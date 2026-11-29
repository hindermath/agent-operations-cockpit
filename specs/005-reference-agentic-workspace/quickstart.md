# RAW-01 prüfen / Verify RAW-01

## Heute prüfbar / Available at Plan

DE: Vom Repository-Stamm das RAW-Gate lesend prüfen. Es bestätigt Auswahl und aktive Intake-Nachweise. Die zwei Schemas können getrennt mit einem Draft-2020-12-Validator geprüft werden. Nutze dafür die Ausgabebeispiele aus dem CLI-Vertrag und aktiviere die `date-time`-Prüfung. Der Plan enthält weder ein Produktprogramm noch ausführbare Produkttests.

EN: Run the read-only RAW gate from the repository root. It verifies selection and active intake evidence. Validate both schemas separately with a Draft 2020-12 validator. Use the output examples in the CLI contract and enable date-time format validation. This plan contains no product executable or runnable product tests. [CLI-Vertrag / CLI contract](contracts/cli.md)

```bash
python3 scripts/validate-aoc-raw-review-gate.py
git diff --check
```

## Geplante Prüfung nach Scaffold und Umsetzung / Planned verification after scaffold and implementation

DE: Vor dem Scaffold prüft T004 `MSTest.Sdk` und MTP v2 in einem temporären Projekt.
Ein Test muss im MTP-Modus bestehen; ein absichtlich fehlschlagender Test muss
einen Fehlercode liefern. Paketübernahme erst nach AC-009.

EN: Before scaffolding, T004 probes `MSTest.Sdk` and MTP v2 in a temporary project.
One test must pass in MTP mode; an intentionally failing test must return a
nonzero exit code. Adopt packages only after AC-009.

DE: Zuerst auf macOS in einem temporären Fixture-Bereich ausführen. Ein Fixture ist vorbereiteter Testbestand mit bekannter Erwartung. Die Fixtures legen drei gelistete Kopien, eine ungelistete Kopie und Testwerkzeuge an. Alle expliziten Wurzeln liegen im temporären Bereich. Fixture-Aufbau und Messung von Discovery sind getrennt. Die Befehle nutzen die nach DEC-T02 freigegebene Solution.

EN: Start on macOS using a temporary fixture area. A fixture is prepared test data with a known expected result. Create three listed copies, an unlisted copy and test tools. Keep all explicit roots under the temporary area. Separate fixture setup from measurement of discovery. The commands use the solution approved under DEC-T02.

```bash
dotnet restore AgentOperationsCockpit.slnx --locked-mode
dotnet build AgentOperationsCockpit.slnx --configuration Release --no-restore
DOTNET_TEST_RUNNER=Microsoft.Testing.Platform TESTINGPLATFORM_TELEMETRY_OPTOUT=1 \
  dotnet test --solution AgentOperationsCockpit.slnx --configuration Release --no-build
```

DE: Auf Linux denselben Bash-Aufruf verwenden. Auf Windows die beiden Runner-Variablen nur für den Produkt-Testschritt setzen und den gleichen `dotnet test`-Befehl verwenden. CI darf die gleichen Schritte auf nativen Runnern ausführen. Die laufenden Maintenance-Prüfungen bleiben separate Evidenz. Für eine manuelle CLI-Prüfung das synthetische Eingabedokument gezielt als stdin weiterreichen und beide Standardkanäle getrennt erfassen.

EN: Use the same Bash command on Linux. On Windows set both runner variables only for the product test step and use the same dotnet test command. Native CI runners may execute those steps. Existing maintenance checks remain separate evidence. For a manual CLI check, explicitly send the synthetic request to stdin and capture both output streams separately.

```bash
aoc snapshot --format json < request.json
aoc snapshot --format text < request.json
```

DE: Ohne lokale Installation rufst du die gebaute CLI über `dotnet` auf.
Das Beispiel prüft nur das Testwerkzeug `example-tool` im angegebenen
Suchordner. Ersetze `/absolute/test-root` durch einen vorhandenen absoluten
Pfad zu einem Testordner ohne umgeleitete Pfadsegmente. Unter Windows wird
ein lokaler Laufwerkspfad gebraucht. Verwende keine realen Zugangsdaten in
Kennungen oder Branch-Namen.

EN: Without local installation, run the built CLI through `dotnet`. The
example checks only `example-tool` in the specified directory. Replace
`/absolute/test-root` with the absolute path to an existing fixture folder
with no redirected path segments. Use a local drive path on Windows. Do not
put real credentials in identifiers or branch names.

```json
{"nodeId":"node-demo","roots":[{"rootId":"demo","path":"/absolute/test-root"}],"repositories":[],"tools":["example-tool"],"toolSearch":[{"rootId":"demo","relativePath":"."}]}
```

```bash
dotnet src/AgentOperationsCockpit.Cli/bin/Release/net11.0/aoc.dll snapshot --format json < request.json
dotnet src/AgentOperationsCockpit.Cli/bin/Release/net11.0/aoc.dll snapshot --format text < request.json
```

```powershell
$request = Get-Content -Raw -Encoding utf8 -LiteralPath request.json
$request | dotnet src/AgentOperationsCockpit.Cli/bin/Release/net11.0/aoc.dll snapshot --format json
$request | dotnet src/AgentOperationsCockpit.Cli/bin/Release/net11.0/aoc.dll snapshot --format text
```

DE: Fehlt das Werkzeug im erlaubten Ordner, liefert die CLI einen gültigen
Snapshot mit `TOOL_NOT_FOUND` und Exit 0. Fehlende Belege ergeben
`Unknown`, nicht eine Vermutung. Die CLI begrenzt die Eingabe auf 1 MiB
und 512 Einträge pro Liste. Sie folgt keinen Dateisystem-Verweisen. Git-
Metadaten erfasst sie nur für gelistete Kopien; bei Git-Formaten oder
Ignore-Regeln ohne sicheren Nachweis bleibt der Arbeitsbaumzustand offen.

EN: If the tool is absent from the authorised directory, the CLI returns
a valid snapshot with `TOOL_NOT_FOUND` and exit 0. Unproven facts are
`Unknown`, never guesses. Input is limited to 1 MiB and 512 entries per
list. The CLI does not follow filesystem redirections. It captures Git
metadata only for listed working copies; unproven Git formats or ignore
rules can leave the worktree state unknown.

| Fall / Case | Erwartung / Expected result |
| --- | --- |
| Drei gelistete Kopien, umsortierte Listen, wiederholter Eintrag / Three listed copies, reordered lists, repeated entry | Drei Beobachtungen in identischer Reihenfolge und bei fester Uhr identische JSON-Bytes. Die vierte Kopie bleibt ungelesen. Eine wiederholte Kopie wird einmal erfasst. / Three observations in identical order and identical JSON bytes with a fixed clock. The fourth copy is untouched. A duplicate is captured once. |
| Git-Sonderfälle / Git edge cases | Benannter Branch `Detached` und abgelöster HEAD unterscheiden sich. Unborn enthält den bekannten Branch. Fünf getrennte Fälle aus US-1.4 belegen Dirty bei vorgemerkter, nicht vorgemerkter oder neuer unignorierter Änderung und Clean bei unverändertem Zustand sowie ausschließlich ignorierten neuen Dateien. Ein zusätzlicher Fall mit unzureichenden Metadaten ergibt `Unknown`, `GIT_FACT_UNPROVEN` und erhält belegte Branch- und HEAD-Werte. Alle Fälle erwarten null Lesezugriffe auf Arbeitsdateiinhalte. Die [Nachweismatrix](research.md#metadaten-nachweis-für-us-14--metadata-evidence-for-us-14) benennt die erlaubten Belege je Fall. / A named Detached branch differs from detached HEAD. Unborn includes the known branch. Five separate US-1.4 cases show Dirty for a staged change, an unstaged change or a new unignored file and Clean for an unchanged worktree or only new ignored files. An additional insufficient-metadata case yields Unknown and GIT_FACT_UNPROVEN while retaining verified branch and HEAD. All cases require zero reads of working-file contents. The evidence matrix identifies the permitted evidence for each case. |
| Lesefehler, Konflikt, Wechsel, fehlendes Werkzeug / Read failure, conflict, change, missing tool | Vor Git-Lesen abgewiesene Konfliktgruppe. Gültige Arbeitskopien mit fehlender oder unlesbarer Git-Quelle behalten Kennungen mit Unavailable, bei nachweislichem Branch-/HEAD-Wechsel Unknown für alle drei Fakten. Ein fehlendes Werkzeug hat einen strukturierten Fehler. Teilfehler bleiben auf stdout, Exit 0. / Conflicts are rejected before Git reads. Valid copies retain IDs when metadata is missing or unreadable, with all facts Unavailable, or Unknown on an observed branch/HEAD change. A missing tool has a diagnostic. Partial failures remain in stdout with exit 0. |
| Wurzelgrenze und Suche / Root boundary and search | Zweite freigegebene Git-Wurzel funktioniert. Ohne Freigabe werden Verweise abgewiesen. Werkzeugprüfung liest nur freigegebene Suchordner, auch bei leerer Repo-Liste. Kein Werkzeugstart. / A second authorised Git root works. Links without authorisation are denied. Tool lookup uses only approved search directories, including for empty repository lists. No tool launches. |
| Host und Sandbox, Uhr und Version / Host and sandbox, clock and version | Dieselbe physische Kopie behält ihre ID, Beobachtungen behalten verschiedene Node-IDs. Verbraucher unterscheidet unbekannte Version von einem Snapshot, dessen Erfassungsbeginn für die vorgegebene Grenze zu alt ist. / One physical copy retains its ID and observations retain distinct node IDs. A consumer distinguishes unsupported version from stale capture start under its supplied validity rule. |
| Ablehnung und Ausgaben / Rejection and output | Bei global ungültiger Eingabe oder ohne verbleibende freigegebene Wurzel bleibt stdout leer und stderr enthält genau ein JSON-Fehlerobjekt, Exit ungleich 0. Eine leere Wurzelliste bei sonst gültiger Eingabe ergibt `NO_AUTHORISED_ROOT` ohne Konfliktursache. Bleibt wegen eines Kennungskonflikts keine Wurzel übrig, ergänzt das Fehlerobjekt `causes: [ROOT_ID_CONFLICT]`. Bleibt eine freigegebene Wurzel, meldet der gültige Snapshot den Konflikt mit Exit 0. Die abgewiesenen Wurzeln bleiben ungelesen. Ansonsten gleiche Fakten im lesbaren Text und in JSON. Vertrauliche Testwerte erscheinen auf keinem Kanal. / Globally invalid input or no remaining authorised root leaves stdout empty and writes exactly one JSON error object to stderr with nonzero exit. An empty roots list in an otherwise valid request gives NO_AUTHORISED_ROOT without a conflict cause. If an ID conflict contributes to no roots remaining, the error adds a ROOT_ID_CONFLICT cause. With an authorised root remaining, the valid snapshot reports the conflict with exit 0. Rejected roots remain unread. Otherwise the readable text and JSON carry the same facts. No sensitive fixture marker appears in either stream. |

## Nachweis abnehmen / Accept the evidence

DE: Je Plattform die genaue Revision, den Befehl, Runner und Betriebssystem, SDK und Test-Runner, Exit-Code, SHA-256 der kanonischen Nutzlast und SHA-256 der freigegebenen Vertragsentscheidung festhalten. Das Fixture-Inventar vor und nach dem Lauf hashen. Instrumentierte Zähler belegen zusätzlich null versuchte Writes, null Lesezugriffe auf abgewiesene Ziele und null geprüfte Werkzeugstarts. Ein unveränderter Dateihash allein kann Schreibversuche nicht ausschließen. Vor Paketübernahme AC-009 separat mit Restore, stabiler Paketauflösung, Schwachstellencheck und SBOM-Entscheidung belegen.

EN: For each platform record exact revision, command, runner and OS, SDK and test runner, exit code, canonical payload SHA-256 and approved contract decision SHA-256. Hash the fixture inventory before and after capture. Instrumented counts also prove zero attempted writes, zero reads of denied targets and zero checked tool launches. Unchanged file hashes alone cannot rule out attempted writes. Before adopting packages, evidence AC-009 separately with restore, stable resolution, vulnerability checking and the SBOM decision.

DE: Lesereihenfolge, Status ohne Farbe, DE/EN-Paare und B2-Verständlichkeit manuell prüfen. Prüfergebnisse den anwendbaren WCAG-2.2-AA-Kriterien zuordnen und die Textausgabe auch in einem Terminal mit assistiver Technik lesen. Ein Test auf macOS, ein Schema-Check oder bestandene Maintenance-CI ersetzt jeweils keinen RAW-01-Nachweis auf den übrigen nativen Plattformen.

EN: Manually check reading order, colour-independent states, German/English pairs and B2 comprehension. Map findings to applicable WCAG 2.2 AA criteria and read terminal output with assistive technology. A macOS run, schema validation or passing maintenance CI, individually, leaves RAW-01 evidence on the other native platforms outstanding.
