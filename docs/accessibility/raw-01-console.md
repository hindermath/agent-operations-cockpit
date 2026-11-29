# RAW-01 Konsolenausgabe / RAW-01 console output

**Bewertung / Assessment:** T028 bestanden für den geprüften Konsolenfall /
T028 passed for the tested console case.

DE: Am 29.11.2026 bestätigte Thorsten den manuellen Test in Terminal.app
mit VoiceOver unter macOS und `pwsh`. Die Ausgabe ließ sich bis zum
separat im Beispielskript ausgegebenen `Exit-Code: 0` vorlesen.
`Named` (Zustand) und `Detached` (Name) waren getrennt verständlich;
die deutsche und englische Fehlermeldung ebenfalls.

EN: On 2026-11-29, Thorsten confirmed the manual test in macOS Terminal.app
with VoiceOver and `pwsh`. The output was readable through the separate
`Exit-Code: 0` line emitted by the example script. `Named` (state)
and `Detached` (name) were clearly distinguishable; the German and
English diagnostics were also understandable.

| Kriterium / Criterion | Beispiel und Befund / Example and result |
| --- | --- |
| 1.3.2 Sinnvolle Reihenfolge / Meaningful Sequence | Version, Quelle und Startzeit stehen vor den Beobachtungen. Fehler folgen mit Kennung und Meldung. Der MTP-Texttest prüft Fakten und Sprachreihenfolge. / Version, source and start time precede observations. Errors then include code and message. The MTP text test checks facts and language order. |
| 1.4.1 Farbe / Use of Color | `Named` und Name `Detached` stehen auf eigenen Zeilen. `Unknown` ist ausgeschrieben. Kein ANSI-Farbcode im Test. / State Named and name Detached occupy separate lines. Unknown is written out. The tested output has no ANSI colour escape. |
| 2.1.1 Tastatur / Keyboard | Eingabe und Formatwahl erfolgen über die Kommandozeile. Kein grafischer Dialog oder Mausbedarf. / Input and format are selected on the command line. No graphical dialog or mouse requirement. |
| 3.1.2 Sprache von Teilen / Language of Parts | DE und EN waren im VoiceOver-Test verständlich. Ein einfacher Konsolenstrom liefert keine programmatische Sprachauszeichnung wie HTML. Der Hörtest belegt Verständlichkeit, nicht automatische Stimmumschaltung. / German and English were understandable in VoiceOver. Plain console streams have no programmatic language markup like HTML. The listening test shows comprehensibility, not automatic voice switching. |

DE: Kurze Hauptsätze und feste Statuswerte erleichtern die Orientierung.
Basis ist [WCAG 2.2](https://www.w3.org/TR/WCAG22/), soweit auf die
Konsolenausgabe anwendbar. Der Nachweis gilt für den genannten Aufbau,
nicht für alle Terminals, Sprachausgaben oder WCAG-Kriterien.

EN: Short sentences and stable status words support orientation. The baseline
is [WCAG 2.2](https://www.w3.org/TR/WCAG22/) where applicable to console text.
The evidence applies to the named setup rather than to every terminal,
speech engine or WCAG criterion.

[Prüfergebnisse / Verification](../../specs/005-reference-agentic-workspace/verification.md)
