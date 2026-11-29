# RAW-01 Architektur / RAW-01 architecture

## Kontext, Bausteine und Datenfluss / Context, components and flow

DE: Der Aufrufer übergibt ein privates JSON-Dokument mit Wurzeln, Arbeitskopien, Suchordnern und Kennungen. Der Anwendungskern prüft und sortiert die Anfragen. Die CLI übergibt nur zugelassene Ziele an lokale Leseadapter. Die Systemuhr liefert den Erfassungsbeginn. Der Kern verbindet die Fakten mit den Kennungen. Die CLI prüft und puffert beide Ausgabeformen vor dem Schreiben auf den Standardkanal.

EN: The caller supplies a private JSON document with roots, working copies, search directories and identifiers. The application core validates and sorts the requests. The CLI passes only admitted targets to local read adapters. The system clock provides the capture start. The core associates facts with identifiers. The CLI validates and buffers either projection before writing to its standard stream.

## Sicherheitskonzept und Qualitätsziele / Security concept and quality goals

DE: Der Core kennt weder Dateideskriptoren noch Konsolen. Der Host-Adapter unterscheidet Auflistung und Dateityp von lesbaren Git-Metadaten. Ein pfadrelativer Zugriff bleibt an einer geöffneten Wurzel verankert; kein aufgelöster Verweis erzeugt eine Wurzel. Nicht belegbare Zugriffe und Git-Fakten werden nicht geraten. Snapshot-Nutzlasten enthalten keine lokalen Pfade. Das Modell verspricht keine atomare Momentaufnahme.

EN: Core knows neither file descriptors nor consoles. The host adapter distinguishes listing and file kind from readable Git metadata. Relative access stays attached to an opened root; resolving a reference does not grant a root. Unproven access and Git facts are never guessed. Snapshot payloads contain no local paths. The model does not promise an atomic filesystem snapshot.

## Architekturentscheidungen / Architecture decisions

DE: Eingebaute Leseadapter statt Git-Unterprozess oder Bibliothek mit unkontrolliertem Zugriff. Eine gemeinsame Faktenquelle für JSON und Text statt getrennten Erfassungen. Die stärkere Isolation hat Vorrang vor der Unterstützung unbelegter Dateisystem- oder Git-Formate. Ablehnungen und portable Ausgabeverträge benötigen eigene Negativnachweise.

EN: Use in-process readers instead of a Git subprocess or library with uncontrolled I/O. Use one source of facts for JSON and text instead of separate captures. Stronger confinement takes priority over support for unproven filesystem or Git formats. Rejections and portable output contracts need their own negative evidence.

Nachweise und Prüfeigner / Evidence and review owner: [Threat Model](../security/raw-01-threat-model.md) · [Plan](../../specs/005-reference-agentic-workspace/plan.md) · RAW-01 Maintainership / RAW-01 maintainers.

## Sicherheits-ADR und technische Grenzen / Security ADR and technical limits

DE: Ein absoluter Pfad wird zuerst als Kandidat relativ zu einer expliziten
Wurzel bestimmt. Das geöffnete Handle belegt die Dateisystemidentität.
Linux verwendet `openat2` mit Verweis- und Mountgrenzen; macOS verwendet
relative Opens mit `O_NOFOLLOW_ANY` und prüft Identität und Volume. Windows
verwendet relative NT-Handles, lehnt Reparse-Punkte ab und prüft Volume
und Datei-ID. Vor einem Bytezugriff wird Dateityp, Größe und Linkanzahl
geprüft. Die Ports bieten keine Schreib- oder Prozessoperation.

EN: First map an absolute path to a candidate relative to an explicit root.
The opened handle establishes identity. Linux uses `openat2` link and mount
limits. macOS uses relative `O_NOFOLLOW_ANY` opens and checks identity and
volume. Windows uses relative NT handles, rejects reparse points and checks
volume and file ID. Before reading bytes, check file type, size and link
count. The read interfaces have no write or process operation.

DE: Die Betriebssystemschnittstellen bestanden die definierten Fälle
auf macOS, Linux und Windows. Die CLI ist kein atomarer Snapshot und kein vollständiger
Ersatz für Git-Status. Gepackte Git-Objekte, alternative Objektquellen,
abweichende Indexformate und unbelegte Ignore-Regeln können `Unknown`
ergeben. Die konkrete Beweisgrenze steht im [Prüfnachweis](../../specs/005-reference-agentic-workspace/verification.md).

EN: The interfaces passed the defined cases on macOS, Linux and Windows.
The CLI is neither atomic nor a complete substitute for Git status. Packed
Git objects, alternative object sources, other index formats and unproven
ignore rules can yield `Unknown`. See the
[verification record](../../specs/005-reference-agentic-workspace/verification.md)
for the exact proof boundary.
