# Prisma portable RC verification

November 18, 2026. Machine: Astralis. Target: standalone .NET Standard 2.0 library.
The test hosts use .NET 10 and the direct executable MSTest 4.0.2 runner.

## Executed source checks

The first run used the existing canonical Common `1.1.2-rc` dependency before
its planned upgrade. `TestClass_Portable.Test_GenXOP` passed with its complete
original method body, two Subtests, comments, and inline XML expectations intact.
Only unused platform imports and unrelated higher-level tests were omitted.

After the bounded extraction corrections and peer coverage were added, the
developer-facing solution built with zero warnings and zero errors. The
handwritten suite passed 1/1 and the separate Nemesis suite passed 9/9. All four
solution projects were built, including the real late-load fixture. This was
the third build attempt; the second stopped on two generated-test indexer
assertions, corrected without changing their intended identity checks.

The installed dependency check verified 27 packages in
`C:\Users\tgreg\.nuget\packages` against recorded nuget.org provenance, SDK
signed-content hashes, archive hashes, and the extracted files used by the build.
No package store, lock file, alternate feed, or dependency binary was substituted.

## What the peer suite establishes

- Portable-only execution and construction from either lateral direction.
- First platform subscription, replacement, stale-event removal, and feedback protection.
- Creation event arguments, sender, handled state, and all four overloads.
- Temporary identity promotion, enum-type distinction, canonical-node admission,
  and retention of the actual bound objects and lookup targets.
- Rejection of identity, scope, merge, and cross-branch collisions before model mutation.
- Stable `Framework.Model`, early subscribers and nodes, and installation of the
  actual XBoundObject graph rather than an independently rebuilt graph.
- HW unique exact-name discovery, ambiguity, checked overrides and vetoes, and a
  real assembly loaded after Common's cache was already initialized.
- A portable public API without decks, managers, navigation, UI or domain dependencies.

## Extraction delta

The modern HW `OnePageMappableImpl` and its low-level contracts are the baseline.
Public namespaces are consolidated under `IVSoftware.OnePage.Portable`.
Default interface forwarders move to the implementation for .NET Standard 2.0.
Discovery uses Common; enum graph construction uses XBoundObject's existing
`BuildNestedEnum` API. The root stays stable while its configuration is installed.

Bounded corrections fix the incoming platform subscription, release old
subscriptions, move actual bound attributes/nodes during merge, dispatch the
activation event, bind portable-only peers, and reject conflicting admission
before mutation. Acquired lookup scope remains immutable. Automatic discovery
retains HW's unique exact-name selection rather than adding derived-type policy.

## Final dependency and stopping point

Final verification on November 18, 2026 passed against canonical Common
**1.1.2 stable**, including its built-in `ObjCRuntime` exclusion. The package is
installed on Astralis at
`C:\Users\tgreg\.nuget\packages\ivsoftware.portable.common\1.1.2`, with nuget.org
recorded as its source. Offline restore succeeded; provenance, archive hashes,
signed-content hashes and extracted files were verified for all 27 resolved
packages. No source reference, alternate feed or local package was substituted.

All four solution projects built in unsigned Debug with zero warnings and zero
errors. The direct executable MSTest runs passed 1/1 handwritten test and 9/9
Nemesis tests, with no failures or skipped tests. Final BOK is established for
the declared stable dependency graph.

The first direct-runner attempts stopped before test discovery because MSTest
could not enter the original build directories under this session's sandbox.
To keep execution sandboxed, the two complete built output folders were copied
to the writable verification scope. All 529 copied files were checked against
their original SHA256 values; the relative late-load fixture layout was retained.
Both suites then passed from those unchanged built outputs. The file manifest
and test results are under
`D:\Codex\IVSoftware\OnePage\verification\prisma-rc\sandbox-runs\common-1.1.2-final`.
The resolved-package receipt remains in
`verification/results/installed-package-provenance.json`.

The earlier NU1101 restore attempt occurred before Common 1.1.2 was installed.
It is historical evidence of the missing dependency, resolved by installation
of the canonical published package.

The maintained entry point is `verification/run.ps1`. It restores offline,
verifies package contents, builds unsigned Debug with visible warnings, and runs
both direct MSTest applications. It stops on any nonzero result. It does not
package, install, publish, deploy, launch an app, or change Git state. A sandbox
must permit the runner to enter its test output directory; this session used the
verified copies described above rather than broadening test permissions.

Existing component/app migration, Android/iOS builds or execution, and trimming/AOT
validation are outside this increment. Shared portable APIs preserve an iOS path;
this source verification does not establish native runtime compatibility.
## OPID naming follow-up

November 18, 2026. The developer's component contract uses `OPID` and `XOP`.
The remaining identity event arguments now expose `OPID`; their constructor
parameter is `opid`, and callers and README examples use the same spelling.
The handwritten test source and its Subtest format were unchanged.

All four projects rebuilt in unsigned Debug with zero warnings and zero errors.
The direct MSTest runs passed 1/1 handwritten test and 9/9 Nemesis tests with no
failures or skipped tests. Execution remained sandboxed using 529 SHA256-verified
built-output copies under
`D:\Codex\IVSoftware\OnePage\verification\prisma-rc\sandbox-runs\opid-naming-20261118-1`.
This follow-up stopped at BOK; no package was generated or published.
