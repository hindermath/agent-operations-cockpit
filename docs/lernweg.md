# Agent Operations Cockpit – Freigaben und Eingabefehler

[English](lernweg.en.md) · [Projektübersicht](../README.md)

Das Cockpit kann für eine freigegebene Arbeitsumgebung eine Momentaufnahme erstellen. Prüfe mit einer leeren Anfrage, wie der Befehl eine fehlende Beschreibung erkennt. `{}` ist ein leeres Objekt im Textformat JSON.

## Wo fange ich an?

Öffne deine lokale Kopie von `agent-operations-cockpit`. Gib `git rev-parse --show-toplevel` ein.
Öffne den angezeigten Ordner im Terminal. Er enthält `src/AgentOperationsCockpit.Cli/Program.cs`.

Prüfe mit `dotnet --version`, ob das .NET-Entwicklungspaket (SDK) 11 verfügbar ist. Der erste Lauf kann Pakete aus dem Internet laden und lokale Build-Dateien erzeugen.

## Ausprobieren

PowerShell 7

```powershell
'{}' | dotnet run --project src/AgentOperationsCockpit.Cli -- snapshot --format text
$LASTEXITCODE
```

Bash

```bash
printf '%s\n' '{}' | dotnet run --project src/AgentOperationsCockpit.Cli -- snapshot --format text
printf '%s\n' "$?"
```

## Ergebnis prüfen

Die Fehlerausgabe enthält `INVALID_REQUEST`. Der Rückgabewert ist `2`. Ohne Angaben zu erlaubten Ordnern und Prüfobjekten entsteht keine Momentaufnahme. Die Anfrage enthält keine echten Verzeichnisse.

Fehlt der Fehlercode, prüfe, ob der Build abgeschlossen wurde und die geschweiften Klammern als Text übergeben wurden. Setze keine privaten Ordner ein.

## Beobachtung erklären

Welche Information braucht der Support? Nenne die Form der Testeingabe, den Fehlercode und den Rückgabewert. Folge für einen gültigen Fall der Anleitung mit eigens angelegten Testdaten.

[Quelle der Übung lesen](../src/AgentOperationsCockpit.Cli/Program.cs) · [Testumgebung und beide Ausgabeformen](../specs/005-reference-agentic-workspace/quickstart.md)
