# Implementierungsplan RAW-01 / RAW-01 implementation plan

**Datum / Date** 2026-11-28 · **Branch** `codex/raw-01-specify` · **Clarify-Revision / Clarify revision** `617d9efd7cdef61b1fb282333699c49a147700a0`

**Grundlagen / Inputs** [Spezifikation / Specification](spec.md) · [Specify-Checkliste / Specify checklist](checklists/requirements.md) · [Aktiver Intake / Active intake](../../requirements/intakes/active/Lastenheft_RAW-01-Reference-Agentic-Workspace.md) · [Ready-Einzelreview / Ready Single review](../../docs/reviews/raw-01-reference-agentic-workspace-2026-11-27-dotnet11.md) · [Konstitution / Constitution](../../.specify/memory/constitution.md)

## Zusammenfassung / Summary

DE: RAW-01 erfasst lesend Git- und Werkzeugstatus in ausdrücklich freigegebenen Wurzeln. Ein fachlicher Kern prüft Zuordnungen vor dem Lesen und erzeugt eine gemeinsame Momentaufnahme. Eine Konsolenschnittstelle gibt diese wahlweise als kanonisches JSON oder zugänglichen Text aus. Einzelne Erfassungsfehler bleiben mit den belegten Beobachtungen sichtbar.

EN: RAW-01 observes Git and tool status within explicitly authorised roots. A shared core validates associations before reading and produces one snapshot. A console interface renders it as canonical JSON or accessible text. Individual capture failures remain visible alongside verified observations.

## Technischer Kontext / Technical context

| Aspekt / Aspect | Entscheidung / Decision |
| --- | --- |
| Sprache und Laufzeit / Language and runtime | C# 15 mit plattformneutralem `net11.0`. C# 15 folgt aus dem Ziel-Framework. / C# 15 with platform-neutral `net11.0`. The target framework selects C# 15. |
| Typ und Abhängigkeiten / Type and dependencies | Core-Bibliothek und lokale CLI. `System.Text.Json` aus der .NET-Basisbibliothek. Git-Adapter im Prozess, dessen Auswahl vom Grenznachweis abhängt. / Core library and local CLI. `System.Text.Json` from .NET. In-process Git adapter selected subject to boundary proof. |
| Speicherung / Storage | Eingabedokument und Snapshot im Speicher. Nur autorisierte Lesezugriffe, Ausgabe über die Standardkanäle. / Request and snapshot in memory. Authorised reads and output through standard streams. |
| Ziel und Test / Target and test | macOS, Linux und Windows. Stabile xUnit.net-v3-Pakete und Microsoft Testing Platform v2 mit `dotnet test`. / macOS, Linux and Windows. Stable xUnit.net v3 packages and Microsoft Testing Platform v2 through `dotnet test`. |
| Umfang und Leistung / Scope and performance | Ein Lauf pro Eingabe mit gelisteten Arbeitskopien und Werkzeugen. Deduplizieren, vor dem Lesen filtern und deterministisch sortieren. Referenzfall mit drei Arbeitskopien. Kein quantitativer Laufzeitgrenzwert im Intake. / One capture per request with listed working copies and tools. Deduplicate, filter before reading and sort deterministically. Three-working-copy reference case. The intake sets no timing threshold. |

## Konstitutionsprüfung / Constitution check

| Vorgabe / Gate | Plan und Nachweis / Design and evidence |
| --- | --- |
| AOC Level 2 und MSL / AOC level 2 and memory safety | Registry-Zeile AgentOperationsCockpit und Prinzip XI gelten. C# bleibt speichersicher. Governance-Checks nutzen weiterhin Python 3.9+, Bash 5+ und PowerShell 7+. / The AgentOperationsCockpit registry row and Principle XI apply. C# is approved as memory-safe. Existing governance checks retain Python 3.9+, Bash 5+ and PowerShell 7+. |
| Sichere Umsetzung und Architektur / Secure coding and architecture | Prinzipien XII und XIII gelten. Eingaben typisiert prüfen, keine Shell-Interpolation, JSON und Text sicher kodieren, keine nativen Fehlermeldungen weiterreichen. Autorisierte Dateizugriffe über einen eigenen Port begrenzen. Pfadzuordnung und Zugriff getrennt prüfen. Referenzen verleihen keine Rechte. / Principles XII and XIII apply. Validate typed input, avoid shell interpolation, encode JSON and text safely, and keep native exception text private. Constrain file access through a dedicated port. Verify path association and access separately. References grant no rights. |
| Sicherheitsdokumentation und Architektur / Security and architecture documentation | Vor Freigabe Threat Model mit STRIDE, Sicherheitsentscheidungen, arc42 Abschnitt 8, Sicherheitscheckliste, Qualitätsfälle und Dependency-Audit mit Quellen ergänzen. Kernrisiken sind unerlaubter Zugriff, Veränderungen, falsche Beobachtungen und Abfluss privater Daten. Der geplante Nachweis liegt unter `docs/security/` und unter `docs/architecture/`. Dort Kontextsichten, Ablauf der Lesegrenze und ADRs zum Git-Adapter und zur Ausgabekompatibilität fortführen. / Before release, provide a STRIDE threat model, security decisions, arc42 section 8, checklist, quality scenarios and a sourced dependency audit. Main risks are unauthorised reads, writes, false observations and private-data disclosure. Planned evidence belongs under `docs/security/` and under `docs/architecture/`. Maintain context views, the read boundary flow and ADRs for the Git adapter and output compatibility there. |
| Standards / Standards | NIST SSDF und CWE Top 25 gelten. OWASP Cheat Sheets und Proactive Controls unterstützen Eingabeprüfung und sichere Ausgabe, CAPEC bei passenden Threat-Model-Szenarien. OWASP ASVS, NIST Zero Trust sowie BSI C3A/C5 sind für die lokale CLI ohne Web-, Fernzugriffs- oder Cloud-Komponente nicht anwendbar. Neu bewerten bei solchen Komponenten. SAMM bleibt Organisationsreife, OpenSSF Scorecard bleibt Repository-Nachweis. Bei erweitertem Lieferumfang prüfen. / NIST SSDF and CWE Top 25 apply. OWASP Cheat Sheets and Proactive Controls support validation and output encoding, and CAPEC informs matching threat scenarios. OWASP ASVS, NIST Zero Trust and BSI C3A/C5 are inapplicable to this local CLI without web, remote-access or cloud components. Reassess if added. SAMM and OpenSSF Scorecard remain organisational and repository evidence respectively. Reassess on wider delivery. |
| Lieferkette und Regulierung / Supply chain and regulation | AC-009 verlangt stabile Auflösung, Restore, Schwachstellenprüfung und begründete SBOM-Anwendbarkeit vor Paketübernahme. Im Lieferkettennachweis festhalten, ob VEX bei Befunden und SLSA/Provenance bei Artefaktveröffentlichung gebraucht werden. Kein AI-SBOM für KI als Entwicklungswerkzeug ohne Produktkomponente. Die RAW-01-Bewertung bindet DSGVO-Datenminimierung. Offene Betreiberfragen sowie die Auslöser für NIS2, CRA, EU AI Act und DORA stehen dort und werden vor der betroffenen Freigabe erneut geprüft. / AC-009 requires stable resolution, successful restore, vulnerability checking and a reasoned SBOM decision before package adoption. Record VEX for applicable findings and SLSA/provenance needs for artifact publication. AI used only for development does not trigger a product AI-SBOM. Use the RAW-01 assessment for GDPR data minimisation and to reassess open operator issues and NIS2, CRA, EU AI Act and DORA triggers before the relevant release. [Regulatorische Bewertung / Regulatory assessment](../../docs/security/raw-01-regulatory-applicability.md) |
| Presets und Agenten / Presets and agent guidance | Das registrierte AOC-Profil mit 14 Presets gilt. Für diesen Plan liefern Statistik, Autonomous, Agent Parity, Cross-Platform, A11Y, iSAQB, Architecture und Security Beiträge zur Vorlage. Autonomous Delivery ist außerhalb dieses Auftrags. Gemeinsame Agentenflächen werden durch den Feature-Plan nicht geändert. / The registered AOC profile with 14 presets applies. Statistics, Autonomous, Agent Parity, Cross-Platform, A11Y, iSAQB, Architecture and Security contribute to this plan template. Autonomous delivery is outside this request. The feature plan does not trigger shared agent guidance changes. [Preset-Register / Preset registry](../../.specify/presets/.registry) |
| Daten und Zugänglichkeit / Data and accessibility | Keine Schlüssel, lokalen Logs, Agentenzustände, History- oder SQLite-Daten versionieren. Text und Doku DE zuerst, EN danach, CEFR B2 und anwendbare WCAG 2.2 AA. Fachbegriffe beim ersten Gebrauch erklären. Für Lernende ab dem ersten Ausbildungsjahr der drei Ziel-Berufsgruppen ohne Spec-Kit-Vorkenntnisse verständlich. Keine Abhängigkeiten oder Zustände nur visuell vermitteln. / Never track secrets, local logs, agent state, history or SQLite state. German-first and English-second text and docs use CEFR B2 and applicable WCAG 2.2 AA. Explain terms on first use. Write for first-year learners in the three target occupations with no Spec Kit knowledge. Provide textual equivalents for dependencies and states. |
| Plattformnachweis / Platform evidence | Erst macOS lokal mit temporären synthetischen Daten, dann native Linux- und Windows-Prüfungen. Isolierte native Runner sind zulässig. Details, Grenzen und Befehle stehen im Quickstart. Shell-Paar-Vorgaben würden bei neuen Skripten greifen. Die .NET-CLI ist kein Skript. / Run on macOS first with temporary synthetic data, then on native Linux and Windows. Isolated native runners are acceptable. See the quickstart for commands and evidence boundaries. Paired-shell rules apply if scripts are added. The .NET CLI is not a script. [Quickstart](quickstart.md) |
| Statistik / Statistics | Keine Fortschreibung für diesen einzelnen Plan-Lauf. Bei einem separat beauftragten fälligen Update gelten Profil 2, Methodik v2 und 80/125 Zeilen pro Arbeitstag. / This individual Plan run does not trigger a statistics update. Profile 2, methodology v2 and the 80/125 lines per workday baselines apply to a separately authorised update when due. |

DE: Vor Phase 0 waren Clarify-Revision, aktiver Intake, Ready-Review und RAW-Gate gebunden. Nach Phase 1 decken Datenmodell, Schnittstellen und Prüffälle die anwendbaren Plan-Gates ab. Produktnachweise und menschliche Freigaben bleiben bis zur jeweils zuständigen Phase offen.

EN: Before Phase 0, the Clarify revision, active intake, Ready review and RAW gate established the baseline. After Phase 1, the data model, contracts and verification cases cover the applicable design gates. Product evidence and human approvals remain open until their respective phases.

## Entwurf und Projektstruktur / Design and project structure

1. DE: Die Eingabe liefert die Lesefreigaben. Der Kern prüft Kennungen, kanonische Ziele, Bezugspunkte, Duplikate und Konflikte vor Zugriffen auf Git-Metadaten. Der Dateisystemadapter prüft die verwendeten Ziele einschließlich Verweisen an der tatsächlichen Lesegrenze erneut. / EN: The request supplies read authority. The core checks identifiers, resolved targets, reference roots, duplicates and conflicts before reading Git metadata. The filesystem adapter rechecks the targets used, including links, at the actual read boundary.
2. DE: Git-Erfassung und Werkzeugprüfung verwenden nur diesen Zugriff. Git erfasst Branch und HEAD vor und nach der Arbeitsbaumprüfung. Der Vergleich weist beobachtete Wechsel aus. Er garantiert keine atomare Dateisystemaufnahme. / EN: Git capture and tool inspection use only this access mechanism. Git captures branch and HEAD before and after the working-tree check. The comparison detects observed changes. It provides no atomic filesystem snapshot.
3. DE: Der fachliche Kern bindet Beobachtungen, Fehler, Quelle und Erfassungsbeginn zusammen. Ausgabeformatter prüfen die vollständige Darstellung, bevor sie an den gewählten Standardkanal schreiben. / EN: The core associates observations and errors with source and capture start. Formatters validate the complete representation before writing to its standard stream.

```text
specs/005-reference-agentic-workspace/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
└── contracts/
    ├── cli.md
    ├── workspace-snapshot.schema.json
    └── fatal-error.schema.json
```

DE: Vorschlag für DEC-T02 vor dem ersten Produkt-Scaffold. Maintenance bleibt separat. Die Abhängigkeit verläuft von CLI zu Core. Tests dürfen beide ansprechen. Die Auswahl bindet erst nach menschlicher Freigabe. Die frühere `net10.0`-Angabe im Entscheidungsdokument ist durch IAD101 und AC-004 des aktuellen Intakes überholt.

EN: Proposed DEC-T02 layout for the first product scaffold. Maintenance remains separate. The CLI depends on Core, and tests may use both. Human approval is required before scaffolding. IAD101 and AC-004 of the active intake supersede the older `net10.0` entry. [Offene Entscheidungen / Open decisions](../../docs/decisions/open-decisions.md)

```text
AgentOperationsCockpit.slnx
src/AgentOperationsCockpit.Core/     # Domain, use cases, restricted read interfaces
src/AgentOperationsCockpit.Cli/      # Platform adapters, composition, projections
tests/AgentOperationsCockpit.Tests/  # xUnit.net v3 / Microsoft Testing Platform v2
```

## Rückverfolgung und Prüfumfang / Traceability and verification scope

| Anforderungen / Requirements | Geplante Verifikation / Planned verification |
| --- | --- |
| FR-001, FR-002, AC-001, SC-001 | Drei Arbeitskopien, umgeordnete Listen, Duplikat, zusätzliche ungelistete Kopie, überlappende Wurzeln, Werkzeugliste ohne Repositories. / Three copies, reordered lists, duplicate, unlisted copy, overlapping roots and tool-only scope. |
| FR-004, AC-003, SC-003 | Feste Uhr und Erfassungsbeginn, zwei Kopien derselben Repo-Kennung, dieselbe physische Kopie in Host und Sandbox, getrennte Node-Kennungen. / Fixed clock and capture start, two copies of a logical repository, one physical copy on host and sandbox, distinct node IDs. |
| FR-005, AC-002, SC-002 | Konflikte vor Git-Lesezugriffen, fehlende und unlesbare Metadaten, verweigerte Quelle, fehlendes Werkzeug, Wechsel von Branch/HEAD, veraltete oder unbekannte Schemaversion. / Conflicts before Git reads, missing and unreadable metadata, denied access, missing tool, branch/HEAD change, stale snapshot and unsupported schema version. |
| FR-002, FR-006, AC-005, SC-004 | `Detached` als Zustand und als literal benannter Branch, `Unborn`, alle Statusvarianten, Schema und Konsolenparität, stabile Fehler und Referenzen, Exit-Code und Stream-Trennung. / Detached state and literal branch name, Unborn, all fact states, schema and console parity, stable errors and references, exit codes and stream separation. |
| FR-003, FR-007, AC-007, SC-005 | Verweigerte Zielpfade und Verweiswechsel, zweite freigegebene Wurzel, beobachtete Anzahl von Schreibversuchen und Werkzeugstarts null, Ausschluss vertraulicher Marker. / Denied targets and link changes, authorised second root, zero attempted writes and tool launches, and no sensitive fixture markers in output. |
| FR-008, AC-008, SC-006 | Native Ergebnismatrix und Text-Review für DE/EN, B2, barrierefreie Reihenfolge und Status ohne Farbe. / Native outcome matrix and text review for German/English, B2, accessible reading order and colour-independent states. |
| AC-004, AC-006, AC-009 | `net11.0` und C# 15, plattformneutrale Referenzen, native Testausführung mit MTP v2, Zulassungsnachweis für stabile Pakete. / net11.0 and C# 15, platform-neutral references, native MTP v2 execution and stable-package approval evidence. |

## Dokumentationsauswirkung / Documentation impact

**UpdateRequired.** DE: Der Feature-Owner pflegt die Spezifikation als fachliche und die versionierten Contracts als technische Quelle. Dieser Plan ergänzt Datenmodell und Quickstart. Mit der späteren Produktfreigabe führt die öffentliche Projektdoku zu Quickstart, Vertrag und Sicherheitsannahmen. Zielgruppe sind Aufrufende, Wartende und Lernende. Anleitung, Referenz und Sicherheitsnachweis bleiben getrennte Dokumentklassen. Alle lesergerichteten Inhalte erhalten DE/EN-Entsprechungen, überprüfte native Beispiele und ausschließlich synthetische Werte. Veröffentlichung im Projekt, kein Home-Sync. Bei einer neuen Ausgabeversion, Datenkategorie, Plattform oder Schnittstelle neu bewerten. Keine zusätzlichen generierten Doku-Ausgaben geplant.

EN: The feature owner maintains the specification as the business source and versioned contracts as the technical source. This plan adds a data model and quickstart. Public project docs will link readers to the quickstart, contract and security assumptions at product release. Readers include callers, maintainers and learners. Guides, reference and security evidence are separate document classes. Reader-facing material is bilingual with verified native examples and synthetic values only. Repository distribution does not require a Home Sync. Reassess on a new output version, data category, platform or interface. No additional generated documentation is planned. [Dokumentations-Governance / Documentation governance](../../docs/documentation-governance.md)

## Entscheidungspunkte und Aufwand / Decision points and complexity

- DE: Produkt-Owner bestätigt DEC-T02 vor Scaffold. Der technische Owner weist sichere Git- und Pfadlesezugriffe vor Adapter-Zulassung nach. Ist ein Git-Fakt innerhalb des Vertrags unbelegbar, wird er als `Unknown` ausgegeben. Falls die verpflichtenden Akzeptanzfälle nur mit einer breiteren Lesefreigabe möglich sind, ist vor Übernahme dieser Technik eine fachliche Entscheidung nötig. / EN: The product owner approves DEC-T02 before scaffolding. The technical owner proves safe Git and path reads before adapter admission. A Git fact that cannot be established within the contract is Unknown. If required acceptance cases requires wider read authority, obtain a product decision before adopting that technique.
- DE: Kein Konstitutionsverstoß im Entwurf. Der getrennte Dateizugriffsport erlaubt Grenzprüfung und sichere Negativtests. Eine zusätzliche Runtime-Bibliothek braucht einen belegten Grund und AC-009. / EN: The design introduces no constitutional exception. The separate file-access interface supports boundary enforcement and safe negative tests. An additional runtime library requires a documented reason and AC-009 evidence.
- DE: Phase 0 dokumentiert Entscheidungen, Phase 1 den prüfbaren Entwurf. Phase 2 bleibt ein Übergabepunkt für einen gesonderten Auftrag. / EN: Phase 0 records decisions and Phase 1 defines the design and its checks. Phase 2 remains a handoff for a separately authorised run. [Forschung / Research](research.md) · [Datenmodell / Data model](data-model.md) · [CLI-Vertrag / CLI contract](contracts/cli.md) · [Quickstart](quickstart.md)
