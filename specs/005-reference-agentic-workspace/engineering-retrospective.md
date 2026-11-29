# RAW-01 · Technischer Abschluss / Technical closeout

**Stand / Date:** 2026-11-29 · **Git-Basis / Git base:** `288572b`.
**Status:** T001–T032 technisch abgenommen, Git-Lieferung separat /
T001–T032 technically verified; Git delivery is separate.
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
- T001–T032 belegt / evidenced; T033 bleibt offen / remains open.
- [PR #82](https://github.com/hindermath/agent-operations-cockpit/pull/82):
  der PR zeigt die abschließenden Pflichtchecks und den tatsächlichen
  Merge-Status. / The PR contains final required checks and actual merge status.
