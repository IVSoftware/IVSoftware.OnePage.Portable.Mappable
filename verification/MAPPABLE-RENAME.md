# Mappable identity alignment — November 28, 2026

The existing foundation now lives at
`D:\Codex\IVSoftware\Quatch\IVSoftware.OnePage.Portable.Mappable`.
The solution, library project, assembly, and package ID are
`IVSoftware.OnePage.Portable.Mappable`. Public API namespaces remain
`IVSoftware.OnePage.Portable` and descendants. Test projects and their private
fixture namespaces follow the new project identity. Demo names retain the Prisma
generation label.

This is the authorized naming increment. Extracting Clickables, ClickableStack,
Deck, NavSearchBar, and Views and creating the listed
`IVSoftware.OnePage.Portable` umbrella remain preflight. No package was generated,
published, or unlisted. No remote repository was accessed.

## Preserved work and checkout layout

The checkout and its Git directory were relocated without overwriting files.
Windows initially blocked the directory move; the remaining files were then
relocated through a guarded script. A duplicate old solution restored during the
move matched the renamed solution after name substitution. That duplicate and
generated-only old project directories were preserved under the ignored
`verification/component-identity-rename/legacy-generated` directory.
The old outer checkout path is now absent. Full read-only Git object verification
passed at the new location.

The core's 39 C# files match their previous tracked contents. The 23 test C#
files match after project-namespace substitution only. Existing demo source edits
were preserved. The index was not changed; no commits, branch changes, fetches,
or pushes were performed.

Eight sibling platform libraries now reference:

```text
Quatch/IVSoftware.OnePage.Portable.Mappable/
  IVSoftware.OnePage.Portable.Mappable/
    IVSoftware.OnePage.Portable.Mappable.csproj
```

The MAUI Deck solution and ESP MAUI project/solution reference the same source.
Other existing ESP edits were preserved. The source audit resolved all 12
Mappable ProjectReference declarations in the participating projects.

The local `origin` URL remains
`https://github.com/IVSoftware/IVSoftware.OnePage.Portable.Prisma.git`.
Changing that Git configuration requires separate explicit authorization.
The project metadata already names the renamed GitHub repository.

## Verification on ASTRALIS

- SDK: 10.0.100; test runtime: .NET 10.0.13.
- Offline restore used the existing invocation-only source configuration and
  normal installed package directory. Thirty-eight installed nuget.org packages
  passed the existing signature, content-hash, and extracted-file verifier.
  Offline certificate revocation limitations remain in its log.
- All three test projects built successfully, as did the WinForms Prisma demo
  and its four platform-library dependencies. Builds disabled Debug assembly
  signing and package generation, kept warnings visible, and disabled
  warnings-as-errors. Existing compiler/analyzer warnings remain.
- Portable Nemesis: 46 passed; native WinForms Nemesis: 11 passed.
- The handwritten suite built, but its execution terminated with
  `System.Runtime.InteropServices.ExternalException (0x80070005)` when an existing
  diagnostic attempted clipboard access. No test source was changed to bypass
  that failure. Its execution is opt-in in the new verification script.
- RTS attempt 1 succeeded for the rebuilt WinForms demo, process 40920.
  It was responsive, with a 540 × 960 client area at 144 DPI, corresponding to
  the existing 360 × 640 designer baseline. A later read-only desktop process
  check found that the demo was no longer running. The cause was not established;
  no further launch was attempted after the successful startup verification.
- Its dependency manifest identifies
  `IVSoftware.OnePage.Portable.Mappable/1.0.0-beta.2`.
- MAUI/Android/iOS builds and runtime behavior were not verified in this increment.
  The portable target remains netstandard2.0; this rename adds no platform API.

Build logs, the blocked handwritten result, and passing TRX files are under
`verification/results/mappable/20261128-115850`. Canonical package evidence is at
`verification/results/winforms/package-verification.txt`. Runtime evidence is at
`verification/designer-size-20261128/prisma-runtime.json`.

Reproduce the focused builds and peer tests with PowerShell 7:

```powershell
& ./verification/verify-mappable.ps1
```

## Proposed commit messages

Review the existing uncommitted work separately. No files have been staged.

`Quatch/IVSoftware.OnePage.Portable.Mappable`

```text
Rename portable foundation to IVSoftware.OnePage.Portable.Mappable

Align project, solution, assembly, package metadata, tests, and documentation
with the Mappable repository while preserving public API namespaces.

Verify Windows builds, 57 peer tests, and WinForms demo startup. Record the
handwritten suite's clipboard-access limitation.
```

`Quatch/IVSoftware.OnePage.Maui.Clickables`

```text
Update portable foundation reference to Mappable
```

`Quatch/IVSoftware.OnePage.Maui.Deck`

```text
Update project and solution references to the Mappable foundation
```

`Quatch/IVSoftware.OnePage.Maui.NavSearchBar`

```text
Update portable foundation reference to Mappable
```

`Quatch/IVSoftware.OnePage.Maui.Views`

```text
Update portable foundation reference to Mappable
```

`Quatch/IVSoftware.OnePage.WinForms.Clickables`

```text
Update portable foundation reference to Mappable
```

`Quatch/IVSoftware.OnePage.WinForms.Deck`

```text
Update portable foundation reference to Mappable
```

`Quatch/IVSoftware.OnePage.WinForms.NavSearchBar`

```text
Update portable foundation reference to Mappable
```

`Quatch/IVSoftware.OnePage.WinForms.Views`

```text
Update portable foundation reference to Mappable
```

`EchoesSyncProxy/IVSoftware.Maui.EchoesSyncProxy`

```text
Update ESP project and solution references to the Mappable foundation
```
