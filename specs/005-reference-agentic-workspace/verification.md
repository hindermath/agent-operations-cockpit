# RAW-01 · Lokaler Prüfnachweis / Local verification record

**Stand / Date:** 2026-11-29 · **Zustand / State:** Lokal geprüft, Abnahme offen /
locally verified, acceptance pending.

**Git-Basis / Git base:** `288572ba2a18569ffb11b87846a026a8c414b136`.
Es gibt keine neue Endrevision: geprüft wurde der lokale, nicht
committete Arbeitsstand. / No new end revision exists; tests used the
uncommitted workspace.

## Gebundene Prüfungen / Bound checks

| Prüfung / Check | Lokales Ergebnis und Grenze / Local result and boundary |
| --- | --- |
| macOS `27.2.1`, arm64, .NET SDK `11.0.100` | `dotnet restore AgentOperationsCockpit.slnx --locked-mode`: Exit 0. Release-Build mit `--no-restore`: Exit 0, 0 Warnungen, 0 Fehler. / Locked restore and Release build passed; zero warnings and errors. |
| Microsoft Testing Platform v2 | `dotnet test --solution AgentOperationsCockpit.slnx --configuration Release --no-build` mit/with `DOTNET_TEST_RUNNER=Microsoft.Testing.Platform`, MSTest `4.5.3`, MTP `2.5.3`: **33/33**, Exit 0, keine übersprungen / none skipped. |
| CLI-Beispiel / CLI example | Synthetische Anfrage: `json` und `text`, Exit 0, stderr leer, beide melden `TOOL_NOT_FOUND`. Ungültige Formatwahl: Exit 2, stdout leer, ein JSON-Fehlerobjekt. Manueller Textabgleich ohne Assistenztechnik. / Synthetic request: both modes return 0, use empty stderr and report TOOL_NOT_FOUND. Invalid format returns 2, empty stdout and one JSON error. Manual text comparison without assistive technology. |
| Zugriff und Seiteneffekte / Access and side effects | `ReadBoundaryTests`: 0 Metadaten-Bytezugriffe im Ablehnungsfall. `WorkspaceReferenceFlowTests`: 18 erlaubte Metadaten-Bytezugriffe über zwei Läufe, drei gelistete Kopien pro Lauf; Fixture-Inventar-Hash unverändert. Werkzeug-Canary nicht ausgelöst. Kein Schreib- oder Startport im Produkt. Kein unabhängiger OS-Zähler für alle Schreib-/Startversuche. / Negative boundary cases saw zero metadata byte reads. Two reference captures used 18 permitted metadata reads for three listed copies each; fixture inventory digest unchanged. Tool canary not triggered. No product write or launch port; no independent OS-level attempt counts. |
| Dokumentation / Documentation | `bash scripts/validate-documentation-impact.sh --evidence specs/005-reference-agentic-workspace/contracts/documentation-impact.json`: Exit 0, genau 1 Entscheidung / exactly one decision. |
| Intake und Hygiene / Intake and hygiene | `python3 scripts/validate-aoc-raw-review-gate.py`: neun aktuelle Receipts und Ready-Single-Reviews in Bash und PowerShell; RAW-01 weiterhin allein Eligible. `git diff --check` und Gitleaks über die geänderten und neuen, nicht ignorierten Dateien: Exit 0. / Nine current receipts and Ready Single reviews in Bash and PowerShell; RAW-01 remains the sole eligible intake. Whitespace check and Gitleaks on changed and new nonignored files passed. |
| Native Linux und Windows / Native Linux and Windows | **NotRun**. Nur die Produktmatrix in [Public Readiness](../../.github/workflows/public-readiness.yml) vorbereitet und YAML sowie Solution-Erkennung lokal geprüft; kein Remote-Lauf ausgelöst. / Prepared product jobs, checked YAML and solution discovery locally; no remote run triggered. |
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
| FR-003, FR-007, AC-007, SC-005 | `ReadBoundaryTests`, `GitMetadataTests`, `DiscoveryFailureTests`: keine Bytezugriffe am abgewiesenen Ziel, zugelassene zweite Wurzel, Pfadwechsel, kein privater Marker in der Ausgabe. Mindestens OS-Nachweis der noch ungetesteten nativen Adapter offen. / Denied byte reads, approved second root, retargeting and no private marker in output. The remaining native adapters still need OS evidence. |
| FR-004, AC-003, SC-003 | `SnapshotProjectionTests` und feste Testuhr: gleicher Arbeitskopiebezug, verschiedene Node-Kennungen; Erfassungsbeginn UTC. / Fixed clock demonstrates capture start in UTC and shared-copy attribution to distinct nodes. |
| FR-005, AC-002, SC-002 | `DiscoveryFailureTests`, `CliFailureTests`, `SnapshotConsumerContractTests`: Teilfehler, fehlende Quelle, Branch-/HEAD-Wechsel, Wurzelkonflikt, Alter und Schemaversion. / Partial and fatal failures, source absence, revision change, root conflicts, stale and unsupported versions. |
| FR-006, AC-005, SC-004 | `SnapshotProjectionTests` prüfen kanonische Bytes, den gültigen Modellzustand und die verwendeten Schema-Aussagen; CLI-Test prüft Stream- und Formatparität. / Canonical bytes, semantic checks, versioned schema assertions and CLI stream/format parity. |
| FR-008, AC-008, SC-006 | DE/EN und farbfreie Textreihenfolge auf macOS samt VoiceOver geprüft. Native Linux-/Windows-Matrix steht noch aus. / German/English and colour-independent order verified on macOS, including VoiceOver; the remaining native platforms are pending. |
| AC-004, AC-006, AC-009 | `net11.0`, C# 15, MTP und [T004-Paketnachweis](../../docs/security/supply-chain-evidence.md); AC-006 insgesamt bis zu den übrigen nativen Läufen offen. / SDK/language/runner and dependency evidence; AC-006 overall awaits the remaining native runs. |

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
| Security, architecture, iSAQB, secure development | Applicable | Partly Fulfilled | [Sicherheit](../../docs/security/raw-01-reference-workspace.md), [STRIDE](../../docs/security/raw-01-threat-model.md) und [ADR](../../docs/architecture/raw-01-reference-workspace.md); native Adapter noch nicht qualifiziert, bei T030 prüfen. / Security evidence, STRIDE and ADR; verify remaining adapters at T030. |
| Accessibility, Cross-Platform | Applicable | Partly Fulfilled | Text und macOS geprüft; siehe oben. Assistenztechnik und native Läufe vor Abnahme. / Text and macOS verified; run assistive technology and remaining native checks before acceptance. |
| SBOM, VEX, SLSA | N/A | Not Assessed | [Lieferkette](../../docs/security/supply-chain-evidence.md): kein distributierbares Artefakt. Bei Release oder Paketbefund SBOM, Provenance und VEX neu bewerten. / No distributable artefact. Reassess on release or a dependency finding. |
| ASVS, AI-SBOM, Zero Trust, BSI C3A/C5 | N/A | Not Assessed | Keine Web-, KI-Laufzeit-, Netz- oder Cloud-Fläche. Bei neuer Schnittstelle oder KI-Komponente neu bewerten. / No web, AI runtime, network or cloud surface. Reassess when adding one. |
| SAMM, OpenSSF Scorecard | N/A | Not Assessed | Keine Organisations- oder Repository-Reifeprüfung in diesem Lauf. Bei entsprechender Freigabe dem zuständigen Owner vorlegen. / No organisational or repository maturity review in this run. Refer to its owner if commissioned. |
| DSGVO / GDPR design | Applicable | Partly Fulfilled | [Regulatorik](../../docs/security/raw-01-regulatory-applicability.md): Datensparsamkeit lokal geprüft; reale Eingaben und Betreiberpflichten vor produktiver Nutzung bewerten. / Minimise data locally; qualified operator reviews real inputs and obligations before use. |
| CRA, NIS2, EU AI Act, DORA | Open | Not Assessed | Betreiber-, Liefer- oder Produktrolle nicht beauftragt. Auslöser in der Regulatorik; bei Eintritt durch qualifizierten Betreiber bewerten. / Deployment, distribution or product role not in scope; operator reassesses on a trigger. |
| Intake Authoring, Intake Review, Intake Sequencing | Applicable | Fulfilled | Aktueller gebundener RAW-Gate; keine Intake-/Lifecycle-Schreibaktion. Vor weiterer Tätigkeit auf Drift prüfen. / Current bound RAW gate; no intake/lifecycle write. Recheck if inputs drift. |
| Agent Parity, Model Routing, Autonomous, Parallel Autonomous | N/A | Not Assessed | Keine gemeinsame Agentenfläche, Delegation oder autonome Lieferung geändert. Nur bei entsprechendem Auftrag bewerten. / No shared agent surface, delegation or autonomous delivery change; revisit if requested. |
| Statistik / Statistics | Open | Not Assessed | Kein Commit genehmigt; Statistik basiert auf genehmigter Inhaltsrevision und separatem Auftrag. / No commit approved; statistics use an approved content revision and separate update authority. |

## Abnahmegrenzen / Acceptance limits

T028 ist belegt. T030 und T032 sind offen. T033 erfordert vollständigen Merge
und separate Archivierungsfreigabe. Kein Commit, Push, PR, Merge, Bypass,
Folgefeature oder Änderung an historischen META-LH-02-Nachweisen in diesem Lauf.
/ T028 is evidenced. T030 and T032 remain open. T033 requires a full merge and
separate archive authority. No commit, push, PR, merge, bypass, next feature or
change to historical META-LH-02 evidence in this run.
