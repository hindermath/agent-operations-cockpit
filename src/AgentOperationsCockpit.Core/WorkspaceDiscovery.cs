namespace AgentOperationsCockpit.Core;

public sealed record CaptureResult(WorkspaceSnapshot? Snapshot, bool RootConflict = false);

public sealed class WorkspaceDiscovery(IWorkspaceMetadata workspace,
    Func<IReadOnlyList<AuthorisedRoot>, IGitObservationReader> buildGitReader,
    IToolObservationReader tools, ICaptureClock clock)
{
    public WorkspaceDiscovery(IWorkspaceMetadata workspace, IGitObservationReader git, IToolObservationReader tools,
        ICaptureClock clock) : this(workspace, _ => git, tools, clock) { }

    public CaptureResult Capture(CaptureRequest request)
    {
        var capturedAt = clock.UtcNow.ToUniversalTime();
        var validated = new DiscoveryRequestValidation(workspace).Validate(request);
        if (validated.Roots.Count == 0)
            return new(null, validated.ErrorCodes.Contains("ROOT_ID_CONFLICT", StringComparer.Ordinal));

        var git = buildGitReader(validated.Roots);
        var repositories = new List<RepositoryObservation>();
        var toolObservations = new List<ToolObservation>();
        var errors = validated.ErrorCodes.Select(code => DiscoveryDiagnostics.For(code)).ToList();
        foreach (var copy in validated.Copies)
        {
            var facts = git.Observe(copy);
            repositories.Add(new(copy.RepositoryId, copy.Id, copy.Root.Id, facts.Branch, facts.Head, facts.WorkingTree));
            if (facts.Code is not null)
                errors.Add(DiscoveryDiagnostics.For(facts.Code, new(ObservationKind.WorkingCopy, copy.Id)));
        }
        foreach (var tool in validated.Tools)
        {
            var availability = tools.Observe(tool, validated.Searches);
            // A rejected search scope prevents a definitive negative result.
            if (availability == Availability.Unavailable && validated.SearchRejected)
                availability = Availability.Unknown;
            toolObservations.Add(new(tool, availability));
            if (availability != Availability.Available)
                errors.Add(DiscoveryDiagnostics.For(availability == Availability.Unavailable ? "TOOL_NOT_FOUND" :
                    "TOOL_CHECK_UNPROVEN", new(ObservationKind.Tool, tool)));
        }
        return new(new(request.NodeId, capturedAt, repositories, toolObservations,
            DiscoveryDiagnostics.CanonicalOrder(errors).ToArray()));
    }
}
