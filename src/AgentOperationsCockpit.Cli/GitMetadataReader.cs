using System.Buffers.Binary;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using AgentOperationsCockpit.Core;

namespace AgentOperationsCockpit.Cli;

public sealed class GitMetadataReader(IWorkspaceMetadata workspace, IGitMetadata git,
    IReadOnlyList<AuthorisedRoot> roots) : IGitObservationReader
{
    private sealed record Location(AuthorisedRoot Root, string Path, FileIdentity Identity);
    private sealed record Locations(Location Worktree, Location Common);
    private sealed record GitConfiguration(int HashBytes, bool CanCheckTree, bool IgnoreCase, string? ExcludesFile);
    private sealed record Entry(string Mode, string Oid);
    private sealed record Revision(Branch Branch, Head Head, string? RawRef, string? Code = null);
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private const int MaxEntries = 32_768;
    private const int MaxObjectBytes = 8 * 1024 * 1024;
    private static readonly GitFacts Unavailable = new(new(BranchState.Unavailable), new(HeadState.Unavailable),
        WorkingTree.Unavailable, "GIT_METADATA_UNAVAILABLE");
    private static readonly GitFacts Changed = new(new(BranchState.Unknown), new(HeadState.Unknown),
        WorkingTree.Unknown, "GIT_STATE_CHANGED");

    public GitFacts Observe(AuthorisedCopy copy)
    {
        var locations = Locate(copy);
        if (locations is null)
            return Unavailable;
        var configResult = Read(locations.Common, "config");
        if (configResult.Status != AccessResult.Present)
            return Unavailable;
        var config = ParseConfig(configResult.Value!);
        var first = ReadRevision(locations, config);
        if (first is null)
            return Unavailable;

        var tree = config?.CanCheckTree is true && first.Code is null
            ? Classify(copy, locations, config, first.Head) : WorkingTree.Unknown;
        var current = Locate(copy);
        if (current is null)
            return Unavailable;
        if (current != locations)
            return Changed;
        var second = ReadRevision(current, config);
        if (second is null)
            return Unavailable;
        if (first != second)
            return Changed;
        return new(first.Branch, first.Head, tree,
            first.Code ?? (tree == WorkingTree.Unknown ? "GIT_FACT_UNPROVEN" : null));
    }

    private Locations? Locate(AuthorisedCopy copy)
    {
        if (workspace.Inspect(copy.Root, copy.RelativePath).Value?.Identity != copy.Identity)
            return null;
        string marker = Combine(copy.RelativePath, ".git");
        var entry = workspace.Inspect(copy.Root, marker);
        Location? worktree;
        if (entry is { Status: AccessResult.Present, Value.Kind: EntryKind.Directory })
            worktree = new(copy.Root, marker, entry.Value.Identity);
        else if (entry is { Status: AccessResult.Present, Value.Kind: EntryKind.RegularFile } &&
            SingleLine(git.ReadMarker(copy)) is { } reference && reference.StartsWith("gitdir: ", StringComparison.Ordinal))
            worktree = LocateReference(Absolute(copy.Root, copy.RelativePath), reference[8..]);
        else
            return null;
        if (worktree is null)
            return null;
        var common = Read(worktree, "commondir");
        return common.Status == AccessResult.Missing ? new(worktree, worktree) :
            SingleLine(common) is { } commonPath &&
                LocateReference(Absolute(worktree.Root, worktree.Path), commonPath) is { } resolved
                ? new(worktree, resolved) : null;
    }

    private Location? LocateReference(string relativeBase, string value)
    {
        if (value.Length is < 1 or > 4096 || value.Any(char.IsControl))
            return null;
        string full;
        try
        {
            // Git references may contain parent components. Normalisation chooses a
            // candidate only. It does not carry any authority from the issuer.
            var candidate = Path.GetFullPath(value, relativeBase);
            if (!DiscoveryRequestValidation.TryAbsolute(candidate, out full))
                return null;
        }
        catch (Exception error) when (error is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return null;
        }
        foreach (var root in roots.OrderByDescending(root => root.Path.Length).ThenBy(root => root.Id, StringComparer.Ordinal))
            if (DiscoveryRequestValidation.TryRelative(root.Path, full, out var relative) &&
                workspace.Inspect(root, relative) is { Status: AccessResult.Present, Value.Kind: EntryKind.Directory } actual)
                return new(root, relative, actual.Value.Identity);
        return null;
    }

    private Revision? ReadRevision(Locations location, GitConfiguration? config)
    {
        var result = Read(location.Worktree, "HEAD");
        var raw = SingleLine(result);
        if (result.Status != AccessResult.Present)
            return null;
        if (raw is null)
            return new(new(BranchState.Unknown), new(HeadState.Unknown), null, "GIT_FACT_UNPROVEN");
        if (raw.StartsWith("ref: refs/heads/", StringComparison.Ordinal))
        {
            var reference = raw[5..];
            var name = raw[16..];
            if (!SafeRefName(name))
                return new(new(BranchState.Unknown), new(HeadState.Unknown), raw, "UNSAFE_VALUE");
            var branch = new Branch(BranchState.Named, name);
            var loose = Read(location.Common, reference);
            if (loose.Status == AccessResult.Denied)
                return null;
            if (loose.Status == AccessResult.Present)
                return SingleLine(loose) is { } oid && Oid(oid, config?.HashBytes)
                    ? new(branch, new(HeadState.Commit, oid), raw)
                    : new(branch, new(HeadState.Unknown), raw, "GIT_FACT_UNPROVEN");
            var packed = Read(location.Common, "packed-refs");
            if (packed.Status == AccessResult.Denied)
                return null;
            if (config is null)
                return new(branch, new(HeadState.Unknown), raw, "GIT_FACT_UNPROVEN");
            if (packed.Status == AccessResult.Missing)
                return new(branch, new(HeadState.Unborn), raw);
            string? found = null;
            if (Decode(packed.Value!) is not { } text)
                return new(branch, new(HeadState.Unknown), raw, "GIT_FACT_UNPROVEN");
            foreach (var row in text.Split('\n'))
            {
                var line = row.TrimEnd('\r');
                if (line.Length == 0 || line[0] == '#')
                    continue;
                if (line[0] == '^' && Oid(line[1..], config.HashBytes))
                    continue;
                var split = line.IndexOf(' ');
                if (split < 1 || !Oid(line[..split], config.HashBytes))
                    return new(branch, new(HeadState.Unknown), raw, "GIT_FACT_UNPROVEN");
                if (!line.AsSpan(split + 1).SequenceEqual(reference))
                    continue;
                if (found is not null)
                    return new(branch, new(HeadState.Unknown), raw, "GIT_FACT_UNPROVEN");
                found = line[..split];
            }
            return found is null ? new(branch, new(HeadState.Unborn), raw) : new(branch, new(HeadState.Commit, found), raw);
        }
        return Oid(raw, config?.HashBytes)
            ? new(new(BranchState.Detached), new(HeadState.Commit, raw), raw)
            : new(new(BranchState.Unknown), new(HeadState.Unknown), raw, "GIT_FACT_UNPROVEN");
    }

    private WorkingTree Classify(AuthorisedCopy copy, Locations location, GitConfiguration config, Head head)
    {
        var previous = new Dictionary<string, Entry>(StringComparer.Ordinal);
        if (head.State == HeadState.Commit)
        {
            var commit = ReadObject(location.Common, head.Oid!, config.HashBytes, "commit");
            if (commit is null)
                return WorkingTree.Unknown;
            var firstLine = 5 + config.HashBytes * 2;
            if (commit.Length <= firstLine || !commit.AsSpan(0, 5).SequenceEqual("tree "u8) || commit[firstLine] != '\n')
                return WorkingTree.Unknown;
            var treeOid = Encoding.ASCII.GetString(commit.AsSpan(5, firstLine - 5));
            if (!Oid(treeOid, config.HashBytes) ||
                !ReadTree(location.Common, treeOid, config.HashBytes, "", 0, [MaxEntries], previous))
                return WorkingTree.Unknown;
        }
        else if (head.State != HeadState.Unborn)
            return WorkingTree.Unknown;

        var indexResult = Read(location.Worktree, "index");
        var index = indexResult.Status == AccessResult.Missing && previous.Count == 0 ?
            new Dictionary<string, Entry>(StringComparer.Ordinal) :
            indexResult.Status == AccessResult.Present ? ReadIndex(indexResult.Value!, config.HashBytes) : null;
        if (index is null)
            return WorkingTree.Unknown;
        if (previous.Count != index.Count || previous.Any(pair => !index.TryGetValue(pair.Key, out var value) || value != pair.Value))
            return WorkingTree.Dirty;

        if (index.Keys.Any(path => workspace.Inspect(copy.Root, Combine(copy.RelativePath, path)).Status == AccessResult.Missing))
            return WorkingTree.Dirty;
        // A present tracked file is not assumed unchanged. We must still look
        // for independently provable Dirty evidence from untracked entries.
        return ClassifyListing(copy, location.Common, config, index.Keys, index.Count > 0);
    }

    private WorkingTree ClassifyListing(AuthorisedCopy copy, Location common, GitConfiguration config,
        IEnumerable<string> indexed, bool incomplete)
    {
        var comparer = config.IgnoreCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
        var tracked = new HashSet<string>(indexed, comparer);
        var untracked = new List<string>();
        var stack = new Stack<(string Path, int Depth)>();
        stack.Push(("", 0));
        var visited = 0;
        var localIgnoreUnknown = false;
        while (stack.TryPop(out var item))
        {
            if (item.Depth > 32)
                return WorkingTree.Unknown;
            var list = workspace.List(copy.Root, Combine(copy.RelativePath, item.Path));
            if (list.Value is not { } names)
            {
                incomplete = true;
                continue;
            }
            foreach (var name in names)
            {
                if (++visited > MaxEntries)
                    return WorkingTree.Unknown;
                if (name.Equals(".git", StringComparison.OrdinalIgnoreCase))
                {
                    if (item.Path.Length != 0)
                        return WorkingTree.Unknown; // A nested Git source was not listed for capture.
                    continue;
                }
                localIgnoreUnknown |= name.Equals(".gitignore", StringComparison.OrdinalIgnoreCase);
                string relative = Combine(item.Path, name);
                var child = workspace.Inspect(copy.Root, Combine(copy.RelativePath, relative));
                if (child.Value?.Kind == EntryKind.Directory)
                    stack.Push((relative, item.Depth + 1));
                else if (child.Value?.Kind == EntryKind.RegularFile && !tracked.Contains(relative))
                    untracked.Add(name);
                else if (child.Status != AccessResult.Present)
                    incomplete = true;
            }
        }

        if (untracked.Count == 0)
            return incomplete ? WorkingTree.Unknown : WorkingTree.Clean;
        if (localIgnoreUnknown || !KnownExcludesFile(config.ExcludesFile, common))
            return WorkingTree.Unknown;
        var excludes = Read(common, "info/exclude");
        if (Decode(excludes.Value) is not { } ignore)
            return WorkingTree.Unknown;
        var patterns = ignore.Split('\n').Select(value => value.TrimEnd('\r'))
            .Where(value => value.Length > 0 && value[0] != '#').ToArray();
        // Only exact basenames are presently proven. Unsupported rules never
        // become an empty or silently truncated ignore set.
        if (patterns.Any(pattern => !WorkspaceReadBoundary.SafeSegment(pattern) ||
            pattern.StartsWith('!') || pattern.IndexOfAny(['*', '?', '[', ']', ' ']) >= 0))
            return WorkingTree.Unknown;
        if (untracked.Any(name => !patterns.Contains(name, comparer)))
            return WorkingTree.Dirty;
        return incomplete ? WorkingTree.Unknown : WorkingTree.Clean;
    }

    private static bool KnownExcludesFile(string? path, Location common) =>
        path is not null && DiscoveryRequestValidation.TryAbsolute(path, out var absolute) &&
        string.Equals(absolute, Absolute(common.Root, Combine(common.Path, "info/exclude")), StringComparison.Ordinal);

    private static GitConfiguration? ParseConfig(byte[] data)
    {
        if (Decode(data) is not { } text)
            return null;
        var section = "";
        int format = 0, hashBytes = 20;
        var supported = true;
        var ignoreCase = false;
        string? excludesFile = null;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var part in text.Split('\n'))
        {
            var line = part.Trim();
            if (line.Length == 0 || line[0] is '#' or ';')
                continue;
            if (line.StartsWith('[') && line.EndsWith(']'))
            {
                section = line[1..^1].Trim().ToLowerInvariant();
                var sectionName = section.Split([' ', '\t', '.'], 2)[0];
                if (sectionName is "include" or "includeif")
                    return null;
                continue;
            }
            var equals = line.IndexOf('=');
            if (equals < 1 || section.Length == 0)
                return null;
            var key = line[..equals].Trim().ToLowerInvariant();
            var value = line[(equals + 1)..].Trim();
            if (value.EndsWith('\\') || !seen.Add(section + "." + key))
                return null;
            if (section == "extensions")
            {
                if (key != "objectformat")
                    return null; // Includes reftable and per-worktree config.
                hashBytes = value switch { "sha1" => 20, "sha256" => 32, _ => 0 };
            }
            else if (section == "core")
            {
                if (key == "repositoryformatversion" && !int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out format))
                    return null;
                if (key == "excludesfile")
                    excludesFile = value.Trim('"');
                if (key is "sparsecheckout" or "bare" or "worktree")
                    supported &= value.Equals("false", StringComparison.OrdinalIgnoreCase);
                if (key == "ignorecase")
                {
                    var isBoolean = bool.TryParse(value, out ignoreCase);
                    supported &= isBoolean;
                }
            }
        }
        return hashBytes == 0 || format is not (0 or 1) || (hashBytes == 32 && format != 1)
            ? null : new(hashBytes, supported, ignoreCase, excludesFile);
    }

    private static Dictionary<string, Entry>? ReadIndex(byte[] data, int hashBytes)
    {
        if (data.Length < 12 + hashBytes || !data.AsSpan(0, 4).SequenceEqual("DIRC"u8))
            return null;
        int end = data.Length - hashBytes;
        if (!Hash(data.AsSpan(0, end), hashBytes).AsSpan().SequenceEqual(data.AsSpan(end)))
            return null;
        uint version = BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(4));
        uint length = BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(8));
        if (version is not (2 or 3) || length > MaxEntries)
            return null;
        var result = new Dictionary<string, Entry>(StringComparer.Ordinal);
        var start = 12;
        int headerLength = 42 + hashBytes;
        for (var i = 0; i < length; i++)
        {
            if (end - start <= headerLength)
                return null;
            var entry = data.AsSpan(start, end - start);
            uint mode = BinaryPrimitives.ReadUInt32BigEndian(entry[24..]);
            var flags = BinaryPrimitives.ReadUInt16BigEndian(entry[(40 + hashBytes)..]);
            if ((flags & 0xf000) != 0)
                return null; // Sparse/intent-to-add/staged conflict require independent interpretation.
            var zero = entry[headerLength..].IndexOf((byte)0);
            if (zero <= 0 || zero > 4096)
                return null;
            var path = Decode(entry.Slice(headerLength, zero));
            if (!ValidGitPath(path) || (flags & 0xfff) != Math.Min(zero, 0xfff))
                return null;
            string? fileMode = mode switch { 0x81a4 => "100644", 0x81ed => "100755", _ => null };
            if (fileMode is null || !result.TryAdd(path!, new(fileMode, Convert.ToHexStringLower(entry.Slice(40, hashBytes)))))
                return null;
            int padded = (headerLength + zero + 8) / 8 * 8;
            if (padded > entry.Length || entry[(headerLength + zero)..padded].ContainsAnyExcept((byte)0))
                return null;
            start += padded;
        }
        while (start < end)
        {
            if (end - start < 8 || data[start] is < (byte)'A' or > (byte)'Z')
                return null; // A required extension cannot be ignored.
            uint size = BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(start + 4));
            if (size > end - start - 8)
                return null;
            start += 8 + (int)size;
        }
        return result;
    }

    private bool ReadTree(Location gitDirectory, string objectId, int hashBytes, string prefix, int depth,
        int[] budget, Dictionary<string, Entry> result)
    {
        if (depth > 32 || --budget[0] < 0 || ReadObject(gitDirectory, objectId, hashBytes, "tree") is not { } data)
            return false;
        var position = 0;
        var names = new HashSet<string>(StringComparer.Ordinal);
        while (position < data.Length)
        {
            if (--budget[0] < 0)
                return false;
            var entry = data.AsSpan(position);
            var zero = entry.IndexOf((byte)0);
            var space = entry.IndexOf((byte)' ');
            if (space is < 1 or > 6 || zero <= space + 1 || zero > 270 || entry.Length <= zero + hashBytes)
                return false;
            var mode = Encoding.ASCII.GetString(entry[..space]);
            var name = Decode(entry[(space + 1)..zero]);
            if (name is null || !WorkspaceReadBoundary.SafeSegment(name) || !names.Add(name) ||
                name.Equals(".git", StringComparison.OrdinalIgnoreCase))
                return false;
            var path = Combine(prefix, name);
            var oid = Convert.ToHexStringLower(entry.Slice(zero + 1, hashBytes));
            if (mode == "40000")
            {
                if (!ReadTree(gitDirectory, oid, hashBytes, path, depth + 1, budget, result))
                    return false;
            }
            else if (mode is not ("100644" or "100755") || !result.TryAdd(path, new(mode, oid)))
                return false;
            position += zero + 1 + hashBytes;
        }
        return true;
    }

    private byte[]? ReadObject(Location location, string oid, int hashBytes, string type)
    {
        var data = Read(location, $"objects/{oid[..2]}/{oid[2..]}").Value;
        if (data is null)
            return null;
        try
        {
            using var stream = new ZLibStream(new MemoryStream(data), CompressionMode.Decompress);
            using var decoded = new MemoryStream();
            var buffer = new byte[8192];
            int read;
            while ((read = stream.Read(buffer)) > 0)
            {
                if (decoded.Length + read > MaxObjectBytes)
                    return null;
                decoded.Write(buffer, 0, read);
            }
            var bytes = decoded.ToArray();
            if (Convert.ToHexStringLower(Hash(bytes, hashBytes)) != oid)
                return null;
            var zero = Array.IndexOf(bytes, (byte)0);
            var prefix = type + " ";
            if (zero <= prefix.Length || zero > 24 || !Encoding.ASCII.GetString(bytes, 0, prefix.Length).Equals(prefix, StringComparison.Ordinal) ||
                !int.TryParse(Encoding.ASCII.GetString(bytes, prefix.Length, zero - prefix.Length),
                    NumberStyles.None, CultureInfo.InvariantCulture, out var length) || length != bytes.Length - zero - 1)
                return null;
            return bytes[(zero + 1)..];
        }
        catch (Exception error) when (error is IOException or InvalidDataException)
        {
            return null;
        }
    }

    private ReadResult<byte[]> Read(Location location, string name) => git.Read(location.Root, location.Path, name, location.Identity);
    private static byte[] Hash(ReadOnlySpan<byte> value, int size) => size == 20 ? SHA1.HashData(value) : SHA256.HashData(value);
    internal static bool Oid(string value, int? length) => (length.HasValue ? value.Length == length.Value * 2 : value.Length is 40 or 64) &&
        value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f') && value.Any(c => c != '0');
    internal static bool SafeRefName(string value) => value.Length is > 0 and <= 255 &&
        !value.Contains("..", StringComparison.Ordinal) &&
        value.Split('/').All(name => name.Length > 0 && !name.StartsWith('.') && !name.EndsWith('.') &&
            !name.EndsWith(".lock", StringComparison.Ordinal) &&
            name.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or '_'));
    private static bool ValidGitPath(string? value) => value is { Length: > 0 } &&
        WorkspaceReadBoundary.SafeRelative(value) && !value.Split('/').Any(v => v.Equals(".git", StringComparison.OrdinalIgnoreCase));
    private static string? SingleLine(ReadResult<byte[]> value) =>
        Decode(value.Value)?.TrimEnd('\r', '\n') is { Length: > 0 } text && !text.Any(char.IsControl) ? text : null;
    private static string? Decode(byte[]? value) => value is null ? null : Decode(value.AsSpan());
    private static string? Decode(ReadOnlySpan<byte> value)
    {
        try { return Utf8.GetString(value); }
        catch (DecoderFallbackException) { return null; }
    }
    private static string Absolute(AuthorisedRoot root, string path) =>
        path.Length == 0 ? root.Path : Path.Combine(root.Path, path.Replace('/', Path.DirectorySeparatorChar));
    private static string Combine(string directory, string path) => directory.Length == 0 || path.Length == 0
        ? directory + path : directory + "/" + path;
}
