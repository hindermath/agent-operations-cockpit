# RAW-01 · Native Abnahme / Native acceptance

**Datum / Date:** 2026-11-29 · **PR:** [#82](https://github.com/hindermath/agent-operations-cockpit/pull/82).
**Geprüfte Revision / Tested revision:** `c8555344b11999f03386166389a8d3328b184d62`.

DE: Die [Produktmatrix](https://github.com/hindermath/agent-operations-cockpit/actions/runs/46289728378)
hat die PR-Revision direkt ausgecheckt. Alle drei Jobs führten gesperrten Restore,
Release-Build und MSTest 4.5.3 über Microsoft Testing Platform 2.5.3 aus,
jeweils mit .NET SDK 11.0.100. Alle drei Befehle lieferten auf jedem nativen
Runner Exit 0. / EN: The product matrix checked out the PR revision directly.
Each native runner used .NET SDK 11.0.100, locked restore, a Release build and
MSTest 4.5.3 on Microsoft Testing Platform 2.5.3. Each command returned 0.

```text
dotnet restore AgentOperationsCockpit.slnx --locked-mode
dotnet build AgentOperationsCockpit.slnx --no-restore --configuration Release
dotnet test --solution AgentOperationsCockpit.slnx --no-build --configuration Release
```

| Nativer Job / Native job | Betriebssystem / Operating system | Tests | Native Öffnungsversuche / Native open attempts | Metadatenlesevorgänge / Metadata reads |
| --- | --- | ---: | ---: | ---: |
| [macos-latest](https://github.com/hindermath/agent-operations-cockpit/actions/runs/46289728378/job/141430355090) | macOS 26.7.2 ARM64 | 34/34 | 301 | 18 |
| [ubuntu-latest](https://github.com/hindermath/agent-operations-cockpit/actions/runs/46289728378/job/141430355207) | Ubuntu 26.04.1 LTS X64 | 34/34 | 406 | 18 |
| [windows-latest](https://github.com/hindermath/agent-operations-cockpit/actions/runs/46289728378/job/141430355235) | Windows 10.0.26100 X64 | 34/34 | 1180 | 18 |

DE: Auf jedem Runner waren Schreiböffnungsversuche und Bytezugriffe auf
das abgewiesene Ziel jeweils 0; kein Testwerkzeug wurde gestartet, und der
Fixture-Hash blieb vor und nach der Erfassung unverändert.
Die Zähler erfassen die nativen Öffnungspfade der Produktadapter. Ein separater
Test prüft die kompilierten .NET-I/O-Referenzen und nativen Importe gegen den
geprüften Umfang. Das ist keine systemweite Prozess- oder Dateisystemüberwachung.
Die höheren Windows-Zahlen entstehen bei segmentweiser Pfadprüfung.

EN: Each runner recorded zero writable open attempts, zero byte reads from
the denied target and no tool launch. The fixture digest was unchanged
across capture. Instrumentation covers the product adapters' native open
paths. A separate test checks compiled managed I/O references and native
imports against the reviewed surface. This is not system-wide tracing.
Windows makes more opens because it checks path components separately.

- Identische kanonische Nutzlast / Identical canonical payload SHA-256:
  `f92e7f8534cc3139891292fd26e704d341400af08ada01a9597cee2a09f9f784`.
- [DEC-T02](../../../docs/decisions/dec-t02-receipt.md) (LF) SHA-256:
  `d42dac8cf82b317927e4c2e3c487915700283fcd434d55028f84ac28ad7705f5`.
  DE: Der rohe Windows-Hash
  `1b34b5e137c17b25e6083bf0e7a29866e15fdb4565342e1ea9e72fb6e7669067`
  wurde durch Umrechnung desselben Git-Blobs auf CRLF reproduziert. Der
  Produktjob protokolliert fortan den LF-normalisierten Hash; die Entscheidung
  bleibt unverändert. / EN: Reproduced the raw Windows hash by converting
  the same Git blob to CRLF. The product job now records the LF-normalised
  hash; the decision did not change.
- Fixture SHA-256 vor und nach / before and after, jeweils identisch /
  identical within each run:
  macOS `e27f91b2a55e02df470c70ca5ae4366b0599fe16eb0e99668b35b4ca6d27f638`,
  Linux `e9df96fab3935151929c98d1824f34af1ac0b4d8898972b0192aa525f7cf9d6d`,
  Windows `2c8b56dc93ba05c0f49d53e89598f1992ef84dcd083c12fd49aacaaaeee00286`.

DE: Der Bericht belegt T030 für die geprüfte Produktrevision. Er ersetzt
keine Pflichtchecks der endgültigen PR-Revision und keine Lieferfreigabe.
/ EN: This report covers T030 for the tested product revision. It does not
replace required checks on the final PR revision or release authority.
