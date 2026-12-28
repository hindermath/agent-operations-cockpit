# Agent Operations Cockpit

[Deutsche Einführung](README.md) · [First exercise in English](docs/lernweg.en.md)

The cockpit can take a snapshot of an approved workspace. Use an empty request to check how the command handles a missing description. `{}` is an empty object in the JSON text format.

## Permissions and input errors

1. Open a local copy of `agent-operations-cockpit` in a terminal.
2. Follow the [exercise and troubleshooting steps](docs/lernweg.en.md).
3. Compare your observation with the [source](./src/AgentOperationsCockpit.Cli/Program.cs).

The error output contains `INVALID_REQUEST` and the exit code is `2`. Without a description of allowed directories and items to check, no snapshot is produced. This request contains no real paths.

## Take the next step

What does support need? Give the shape of the test input, the error code and the exit code. For a valid case, follow the guide with purpose-built test data.

- [Test setup and both output formats](./specs/005-reference-agentic-workspace/quickstart.md)
- [Project reference and maintenance history (German and English)](README.md)
