# Mappable 1.0.0-beta.5 readiness — December 20, 2026

Machine: ASTRALIS. Checkout:
`D:\Codex\IVSoftware\OnePage.Mappable (Prisma)\IVSoftware.OnePage.Portable.Mappable`.
The globally designated `D:\Codex\IVSoftware\OnePage (Prisma)` path is absent on
this machine. This review used the user-supplied Mappable workspace and took
turns with the Commit.All.Repos.Mappable and Publish interface to NuGet chats.

## Authorized package and documentation changes

- Set the package suffix and current release notes to beta.5. Preserve the
  existing Interface beta.9 dependency and source-selection conditions.
- Exclude the historical `opportable.snippet` and `bvp.snippet` copies from the
  package; retain both source files. Interface beta.9 supplies the curated seven
  snippets and manual installer. Further consolidation belongs to Interface's
  beta.10 development. No Interface source changed in this turn.
- Preserve the packaged beta disclaimer byte-for-byte and retain the README's
  structure. Correct only conflicting dependency, namespace, construction and
  snippet claims, with matching corrections in the repository README and field
  guide. Identify the older supporting examples and snippet bench as historical.
- Preserve optional-import guards, dependency versions, signing, warning policy,
  production implementation and the other chats' preexisting changes.

## Verified

- Inspected the actual installed Interface beta.9 archive at
  `C:\Users\tgreg\.nuget\packages\ivsoftware.onepage.portable.interface\1.0.0-beta.9\ivsoftware.onepage.portable.interface.1.0.0-beta.9.nupkg`.
  It contains `tools/Install-IVSSnippets.ps1`, the optional icon font, and
  `tools/snippets/one-page.snippet` with opportable, opmaui, opxbvp, opbvp, opsvp,
  oplfx and opregionendregion. Its opportable differs from the old Mappable copy,
  which still performs constructor-time XOP binding. Excluding that copy avoids
  introducing another conflicting shortcut from Mappable beta.5.
- The existing verification script restored all three test projects using its
  empty-source offline configuration and ordinary global-packages folder.
  No online retrieval or alternate package store was used.
- All 35 installed dependencies in the test graphs passed source, signature,
  content/archive hash and installed-file checks. Recorded source:
  `https://api.nuget.org/v3/index.json`. Offline certificate-revocation warnings
  remain; live revocation was not checked.
- The library compiled successfully as the first test project's dependency in
  unsigned Debug. The encompassing test-project build failed as described below.
- Release MSBuild evaluation reports package version `1.0.0-beta.5` and 11
  explicitly packed non-library assets: README, agent guide, release notes,
  seven supporting documentation pages and icon. Every source asset exists.
  No snippet or tool is selected for the Mappable package. This evaluates the
  intended package items; it does not inspect a generated beta.5 archive.

## Publication blockers and unverified scope

The first verification build stopped with CS0535 at
`IVSoftware.OnePage.Portable.Mappable.MSTest/TestClass_STA.cs:108`:
`TestClass_STA.LocalOPControl` lacks `IOnePageMappable.Ready`, required by Interface
beta.9. No test fixture or production declaration was changed to bypass it.
This was one failed verification build attempt; it was not repeated unchanged.

No test suite executed and no clipboard access occurred. Clipboard helpers
support authoring expected test limits; retained calls can still write during
execution and require explicit clipboard permission. Their purpose does not
justify omitting the handwritten regression assertions.
The portable and WinForms suites remain unverified against the current contract;
their older passing totals are historical. No signed Release beta.5 build,
package archive, archive-consumer validation or publication was performed.

Next step: reconcile the test fixtures with the current contract within their
authorized source-maintenance scope, complete source verification, and generate
and inspect a fresh signed beta.5 candidate before publication.

Evidence from this cycle is under
`verification/results/mappable/20261220-155348/`; dependency verification is in
`verification/results/winforms/package-verification.txt`. Generated evidence is
Git-ignored. No Git writes, authenticated GitHub access, remote writes, device
deployment or app launch occurred in this turn.

## Proposed commit

```text
Prepare Mappable beta.5 metadata and centralize shipped snippets in Interface

Retain the beta disclaimer and correct conflicting README and field-guide claims.
Exclude historical Mappable snippets and record the current verification blocker.
```

## Verification continuation — approved Ready fixture cutover

This continuation supersedes the earlier missing-Ready build blocker. The user
explicitly approved forwarding `LocalOPControl.Ready` to its retained portable
peer and finishing verification, then separately approved clipboard writes.
The corresponding watermarked Nemesis platform fixtures now forward Ready too;
the metadata-only discovery fixture returns Task.CompletedTask. Comparison with
the committed files confirms these five source edits add only Ready declarations.
Existing assertions, snapshots and production implementation are unchanged.

All three test projects built successfully in unsigned Debug with warnings
visible. The current source-development test projects retain their direct
Mappable ProjectReference and published Interface beta.9 PackageReference.
Application dependency cutover settings remain unchanged. All 35 installed
dependencies passed the existing canonical-package verification again.

The handwritten runner initially encountered the sandbox clipboard denial.
After the explicit clipboard approval, the same direct executable ran with the
necessary access and passed. Only the assigned test helpers used the clipboard;
unrelated contents and clipboard history were not inspected.

| Suite | Passed | Failed | Skipped | Total |
| --- | ---: | ---: | ---: | ---: |
| Handwritten | 1 | 0 | 0 | 1 |
| Portable Nemesis | 57 | 5 | 0 | 62 |
| WinForms Nemesis | 7 | 4 | 0 | 11 |
| Total | 65 | 9 | 0 | 74 |

Every suite executed; the result is not green. The remaining failures concern:

- Portable-first construction: several checks expect automatic discovery and
  peer creation, while the current constructor retains no platform when none
  was supplied. Four WinForms cases consequently dereference a null peer before
  reaching their later behavioral checks.
- Admission binding and late attachment: two checks expect the retained bound
  attribute's Tag to become the platform peer; the observed Tag remains portable.
- Unbound identity rejection: its setup now receives an identity during shared
  initialization, so it no longer establishes the unbound precondition it names.

These observations require reconciliation with the intended lifecycle contract;
no expected outputs were regenerated and no production behavior was changed to
obtain a pass. Detailed failed test names are in the machine-readable summary.

The coordinated read-only review confirmed that headless portable construction,
separate discovery, and initialization-owned self-binding are settled. The first
failure in seven cases follows the older construction/setup assumptions. The
automatic Tag-upgrade trigger asserted by the other two cases remains unsettled:
WithPreferredContext upgrades a binding when invoked, but admission or late
attachment alone does not establish that invocation. Fixing earlier setup
failures may expose additional assertions; seven eventual passes are not claimed.
The composed-dictionary invariant that Tag references the actual public owner
remains unchanged.

The separate Genesis project under the MAUI repository is not one of these
three solution suites and is not counted. Its current evaluation reports
EnableMSTestRunner=false; it was not run through a different runner or silently
reconfigured. This receipt establishes the explicitly listed 74-test scope.

Final TRX files, logs and `summary.json` are under
`verification/results/mappable/20261220-170029/recovery/`. The parent directory
retains the earlier failed build cycle. No archive was generated or repacked and
no publication, Git write, deployment or app launch occurred in this continuation.

Proposed commit for this continuation:

```text
Complete Ready contract forwarding in Mappable verification fixtures

Preserve existing assertions and record the completed 74-test verification run.
```
