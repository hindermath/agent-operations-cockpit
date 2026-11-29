# RAW-01 · Lokaler Prüfnachweis / Local verification record

**Stand / Date:** 2026-11-29 · **Zustand / State:** T028, T030 und T032
abgenommen; Lieferung folgt nach grünen Pflichtchecks. / T028, T030 and
T032 verified; delivery follows only after required checks pass.

**Git-Basis / Git base:** `288572ba2a18569ffb11b87846a026a8c414b136`.
Der lokale Vorlauf bleibt als [historischer Nachweis](phase-results/local-verification-2026-11-29.md)
erhalten. Die [native Abnahme](phase-results/native-acceptance.md) bindet
die drei Produktjobs an Revision `c8555344b11999f03386166389a8d3328b184d62`.
/ The historical record preserves the local run. Native acceptance binds
the three product jobs to the stated revision.

## Lokaler Vorlauf und native Abnahme / Local preliminary run and native acceptance

| Prüfung / Check | Lokales Ergebnis und Grenze / Local result and boundary |
| --- | --- |
| macOS `27.2.1`, arm64, .NET SDK `11.0.100` | `dotnet restore AgentOperationsCockpit.slnx --locked-mode`: Exit 0. Release-Build mit `--no-restore`: Exit 0, 0 Warnungen, 0 Fehler. / Locked restore and Release build passed; zero warnings and errors. |
| Microsoft Testing Platform v2 | `dotnet test --solution AgentOperationsCockpit.slnx --configuration Release --no-build` mit/with `DOTNET_TEST_RUNNER=Microsoft.Testing.Platform`, MSTest `4.5.3`, MTP `2.5.3`: **33/33**, Exit 0, keine übersprungen / none skipped. |
| CLI-Beispiel / CLI example | Synthetische Anfrage: `json` und `text`, Exit 0, stderr leer, beide melden `TOOL_NOT_FOUND`. Ungültige Formatwahl: Exit 2, stdout leer, ein JSON-Fehlerobjekt. Manueller Textabgleich ohne Assistenztechnik. / Synthetic request: both modes return 0, use empty stderr and report TOOL_NOT_FOUND. Invalid format returns 2, empty stdout and one JSON error. Manual text comparison without assistive technology. |
| Zugriff und Seiteneffekte / Access and side effects | `ReadBoundaryTests`: 0 Metadaten-Bytezugriffe im Ablehnungsfall. `WorkspaceReferenceFlowTests`: 18 erlaubte Metadaten-Bytezugriffe über zwei Läufe, drei gelistete Kopien pro Lauf; Fixture-Inventar-Hash unverändert. Werkzeug-Canary nicht ausgelöst. Kein Schreib- oder Startport im Produkt. Kein unabhängiger OS-Zähler für alle Schreib-/Startversuche. / Negative boundary cases saw zero metadata byte reads. Two reference captures used 18 permitted metadata reads for three listed copies each; fixture inventory digest unchanged. Tool canary not triggered. No product write or launch port; no independent OS-level attempt counts. |
| Dokumentation / Documentation | `bash scripts/validate-documentation-impact.sh --evidence specs/005-reference-agentic-workspace/contracts/documentation-impact.json`: Exit 0, genau 1 Entscheidung / exactly one decision. |
| Intake und Hygiene / Intake and hygiene | `python3 scripts/validate-aoc-raw-review-gate.py`: neun aktuelle Receipts und Ready-Single-Reviews in Bash und PowerShell; RAW-01 weiterhin allein Eligible. `git diff --check` und Gitleaks über die geänderten und neuen, nicht ignorierten Dateien: Exit 0. / Nine current receipts and Ready Single reviews in Bash and PowerShell; RAW-01 remains the sole eligible intake. Whitespace check and Gitleaks on changed and new nonignored files passed. |
| Native macOS, Linux und Windows / Native macOS, Linux and Windows | **Pass (T030)**. [Native Produktmatrix](phase-results/native-acceptance.md): je 34/34 Tests, gleicher kanonischer SHA-256, 0 versuchte Schreiböffnungen und 0 Bytezugriffe auf verworfene Ziele. / Each platform passed 34/34 tests with the same canonical digest, zero attempted writable opens and zero byte reads from denied targets. |
| Assistenztechnik / Assistive technology | **Pass (T028)**: Thorsten las mit VoiceOver in Terminal.app unter macOS bis `Exit-Code: 0`; Zustand `Named` und Name `Detached` waren getrennt verständlich; DE/EN-Meldungen ebenfalls. [Beobachtung und Kriterien](../../docs/accessibility/raw-01-console.md). / Tested Terminal.app with VoiceOver through exit 0. The Git name/state distinction and German/English diagnostics were understandable. |

SHA-256-Bindungen / SHA-256 bindings:

- Produktprüffläche / Product check surface `c40308e22b90b1c5fc7b6481b8b2795dafbf5c0487fcc5f22891b49a2d1cc846`.
  UTF-8-Liste der `shasum -a 256`-Zeilen für Solution, Source, Test und
  Workflow, alphabetisch mit `LC_ALL=C`, ohne ignorierte Build-Ausgaben. /
  UTF-8 list of SHA-256 lines ordered by path in the C locale, for solution,
  product and test sources and workflow, excluding ignored build outputs.
- Kanonische Testnutzlast / Canonical test payload `3525f56755bd7725ffdadd2b1d872c72a82f39aa9b4b01051fc5cf58c205d571`.
  Feste Uhr und bekannte Escape-Sequenzen aus
  [SnapshotProjectionTests](../../tests/AgentOperationsCockpit.Tests/SnapshotProjectionTests.cs). /
  Fixed clock and pinned escapes from the named test.
- [DEC-T02](../../docs/decisions/dec-t02-receipt.md) `d42dac8cf82b317927e4c2e3c487915700283fcd434d55028f84ac28ad7705f5`;
  [Entscheidungsregister / decision register](../../docs/decisions/open-decisions.md)
  `7db44eb766213bf2698189f0639198c8d8cb5bc58320888a01329c95c113427a`.
- [Paket-Lock / Package lock](../../tests/AgentOperationsCockpit.Tests/packages.lock.json)
  `c72e05b12ab7de5fe95970a628db88e014b43949dbccc66443154517626ca2c9`.

## Anforderungen und Abnahmekriterien / Requirements and acceptance criteria

| Bezug / Reference | Beleg und Restpunkt / Evidence and remaining work |
| --- | --- |
| FR-001, FR-002, AC-001, SC-001 | `DiscoveryRequestTests` und `WorkspaceReferenceFlowTests`: drei Kopien, Duplikat, Umordnung, zwei Werkzeuge, unlistete Kopie. `GitMetadataTests`: fünf Clean-/Dirty-Fälle; Named, Detached, Unborn, Unknown getrennt. / Three copies, duplicate, reordering, two tools and excluded fourth copy; five Clean/Dirty cases and distinct Git states. |
| FR-003, FR-007, AC-007, SC-005 | `ReadBoundaryTests`, `GitMetadataTests`, `DiscoveryFailureTests` und die [native Messung](phase-results/native-acceptance.md) belegen zweite Wurzel, Pfadwechsel, Datenminimierung und die Grenzen für Öffnungsversuche auf drei Plattformen. / Native checks prove approved second-root access, retargeting protection, minimisation and open boundaries across three platforms. |
| FR-004, AC-003, SC-003 | `SnapshotProjectionTests` und feste Testuhr: gleicher Arbeitskopiebezug, verschiedene Node-Kennungen; Erfassungsbeginn UTC. / Fixed clock demonstrates capture start in UTC and shared-copy attribution to distinct nodes. |
| FR-005, AC-002, SC-002 | `DiscoveryFailureTests`, `CliFailureTests`, `SnapshotConsumerContractTests`: Teilfehler, fehlende Quelle, Branch-/HEAD-Wechsel, Wurzelkonflikt, Alter und Schemaversion. / Partial and fatal failures, source absence, revision change, root conflicts, stale and unsupported versions. |
| FR-006, AC-005, SC-004 | `SnapshotProjectionTests` prüfen kanonische Bytes, den gültigen Modellzustand und die verwendeten Schema-Aussagen; CLI-Test prüft Stream- und Formatparität. / Canonical bytes, semantic checks, versioned schema assertions and CLI stream/format parity. |
| FR-008, AC-008, SC-006 | DE/EN und farbfreie Textreihenfolge in Terminal.app samt VoiceOver geprüft. Status und Fehlerfälle bestehen auf allen drei nativen Plattformen. / Text order and German/English verified with VoiceOver in Terminal.app, with matching statuses and error cases across three native platforms. |
| AC-004, AC-006, AC-009 | `net11.0`, C# 15, MTP auf drei Plattformen und [T004-Paketnachweis](../../docs/security/supply-chain-evidence.md). / SDK/language and runner on three platforms, with the dependency evidence from T004. |

## Preset- und Querschnittsmatrix / Preset and cross-cutting matrix

DE: Standard-Owner ist der AOC RAW-01 Maintainer, Prüfinstanz das technische
Review. Die letzte Spalte nennt Restrisiko, Wiedervorlage und Folgeaktion pro
Prüfpunkt. Fachliche Freigaben verbleiben beim Product Owner; rechtliche
Anwendbarkeit beim qualifizierten Betreiber. `N/A` bedeutet `Not Assessed`,
nicht bestanden. / EN: The AOC RAW-01 maintainer owns the rows unless noted;
technical review is the reviewing body. The last column records residual risk,
trigger and follow-up per checkpoint. Product owners retain acceptance;
qualified operators own legal questions. N/A means Not Assessed, not passed.

| Prüfpunkt / Checkpoint | Anwendbar / Applies | Umsetzung / Implementation | Grund, Evidence, Risiko und Folgeschritt / Rationale, evidence, residual risk and follow-up |
| --- | --- | --- | --- |
| Security, architecture, iSAQB, secure development | Applicable | Fulfilled | [Sicherheit](../../docs/security/raw-01-reference-workspace.md), [STRIDE](../../docs/security/raw-01-threat-model.md), [ADR](../../docs/architecture/raw-01-reference-workspace.md), T030. Außerhalb der geprüften Formate bleibt `Unknown`; Änderungen an Adapter oder Schnittstelle erneut prüfen. / Security evidence, STRIDE, ADR and T030. Unknown remains for unproven formats; recheck adapter or interface changes. |
| Accessibility, Cross-Platform | Applicable | Fulfilled | T028 (Terminal.app/VoiceOver), T030 (drei native Jobs). Keine Aussage für weitere Terminal- oder Assistenzsoftware; bei Änderung der Ausgabe erneut prüfen. / T028 and T030; no claim for other terminals or assistive technology. Reassess projection changes. |
| SBOM, VEX, SLSA | N/A | Not Assessed | [Lieferkette](../../docs/security/supply-chain-evidence.md): kein distributierbares Artefakt. Bei Release oder Paketbefund SBOM, Provenance und VEX neu bewerten. / No distributable artefact. Reassess on release or a dependency finding. |
| ASVS, AI-SBOM, Zero Trust, BSI C3A/C5 | N/A | Not Assessed | Keine Web-, KI-Laufzeit-, Netz- oder Cloud-Fläche. Bei neuer Schnittstelle oder KI-Komponente neu bewerten. / No web, AI runtime, network or cloud surface. Reassess when adding one. |
| SAMM, OpenSSF Scorecard | N/A | Not Assessed | Keine Organisations- oder Repository-Reifeprüfung in diesem Lauf. Bei entsprechender Freigabe dem zuständigen Owner vorlegen. / No organisational or repository maturity review in this run. Refer to its owner if commissioned. |
| DSGVO / GDPR design | Applicable | Partly Fulfilled | [Regulatorik](../../docs/security/raw-01-regulatory-applicability.md): Datensparsamkeit lokal geprüft; reale Eingaben und Betreiberpflichten vor produktiver Nutzung bewerten. / Minimise data locally; qualified operator reviews real inputs and obligations before use. |
| CRA, NIS2, EU AI Act, DORA | Open | Not Assessed | Betreiber-, Liefer- oder Produktrolle nicht beauftragt. Auslöser in der Regulatorik; bei Eintritt durch qualifizierten Betreiber bewerten. / Deployment, distribution or product role not in scope; operator reassesses on a trigger. |
| Intake Authoring, Intake Review, Intake Sequencing | Applicable | Fulfilled | Aktueller gebundener RAW-Gate; keine Intake-/Lifecycle-Schreibaktion. Vor weiterer Tätigkeit auf Drift prüfen. / Current bound RAW gate; no intake/lifecycle write. Recheck if inputs drift. |
| Agent Parity, Model Routing, Autonomous, Parallel Autonomous | N/A | Not Assessed | Keine gemeinsame Agentenfläche, Delegation oder autonome Lieferung geändert. Nur bei entsprechendem Auftrag bewerten. / No shared agent surface, delegation or autonomous delivery change; revisit if requested. |
| Statistik / Statistics | Open | Not Assessed | Kein Commit genehmigt; Statistik basiert auf genehmigter Inhaltsrevision und separatem Auftrag. / No commit approved; statistics use an approved content revision and separate update authority. |

## Abnahmegrenzen / Acceptance limits

DE: T032 verknüpft oben die Anforderungen, Abnahmekriterien und Preset-Prüfpunkte
mit ausgeführten Prüfungen und benannten Grenzen. Technische Abnahme ist keine
Lieferung: [PR #82](https://github.com/hindermath/agent-operations-cockpit/pull/82)
benötigt alle Pflichtchecks auf der endgültigen Revision. T033 bleibt trotz
Lieferauftrag offen, bis der Intake separat zur Archivierung freigegeben wird.
Kein Folgefeature und keine Änderung an historischen META-LH-02-Nachweisen.

EN: T032 maps requirements, acceptance criteria and preset checkpoints to
executed tests and stated limits above. Technical acceptance is not delivery:
PR #82 requires green checks on its final revision. T033 remains open until
separate archive approval. No next feature or change to historical META-LH-02.
