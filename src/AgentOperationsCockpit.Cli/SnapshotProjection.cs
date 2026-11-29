using System.Globalization;
using System.Text;
using System.Text.Json;
using AgentOperationsCockpit.Core;

namespace AgentOperationsCockpit.Cli;

public static class SnapshotProjection
{
    public const string TimestampFormat = "yyyy-MM-dd'T'HH:mm:ss.fffffff'Z'";

    public static byte[] Json(WorkspaceSnapshot model)
    {
        Validate(model);
        return JsonBytes(writer =>
        {
            writer.WriteStartObject();
            writer.WriteString("schemaVersion", WorkspaceSnapshot.SchemaVersion);
            writer.WriteString("source", WorkspaceSnapshot.Source);
            writer.WriteString("nodeId", model.NodeId);
            writer.WriteString("capturedAt", Timestamp(model));
            writer.WriteStartArray("repositories");
            foreach (var repository in model.Repositories)
            {
                writer.WriteStartObject();
                writer.WriteString("repositoryId", repository.RepositoryId);
                writer.WriteString("workingCopyId", repository.WorkingCopyId);
                writer.WriteString("rootId", repository.RootId);
                writer.WriteStartObject("branch");
                writer.WriteString("state", repository.Branch.State.ToString());
                if (repository.Branch.Name is not null)
                    writer.WriteString("name", repository.Branch.Name);
                writer.WriteEndObject();
                writer.WriteStartObject("head");
                writer.WriteString("state", repository.Head.State.ToString());
                if (repository.Head.Oid is not null)
                    writer.WriteString("oid", repository.Head.Oid);
                writer.WriteEndObject();
                writer.WriteString("workingTree", repository.WorkingTree.ToString());
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
            writer.WriteStartArray("tools");
            foreach (var tool in model.Tools)
            {
                writer.WriteStartObject();
                writer.WriteString("tool", tool.Tool);
                writer.WriteString("availability", tool.Availability.ToString());
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
            writer.WriteStartArray("errors");
            foreach (var error in model.Errors)
            {
                WriteDiagnostic(writer, error);
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
            writer.WriteEndObject();
        });
    }

    public static string Text(WorkspaceSnapshot model)
    {
        Validate(model);
        var output = new StringBuilder();
        void Line(string value) => output.Append(value).Append('\n');
        Line("Workspace-Momentaufnahme / Workspace snapshot");
        Line($"Schemaversion / Schema version: {WorkspaceSnapshot.SchemaVersion}");
        Line($"Quelle / Source: {WorkspaceSnapshot.Source}");
        Line($"Node-Kennung / Node ID: {model.NodeId}");
        Line($"Erfassungsbeginn (UTC) / Capture start (UTC): {Timestamp(model)}");
        Line("");
        Line("Arbeitskopien / Working copies");
        if (model.Repositories.Count == 0)
            Line("Keine / None");
        foreach (var repository in model.Repositories)
        {
            Line($"Arbeitskopie-Kennung / Working-copy ID: {repository.WorkingCopyId}");
            Line($"Repository-Kennung / Repository ID: {repository.RepositoryId}");
            Line($"Bezugswurzel / Reference root: {repository.RootId}");
            Line($"Branch-Zustand / Branch state: {repository.Branch.State}");
            if (repository.Branch.Name is not null)
                Line($"Branch-Name / Branch name: {repository.Branch.Name}");
            Line($"HEAD-Zustand / HEAD state: {repository.Head.State}");
            if (repository.Head.Oid is not null)
                Line($"Commit-Kennung / Commit ID: {repository.Head.Oid}");
            Line($"Arbeitsbaumklasse / Worktree class: {repository.WorkingTree}");
            Line("");
        }
        Line("Werkzeuge / Tools");
        if (model.Tools.Count == 0)
            Line("Keine / None");
        foreach (var tool in model.Tools)
        {
            Line($"Werkzeug / Tool: {tool.Tool}");
            Line($"Verfügbarkeit / Availability: {tool.Availability}");
        }
        Line("");
        Line("Fehler / Errors");
        if (model.Errors.Count == 0)
            Line("Keine / None");
        foreach (var error in model.Errors)
        {
            Line($"Fehlercode / Error code: {error.Code}");
            Line($"DE: {error.Message.De}");
            Line($"EN: {error.Message.En}");
            if (error.Observation is not null)
                Line($"Beobachtungsverweis / Observation reference: {error.Observation.Kind}, {error.Observation.Id}");
        }
        return output.ToString();
    }

    internal static byte[] Fatal(string code, bool rootConflict = false) => JsonBytes(writer =>
    {
        WriteDiagnostic(writer, DiscoveryDiagnostics.For(code));
        if (rootConflict && code == "NO_AUTHORISED_ROOT")
        {
            writer.WriteStartArray("causes");
            writer.WriteStringValue("ROOT_ID_CONFLICT");
            writer.WriteEndArray();
        }
        writer.WriteEndObject();
    });

    private static void Validate(WorkspaceSnapshot model)
    {
        var repositories = model.Repositories.Select(row => row.WorkingCopyId).ToArray();
        var tools = model.Tools.Select(row => row.Tool).ToArray();
        static bool OrderedUnique(IEnumerable<string> values) =>
            values.SequenceEqual(values.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
        if (!DiscoveryRequestValidation.ValidIdentifier(model.NodeId) ||
            !OrderedUnique(repositories) || !OrderedUnique(tools) ||
            !model.Errors.SequenceEqual(DiscoveryDiagnostics.CanonicalOrder(model.Errors)))
            throw Invalid();

        foreach (var row in model.Repositories)
        {
            if (!DiscoveryRequestValidation.ValidIdentifier(row.RepositoryId) ||
                !DiscoveryRequestValidation.ValidIdentifier(row.RootId) ||
                !DiscoveryRequestValidation.ValidIdentifier(row.WorkingCopyId) ||
                !Enum.IsDefined(row.Branch.State) || !Enum.IsDefined(row.Head.State) || !Enum.IsDefined(row.WorkingTree) ||
                !(row.Branch.State == BranchState.Named ? row.Branch.Name is not null && GitMetadataReader.SafeRefName(row.Branch.Name) : row.Branch.Name is null) ||
                !(row.Head.State == HeadState.Commit ? row.Head.Oid is not null && GitMetadataReader.Oid(row.Head.Oid, null) : row.Head.Oid is null) ||
                (row.Branch.State == BranchState.Detached && row.Head.State != HeadState.Commit) ||
                (row.Head.State == HeadState.Unborn && row.Branch.State != BranchState.Named) ||
                ((row.Branch.State == BranchState.Unavailable || row.Head.State == HeadState.Unavailable || row.WorkingTree == WorkingTree.Unavailable) &&
                    !(row.Branch.State == BranchState.Unavailable && row.Head.State == HeadState.Unavailable && row.WorkingTree == WorkingTree.Unavailable)) ||
                ((row.WorkingTree is WorkingTree.Clean or WorkingTree.Dirty) &&
                    (row.Head.State is not (HeadState.Commit or HeadState.Unborn) || row.Branch.State is not (BranchState.Named or BranchState.Detached))))
                throw Invalid();
        }
        foreach (var tool in model.Tools)
            if (!DiscoveryRequestValidation.ValidToolName(tool.Tool) || !Enum.IsDefined(tool.Availability))
                throw Invalid();

        var repositoryIds = repositories.ToHashSet(StringComparer.Ordinal);
        var toolIds = tools.ToHashSet(StringComparer.Ordinal);
        foreach (var error in model.Errors)
        {
            if (!DiscoveryDiagnostics.IsSnapshotCode(error.Code) ||
                DiscoveryDiagnostics.For(error.Code).Message != error.Message ||
                (error.Observation is { } reference && !(reference.Kind switch
                {
                    ObservationKind.WorkingCopy => repositoryIds.Contains(reference.Id),
                    ObservationKind.Tool => toolIds.Contains(reference.Id),
                    _ => false
                })))
                throw Invalid();
        }
    }

    private static InvalidOperationException Invalid() => new("Snapshot violates its output contract.");
    private static string Timestamp(WorkspaceSnapshot model) =>
        model.CapturedAt.UtcDateTime.ToString(TimestampFormat, CultureInfo.InvariantCulture);

    private static byte[] JsonBytes(Action<Utf8JsonWriter> emit)
    {
        using var output = new MemoryStream();
        using (var writer = new Utf8JsonWriter(output, new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Default }))
            emit(writer);
        return output.ToArray();
    }

    private static void WriteDiagnostic(Utf8JsonWriter writer, Diagnostic error)
    {
        writer.WriteStartObject();
        writer.WriteString("code", error.Code);
        writer.WriteStartObject("message");
        writer.WriteString("de", error.Message.De);
        writer.WriteString("en", error.Message.En);
        writer.WriteEndObject();
        if (error.Observation is not null)
        {
            writer.WriteStartObject("observation");
            writer.WriteString("kind", error.Observation.Kind.ToString());
            writer.WriteString("id", error.Observation.Id);
            writer.WriteEndObject();
        }
    }
}
