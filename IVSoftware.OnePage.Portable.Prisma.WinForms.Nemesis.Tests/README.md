# WinForms Nemesis lateral bench

This peer MSTest project pairs real `Button` and `TextBox` subclasses with
portable `OnePageLateralImpl` specializations. It references the maintained
`../IVSoftware.OnePage.Portable.Prisma/IVSoftware.OnePage.Portable.Prisma.csproj`
source directly. Both projects belong in this repository at their checked-in
relative locations; no Components checkout or OnePage package substitution is
required. The test controls are bench fixtures, not published WinForms controls.

Open `IVSoftware.OnePage.Portable.Prisma.sln` to find both Nemesis projects.
The new project uses the existing MSTest 4.0.2 and Test SDK 18.0.1 versions,
targets `net10.0-windows`, and runs as a direct executable on Windows.

## Native controls and ownership

`Nemesis_LateralButton` and `Nemesis_LateralTextBox` inherit the actual native
controls. Each retains the supplied portable peer and delegates OnePage identity,
XOP, parent admission and lookup to that peer's single `MappableContext`.

Portable-first construction uses the maintained resolver's real platform
constructor seam. Native-first construction calls the same resolver and its
selected portable constructor. The public constructors accept the exact
`IOnePagePortableContext` / `IOnePagePlatformContext` contracts. Supplying a peer
does not rediscover or reconstruct it.

The portable specialization owns text and button activation. The native adapter
projects text and reports real `TextChanged` events. Its projection guard prevents
native echoes; the maintained OnePage implementation forwards origins and owns
the shared XML binding. Replacement and disposal retire the adapter's subscription.
Inherited WinForms `BindingContext` and application `DataBindings` remain independent.

## Verified scenarios

Eight test methods produce nine executed cases:

- Both controls construct exactly one pair from either side through real discovery.
- Native attachment and canonical-node admission retain the original peer attribute.
- Native and portable text changes cross once with the correct sender and marker,
  including idempotent attachment and property assignment, for each control.
- Replacement preserves the binding and stops retired native traffic and projection.
- Disposal stops projection while leaving portable state usable.
- Foreign peer assignment rejects before changing either pair.
- Ordinary application binding survives lateral text traffic and retains its context.
- Native `PerformClick` reaches the existing portable behavior once; disabled clicks do not.

STA execution creates native HWNDs and disposes all controls. No application
windows are shown, no physical input is injected, and no clipboard or user data is
used. These tests do not verify a message-pump dispatcher, visual appearance,
physical gestures, MAUI, Android or iOS.

## Run

From the repository root in PowerShell 7:

```powershell
& ./verification/run-winforms-nemesis.ps1
```

The script restores offline from installed packages, verifies canonical nuget.org
signatures, content hashes and extracted files, builds the developer solution,
then runs both included suites directly. It uses unsigned Debug assemblies,
disables package generation, keeps warnings visible and disables warnings-as-errors.
It does not change lock files, dependency versions, package storage or normal feeds.
Missing or conflicting packages stop verification; nothing is downloaded or repacked.
Offline signature checks cannot establish current certificate revocation status;
the package log preserves that diagnostic.

To additionally build and run the protected handwritten project, which is currently
outside the solution:

```powershell
& ./verification/run-winforms-nemesis.ps1 -IncludeHandwritten
```

Every failed command returns control without deployment, automatic repair or retry.
Per-run build logs, console output and TRX files live under
`verification/results/winforms/` (ignored by Git).

## November 22, 2026 checkpoint

Verified on ASTRALIS with SDK 10.0.100 and .NET runtime 10.0.13:

| Scope | Result |
| --- | --- |
| Developer solution Debug build | Passed |
| WinForms Nemesis bench | 9 passed, 0 failed, 0 skipped |
| Existing portable Nemesis suite | 38 passed, 0 failed, 0 skipped |
| Included-solution test total | 47 passed |
| Handwritten project, outside the solution | 10 passed, 0 failed, 0 skipped (separate approved follow-up) |

The developer approved adding only `using IVSoftware.Portable.Xml.Linq;` to
`LateralCompositionTests.cs`. The handwritten follow-up then built and passed all
10 tests through its direct executable runner. A byte-level SHA256 check verified
that removing the inserted import reproduces the original file exactly; assertions,
snapshots, encoding and existing line endings remain unchanged. This separate suite
is not counted in the included-solution total above. Its build emitted two existing
CS8604 nullable warnings in the foundation's `PreviewTypeEventArgs.cs` and no errors.
Evidence is under `verification/results/handwritten/`: `build.log`, `handwritten.trx`
and `import-preservation.txt`.

The existing generated fixtures were adapted to the current `OnePageLateralImpl`
and explicit context contracts. Their assertions and expected snapshots were
preserved; type-only resolver candidates now reject accidental attachment or
notification use. No production source was edited for this bench.

The successful saved-script run is `verification/results/winforms/20261122-074850/`.
Its solution build was incremental with zero warnings and zero errors; an earlier
compilation emitted the existing portable suite's obsolete-API, unused-event and
assertion-style warnings, which remain visible. Installed-package verification
used the existing `C:\Users\tgreg\.nuget\packages` contents and canonical nuget.org
repository signatures; no package lock, version override, alternate package store,
compensating MSBuild hook, package generation or remote write was introduced.
