# RAW-01 · Sicherheitsbasis / Security baseline

## T003 · Laufzeit und Projektvorgaben / Runtime and project rules

**Stand / Status:** 2026-11-29 · Basis / Base `288572ba2a18569ffb11b87846a026a8c414b136`

| Prüfung / Check | Nachweis / Evidence |
| --- | --- |
| Sprache / Language | C# steht nach Prinzip XI auf der Liste speichersicherer Sprachen. Es ist keine Sprachausnahme erforderlich. / Principle XI lists C# as memory-safe. No language exception is required. |
| Zielplattform / Target platform | IAD101 und AC-004 verlangen plattformneutrales `net11.0` und C# 15. Core und Domain bleiben frei von Windows-spezifischen Abhängigkeiten. Lokal ist .NET SDK 11.0.100 (macOS arm64) vorhanden. / IAD101 and AC-004 require platform-neutral net11.0 and C# 15. Core and domain must stay free of Windows-specific dependencies. .NET SDK 11.0.100 is available locally on macOS arm64. |
| Freigabe / Approval | AOC-Konstitution v1.24.0 ist mit [PR #81](https://github.com/hindermath/agent-operations-cockpit/pull/81) auf `main`. IAD103 und AC-006 binden MSTest und MTP v2 an Produkttests; Maintenance-TUI bleibt bei VSTest. / AOC constitution v1.24.0 is on main through PR #81. IAD103 and AC-006 bind MSTest and MTP v2 to product tests; the maintenance TUI keeps VSTest. |
| Prüfgrundlage / Entry check | Beide Feature-Checklisten bestanden (9/9 und 19/19); ausgewähltes Feature ist 005. / Both feature checklists passed (9/9 and 19/19); feature 005 is selected. |

## Anwendbare Vorgaben / Applicable rules

DE: Das AOC-Register enthält 14 installierte Presets. Für den Produktentwurf
sind Sicherheit und Secure-Development-Nachweise, Architektur (einschließlich
iSAQB), Barrierefreiheit und native Plattformprüfung anwendbar. Die
Intake-Presets binden den bereits geprüften Auftrag. Agentenparität betrifft
gemeinsame Guidance; T003 ändert sie nicht. Model-Routing, Einzel- und
Parallel-Autonomous sowie Statistik erteilen hier keine zusätzliche
Ausführungs-, Veröffentlichungs- oder Änderungsbefugnis.

EN: The AOC registry contains 14 installed presets. Security and secure
development evidence, architecture (including iSAQB), accessibility, and native
platform verification apply to the product design. The intake presets bind the
reviewed request. Agent parity covers shared guidance; T003 does not change it.
Model routing, single and parallel autonomous runs, and statistics confer no
additional execution, publication, or change authority here.

DE: Die Sicherheitsgrenze bleibt lesend und auf ausdrücklich freigegebene
Wurzeln beschränkt. Eingaben werden typisiert geprüft; Tool-Erkennung startet
keine Prozesse. Ausgabe und Fehler dürfen keine internen Details oder
vertraulichen Daten offenlegen. Dieses Eingangs-Gate bestätigt die Vorgaben,
nicht deren spätere Umsetzung. Paketnachweis (T004), Produkt-Sicherheitsreview
(T027) und native Abnahme (T030) sind eigene Prüfungen.

EN: The security boundary remains read-only and limited to explicitly approved
roots. Validate typed inputs; tool detection must not launch processes. Output
and errors must not disclose internal details or confidential data. This entry
gate confirms the rules, not their later implementation. Package evidence
(T004), product security review (T027), and native acceptance (T030) are
separate checks.

- [Projektkonstitution / Project constitution](../../constitution.md)
- [RAW-01-Intake / RAW-01 intake](../../requirements/intakes/archive/Lastenheft_RAW-01-Reference-Agentic-Workspace.005-reference-agentic-workspace.md)
- [Installiertes Preset-Register / Installed preset registry](../../.specify/presets/.registry)
- [Feature-Plan / Feature plan](../../specs/005-reference-agentic-workspace/plan.md)

## T027 · Lokales Architektur- und Sicherheitsreview / Local architecture and security review

| Prinzip / Principle | Befund und Beweisgrenze / Finding and evidence boundary |
| --- | --- |
| XII–XIII | JSON ohne Typaktivierung und mit abgewiesenen Duplikatschlüsseln; sichere UTF-8-Ausgabe; getrennte Leseports; kein Shell-Aufruf im Produkt. Annahmen und Grenzen im [Architektur-ADR](../architecture/raw-01-reference-workspace.md). / Typed JSON without dynamic activation or duplicate keys; safe UTF-8 output; separate read interfaces; no product shell call. The architecture ADR records assumptions and limits. |
| XIV–XV | Eingabe, Freigabe, Ausgabe und Testnachweise sind getrennt. Die Tests prüfen die wichtigsten Risiken für Zugriff, Pfadgrenzen und Eingabefehler anhand von CWE-862, CWE-22, CWE-78, CWE-502 und CWE-20. Native ABI- und Konkurrenzfälle bleiben plattformspezifisch zu verifizieren. / Input, authority, output and testing evidence are separate. Tests address access, confinement and malformed input against the named CWE entries. Platform-specific ABI and concurrency cases still need verification. |
| XVI | Unveränderter Paketgraph; Produktionsprojekte haben keine zusätzlichen NuGet-Abhängigkeiten. Die [Lieferkettenbewertung](supply-chain-evidence.md) begrenzt SBOM und Provenance auf den tatsächlichen Lieferumfang. / Package graph unchanged and no new product dependencies. The supply-chain assessment binds SBOM and provenance to the actual delivery scope. |
| XVII | [STRIDE](raw-01-threat-model.md) und CAPEC-Klassen leiten defensive Testfälle ab. Der macOS-Lauf belegt verweigerte Links, andere Wurzeln und ausgetauschte Identitäten. / STRIDE and CAPEC classes guide defensive fixtures. The macOS run checks rejected links, separate roots and replaced identities. |
| XVIII–XIX | Keine Netz-, Cloud- oder KI-Laufzeitschnittstelle. Datenschutz und spätere Betreiberpflichten bleiben getrennt in der [Anwendbarkeit](raw-01-regulatory-applicability.md). / No network, cloud or AI runtime interface. Privacy and future operator obligations remain separate in the applicability assessment. |

DE: [NIST SSDF](https://csrc.nist.gov/pubs/sp/800/218/final): PW.1/PW.2
durch Entwurf und begrenztes Architekturreview, PW.5/PW.7/PW.8 durch
eingeschränkte Eingaben, Quellprüfungen und ausführbare Positiv- und
Negativtests. Die [CWE Top 25](https://cwe.mitre.org/top25/archive/2025/2025_cwe_top25.html)
dienen als Risikokatalog, nicht als Zertifizierung. Datenbank-, Web- und
Upload-Schwächen haben keine entsprechende Oberfläche im lokalen Vertrag.
P/Invoke ist auf die Betriebssystemadapter begrenzt. Kein `unsafe`, keine
geschriebenen Worktree-Daten und kein Ausführen geprüfter Werkzeuge im
Produktcode. Normalisierung allein gilt nicht als Freigabe. Restrisiko:
Native Dateisystemvarianten und concurrent Änderungen sind nicht vollständig
qualifiziert. Keine Release- oder formale Secure-Development-Abnahme.

EN: The NIST SSDF mapping covers design and scoped review (PW.1/PW.2) and
bounded input, source inspection and positive and negative tests
(PW.5/PW.7/PW.8). CWE Top 25 is a risk catalogue, not a certification.
Database, web and upload weaknesses have no corresponding surface here.
P/Invoke is isolated to OS adapters. Product code uses no unsafe blocks,
worktree writes or tool launches. Normalisation alone grants no access.
Residual risk: native filesystem variants and concurrent changes are not
fully qualified. This is not release or formal Secure Development acceptance.
