# Agent Operations Cockpit

[Deutscher Lernweg](docs/lernweg.md) · [English introduction](README.en.md)

Das Cockpit kann für eine freigegebene Arbeitsumgebung eine Momentaufnahme erstellen. Prüfe mit einer leeren Anfrage, wie der Befehl eine fehlende Beschreibung erkennt. `{}` ist ein leeres Objekt im Textformat JSON.

**Dein Einstieg ab dem ersten Ausbildungsjahr**

[Freigaben und Eingabefehler](docs/lernweg.md) mit Startordner, Beispiel und Fehlerhilfe.
Weiterlesen – [Testumgebung und beide Ausgabeformen](./specs/005-reference-agentic-workspace/quickstart.md).

## Zweck und Status / Purpose and status

Agent Operations Cockpit (AOC) ist ein öffentliches C#/.NET-Level-2-Projekt zur
nachvollziehbaren Beobachtung und späteren Steuerung agentischer
Entwicklungsumgebungen. „Agentisch“ bedeutet hier: KI-Werkzeuge bearbeiten klar
begrenzte Aufgaben mit dokumentierter Autorität, Evidence (prüfbaren
Nachweisen) und menschlichen Stop-Gates.

Neben der Wissens-, Governance- und Lastenheftgrundlage gibt es für RAW-01
eine lokale, rein lesende Referenz-CLI. Sie erfasst freigegebene Git- und
Werkzeugmetadaten und gibt eine Momentaufnahme als JSON oder Text aus.
Der lokale Nachweis ist keine plattformübergreifende Produktfreigabe.
Logging, Kommunikation zwischen Prozessen, Native AOT und Hardwareadapter
gehören nicht zu RAW-01.

*Agent Operations Cockpit (AOC) is a public C#/.NET level-2 project for the
traceable observation and later control of agentic development environments.
Here, “agentic” means that AI tools work on clearly bounded tasks with
documented authority, evidence, and human stop gates.*

*Alongside the knowledge, governance and requirements baseline, RAW-01 adds
a local, read-only reference CLI. It captures authorised Git and tool metadata
and emits a snapshot as JSON or text. Local evidence is not a cross-platform
product release. Logging, inter-process communication, Native AOT, and hardware
adapters are not part of RAW-01.*

## Zielgruppe und Barrierefreiheit / Audience and accessibility

AOC ist ein nichtproduktives, nichtkommerzielles Ausbildungs- und
Referenzprojekt. Die frühere 13-Preset-Installation und ihre technische
Prüfgrenze stehen im [Assurance-v0.1.3-Feldbericht](docs/maintenance/secure-development-assurance-v013-field-test.md).
Sie startet keinen Produktlauf und ersetzt keine menschliche Freigabe.

*AOC is a non-production, non-commercial educational/reference project.
The linked report documents the earlier thirteen-preset profile and its
technical proof boundary; installation starts no product run and grants no
human approval.*

Die Dokumentation richtet sich an Auszubildende der IHK-IT-Berufe ab dem ersten
Ausbildungsjahr und an erfahrene Fachkräfte. Inhalte werden auf CEFR-B2-Niveau
verfasst: Deutsch zuerst, danach terminologisch konsistentes Englisch.
Fachbegriffe werden bei ihrem ersten relevanten Auftreten erklärt oder in einem
zweisprachigen Glossar verankert.

Für anwendbare Oberflächen und Dokumentationsmuster gilt WCAG 2.2 AA. Dazu
gehören semantische Struktur, Tastaturbedienbarkeit, sichtbare Fokusführung,
ausreichender Kontrast, Textalternativen und keine ausschließlich farbcodierte
Bedeutung.

*The documentation serves apprentices in German IHK IT occupations from their
first training year as well as experienced professionals. Content targets CEFR
B2: German first, followed by terminologically consistent English. Technical
terms are explained when first relevant or anchored in a bilingual glossary.*

*WCAG 2.2 AA applies to relevant interfaces and documentation patterns. This
includes semantic structure, keyboard operation, visible focus, sufficient
contrast, text alternatives, and no meaning conveyed by colour alone.*

## Aktueller Scope / Current scope

Phase 2 erstellt zunächst:

- eine eigenständige Programmquellen- und Constraint-Basis,
- ein vollständiges Review-Findings-Ledger,
- die Meta-Lastenhefte `META-LH-01` bis `META-LH-05`,
- ein de-dupliziertes fachliches Lastenheft-Portfolio,
- nachvollziehbare Reihenfolge-, Autonomie-, Review- und Evidence-Regeln.

Specify-, Plan-, Tasks- und Implementierungsläufe sowie Produktcode sind bis zu
den jeweiligen späteren Freigaben außerhalb dieses Scopes.

*Phase 2 first creates a self-contained source and constraint baseline, a full
review-findings ledger, meta requirements `META-LH-01` through `META-LH-05`, a
deduplicated domain requirements portfolio, and traceable sequencing,
autonomy, review, and evidence rules. Specify, plan, task, and implementation
runs, as well as product code, remain out of scope until separately approved.*

### Feature-Serie und Folgearbeit / Feature series and follow-up

Die abgeschlossene Phase-2-Serie und der Authoring-Meilenstein bleiben
historisch belegt. RAW-01 ist abgeschlossen; RAW-03 ist der ausgewählte nächste Intake. Die
`requirements/intakes/series/order.md` beschreibt die neun Mitglieder,
Abhängigkeiten und Nachweise der RAW-Feature-Serie.

Vor RAW-01 müssen die neun Einzelreviews und Authoring-Receipts der
RAW-Serie an ihren aktuellen Pfaden bestehen. Die lesende Prüfung lautet
`python3 scripts/validate-aoc-raw-review-gate.py`. Weitere Läufe benötigen
ihre bindenden Vorgänger, aktuelle Nachweise und einen eigenen Auftrag.
Ein `Eligible`-Eintrag bezeichnet nur den ausgewählten Kandidaten.

*Before RAW-01, all nine single reviews and authoring receipts must pass
at their current paths. Run the read-only check with
`python3 scripts/validate-aoc-raw-review-gate.py`. Later runs also require completed binding
predecessors, current evidence and a separate request. Eligible identifies
the selected candidate.*

### RAW-01 lokal ausprobieren / Try RAW-01 locally

[Eine leere Testanfrage prüfen](docs/lernweg.md) · [Check an empty sample request](docs/lernweg.en.md)

Verwende den [RAW-01-Quickstart](specs/005-reference-agentic-workspace/quickstart.md)
für .NET 11, den lokalen Build und die beiden Ausgabeformen. Gib nur eine
Testwurzel mit synthetischen Daten frei. Die CLI startet weder Git noch die
geprüften Werkzeuge; unbelegte Fakten bleiben als solche sichtbar.
Die [Abnahmeübersicht](specs/005-reference-agentic-workspace/verification.md)
trennt ausgeführte Prüfungen von ausstehenden Nachweisen.

Use the [RAW-01 quickstart](specs/005-reference-agentic-workspace/quickstart.md)
for .NET 11, the local build, and both output formats. Grant only a test root
with synthetic data. The CLI starts neither Git nor the inspected tools;
unproven facts are marked explicitly. The
[verification record](specs/005-reference-agentic-workspace/verification.md)
keeps executed checks separate from pending evidence.

## Governance und Spec-kit / Governance and Spec Kit

Das Repository verwendet das Preset-Profil
`intake-sequencing-eleven-governance-presets`. Es umfasst elf versionierte
Security-, Architecture-, iSAQB-, Accessibility-, Cross-Platform-, Agent-
Parity-, Intake- und Autonomie-Presets. `.specify/presets/.cache/` ist lokaler
Cache und darf nicht veröffentlicht werden.

Die Lastenheftreihenfolge steht in
[`Lastenheft_Abarbeitungsreihenfolge.md`](Lastenheft_Abarbeitungsreihenfolge.md).
Die Verfassung in [`constitution.md`](constitution.md) und die Agent-Guidance
definieren die verbindlichen Qualitäts- und Sicherheitsgrenzen.

*This repository uses the `intake-sequencing-eleven-governance-presets`
profile, containing eleven versioned security, architecture, iSAQB,
accessibility, cross-platform, agent-parity, intake, and autonomy presets. The
`.specify/presets/.cache/` directory is a local cache and must not be
published. The requirements order and repository constitution define the
binding quality and security boundaries.*

Der kanonische Einstieg in das neue Anforderungsprogramm ist
[`Pflichtenheft.md`](Pflichtenheft.md). Dort sind die eigenständige Baseline,
`META-LH-01` bis `META-LH-05`, die neun fachlichen Owner-Reihen, ihre Status und
die erlaubte nächste Aktion verlinkt.

*The canonical entry into the new requirements programme is
[`Pflichtenheft.md`](Pflichtenheft.md), linking the self-contained baseline, five
meta intakes, nine domain owner series, their status, and the allowed next action.*

## AEPS-Evidence und Learnings / AEPS evidence and learnings

Das AOC ist ein Level-2-Referenzprojekt für das **Agentic Engineering Preset
System (AEPS)**. Findings, Learnings, Patterns, Anti-Patterns sowie positive und
negative Evidence werden unter [`docs/aeps/`](docs/aeps/) gesammelt und gegen
das strategische Level-0-Anchor-Issue
[`hindermath/home-baseline#196`](https://github.com/hindermath/home-baseline/issues/196)
eingeordnet. Der [AEPS-Evidence-Vertrag](docs/aeps/README.md) definiert
Erfassungszeitpunkte, Pflichtfelder, Reifegrade, Deduplizierung und den späteren
Upstream-Handoff.

AOC entdeckt, testet und härtet projektbezogene Evidence. Preset-
Konsolidierung, Versionierung und Promotion bleiben Aufgabe des Level-0-
System-of-Record. Ein formales `Ready`-Review ist weder Series-Eligibility noch
Ausführungs- oder Promotion-Authority. / *The AOC is a level-2 AEPS reference.
It discovers, tests, and hardens project evidence under `docs/aeps/`; level 0
retains consolidation, versioning, and promotion. A formal Ready review is
neither Series eligibility nor execution or promotion authority.*

## Für Auszubildende / For Apprentices

Auszubildende benötigen keine Kenntnis der internen Entstehungsgeschichte oder
früherer Level-0-Issues. Jedes freigegebene Lastenheft muss seine Quellen,
Begriffe, Grenzen, Entscheidungen, Akzeptanzkriterien und erwartete Evidence
selbständig erklären. Berufsschule, betriebliche Ausbildung,
Ausbilderentscheidungen und Prüfungsvorbereitung bleiben eigenständige
Autoritäten.

*Apprentices do not need knowledge of the project's internal history or earlier
level-0 issues. Every approved requirement must independently explain its
sources, terms, boundaries, decisions, acceptance criteria, and expected
evidence. Vocational school, workplace training, instructor decisions, and
exam preparation remain separate authorities.*

## Prüfen und beitragen / Validate and contribute

Vor einem Beitrag sind die Regeln in [`CONTRIBUTING.md`](CONTRIBUTING.md) und
[`SECURITY.md`](SECURITY.md) zu lesen. Der lokale Homogenitätscheck lautet:

```bash
bash scripts/check-homogeneity.sh --json --fail-fast .
```

Die CI meldet Restore, Build und Test ausdrücklich als `NotApplicable`, solange
kein freigegebenes Produktprojekt existiert. Sobald ein Produkt-Scaffold
hinzukommt, muss derselbe Workflow Restore, Build und Test tatsächlich
ausführen; ein stilles Überspringen ist dann unzulässig.

*Read `CONTRIBUTING.md` and `SECURITY.md` before contributing. CI reports
restore, build, and test as `NotApplicable` while no approved product project
exists. Once a product scaffold is added, the same workflow must actually run
restore, build, and test; silent skipping is then forbidden.*

## Lizenz / License

Dieses Repository steht unter der [MIT-Lizenz](LICENSE).

*This repository is licensed under the [MIT License](LICENSE).*

<!-- BEGIN spec-kit-diagrams-completion -->
## Diagramme und Ergebnisberichte / Diagrams and outcome reports

[Mermaid- und Abschlussbericht-Regeln](docs/spec-kit-diagrams-and-completion-reports.md)
führen vom neuen Lastenheft zum belegten Feature-Ergebnisbericht. / The linked
rules explain accessible intake diagrams and evidence-based feature reports.
<!-- END spec-kit-diagrams-completion -->
## Statistik-Preset / Statistics preset

Reproduzierbare Projekttransparenz: [Statistik-Kontext und Bedienung](docs/project-statistics/README.md).
Das 15er-Profil enthält Statistik v0.1.5 und Constitution Governance v0.1.5. Die bisherigen 13 Presets
und die [kanonische Profil-2-Statistik](docs/project-statistics.md) bleiben erhalten.
[Rollout-Nachweis](docs/maintenance/project-statistics-rollout-v010.md).
Installation startet keinen Produktlauf und erteilt keine Freigabe.

Reproducible project transparency: use the linked context and operating guide.
The fifteen-preset profile includes statistics v0.1.5 and Constitution Governance v0.1.5. It preserves the previous presets
and legacy statistics. Installation does not authorize product execution or acceptance.

<!-- fleet-standard-2026-12 -->
## Spec-Kit-Governance-Presets / Spec Kit Governance Presets

DE: Das verbindliche Profil `constitution-fifteen-governance-presets`
enthält 15 Presets. [Die Projektverfassung](constitution.md) nennt die
Versionen und Prioritäten. Prüfe den lokalen Stand mit `specify preset list`.
Frühere Pilotberichte dokumentieren den damaligen Stand. Eine Installation
startet keinen autonomen Lauf und erteilt keine Freigabe.

EN: The required `constitution-fifteen-governance-presets` profile contains
15 presets. The [project constitution](constitution.md) lists versions and
priorities. Check the local installation with `specify preset list`.
Earlier pilot reports describe their historical state. Installation starts
no autonomous run and grants no approval.
<!-- /fleet-standard-2026-12 -->
