# Prisma portable RC verification

## Interface-first resolver and static framework preview

November 18, 2026. Machine: ASTRALIS. The maintained foundation now owns
`Framework.OnePageTypeResolver`, `OnePageLateralPreference`, preview event
arguments, and static `Framework.PreviewType` dispatch through `RaiseEvent`.
The component-level resolver and its duplicate event arguments are removed.
The foundation's top-level resolver is only an inventory/local-preview adapter
to the same static implementation. Common remains the inventory/cache owner.

Interface requests consider compatible concrete types without a name restriction,
reduce inheritance chains, and arbitrate only an unambiguous platform/portable
lateral pair. Ordered declaration-enum and concrete-anchor hints are supported.
Every valid request raises the application-wide preview, including zero/one/many
results, and retains the candidate inventory for inspection. Final selections
must be concrete, closed and compatible with the requested contract.

Offline restore reused installed packages, and the existing provenance check
verified all 27 foundation dependencies at `C:\Users\tgreg\.nuget\packages`
against nuget.org metadata, archives and used files. No package was generated,
installed into a feed or published. The foundation solution built successfully;
one existing vocabulary assertion-style warning remains visible. Direct
executables passed 1/1 handwritten and 18/18 peer tests, including seven new
resolver tests. The handwritten baseline remains unchanged.

The migrated component verification executable passed 115/115 selected tests.
`LogTests` were excluded because logging is intentionally disabled. Both ESP
source graphs passed preflight with the maintained foundation project present.
The app and bundled service restored from installed packages and achieved
Windows Debug BOK with the established LDS executable signatures; routine
assembly strong-name signing and warnings-as-errors were disabled by CLI only.

An opt-in Windows Debug observer verified the actual ESP startup request through
`OPContentDeck`: `IOnePageStartupSplash` naturally resolved to
`IVSoftware.Maui.EchoesSyncProxy.Startup.StartupSplash`, static
`Framework.PreviewType` fired once, and the real splash was retained and attached
in CardA. The observer did not assign an override. All four native checks passed.
The constructor snapshot recorded the splash visible; the later screenshot
verified the starter page after the existing null-hot projection. This does not
establish the proposed animated splash-to-startup handoff.

Windows RTS succeeded on its first attempt for this increment, leaving app
process 10964 running. Process IDs describe this run only. Runtime evidence:
[splash probe](D:/Codex/IVSoftware/EchoesSyncProxy/tmp/resolve-views-recovery/splash-resolution-20261118-191059459.json),
[RTS receipt](D:/Codex/IVSoftware/EchoesSyncProxy/tmp/resolve-views-recovery/result-20261118-191059459.json).
Portable test results are under `verification/results/resolver-port-static`;
component results are in the ESP `tmp/resolve-views-recovery` evidence directory.
Shared production APIs and mobile constructor-preservation metadata remain;
Android/iOS builds, trimming and runtime behavior were not verified. No Git state
changes, remote access, credential changes or data clearing were performed.

## XML vocabulary correction staged for the next version

November 18, 2026. The source correction restores the declaration vocabulary and
its inline documentation; excluding deck/manager implementation did not authorize
removing their XML names or member-level summaries.

The baseline is OP HelloWorld's
`D:\Codex\IVSoftware\OnePage\IVSoftware.OnePage.Portable\IVSoftware.OnePage.Portable\Enums\Enums.cs`.
All 26 original element names and the original comments, summaries, region and
remarks are retained in their original order, followed by Components' existing
`xop` and `mgr` names. The original eight attribute names and their member
summaries are followed by the five existing Components additions, retaining the
established thirteen-name printed attribute order. Whitespace-only formatting
changes remove trailing spaces; the historical comment wording is preserved.

The developer clarified that the established declaration/printed XML order is
the contract, rather than the shortened beta's incidental underlying integers.
The source uses that original order without explicit numeric compatibility
assignments. This restores declarations and documentation only; no deck/manager
implementation, navigation policy, platform API or dependency is introduced.

The project still declares `1.0.0-beta`. Published package contents and current
Components/ESP consumption remain unchanged. A future version and coordinated
consumer update are separate checkpoints; this source preparation does not claim
package verification or app RTS for the future package. No Git index change or
publication is part of this work.

Source verification passed on build attempt 1: offline restore, validation of all
27 installed nuget.org dependencies on ASTRALIS at
`C:\Users\tgreg\.nuget\packages`, and the unsigned Debug solution build. The
build reported zero errors and one MSTEST0037 assertion-style warning. The direct
executable runners passed 1/1 handwritten and 11/11 Nemesis tests, with no failed
or skipped tests. The handwritten source remains unchanged. The new peer tests
verify the full vocabulary, the actual printed XML attribute order, recursive
sorting and retention of bound attributes, objects, nodes and lookup identities.

The maintained `verification/run.ps1` ran inside the sandbox without generating,
installing or publishing a package. The captured log is
`verification/results/vocabulary-next-version/source-verification.log`.
This increment stops at source verification; published-package consumption and
Android/iOS runtime verification remain outside this staged correction.

## Original verification context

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
