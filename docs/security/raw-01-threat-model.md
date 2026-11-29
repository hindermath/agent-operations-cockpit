# RAW-01 Bedrohungsmodell / RAW-01 threat model

DE: Die Vertrauensgrenze liegt zwischen privaten Eingaben, erlaubten lokalen Metadaten und veröffentlichbaren Fakten. Ein lokal manipulierbarer Workspace ist keine Vertrauensquelle für Rechte. Die RAW-01-Maintainer verantworten den Leseadapter; die Produkt-Owner prüfen die fachliche Freigabe. Syntax, Belege und Autorität sind getrennt.

EN: The trust boundary separates private input, permitted local metadata and publishable facts. An editable local workspace is not a source of authority. RAW-01 maintainers own the read adapter; product owners review domain approval. Syntax, evidence and authority are separate.

| STRIDE | Schutz und Prüffall / Protection and verification |
| --- | --- |
| Spoofing | Kennungen sind Behauptungen des Aufrufers, keine Zugangsdaten. Konfliktgruppen vor Erfassung ablehnen. / IDs are caller assertions, not credentials. Reject conflicts before capture. |
| Tampering | Zielwechsel und Verweise prüfen; Git-Beobachtungen bei erkennbarem HEAD-Wechsel verwerfen. / Check target changes and references; discard Git facts on a detected HEAD change. |
| Repudiation | Ausgabe bindet Quelle, Node und Startzeit; kein Anspruch auf unveränderlichen Audit-Log. / Bind source, node and start time; no claim of an immutable audit log. |
| Information disclosure | Keine Arbeitsdateiinhalte, Rohpfade oder Ausnahme-Texte ausgeben. Markertests prüfen beide Kanäle. / Do not expose working-file contents, raw paths or exception text. Marker tests check both streams. |
| Denial of service | Metadaten und Verzeichnisauflistung begrenzen. Spezialdateien und unvollständige Belege ablehnen. / Bound metadata and directory listing. Reject special files and incomplete evidence. |
| Elevation of privilege | Dateisystemrechte gelten zusätzlich; kein Verweis erweitert die Wurzel. / OS permissions still apply; references do not extend root authority. |

DE: Vertraulichkeit beruht auf Datenminimierung und zugriffsgebundenen Handles. Integrität beruht auf eindeutigem Bezug, validierter Ausgabe und ehrlichem Unbekannt-Zustand. Für Verfügbarkeit dürfen fehlerhafte Einzelquellen andere Beobachtungen nicht verwerfen. CAPEC-126 (Pfade wechseln oder verlassen) und CAPEC-27 (Wechsel zwischen Prüfung und Nutzung) begründen defensive Tests für ungültige, verknüpfte und ausgewechselte Ziele.

EN: Confidentiality uses minimisation and access-bound handles. Integrity uses clear attribution, validated output and an honest unknown state. For availability, individual source failures must not discard other observations. CAPEC-126 (path traversal) and CAPEC-27 (time of check versus time of use) motivate defensive tests for invalid, linked and replaced targets.
