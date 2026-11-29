using AgentOperationsCockpit.Core;
using Microsoft.Win32.SafeHandles;

namespace AgentOperationsCockpit.Cli;

public sealed class ReadCounts
{
    public int MetadataByteReads { get; internal set; }
    public int DirectoryListings { get; internal set; }
    public int EntryInspections { get; internal set; }
    public int NativeOpenAttempts { get; private set; }
    public int WritableOpenAttempts { get; private set; }

    internal void RecordNativeOpen(bool readOnly)
    {
        NativeOpenAttempts++;
        if (!readOnly)
            WritableOpenAttempts++;
    }
}

internal static class ReadOnlyOpen
{
    internal static void Require(ReadCounts? counts, bool readOnly)
    {
        counts?.RecordNativeOpen(readOnly);
        if (!readOnly)
            throw new InvalidOperationException("Discovery cannot acquire a writable handle.");
    }
}

internal enum OpenPurpose { Inspect, List, Read, ExecuteCheck }
internal sealed record NativeEntry(EntryInfo Info, uint Links, long Size);
internal sealed class OpenedEntry(SafeFileHandle handle, NativeEntry entry, IDisposable? parents = null) : IDisposable
{
    private IDisposable? ancestor;
    public SafeFileHandle Handle { get; } = handle;
    public NativeEntry Entry { get; } = entry;
    public void Keep(IDisposable root) => ancestor = root;
    public void Dispose()
    {
        Handle.Dispose();
        parents?.Dispose();
        ancestor?.Dispose();
    }
}

internal interface IRootedFileSystem
{
    ReadResult<OpenedEntry> OpenRoot(string absolutePath);
    ReadResult<OpenedEntry> Open(OpenedEntry root, string relative, OpenPurpose purpose);
    ReadResult<IReadOnlyList<string>> List(OpenedEntry directory);
}

public sealed class WorkspaceReadBoundary(ReadCounts? counts = null) : IWorkspaceMetadata, IGitMetadata
{
    private const int MaxMetadataBytes = 8 * 1024 * 1024;
    private readonly IRootedFileSystem? system = OperatingSystem.IsWindows() ? new WindowsRootedFileSystem(counts) :
        OperatingSystem.IsMacOS() || OperatingSystem.IsLinux() ? new UnixRootedFileSystem(counts) : null;

    public ReadResult<EntryInfo> IdentifyRoot(string absolutePath)
    {
        var result = system?.OpenRoot(absolutePath) ?? new(AccessResult.Denied, null);
        using var root = result.Value;
        return new(result.Status, root?.Entry.Info);
    }

    public ReadResult<EntryInfo> Inspect(AuthorisedRoot root, string relativePath)
    {
        var result = Open(root, relativePath, OpenPurpose.Inspect);
        using var entry = result.Value;
        if (entry is not null && counts is not null)
            counts.EntryInspections++;
        return new(result.Status, entry?.Entry.Info);
    }

    internal ReadResult<EntryInfo> InspectExecutable(AuthorisedSearch search, FileIdentity expectedDirectory, string name)
    {
        if (!SafeSegment(name))
            return new(AccessResult.Denied, null);
        using var parent = Open(search.Root, search.RelativePath, OpenPurpose.List).Value;
        if (parent is null || parent.Entry.Info.Identity != expectedDirectory)
            return new(AccessResult.Denied, null);
        var result = system!.Open(parent, name, OpenPurpose.ExecuteCheck);
        using var entry = result.Value;
        if (entry is not null && counts is not null)
            counts.EntryInspections++;
        return new(result.Status, entry?.Entry.Info);
    }

    public ReadResult<IReadOnlyList<string>> List(AuthorisedRoot root, string relativeDirectory)
    {
        var result = Open(root, relativeDirectory, OpenPurpose.List);
        using var directory = result.Value;
        if (directory is null)
            return new(result.Status, null);
        if (counts is not null)
            counts.DirectoryListings++;
        return system!.List(directory);
    }

    public ReadResult<byte[]> ReadMarker(AuthorisedCopy copy)
    {
        var rootResult = Open(copy.Root, copy.RelativePath, OpenPurpose.List);
        using var directory = rootResult.Value;
        if (directory is null || directory.Entry.Info.Identity != copy.Identity)
            return new(AccessResult.Denied, null);
        // A linked-worktree marker is the only metadata file permitted in a copy's root.
        return ReadFrom(directory, ".git");
    }

    public ReadResult<byte[]> Read(AuthorisedRoot root, string relativeGitDirectory, string metadataName,
        FileIdentity? expectedDirectory = null)
    {
        if (!IsGitMetadataName(metadataName))
            return new(AccessResult.Denied, null);
        var result = Open(root, relativeGitDirectory, OpenPurpose.List);
        using var directory = result.Value;
        if (directory is null)
            return new(result.Status, null);
        return expectedDirectory is not null && directory.Entry.Info.Identity != expectedDirectory
            ? new(AccessResult.Denied, null)
            : ReadFrom(directory, metadataName);
    }

    private ReadResult<OpenedEntry> Open(AuthorisedRoot root, string relative, OpenPurpose purpose)
    {
        if (system is null || !SafeRelative(relative))
            return new(AccessResult.Denied, null);
        var rootResult = system.OpenRoot(root.Path);
        var granted = rootResult.Value;
        if (granted is null || granted.Entry.Info.Identity != root.Identity)
        {
            granted?.Dispose();
            return new(AccessResult.Denied, null);
        }
        try
        {
            var result = system.Open(granted, relative, purpose);
            if (result.Value is not { } entry)
                return result;
            entry.Keep(granted);
            granted = null;
            return result;
        }
        finally
        {
            granted?.Dispose();
        }
    }

    private ReadResult<byte[]> ReadFrom(OpenedEntry directory, string name)
    {
        var result = system!.Open(directory, name, OpenPurpose.Read);
        using var file = result.Value;
        if (file is null)
            return new(result.Status, null);
        if (file.Entry is not { Info.Kind: EntryKind.RegularFile, Links: 1, Size: >= 0 and <= MaxMetadataBytes })
            return new(AccessResult.Denied, null);
        try
        {
            var data = new byte[(int)file.Entry.Size];
            if (counts is not null)
                counts.MetadataByteReads++;
            int offset = 0;
            while (offset < data.Length)
            {
                var read = RandomAccess.Read(file.Handle, data.AsSpan(offset), offset);
                if (read == 0)
                    return new(AccessResult.Denied, null);
                offset += read;
            }
            Span<byte> last = stackalloc byte[1];
            return RandomAccess.Read(file.Handle, last, offset) == 0
                ? new(AccessResult.Present, data)
                : new(AccessResult.Denied, null);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            return new(AccessResult.Denied, null);
        }
    }

    private static bool IsGitMetadataName(string name)
    {
        if (!SafeRelative(name))
            return false;
        if (name is "HEAD" or "commondir" or "packed-refs" or "index" or "config" or "info/exclude")
            return true;
        if (name.StartsWith("refs/heads/", StringComparison.Ordinal))
            return name.Length > "refs/heads/".Length;
        return name.StartsWith("objects/", StringComparison.Ordinal) && name.Length is 49 or 73 &&
            name[10] == '/' && name[8..10].All(IsHex) && name[11..].All(IsHex);
    }

    private static bool IsHex(char value) => value is >= '0' and <= '9' or >= 'a' and <= 'f';

    internal static bool SafeRelative(string value) =>
        value.Length == 0 || (value.Length <= 4096 && value.Split('/').All(SafeSegment));

    internal static bool SafeSegment(string value) =>
        value.Length is > 0 and <= 255 && value is not ("." or "..") &&
        !value.Any(c => c is '/' or '\\' or ':' || char.IsControl(c)) &&
        (!OperatingSystem.IsWindows() ||
            (!value.EndsWith(' ') && !value.EndsWith('.') && value.IndexOfAny(['<', '>', '"', '|', '?', '*']) < 0));
}
