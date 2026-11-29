namespace AgentOperationsCockpit.Core;

public interface ICaptureClock
{
    DateTimeOffset UtcNow { get; }
}

public enum AccessResult { Present, Missing, Denied }
public enum EntryKind { Directory, RegularFile, Other }
public enum ExecutableEvidence { Yes, No, Unproven }
public readonly record struct FileIdentity(ulong Volume, ulong File, ulong FileHigh = 0);
public sealed record EntryInfo(FileIdentity Identity, EntryKind Kind, ExecutableEvidence Executable = ExecutableEvidence.Unproven);
public readonly record struct ReadResult<T>(AccessResult Status, T? Value) where T : class;
public sealed record AuthorisedRoot(string Id, string Path, FileIdentity Identity);
public sealed record AuthorisedCopy(string RepositoryId, string Id, AuthorisedRoot Root,
    string RelativePath, FileIdentity Identity);
public sealed record AuthorisedSearch(AuthorisedRoot Root, string RelativePath);

// Only this port admits absolute roots. Operations on a root take relative paths.
public interface IWorkspaceMetadata
{
    ReadResult<EntryInfo> IdentifyRoot(string absolutePath);
    ReadResult<EntryInfo> Inspect(AuthorisedRoot root, string relativePath);
    ReadResult<IReadOnlyList<string>> List(AuthorisedRoot root, string relativeDirectory);
}

// A metadata byte read is deliberately a separate capability, not a general file API.
public interface IGitMetadata
{
    ReadResult<byte[]> ReadMarker(AuthorisedCopy copy);
    ReadResult<byte[]> Read(AuthorisedRoot root, string relativeGitDirectory, string metadataName,
        FileIdentity? expectedDirectory = null);
}

public sealed record GitFacts(Branch Branch, Head Head, WorkingTree WorkingTree, string? Code = null);

public interface IGitObservationReader
{
    GitFacts Observe(AuthorisedCopy copy);
}

public interface IToolObservationReader
{
    Availability Observe(string tool, IReadOnlyList<AuthorisedSearch> directories);
}
