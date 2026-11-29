# RAW-01 · Technischer Abschluss / Technical closeout

**Stand / Date:** 2026-11-29 · **Git-Basis / Git base:** `288572b`.
**Status:** T001–T033 abgeschlossen; Implementierung gemergt, Archivierung
und Serienübergang separat / T001–T033 complete; implementation merged,
archival and series transition separate.
Manueller Spec-Kit-Implement-Lauf, kein Autonomous-Run.

## 1. Output / Outcome

DE: Die neue `aoc snapshot`-CLI liest autorisierte Git- und
Werkzeugmetadaten. Ihr plattformneutraler Kern erzeugt ein typisiertes
Modell. Die CLI liefert kanonisches UTF-8-JSON oder DE/EN-Text und
getrennte, strukturierte Fehler. Der gesperrte Restore, Release-Build und
34 MTP-Tests bestanden jeweils auf macOS, Linux und Windows.

EN: The new `aoc snapshot` CLI reads authorised Git and tool metadata.
Its platform-neutral core creates a typed model. The CLI produces
canonical UTF-8 JSON or bilingual text and separate structured errors.
Locked restore, Release build and all 34 MTP tests passed on each of
macOS, Linux and Windows.

## 2. Findings / Findings

DE: Gleich aussehende Zeit- und Größenwerte reichen nicht für `Clean`.
Ein unlesbares Git-Objekt darf belegte Branch- und HEAD-Werte nicht
verwerfen. Der zunächst abweichende Windows-Entscheidungshash ließ sich
reproduzierbar auf CRLF zurückführen. Die Entscheidung blieb unverändert.

EN: Matching times and sizes cannot establish Clean. An unreadable
Git object must not discard verified branch and HEAD values. The initial
Windows decision hash differed due to CRLF; the decision did not change.

## 3. Bestätigte Regeln / Confirmed rules

DE: Die Trennung zwischen Wurzelfreigabe, Zugriff und Ausgabe ist im
Positiv- und Negativtest wirksam. Kein Git- oder Werkzeugprozess ist
für Discovery erforderlich. Ein fehlender Beleg ist weder ein
erfundener Fakt noch eine Abnahme. VoiceOver in Terminal.app machte den
Status, den Branch-Namen und beide Sprachfassungen verständlich.

EN: Positive and negative tests confirm the separation of grants,
access and output. Discovery needs no Git or tool process. Missing
evidence is neither an invented fact nor acceptance. VoiceOver in
Terminal.app made the state, branch name and both languages understandable.

## 4. Interventionen / Interventions

DE: Beim Sichtungslauf wurde ein Negativtest für beschädigte Git-Objekte
ergänzt; der Adapter erhält danach die belegten Fakten. Die bestehenden
Produktjobs erkennen die Solution explizit, prüfen die PR-Revision und
protokollieren native Öffnungen und einen normalisierten Entscheidungshash.
Keine neue Produktentscheidung, kein Folgefeature.

EN: Review added a corrupt Git object test; the reader now retains
verified facts in that case. Existing product jobs explicitly discover
the solution, test the PR revision, and report native opens and a
normalised decision hash. No new product decision or next feature.

## 5. Effizienz / Efficiency

DE: Die Paketentscheidung und der gesperrte Graph wurden übernommen.
Vollständige Testläufe blieben auf geänderte Produktflächen beschränkt.
Eine getrennte native Matrix vermeidet, dass Maintenance-Grün als
Produktnachweis verstanden wird. Aktive Arbeitszeit nicht gemessen.

EN: Reused the approved dependency decision and locked graph. Full test
runs followed changes to the product surface. Separate native jobs keep
maintenance success from being mistaken for product evidence. Active
working time was not measured.

## 6. AEPS-Relevanz / AEPS relevance

DE: Zusätzliche lokale Evidence stärkt die vorhandenen Findings zur
Anwendbarkeit, Reproduzierbarkeit und getrennten A11Y-Abnahme. Kein neues
Preset oder Promotion-Kandidat. / EN: Local evidence extends existing
applicability, reproducibility and accessibility findings. No new preset or
promotion candidate. [AEPS-Receipt](../../docs/aeps/receipts/2026-11-29-raw-01-local-implementation.md).

## Prüfungen, Umfang und Restpunkte / Checks, scope and remaining work

- [Prüfnachweis / Verification](verification.md), [Native Abnahme / Native acceptance](phase-results/native-acceptance.md),
  [Quickstart](quickstart.md), [Documentation Impact: UpdateRequired](contracts/documentation-impact.json).
- Inhaltsrevision / Content revision `c855534` gegenüber / vs. `288572b`:
  46 Dateien / files, +3.905/−40 Zeilen / lines (Code, Tests, Dokumentation
  und Evidence zusammen / code, tests, docs and evidence combined;
  `git diff --shortstat 288572b c855534`). Keine Zeitmessung / No time measurement.
- T001–T033 belegt / evidenced. Der T033-PR ist kein Folgefeature. /
  The T033 PR is not a follow-up feature.
- [PR #82](https://github.com/hindermath/agent-operations-cockpit/pull/82):
  der PR zeigt die abschließenden Pflichtchecks und den tatsächlichen
  Merge-Status. / The PR contains final required checks and actual merge status.

## T033 · Archiv- und Übergabenachweis / Archival and handoff evidence

- [Implementierungsmerge / Implementation merge #82](https://github.com/hindermath/agent-operations-cockpit/pull/82): `396e514f962a1a11a8336b8e3d3eb9ff85786dc1`.
- Skript-Rename / Script rename: `674c9d449f2b459865f02d334edfa26056ff8d96`.
- [Archiviertes Lastenheft / Archived intake](../../requirements/intakes/archive/Lastenheft_RAW-01-Reference-Agentic-Workspace.005-reference-agentic-workspace.md): unveränderte Bytes / unchanged bytes, SHA-256 `027f226cf7fb63f3ac5fcc2f089ada4339452274932f270854c3d7e904098554`.
- [Lifecycle](intake-lifecycle.json) bindet den Archivpfad und die unveränderten historischen Reviews und Receipts. / It binds the archived path and the unchanged historical reviews and receipts.
- [Serienmanifest / Series manifest](../intake-series/aoc-raw-features/manifest.json) und [Receipt](../intake-series-receipts/aoc-raw-features.json): RAW-01 `Completed`, RAW-03 allein `Eligible`. Kein Folgelauf oder Merge der Archivierung. / RAW-01 is Completed and only RAW-03 is Eligible. No follow-up run or archive merge.
- Bash und PowerShell bestätigten Serien-Receipt, aktive Einzelreviews und beide Reihenfolge-Ansichten (`Current`, 0 Schreibzugriffe). Die Startnachweise von RAW-01 bleiben historisch an PR #82 gebunden. / Bash and PowerShell verified the series receipt, active Single reviews and both order views (Current, zero writes). RAW-01's start evidence remains historically bound to PR #82.
- [AEPS-Receipt](../../docs/aeps/receipts/2026-11-29-raw-01-archive.md): keine neue projektübergreifende Evidence / no new cross-project evidence.
