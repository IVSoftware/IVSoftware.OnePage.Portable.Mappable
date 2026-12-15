# Portable.Mappable Interface beta.5 cutover — December 14, 2026

Machine: ASTRALIS. Source: active `OnePage (Prisma)` checkout. Prepared Mappable
version remains `1.0.0-beta.4`; its library and all three solution test projects
consume published Interface `1.0.0-beta.5` using PackageReference.

## Package provenance and build

Canonical installed package:
`C:\Users\tgreg\.nuget\packages\ivsoftware.onepage.portable.interface\1.0.0-beta.5`.
Source: `https://api.nuget.org/v3/index.json`. Verified installed files against
the archive, raw archive SHA512, NuGet content hashes, and repository signature.
39 installed dependencies passed content/provenance checks. Signature verification
succeeded with offline revocation warnings; live certificate revocation was not checked.

Unsigned Debug builds passed for the library and all three included test projects.
Existing nullability and analyzer warnings remain visible. No source/binary
substitution, alternate package store, or local beta repack was used.

## Executed verification

| Suite | Passed | Failed | Skipped |
| --- | ---: | ---: | ---: |
| Portable Nemesis | 62 | 0 | 0 |
| WinForms Nemesis | 11 | 0 | 0 |

The combined `[OnePageBootstrap, OnePageDefault, OnePageType<ILeaf>]` regression
passes against the published generic attribute and resolves both peer types
without constructing them. Additional checks keep unilateral names and plural
requirements unresolved and confirm HasOrderedCandidates is compiled out.

The first portable run failed only because isolated construction children wrote
TestResults outside the sandbox. Their Nemesis launcher now passes a unique
writable temporary results directory; all 62 tests passed afterward.

The handwritten runner aborted at its existing clipboard diagnostic with access
denied (0x80070005). It was not elevated, rewritten, disabled, or counted as
passed. This is 73 passed Nemesis tests, not a full solution UTAC claim.

The developer solution includes all three suites. Its filter inventory is retained;
the verification script now restores/builds those projects directly to avoid
the SDK's path-encoding failure under `OnePage (Prisma)`.

TRX evidence from this run:
`C:\Users\tgreg\.codex\visualizations\2026\12\14\01a275b8-4f4c-7c01-8810-25620d7b3384\onepage-type\mappable-interface5-results-final`.

No signed Release build, package generation/publication, deployment, app launch,
Git state changes, or remote writes were performed for this cutover. ESP's
solution-reference alignment and its configuration-contract build blocker are
a separate scope.

## Proposed commit message

```text
Complete Portable.Mappable cutover to published Interface beta.5

Add enum-first PreviewType discovery and retain generic declaration support.
Keep unilateral and plural resolution deferred, extend Nemesis regressions,
and record 73 passing Nemesis tests plus the handwritten clipboard limitation.
```
