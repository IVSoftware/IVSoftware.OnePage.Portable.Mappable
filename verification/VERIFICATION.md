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

The final project declaration requires canonical Common **1.1.2 stable**,
including the maintained default `ObjCRuntime` exclusion. The source/test results
above used the previous RC and do not establish final BOK with that new dependency.
Final verification requires that canonical package to be available; the locally
prepared Common release package is not an integration feed or installed substitute.

The final offline restore was attempted and stopped with NU1101: Common 1.1.2
is not installed in the verified package directory on Astralis. No fallback was used.

Run `verification/run.ps1` after the declared canonical package is installed.
It restores offline, verifies package contents, builds unsigned Debug with visible
warnings, and runs both direct MSTest applications. It stops on any nonzero result.
It does not package, install, publish, deploy, launch an app, or change Git state.

Existing component/app migration, Android/iOS builds or execution, and trimming/AOT
validation are outside this increment. Shared portable APIs preserve an iOS path;
this source verification does not establish native runtime compatibility.
