namespace AgentOperationsCockpit.Core;

public sealed record RootGrant(string? RootId, string? Path);
public sealed record WorkingCopyRequest(string? RepositoryId, string? WorkingCopyId,
    string? Path, string? ReferenceRootId);
public sealed record ToolSearch(string? RootId, string? RelativePath);
public sealed record CaptureRequest(string NodeId, IReadOnlyList<RootGrant> Roots,
    IReadOnlyList<WorkingCopyRequest> Repositories, IReadOnlyList<string?> Tools, IReadOnlyList<ToolSearch> ToolSearch);

public enum BranchState { Named, Detached, Unknown, Unavailable }
public enum HeadState { Commit, Unborn, Unknown, Unavailable }
public enum WorkingTree { Clean, Dirty, Unknown, Unavailable }
public enum Availability { Available, Unavailable, Unknown }
public enum ObservationKind { WorkingCopy, Tool }
public sealed record Branch(BranchState State, string? Name = null);
public sealed record Head(HeadState State, string? Oid = null);
public sealed record RepositoryObservation(string RepositoryId, string WorkingCopyId, string RootId,
    Branch Branch, Head Head, WorkingTree WorkingTree);
public sealed record ToolObservation(string Tool, Availability Availability);
public sealed record ObservationReference(ObservationKind Kind, string Id);
public sealed record DiagnosticMessage(string De, string En);
public sealed record Diagnostic(string Code, DiagnosticMessage Message, ObservationReference? Observation = null);
public sealed record WorkspaceSnapshot(string NodeId, DateTimeOffset CapturedAt,
    IReadOnlyList<RepositoryObservation> Repositories, IReadOnlyList<ToolObservation> Tools,
    IReadOnlyList<Diagnostic> Errors)
{
    public const string SchemaVersion = "1.0";
    public const string Source = "LocalDiscovery";
}
