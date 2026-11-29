# RAW-01 · Software-Lieferkette / Software supply chain

## T004 · Erfolgreiche Wiederholungsprobe / Successful repeat probe

**Datum / Date:** 2026-11-29 · **Ergebnis / Outcome:** bestanden / passed

**Basis / Base:** `288572ba2a18569ffb11b87846a026a8c414b136`

DE: Die Diagnose des Erstlaufs zeigte: MSBuild wählte über
`CandidateAssemblyFiles` den .NET-Framework-Adapter (`net462`), obwohl
der Paketverweis auf die moderne Variante (`net9.0`) zeigte. Der
NuGet-Cache lag unterhalb des Projektordners und wurde von der
Dateisuche des SDK erfasst. Im erneuten Versuch lagen Projekt und Cache
in getrennten Nachbarordnern. Projektdatei, Testcode, NuGet-Konfiguration,
Paketversionen und Lockdatei blieben byte-identisch. Der Bytevergleich
der ausgegebenen Adapter-DLLs bestätigte die moderne Paketvariante.

EN: In the initial run, MSBuild resolved the .NET Framework adapter
(`net462`) through CandidateAssemblyFiles despite the package hint naming
the modern .NET asset (`net9.0`). The NuGet cache was inside the project
directory and became part of the SDK's default file scan. The repeat run
placed the project and cache in sibling directories. Project, test source,
NuGet configuration, package versions, and lock file were byte-identical.
The output adapter DLLs matched the modern package assets byte for byte.

| Prüfung / Check | Wiederholungsprobe / Repeat result |
| --- | --- |
| Umgebung / Environment | macOS arm64, SDK `11.0.100`, `net11.0`, C# 15, `MSTest.Sdk` 4.5.3, MTP 2.5.3; keine Runner- oder Paketänderung / no runner or package changes. |
| Auflösung, Restore und Build / Resolution, restore, and build | Stabile direkte und transitive Versionen wie unten; normaler und gesperrter Restore sowie Release-Build jeweils Exit 0. Build ohne Warnungen oder Fehler. / Same stable direct and transitive versions as below; normal and locked restores and Release build returned 0. Build had no warnings or errors. |
| NuGet-Audit / NuGet audit | In direkten und transitiven Projektpaketen keine bekannten Schwachstellen gemeldet. Der separate Abgleich von `MSTest.Sdk` in Basis und Update des offiziellen NuGet-Advisory-Index meldete ebenfalls keine Befunde. / No known vulnerabilities reported in direct or transitive project packages. The separate MSTest.Sdk lookup across both official NuGet advisory pages also found no entries. |
| Positiv / Positive | Exit 0; 1 erkannt, 1 bestanden. Der Test prüfte die laufende .NET-Version. / Exit 0; one test discovered and passed. It checked the running .NET version. |
| Negativ / Negative | Exit 2; 1 erkannt, 1 gezielt fehlgeschlagen; Meldung `RAW01 intentional failed assertion`. Kein Absturz oder Fehler bei der Testerkennung. / Exit 2; one test discovered and failed as intended, with the named assertion message. No crash or discovery failure. |
| SBOM | Die temporäre Probe wird nicht verteilt. Für verteilbare Produktartefakte bleibt eine SBOM verpflichtend. / The temporary probe is not distributed. Distributable product artefacts still require an SBOM. |

### Wiederholung / Reproduction

DE: Die Paket- und Auditquelle auf NuGet.org begrenzen, das
Extension-Profil `None` beibehalten und `NUGET_PACKAGES` auf einen
Nachbarordner außerhalb des Projektverzeichnisses setzen. Nach Restore
einschließlich `--locked-mode` und Release-Build den Runner nur für den
jeweiligen Testaufruf wählen. Der Test prüft zuerst die Hauptversion 11 der
Runtime und schlägt nur für den Wert `1` über die markierte Assertion fehl.

EN: Limit package and audit sources to NuGet.org, retain extensions profile
None, and place NUGET_PACKAGES in a sibling directory outside the project.
After restore (including locked mode) and Release build, select the runner
only for each invocation. The test checks runtime major version 11 first and
uses the marked failing assertion only for value 1.

```bash
DOTNET_TEST_RUNNER=Microsoft.Testing.Platform AOC_MSTEST_PROBE_FAIL=0 \
  dotnet test --project Probe.csproj --configuration Release --no-build
DOTNET_TEST_RUNNER=Microsoft.Testing.Platform AOC_MSTEST_PROBE_FAIL=1 \
  dotnet test --project Probe.csproj --configuration Release --no-build
```

SHA-256 der Laufprotokolle / SHA-256 of the run logs:

- Positiv / positive: `e2328ea65bb7366ad956bef31ad4af76d906f9ee87b51fabeb3a109a129bcad8`
- Negativ / negative: `43e4af3379101dc7bf1fb9041ad989a64a75739256d0d1863cb1d4f5c75d3b81`

DE: T004 ist für die isolierte Paketprüfung bestanden. Kein Paket und
kein Projektgerüst wurde ins Repository übernommen. Die native
Produktabnahme auf macOS, Linux und Windows bleibt T030 vorbehalten.

EN: T004 is passed for the isolated package check. No package or product
scaffold was added to the repository. Native product acceptance on macOS,
Linux and Windows is still part of T030.

## Historischer Erstlauf / Historical initial probe

**Stand / Status:** 2026-11-29 · **Ergebnis / Outcome:** blockiert / blocked

**Basis / Base:** `288572ba2a18569ffb11b87846a026a8c414b136`

DE: Die Probe lief außerhalb des Repositorys auf macOS arm64 mit .NET SDK
11.0.100. Das temporäre Projekt verwendete `net11.0`, C# 15.0,
`MSTest.Sdk/4.5.3` und `TestingExtensionsProfile=None`. Paket- und
Audit-Quelle war ausschließlich der offizielle NuGet.org-Dienst. Die
Variable `DOTNET_TEST_RUNNER` wählte MTP nur für diesen Testprozess;
die MTP-Telemetrie war deaktiviert.

EN: The probe ran outside the repository on macOS arm64 with .NET SDK
11.0.100. The temporary project used net11.0, C# 15.0, MSTest.Sdk 4.5.3, and
the None testing extensions profile. The official NuGet.org service was the
only package and audit source. DOTNET_TEST_RUNNER selected MTP only for this
test process; MTP telemetry was disabled.

| Prüfung / Check | Ergebnis / Result |
| --- | --- |
| Auflösung und Restore / Resolution and restore | Restore und Wiederholung im Locked Mode: Exit 0. Alle aufgelösten Versionen sind stabil. / Restore and locked-mode repeat: exit 0. All resolved versions are stable. |
| Build | Release: Exit 0, keine Warnungen oder Fehler. `TargetFramework=net11.0`, `LangVersion=15.0`. / Release: exit 0, no warnings or errors. |
| Schwachstellenprüfung / Vulnerability audit | Restore mit `NuGetAuditMode=all`, Schwelle `low`; `dotnet package list --vulnerable --include-transitive`: Exit 0, keine bekannten Befunde im Projekt-Paketgraphen. Der MSBuild-SDK-Import steht nicht in diesem Graphen. / Restore audited the full graph at low severity or higher; NuGet reported no known issues in the resolved project graph. The MSBuild SDK import is outside this graph. |
| Positiver MTP-Test / Positive MTP test | Exit 134, null Tests ausgeführt. `TestSourceHost.SetupHost()` im Adapter bricht mit `MissingMethodException` für `System.AppDomainSetup.set_ApplicationBase(System.String)` ab. / Exit 134, zero tests ran; the runner aborted during adapter initialisation. |
| Absichtlich fehlschlagender Test / Intentional assertion failure | Nicht ausgeführt, weil der positive Lauf vor der Testerkennung abbrach. Der Exit 134 belegt keine fehlgeschlagene Assertion. / Not run because the positive case stopped before test discovery. Exit 134 is not assertion-failure evidence. |
| Software-Stückliste (SBOM) / Software bill of materials | Für die temporäre, nicht veröffentlichte Probe nicht anwendbar. Bei verteilbaren RAW-01-Artefakten gilt die SBOM-Pflicht. / Not applicable to the temporary, unpublished probe. The SBOM requirement applies to distributable RAW-01 artefacts. |

### Aufgelöste Pakete / Resolved packages

- SDK-Import / SDK import: `MSTest.Sdk 4.5.3`.
- Direkt / Direct: `MSTest.TestAdapter 4.5.3`, `MSTest.TestFramework 4.5.3`.
- Transitiv / Transitive: `MSTest.Analyzers 4.5.3`, `Microsoft.ApplicationInsights 2.23.0`,
  `Microsoft.Testing.Extensions.Telemetry 2.5.3`, `Microsoft.Testing.Extensions.TrxReport.Abstractions 2.5.3`,
  `Microsoft.Testing.Platform 2.5.3`, `Microsoft.Testing.Platform.MSBuild 2.5.3`,
  `Microsoft.TestPlatform.ObjectModel 18.10.2`.
- SHA-256 der temporären Lockdatei / Temporary lock file SHA-256:
  `508e06dc49aa4f626c97da1494104571c21b6e3fe3fd13e085b889dd085f2db0`.

### Bewertung zum Erstlauf / Initial assessment

DE: Dieser Lauf belegte keine funktionsfähige Testausführung und gab
keine Paketübernahme frei. Die Wiederholungsprobe oben ersetzt diese
Bewertung, nicht die Aufzeichnung des Fehlers.

EN: This run did not prove working test execution or approve adopting
packages. The repeat probe above supersedes this assessment, not the
record of what failed.

[Microsoft · MSTest SDK](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-mstest-sdk) ·
[Microsoft · NuGet Audit](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages)

## T029 · Anwendbarkeit für die lokale Implementierung / Local implementation applicability

DE: Die Implementierung fügt keine Paketabhängigkeit zum T004/T005-Graphen
hinzu. Das Testpaket ist keine Produktlaufzeitabhängigkeit.
Eine Software-Stückliste (SBOM) bleibt vor Veröffentlichung eines
distributierbaren Artefakts erforderlich; lokal entsteht kein Release.
VEX bewertet dann, ob ein gemeldeter Paketbefund das Artefakt betrifft.
SLSA und Build-Provenance sind für eine verteilbare, reproduzierbare Lieferung
neu zu bewerten.

EN: Implementation adds no dependency to the T004/T005 graph. Test
packages are not product runtime dependencies. A software bill of
materials remains required before distributing a release artefact; no
release is made here. A VEX statement would assess the impact of a reported
dependency finding on that artefact. Reassess SLSA and build provenance
before a distributable, reproducible delivery.

DE: Kein AI-SBOM für KI als reines Entwicklungswerkzeug. ASVS betrifft keine
Oberfläche dieses lokalen Produkts; Zero Trust und BSI C3A/C5 finden keine
Cloud- oder Netzschnittstelle vor. SAMM misst Organisationen, OpenSSF
Scorecard das Repository: hier keine organisationsweite Aussage und keine
neue Scorecard-Prüfung. Die [Prüfmatrix](../../specs/005-reference-agentic-workspace/verification.md)
nennt jeweils Wiedervorlage und Rollen.

EN: No AI-SBOM for AI used only as development tooling. No ASVS surface exists
in this local product, and no cloud or network interface triggers Zero Trust
or BSI C3A/C5. SAMM measures organisational maturity and OpenSSF Scorecard
addresses the repository: no organisation-wide claim or new Scorecard run
here. The verification record lists review triggers and roles.
