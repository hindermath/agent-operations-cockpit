# Agent Operations Cockpit – Permissions and input errors

[Deutsch](lernweg.md) · [Project overview](../README.en.md)

The cockpit can take a snapshot of an approved workspace. Use an empty request to check how the command handles a missing description. `{}` is an empty object in the JSON text format.

## Where to start

Open your local copy of `agent-operations-cockpit`. Run `git rev-parse --show-toplevel` and open the
printed directory in your terminal. It contains `src/AgentOperationsCockpit.Cli/Program.cs`.

Use `dotnet --version` to check for the .NET development kit (SDK) 11. The first run may download packages and create local build files.

## Try it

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

## Check the result

The error output contains `INVALID_REQUEST` and the exit code is `2`. Without a description of allowed directories and items to check, no snapshot is produced. This request contains no real paths.

If the error code is missing, check that the build finished and that you passed the braces as text. Keep personal directories out of the request.

## Explain your observation

What does support need? Give the shape of the test input, the error code and the exit code. For a valid case, follow the guide with purpose-built test data.

[Read the source for this exercise](../src/AgentOperationsCockpit.Cli/Program.cs) · [Test setup and both output formats](../specs/005-reference-agentic-workspace/quickstart.md)
