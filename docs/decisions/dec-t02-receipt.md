# Freigabenachweis DEC-T02 · RAW-01 / DEC-T02 decision receipt

**Datum / Date** 2026-11-29 · **Status** Freigegeben / Approved · **Dokumentationsauswirkung / Documentation impact** `UpdateRequired`

DE: Der Produktverantwortliche hat den im RAW-01-Plan vorgeschlagenen Zuschnitt im Projektchat ausdrücklich freigegeben. Die Produkt-Solution `AgentOperationsCockpit.slnx` umfasst die folgenden drei Projekte.

EN: The product owner explicitly approved the layout proposed in the RAW-01 plan in the project chat. The product solution `AgentOperationsCockpit.slnx` contains the following three projects.

| Projekt / Project | Verantwortung / Responsibility |
| --- | --- |
| `src/AgentOperationsCockpit.Core/` | Plattformneutraler Fachkern und Schnittstellen für begrenzte Lesezugriffe. / Platform-neutral domain logic and interfaces for confined reads. |
| `src/AgentOperationsCockpit.Cli/` | Plattformadapter, Konsolenanwendung und Ausgabe. Referenziert Core. / Platform adapters, console application and output. References Core. |
| `tests/AgentOperationsCockpit.Tests/` | Vertrags-, Funktions- und Plattformtests. Darf Core und CLI referenzieren. / Contract, functional and platform tests. May reference Core and CLI. |

DE: Die Maintenance-TUI behält ihre eigene Solution und ihren eigenen Testlauf. Die Freigabe erfüllt die Voraussetzung T002 vor dem ersten Scaffold. Die Umsetzung braucht einen eigenen Auftrag.

EN: The Maintenance TUI keeps its own solution and test run. This approval satisfies T002 before the first scaffold. Implementation requires separate authorisation. [Entscheidungsregister / Decision register](open-decisions.md) · [RAW-01-Plan / RAW-01 plan](../../specs/005-reference-agentic-workspace/plan.md) · [Aufgabenliste / Task list](../../specs/005-reference-agentic-workspace/tasks.md)
