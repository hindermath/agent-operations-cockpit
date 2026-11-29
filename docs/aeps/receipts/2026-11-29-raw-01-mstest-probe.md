# AEPS-Receipt · RAW-01 Paketprobe / RAW-01 package probe

**Ergebnis / Outcome:** Keine neue AEPS-Evidence / No new AEPS evidence

**Basis / Base:** `288572ba2a18569ffb11b87846a026a8c414b136`

DE: Die [T004-Paketprobe](../../security/supply-chain-evidence.md) ist nach
erfolgreichem Restore, Build und NuGet-Audit vor der Testerkennung
abgebrochen. Das bestehende Gate hat verhindert, dass der Prüfkandidat ohne
Testnachweis übernommen wird. Der Befund bindet nur diese Paketkombination
auf diesem macOS-Runner; er rechtfertigt keine allgemeine Aussage über
MSTest oder ein AEPS-Preset. Keine neue Finding-ID, kein Handoff und keine
Promotion.

EN: The T004 package probe stopped before discovering tests despite passing
restore, build, and NuGet audit. The existing gate prevented adopting a
candidate without test evidence. This finding covers only this package
combination on this macOS runner; it supports no general claim about
MSTest or an AEPS preset. No new finding ID, handoff, or promotion.

## Lokale Nachprüfung / Local follow-up

DE: Mit dem NuGet-Cache außerhalb des Testprojekts wählte MSBuild den
richtigen Adapter. Bei unveränderten Paketversionen bestanden der
Positivtest und der erwartete Assertionsfehler. Die AOC-Beobachtung
gehört zum [T004-Nachweis](../../security/supply-chain-evidence.md).
Sie ist kein projektübergreifender Nachweis und führt zu keinem neuen
Preset-Kandidaten.

EN: With the NuGet cache outside the test project, MSBuild selected the
correct adapter. With the same package versions, the positive test and
the expected assertion failure passed the verification criteria. This
AOC observation belongs to the T004 record. It is not cross-project
evidence and does not create a preset candidate.
