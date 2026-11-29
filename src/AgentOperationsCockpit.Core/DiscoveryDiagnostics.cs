namespace AgentOperationsCockpit.Core;

public static class DiscoveryDiagnostics
{
    private static readonly IReadOnlyDictionary<string, DiagnosticMessage> Catalogue =
        new Dictionary<string, DiagnosticMessage>(StringComparer.Ordinal)
        {
            ["ROOT_ID_CONFLICT"] = new("Eine Wurzelkennung bezeichnet mehrere Wurzeln.", "A root ID refers to multiple roots."),
            ["ROOT_UNAVAILABLE"] = new("Eine Wurzel konnte nicht freigegeben werden.", "A root could not be authorised."),
            ["ROOT_REFERENCE_INVALID"] = new("Die Bezugswurzel ist nicht eindeutig.", "The reference root is ambiguous."),
            ["WORKING_COPY_ID_CONFLICT"] = new("Kennungen für Arbeitskopien widersprechen sich.", "Working-copy IDs conflict."),
            ["ACCESS_DENIED"] = new("Eine Quelle liegt nicht im belegten Lesebereich.", "A source is outside the verified read scope."),
            ["GIT_METADATA_UNAVAILABLE"] = new("Git-Metadaten fehlen oder sind nicht lesbar.", "Git metadata is absent or unreadable."),
            ["GIT_STATE_CHANGED"] = new("Der Branch oder HEAD hat sich während der Erfassung geändert.", "The branch or HEAD changed during capture."),
            ["GIT_FACT_UNPROVEN"] = new("Die erlaubten Metadaten reichen für eine Git-Angabe nicht aus.", "Permitted metadata cannot establish a Git fact."),
            ["TOOL_NOT_FOUND"] = new("Werkzeug nicht gefunden.", "Tool not found."),
            ["TOOL_CHECK_UNPROVEN"] = new("Die Verfügbarkeit des Werkzeugs ist nicht belegt.", "Tool availability is not established."),
            ["ENTRY_INVALID"] = new("Ein Eintrag der Anfrage ist ungültig.", "A request entry is invalid."),
            ["UNSAFE_VALUE"] = new("Eine Git-Angabe kann nicht sicher ausgegeben werden.", "A Git value cannot be emitted safely."),
            ["INVALID_REQUEST"] = new("Aufruf oder Eingabe ist ungültig.", "The invocation or input is invalid."),
            ["NO_AUTHORISED_ROOT"] = new("Keine freigegebene Wurzel verbleibt.", "No authorised root remains."),
            ["SNAPSHOT_FAILURE"] = new("Die Momentaufnahme konnte nicht erstellt werden.", "The snapshot could not be produced."),
            ["OUTPUT_FAILURE"] = new("Die Ausgabe wurde unterbrochen.", "Output was interrupted.")
        };

    public static Diagnostic For(string code, ObservationReference? reference = null) =>
        new(code, Catalogue[code], reference);

    public static bool IsSnapshotCode(string code) => Catalogue.ContainsKey(code) &&
        code is not ("INVALID_REQUEST" or "NO_AUTHORISED_ROOT" or "SNAPSHOT_FAILURE" or "OUTPUT_FAILURE");

    public static IEnumerable<Diagnostic> CanonicalOrder(IEnumerable<Diagnostic> source) => source
        .OrderBy(error => error.Code, StringComparer.Ordinal)
        .ThenBy(error => error.Observation?.Kind.ToString() ?? "", StringComparer.Ordinal)
        .ThenBy(error => error.Observation?.Id ?? "", StringComparer.Ordinal)
        .ThenBy(error => error.Message.De, StringComparer.Ordinal)
        .ThenBy(error => error.Message.En, StringComparer.Ordinal);
}
