# Datenmodell RAW-01 / RAW-01 data model

## Eingabe und Lesefreigabe / Request and read authority

| Typ / Type | Felder und Grenzen / Fields and boundaries |
| --- | --- |
| CaptureRequest | `nodeId`, `roots`, `repositories`, `tools`, `toolSearch`. Explizite Listen je Lauf. Mindestens eine freigegebene Wurzel. Leere Repository-Liste nur bei mindestens einem Werkzeug. / Explicit lists per capture. At least one authorised root. An empty repository list requires at least one tool. |
| RootGrant | `rootId` und lokaler absoluter Pfad. Bei gleicher Kennung für verschiedene Wurzeln alle betroffenen Freigaben vor Zugriff ablehnen. / `rootId` and local absolute path. Reject all affected grants before access when multiple roots share an ID. |
| WorkingCopyRequest | `repositoryId`, `workingCopyId`, lokaler absoluter Pfad und optional `referenceRootId`. Eine Bezugsauswahl ist bei Überlappung Pflicht. Treffen mehrere sonst identische Einträge verschiedene Bezugsauswahlen, gilt der Bezug als widersprüchlich. / `repositoryId`, `workingCopyId`, local absolute path and optional `referenceRootId`. Overlap requires a selected reference. Conflicting reference selections on otherwise identical entries make the reference ambiguous. |
| ToolRequest / ToolSearch | `tools` enthält angefragte Werkzeugnamen. `toolSearch` enthält explizite Verzeichnisse als Wurzelkennung und relativen Pfad. Den tatsächlichen Zielzugriff separat prüfen. / `tools` contains requested tool names. `toolSearch` specifies directories by root ID and relative path. Recheck actual target access separately. |

DE: Kennungen bleiben opake, ordinale, groß-/kleinschreibungssensitive Zeichenketten. Der Aufrufer verantwortet datensparsame Werte. Leere Kennungen, offensichtliche Pfadwerte und Steuerzeichen werden ohne Echo abgewiesen. Ein lokaler Pfad oder seine Identität darf weder eine Austauschkennung erzeugen noch Berechtigungen an Dritte vergeben. Dateisystemidentität wird nach der Plattform bestimmt und vom Vergleich der Fachkennungen getrennt. Die Konfliktprüfung darf vor dem Git-Lesen nur notwendige, innerhalb der Freigabe liegende Identitätsdaten der Eingabeziele verwenden.

EN: Identifiers are opaque, ordinal and case-sensitive strings. The caller is responsible for data-minimised values. Reject empty IDs, obvious paths and control characters without echoing them. Local paths and filesystem identities do not generate exchange identifiers or grant authority to third parties. Filesystem identity is platform-specific and separate from domain ID comparison. Before Git reads, conflict detection may use only the necessary authorised identity data for request targets.

## Ausgabe / Output

| Typ / Type | Daten und Beziehungen / Data and relationships |
| --- | --- |
| WorkspaceSnapshot | `schemaVersion`, `source`, `nodeId`, `capturedAt`, `repositories`, `tools`, `errors`. Herkunft und Zeitpunkt gelten für alle Zeilen. Das Modell hat kein Gesamtstatusfeld. / Version, source, node, capture start, repositories, tools and shared errors. Source and time apply to every row. The model has no overall status field. |
| RepositoryObservation | `repositoryId`, `workingCopyId`, `rootId`, `branch`, `head`, `workingTree`. `workingCopyId` ist innerhalb der Beobachtungen eindeutig. `repositoryId` kann geteilt werden. Die Bezugswurzel erscheint nur als freigegebene Kennung. Pfade und weitere private Rohdaten bleiben lokal. / Working-copy ID is unique among observations. Logical repository ID can be shared. The root association emits only its authorised ID. |
| Branch | `Named` mit `name`. `Detached`, `Unknown` und `Unavailable` sind separate Zustände ohne Namenswert. / `Named` has a `name`. `Detached`, `Unknown` and `Unavailable` are separate states without a name. |
| Head | `Commit` mit Git-Objektkennung `oid` in kleingeschriebenem SHA-1- oder SHA-256-Format. `Unborn`, `Unknown`, `Unavailable` ohne OID. / `Commit` has a lowercase SHA-1 or SHA-256 Git object ID. Unborn, Unknown and Unavailable carry no OID. |
| WorkingTree | `Clean`, `Dirty`, `Unknown`, `Unavailable`. Dirty steht für mindestens eine vorgemerkte, nicht vorgemerkte oder neue unignorierte Änderung. / Dirty means at least one staged, unstaged or new unignored change. |
| ToolObservation | `tool` ist der angefragte Name. `availability` ist `Available`, `Unavailable` oder `Unknown`. Kein Treffer nach vollständiger zulässiger Prüfung bedeutet Unavailable mit Fehler. Bei unklarer Ausführbarkeit oder unvollständiger Prüfung ohne belegten Treffer gilt Unknown mit Fehler. / The requested name and availability. An exhaustive permitted check with no match gives Unavailable with an error. Unproven executability or incomplete lookup without a verified match gives Unknown with an error. |
| Diagnostic | Stabiler `code`, verständliche `message.de` und `message.en`, optional `observation`. Ein Verweis nennt `kind` und die eindeutige `id` einer ausgegebenen Arbeitskopie oder Werkzeugbeobachtung. / Stable code, understandable German and English messages and an optional reference. The reference identifies the kind and unique ID of an emitted working-copy or tool observation. |

DE: Fehlende oder unlesbare Git-Metadaten setzen alle drei Fakten auf `Unavailable`. Beobachteter Branch- oder HEAD-Wechsel setzt sie auf `Unknown`. Beide Fälle behalten die Kennungen und erzeugen einen Fehler mit sicherem Bezug. Nachweisbarer Detached-HEAD behält seine Commit-ID. Unborn gehört zu einem belegten benannten Branch ohne ersten Commit. Bei Konflikten stehen nur belegte Beobachtungen und der strukturierte Konfliktfehler in der Ausgabe.

EN: Missing or inaccessible Git metadata makes all three facts Unavailable. An observed branch or HEAD change makes them Unknown. Both cases retain IDs and produce a safely associated diagnostic. A verified detached HEAD retains its commit ID. Unborn means a verified named branch before its first commit. Conflicts leave verified observations and a structured conflict diagnostic in the snapshot.

DE: JSON-Schema prüft Felder und Zustände. Die Semantikprüfung bindet Fehlerverweise an vorhandene Zeilen, stellt Eindeutigkeit und stabile Sortierung sicher und prüft gekoppelte Git-Zustände. Der Uhrwert stammt vom beobachtenden Node und bezeichnet den Erfassungsbeginn. Verbraucher übernehmen `capturedAt` als Beobachtungszeit und unterscheiden Beobachtungen über `nodeId` und `workingCopyId`. RAW-03 entscheidet später über die Altersbewertung und seinen Hüllenvertrag.

EN: JSON Schema checks fields and states. Semantic validation resolves diagnostic references to present rows, verifies uniqueness and stable sorting, and checks combined Git states. The observing node's clock supplies capture start. Consumers use it as observed time and distinguish observations by node and working-copy ID. RAW-03 owns later freshness evaluation and its envelope contract. [Spezifikation / Specification](spec.md) · [CLI-Vertrag / CLI contract](contracts/cli.md)

## Übergaben / Handoffs

DE: RAW-03 übernimmt Quelle, Node-Kennung und den Erfassungsbeginn als Beobachtungszeit in seinen Hüllenvertrag. RAW-02 verwendet die Beobachtungen als Eingabe für Orchestrierung. RAW-05 kann Beobachtungen mit Node- und Arbeitskopie-Kennung zuordnen. RAW-06 verwendet dieselben Fakten für spätere Nachweise. Keine dieser Übergaben übernimmt Pfade oder verleiht Berechtigungen.

EN: RAW-03 maps source, node identifier and capture start as observed time into its envelope. RAW-02 can use observations as orchestration input. RAW-05 can attribute records by node and working-copy ID. RAW-06 can use the same facts in later evidence. These handoffs carry no paths and grant no authority.
