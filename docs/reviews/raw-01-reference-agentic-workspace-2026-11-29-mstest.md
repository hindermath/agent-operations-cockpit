# RAW-01 · Einzelreview zur MSTest-Umstellung / Single review for the MSTest change

**Ergebnis / Outcome:** `Ready` · **Datum / Date:** 2026-11-29
**Review-ID:** `163ae0b2-cee3-4d68-9377-5173a97f3ae3`

## Prüfbasis / Review basis

DE: Ein aktiver RAW-01-Intake wurde vollständig geprüft. MSTest ersetzt die
frühere Framework-Wahl; Microsoft Testing Platform v2 bleibt der Test-Runner.
Dieses Review löst `c062d94c-272b-4beb-ad67-4fe81279b73d` ab. Es bewertet Anforderungen,
keine Produktimplementierung.

EN: The review covers one active RAW-01 intake in full. MSTest replaces the
previous framework choice; Microsoft Testing Platform v2 remains the runner.
This review supersedes `c062d94c-272b-4beb-ad67-4fe81279b73d`. It assesses requirements,
not product implementation.

- [Intake / Intake](../../requirements/intakes/active/Lastenheft_RAW-01-Reference-Agentic-Workspace.md) · SHA-256 `027f226cf7fb63f3ac5fcc2f089ada4339452274932f270854c3d7e904098554`.
- [Entscheidung / Decision](../decisions/iad103-mstest-receipt.md) · [Authoring Receipt](../../specs/intake-authoring-receipts/RAW-01-Reference-Agentic-Workspace.json) `d83feae6-407a-4a21-bd09-6d943ba9cf30`.
- [Review-Auftrag / Review request](../../specs/intake-review-requests/raw-01-reference-agentic-workspace-2026-11-29-mstest.json) · [Maschinenlesbares Ergebnis / Machine-readable result](../../specs/intake-review-results/raw-01-reference-agentic-workspace-2026-11-29-mstest.json).

## Abdeckung / Coverage

| Prüfbereich / Area | Ergebnis / Result |
| --- | --- |
| Identität, Publikum und Begriffe / Identity, audience, terms | Zielgruppe und Git-/Terminal-Grundlagen sind benannt. Discovery, Snapshot, MSTest und Runner sind beim ersten Auftreten erklärt. / Audience and assumed Git and terminal basics are stated. Discovery, snapshots, MSTest and the runner are explained on first use. |
| Ziel, Umfang und Abgrenzung / Goal, scope, limits | Lesender Workspace-Snapshot; keine Befehle, Inhalte von Arbeitsdateien, Zugangsdaten, UI oder Hardware. / Read-only workspace snapshot; no command execution, working-file contents, credentials, UI or hardware. |
| Anforderungen und Entscheidungen / Requirements and decisions | IAD101, IAD102 und DEC-T02 bleiben unverändert. IAD103 und AC-006 verlangen MSTest, MTP v2, stabile Pakete und native Testausführung auf drei Plattformen. / IAD101, IAD102 and DEC-T02 are unchanged. IAD103 and AC-006 require MSTest, MTP v2, stable packages and native tests on three platforms. |
| Akzeptanz und Nachweise / Acceptance and evidence | AC-001–009 bleiben einzeln prüfbar. Positive und negative Testfälle belegen das Nur-Lese-Verhalten, Fehler und Ausgabe. AC-009 verlangt Paketnachweise vor Übernahme. / AC-001–009 remain individually testable. Positive and negative cases verify read-only behaviour, errors and output. AC-009 requires package evidence before adoption. |
| Übergaben und Autorität / Handoffs and authority | RAW-01 bleibt der Root; der Übergang zu RAW-03 vor RAW-02 bleibt bestehen. Die Prompts verlangen eine eigene Freigabe. / RAW-01 remains the root; RAW-03 still precedes RAW-02. The prompts require separate approval. |
| Sicherheit und Datenschutz / Security and privacy | Freigaben begrenzen Lesezugriffe. Das Lastenheft verbietet Secrets und unnötige private Daten in der Ausgabe; es enthält keine solchen Daten. / Explicit authority confines reads. The intake forbids secrets and unnecessary private data in output and contains none. |
| Zugänglichkeit und Plattform / Accessibility and platform | Deutsch zuerst, Englisch danach; Zustände, Grenzen und Abhängigkeiten stehen im Text. B2, anwendbare WCAG-2.2-AA-Kriterien und drei native Plattformen bleiben Pflicht. / German first, English second; states, limits and dependencies are described in text. B2, applicable WCAG 2.2 AA criteria and three native platforms remain mandatory. |

## Befunde und nächster Schritt / Findings and next step

DE: Keine Findings, offenen Fragen oder akzeptierten Risiken. `Ready`
bestätigt die geprüften Anforderungen. Die formale Freigabe der AOC-
Konstitutionsänderung und die isolierte Produkt-Paketprüfung bleiben offen.
Kein Scaffold, keine Implementierungs- oder Lieferfreigabe aus diesem Review.

EN: No findings, open questions or accepted risks. `Ready` confirms the
reviewed requirements. Formal approval of the AOC constitution amendment and
the isolated product package check are still pending. This review authorises
no scaffold, implementation or delivery.
