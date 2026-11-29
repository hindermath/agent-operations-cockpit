# RAW-01 CLI und JSON-Verträge / RAW-01 CLI and JSON contracts

## Aufruf / Invocation

DE: Der geplante Aufruf lautet `aoc snapshot --format json` oder `aoc snapshot --format text`. `--format` ist Pflicht. Die CLI liest ein UTF-8-JSON-Objekt von stdin bis zum Ende der Eingabe. Die Eingabe enthält lokale Pfade und ist privat. `path` bezeichnet einen absoluten Pfad auf der jeweiligen Plattform. `relativePath` bezeichnet einen relativ zur Wurzel aufzulösenden Suchordner. `tools` enthält nur Werkzeugnamen ohne Pfad. Namen oder Endungen erweitern keine Lesefreigabe. Alle Listenfelder sind Pflicht. `referenceRootId` kann bei eindeutiger Wurzelzuordnung entfallen.

EN: The proposed invocation is `aoc snapshot --format json` or `aoc snapshot --format text`. The format option is required. The CLI reads one UTF-8 JSON object from stdin to end of input. This private input contains local paths. Each `path` is absolute on the respective platform. A `relativePath` is a search directory resolved relative to the root. The tools list takes names without paths. Names and extensions never extend read authority. All list fields are required. The reference root ID may be omitted when the root is unambiguous.

```json
{
  "nodeId": "node-a",
  "roots": [{"rootId": "root-a", "path": "/mnt/demo"}],
  "repositories": [{
    "repositoryId": "repo-a",
    "workingCopyId": "copy-a",
    "path": "/mnt/demo/copy-a",
    "referenceRootId": "root-a"
  }],
  "tools": ["demo-tool"],
  "toolSearch": [{"rootId": "root-a", "relativePath": "tools"}]
}
```

DE: Syntaxfehler, doppelte JSON-Schlüssel, zusätzliche Felder, eine unbrauchbare obligatorische Hülle oder leere Repo- und Werkzeuglisten ergeben `INVALID_REQUEST`. Wurzeln, Arbeitskopien und Werkzeuganfragen werden vor Zugriff einzeln geprüft. Gültige Einträge werden trotz ablehnbarer Einzelfehler bearbeitet. Bleibt nach der Prüfung keine freigegebene Wurzel übrig, endet der Aufruf ohne Snapshot mit `NO_AUTHORISED_ROOT`. Das gilt auch, wenn sämtliche Wurzeln abgewiesen werden. Es gibt keine Ersatzwurzel. Die erlaubten Felder und ihre Zusammenhänge stehen im Datenmodell.

EN: Malformed JSON, duplicate JSON keys, extra properties, an unusable required envelope, or empty repository and tool lists produce INVALID_REQUEST. Validate roots, working copies and tools before accessing them. Process valid entries despite rejectable individual faults. If no authorised root remains after validation, the invocation returns `NO_AUTHORISED_ROOT` without a snapshot. This includes rejection of all supplied roots. There is no fallback root. See the data model for permitted fields and relationships. [Datenmodell / Data model](../data-model.md)

DE: Trägt mindestens ein Wurzelkennungskonflikt dazu bei, dass keine freigegebene Wurzel verbleibt, enthält das einzelne fatale JSON-Fehlerobjekt zusätzlich `"causes": ["ROOT_ID_CONFLICT"]`. `causes` ist nur bei `NO_AUTHORISED_ROOT` zulässig. Ohne beteiligten Konflikt entfällt das Feld. Verbleibt eine freigegebene Wurzel, gehört `ROOT_ID_CONFLICT` in die gemeinsame Fehlerliste des gültigen Snapshots. Es werden keine Pfade oder Kennungen als Ursachen ausgegeben.

EN: If a root identifier conflict contributes to no authorised root remaining, the single fatal JSON error object also includes `"causes": ["ROOT_ID_CONFLICT"]`. The field is allowed only with `NO_AUTHORISED_ROOT` and is omitted if no conflict contributed. If an authorised root remains, `ROOT_ID_CONFLICT` belongs in the valid snapshot's shared error list. Causes contain no paths or identifiers.

## Kanonisches JSON 1.0 / Canonical JSON 1.0

DE: Ein kompaktes UTF-8-Dokument ohne BOM oder abschließenden Zeilenumbruch. Objektfelder erscheinen in der Reihenfolge der jeweiligen `properties` im Schema. Escaping folgt `System.Text.Json` mit `JavaScriptEncoder.Default` unter der freigegebenen .NET-11-Laufzeit. Referenz-Fixtures fixieren auch Escape-Sequenzen für Sonderzeichen. Eine abweichende Bytefolge muss im Vertrag bewertet werden. `capturedAt` hat UTC-Suffix `Z` und sieben Dezimalstellen für Sekundenbruchteile. Repositories werden nach `workingCopyId` sortiert, Werkzeuge nach `tool`, jeweils ordinal unter Beachtung der Groß- und Kleinschreibung. Identische Werkzeugnamen ergeben eine Beobachtung. Die gemeinsame Fehlerliste sortiert nach `code`, dann nach Verweisart und Kennung, dann nach deutschem und englischem Meldungstext. Fehlende Verweise kommen beim gleichen Code zuerst. Gleichwertige Eingaben ergeben bei gleichen Beobachtungen und gleicher Testuhr dieselben Bytes.

EN: One compact UTF-8 document without a BOM or trailing newline. Object properties follow the order of their declarations in the schema. Escaping follows `System.Text.Json` with `JavaScriptEncoder.Default` on the approved .NET 11 runtime. Reference fixtures pin escape sequences for special characters. Review byte changes against the contract. Capture time has a UTC `Z` suffix and seven fractional-second digits. Sort repositories by working-copy ID and tools by name with ordinal case-sensitive comparison. Identical tool names yield one observation. Sort the shared error list by code, reference kind and ID, then German and English message. Missing references sort first for the same code. Equivalent inputs with the same observations and test clock produce identical bytes.

DE: Verbraucher bestimmen zuerst die Version. Unbekannte Versionen sind ein unterscheidbarer Validierungsfehler. Sie prüfen JSON Schema Draft 2020-12 und lesen Zeitangaben als gültiges RFC-3339-Datum. Sie prüfen Beziehungen, Eindeutigkeit und erlaubte Werte zusätzlich zum Schema. Altersprüfung verwendet die vorgegebene Gültigkeit und `capturedAt`, auch wenn der Erfassungsschluss diese Grenze noch einhalten würde. Die CLI liest keine Snapshots ein.

EN: Consumers check the version first. Unknown versions produce a distinct validation failure. Consumers validate the Draft 2020-12 schema and parse timestamps as valid RFC 3339 times. Check relationships, uniqueness and permitted values in addition to schema validation. Freshness uses the supplied validity rule and capture start, even if completion time would still pass. The CLI does not ingest snapshots. [Snapshot-Schema / Snapshot schema](workspace-snapshot.schema.json)

```json
{
  "schemaVersion": "1.0",
  "source": "LocalDiscovery",
  "nodeId": "node-a",
  "capturedAt": "2026-11-28T10:30:00.0000000Z",
  "repositories": [{
    "repositoryId": "repo-a",
    "workingCopyId": "copy-a",
    "rootId": "root-a",
    "branch": {"state": "Named", "name": "Detached"},
    "head": {"state": "Unborn"},
    "workingTree": "Clean"
  }],
  "tools": [{"tool": "demo-tool", "availability": "Unavailable"}],
  "errors": [{
    "code": "TOOL_NOT_FOUND",
    "message": {"de": "Werkzeug nicht gefunden.", "en": "Tool not found."},
    "observation": {"kind": "Tool", "id": "demo-tool"}
  }]
}
```

DE: Das Beispiel ist eingerückt, damit die Struktur lesbar ist. Meldungen kommen aus einem festen DE/EN-Katalog. Zurückgewiesene Werte, native Ausnahme- und Pfadtexte, Exit-Ausgaben lokaler Werkzeuge und sensible Metadaten werden nicht hinein kopiert. Auch zulässige Felder werden vor der Ausgabe auf Vertragsgrenzen geprüft. Ein nicht freigabefähiger Git-Wert wird unbelegt gemeldet. Geheimnisfreiheit beliebiger, vom Aufrufer gewählter Kennungen lässt sich nicht automatisch beweisen. Dafür bleibt die Eingabepflicht aus FR-007 verbindlich.

EN: The example is indented for readability. Diagnostics use a fixed German/English catalogue. Never copy rejected values, native exception or path text, local tool output or sensitive metadata into it. Validate permitted fields against contract boundaries before rendering. Withhold any Git value that cannot be released and mark it unproven. Automatic checks cannot prove that arbitrary caller-supplied IDs contain no secrets. The caller's FR-007 obligation still applies.

DE: Bei unzureichenden erlaubten Metadaten für die Arbeitsbaumklasse gibt der
Snapshot `workingTree: Unknown` und den strukturierten Fehler
`GIT_FACT_UNPROVEN` aus. Der Fehler verweist auf die betroffene Arbeitskopie,
wenn er eindeutig und datensparsam zugeordnet werden kann. Belegte Branch-
und HEAD-Angaben bleiben erhalten. Arbeitsdateiinhalte werden nicht gelesen.

EN: If permitted metadata is insufficient to establish the worktree class,
the snapshot reports `workingTree: Unknown` and a `GIT_FACT_UNPROVEN`
diagnostic. The error references the affected working copy when attribution
is unambiguous and data-minimised. Verified branch and HEAD values remain.
Discovery does not read working-file contents.

## Text und Prozessstatus / Text and process status

DE: Text enthält dieselben Felder, Werte, Zustände und Fehlerbezüge wie JSON. Gut lesbare Überschriften und Bezeichnungen erscheinen DE zuerst und EN danach. Die Erfassung eines Branches namens `Detached` zeigt Zustand `Named` und den Namen separat. Keine ANSI-Sequenzen. Zeilen- und Steuerzeichen in Werten dürfen die Darstellung nicht verändern. Prüfen lässt sich die Parität mit demselben Snapshot-Modell und einer festen Uhr.

EN: Text carries the same fields, values, states and error references as JSON. Readable headings and labels are German-first and English-second. A branch named Detached shows state Named and the branch name separately. No ANSI sequences. Newlines and control characters in values must not alter the presentation. Verify parity against the same snapshot model and a fixed clock.

| Ausgang / Outcome | stdout | stderr | Exit |
| --- | --- | --- | --- |
| Gültiger Snapshot, auch mit Teilfehlern / Valid snapshot, including partial failures | Vollständige gewählte Darstellung / Complete selected projection | Leer / Empty | `0` |
| Ungültige Eingabe oder Option / Invalid input or option | Leer / Empty | Ein JSON-Objekt / One JSON object, `INVALID_REQUEST` | `2` |
| Keine freigegebene Wurzel nach der Prüfung / No authorised root after validation | Leer / Empty | Ein JSON-Objekt / One JSON object, `NO_AUTHORISED_ROOT` | `2` |
| Snapshot kann intern nicht erzeugt oder validiert werden / Internal model or rendering failure | Leer / Empty | Ein JSON-Objekt / One JSON object, `SNAPSHOT_FAILURE` | `1` |

```json
{
  "code": "NO_AUTHORISED_ROOT",
  "message": {"de": "Keine freigegebene Wurzel verbleibt.", "en": "No authorised root remains."},
  "causes": ["ROOT_ID_CONFLICT"]
}
```

DE: Die vollständige Darstellung wird vor dem ersten Write vorbereitet und geprüft. Der Vertrag setzt funktionsfähige Standardkanäle voraus. Eine während der Ausgabe unterbrochene Pipe kann bereits übertragene Bytes nicht zurücknehmen. Transportfehler führen zu Exit `1` und, falls stderr noch verfügbar ist, `OUTPUT_FAILURE`. Das Fehlerformat ist unabhängig vom Ausgabemodus. / EN: Prepare and validate the entire projection before the first write. The contract assumes functioning streams. A broken pipe during emission cannot retract bytes already transferred. Transport failures exit with 1 and emit OUTPUT_FAILURE if stderr still works. The error format is independent of output mode. [Schema für fatale Fehler / Fatal error schema](fatal-error.schema.json)
