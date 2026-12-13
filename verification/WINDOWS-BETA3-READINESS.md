# Windows beta.3 readiness — December 12, 2026

**Windows solution BOK, UTAC @ 99, canonical snippet checks passed, Windows RTS verified.**

## Executed scope

The full IVSoftware.OnePage.Portable.Mappable.sln built successfully for Windows
Debug on the first solution-build attempt: all ten projects, 15 visible existing
test warnings, zero errors. The solution build used TargetFrameworks set to
net10.0-windows10.0.19041.0; singular portable/test/WinForms target frameworks
retained their own values. Android, iOS and Mac Catalyst were not built or run.

Evidence: verification/results/windows-20261212/build-1.log and restore-1.log.
Generated verification commands disabled assembly strong-name signing and
warnings-as-errors, preserved warnings, and disabled package generation.

The allowed bounds for this increment were 20 BOK iterations and 10 RTS attempts.
The full Windows solution required one build attempt and the app one launch.

## Published Interface dependency and alpha removal

The maintainer selected IVSoftware.OnePage.Portable.Interface 1.0.0-beta.0.
Portable Mappable now declares that PackageReference. The four test projects and
WinForms demo also consume that published version instead of retaining direct
Interface source-project references. The source checkout is not a substitute for
the runtime package.

The package was restored from https://api.nuget.org/v3/index.json. Installed
package signatures, content hashes and extracted files were verified for 175
packages in the restored solution graph. The verification log is preserved at
verification/results/windows-20261212/package-verification.log. Offline checking
cannot establish current certificate revocation status.

At the maintainer's explicit request, only this installed alpha entry was deleted:

    C:\Users\tgreg\.nuget\packages\ivsoftware.onepage.portable.interface\1.0.0-alpha.interfaceonly.20261212.1

No local-feed alpha artifact was deleted. The beta.0 package is the current
installed Interface version used by this solution.

## Unit tests and the handwritten freeze

All four newly built direct executable MSTest suites passed against the published
Interface package in one verification batch:

| Suite | Passed | Failed | Skipped |
| --- | ---: | ---: | ---: |
| Handwritten | 1 | 0 | 0 |
| Portable Nemesis | 49 | 0 | 0 |
| WinForms Nemesis | 11 | 0 | 0 |
| Analyzer tests | 38 | 0 | 0 |
| Total | 99 | 0 | 0 |

Evidence: verification/results/windows-20261212/tests/summary.json and its TRX files.
The frozen handwritten TestClass_STA.cs remains byte-for-byte unchanged from the
approved repair, SHA256:
8C58E9B4A28F0AF1ED440858CD8FC1982454D690410ADA75C5E0CD86200CC5B9.

No further runtime source changes were needed for this Windows increment.

## Canonical snippet and package assets

Only opportable.snippet and opmaui.snippet remain in the two Mappable repositories.
The maintainer explicitly approved compatibility corrections to the protected
opmaui template: current contract imports, public generated types, XBA forwarding,
IOnePageDualKeyLookup and removal of the unused missing-type member. Its existing
attachment, PCI and native-component lifecycle flow remains intact.

The actual snippet files were expanded with matching component names and a
ContentView native base. The generated consumer referenced the maintained
Portable Mappable project, the published Interface dependency, and the maintained
MAUI Extensions.cs used by the scaffold.

Compilation passed with zero warnings and zero errors. Four managed witnesses passed:

- Portable-first discovery retains exactly one pair and its bound attribute.
- Native-first construction retains an independent portable owner.
- Application BindingContext remains independent.
- Headless identity/admission retains the original XOP and XBA.

Evidence: verification/results/snippets/20261212-163111/summary.json, build.log
and run.log. These four witnesses are separate from the 99 unit tests.
They do not create native handlers or establish physical input behavior.

Both package declarations and actual local validation archives were checked.
The unique validation version was 1.0.0-alpha.snippets.20261212.233518. Each archive
contains exactly its one canonical snippet, plus ReadMe.md, AGENT.README.md and
RELEASE-NOTES.md at their intended package paths. The Portable archive declares
Interface beta.0. These local alpha artifacts were not installed, copied to a
feed or published.

Evidence: verification/results/windows-20261212/packages/summary.json.
The MAUI validation artifact contains the Windows target only; it is not a
signed multi-target release artifact.

## Windows startup

The successful-build MAUI Mappable demo was launched on the first RTS attempt.
Observed process: 19680; window title: OnePage · Mappable Demo.
The window was visible and responsive. The startup screenshot showed the expected
OnePage logo, Mappable Demo title and OnePage · MAUI subtitle.

Evidence: verification/results/windows-20261212/rts.json and maui-startup.png.
Application data and window-placement preferences were preserved. No app storage
was cleared, credentials changed, or physical input injected.
The app was left running after startup verification; no continuous monitor was installed.

## Documentation and handoff

The root and packaged customer READMEs explain portable-forward behavior,
declarative enums, live object instances bound to XElement through XBoundObject,
native inheritance and a separate application BindingContext. Each package now
includes an AGENT.README.md field guide and RELEASE-NOTES.md. The human README
links to those implementation details rather than duplicating an obsolete scaffold.

Portable Mappable remains prepared as 1.0.0-beta.3. MAUI Mappable remains beta.0.
No signed release artifact or public package publication is claimed.
No Git state was changed by Gabriel: no staging, commits, pushes or remote GitHub access.

Proposed commit messages, one per affected repository:

Portable Mappable:

    docs(mappable): prepare beta.3 canonical snippets and published Interface dependency

MAUI Mappable:

    docs(maui-mappable): refresh canonical scaffolding and packaged guides

WinForms Mappable:

    build(winforms-mappable): consume published Interface beta.0
