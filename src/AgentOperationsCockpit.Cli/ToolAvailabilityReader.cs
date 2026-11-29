using AgentOperationsCockpit.Core;

namespace AgentOperationsCockpit.Cli;

public sealed class ToolAvailabilityReader(WorkspaceReadBoundary workspace) : IToolObservationReader
{
    public Availability Observe(string tool, IReadOnlyList<AuthorisedSearch> directories)
    {
        if (!DiscoveryRequestValidation.ValidToolName(tool))
            return Availability.Unknown;
        var incomplete = directories.Count == 0;
        string[] names = OperatingSystem.IsWindows() && !Path.HasExtension(tool) ?
            [tool, tool + ".exe", tool + ".com"] : [tool];
        foreach (var directory in directories)
        {
            var folder = workspace.Inspect(directory.Root, directory.RelativePath);
            if (folder is not { Status: AccessResult.Present, Value.Kind: EntryKind.Directory })
            {
                incomplete = true;
                continue;
            }
            foreach (var name in names)
            {
                var result = workspace.InspectExecutable(directory, folder.Value.Identity, name);
                if (result is { Status: AccessResult.Present, Value.Kind: EntryKind.RegularFile, Value.Executable: ExecutableEvidence.Yes })
                    return Availability.Available;
                incomplete |= result.Status == AccessResult.Denied ||
                    result is { Status: AccessResult.Present, Value.Kind: EntryKind.RegularFile, Value.Executable: ExecutableEvidence.Unproven };
            }
        }
        return incomplete ? Availability.Unknown : Availability.Unavailable;
    }
}
