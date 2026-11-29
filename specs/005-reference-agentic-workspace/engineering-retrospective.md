# Zwischenbericht RAW-01 / RAW-01 interim engineering retrospective

**Stand / Date:** 2026-11-29 · **Git-Basis / Git base:** `288572b`.
**Status:** Lokal implementiert, Abnahme offen. / Implemented locally,
acceptance pending. Manueller Spec-Kit-Implement-Lauf, kein Autonomous-Run.

## 1. Output / Outcome

DE: Die neue `aoc snapshot`-CLI liest autorisierte Git- und
Werkzeugmetadaten. Ihr plattformneutraler Kern erzeugt ein typisiertes
Modell. Die CLI liefert kanonisches UTF-8-JSON oder DE/EN-Text und
getrennte, strukturierte Fehler. Unter macOS bestanden der gesperrte
Restore, der Release-Build ohne Warnungen und alle 33 MTP-Tests.

EN: The new `aoc snapshot` CLI reads authorised Git and tool metadata.
Its platform-neutral core creates a typed model. The CLI produces
canonical UTF-8 JSON or bilingual text and separate structured errors.
Locked restore, warning-free Release build and all 33 MTP tests passed
on macOS.

## 2. Findings / Findings

DE: Gleich aussehende Zeit- und Größenwerte reichen nicht für `Clean`.
Ein unlesbares Git-Objekt darf belegte Branch- und HEAD-Werte nicht
verwerfen. Die native Linux-/Windows-Matrix und Nutzung mit
Assistenztechnik sind noch nicht nachgewiesen.

EN: Matching times and sizes cannot establish Clean. An unreadable
Git object must not discard verified branch and HEAD values. Native
Linux, Windows and assistive-technology tests are not yet evidenced.

## 3. Bestätigte Regeln / Confirmed rules

DE: Die Trennung zwischen Wurzelfreigabe, Zugriff und Ausgabe ist im
Positiv- und Negativtest wirksam. Kein Git- oder Werkzeugprozess ist
für Discovery erforderlich. Ein fehlender Beleg ist weder ein
erfundener Fakt noch eine Abnahme.

EN: Positive and negative tests confirm the separation of grants,
access and output. Discovery needs no Git or tool process. Missing
evidence is neither an invented fact nor acceptance.

## 4. Interventionen / Interventions

DE: Beim Sichtungslauf wurde ein Negativtest für beschädigte Git-Objekte
ergänzt; der Adapter erhält danach die belegten Fakten. Die bestehenden
Produktjobs erkennen die Solution nun explizit und verwenden MTP. Keine
neue Produktentscheidung, kein Start eines Folgefeatures.

EN: Review added a corrupt Git object test; the reader now retains
verified facts in that case. Existing product jobs now explicitly discover
the solution and use MTP. No new product decision or subsequent feature.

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

- [Prüfnachweis / Verification](verification.md),
  [Quickstart](quickstart.md), [Documentation Impact: UpdateRequired](contracts/documentation-impact.json).
- Lokaler Netto-Bestand / Local source inventory: `src` 1.903 Zeilen,
  `tests` 1.010 Zeilen (einschließlich Projekt- und Paketmetadaten, ohne
  generierte Builds). Das ist keine Git-Lieferstatistik. / Source and test
  counts include project and package metadata, not generated builds. Not
  delivery volume.
- T001–T027, T029, T031 lokal erledigt / complete locally.
  T028, T030, T032 offen / pending; T033 separat erst nach Merge und
  Archivierungsfreigabe / after merge and separate authority only.
- Keine neuen Commits, kein PR, kein Merge und kein veröffentlichtes
  Completion-Receipt. / No new commits, PR, merge or published
  completion receipt.
