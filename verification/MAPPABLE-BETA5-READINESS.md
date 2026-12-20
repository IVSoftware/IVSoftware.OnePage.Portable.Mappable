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
