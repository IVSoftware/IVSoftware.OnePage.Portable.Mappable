# PlatformComponentCreated — December 8, 2026

Implemented in the sibling OnePage (Prisma) source repositories:

- Portable.Mappable: `IOnePagePlatformContext.PlatformComponentCreated` and the
  protected virtual `OPMappableImpl.OnPlatformComponentCreated(object?, EventArgs)`.
  The portable peer subscribes and unsubscribes with its platform attachment.
- Maui.Clickables: OPButton and OPClickableStack publish native lifecycle events.
  Windows OPButton removes existing focus if necessary, sets native `IsTabStop`
  and `AllowFocusOnInteraction` to false, then publishes the event.
- Maui.NavSearchBar: OPNavSearchBar and OPSearchTextEntry publish native lifecycle
  events. Its demo contains an opt-in Windows runtime probe and launch/capture script.
- Maui.Deck: OPDeck, OPDeckHost and OPMenuDrawer implement the new platform event.

The MAUI publishers wait for reciprocal attachment, component initialization and
a non-null native view. They publish once per native instance, reset on handler
removal, and publish again after native recreation. Delivery occurs on the native
UI thread. Native availability does not promise layout completion or visibility.
Custom platform-context implementers must implement the new event. In WinForms,
raise it after `base.OnHandleCreated(e)` and native setup.

## Verification on ASTRALIS

- The focused direct-executable MSTest runner passed all four checks: real
  WinForms handle creation, recreation, repeated attachment and detached-peer cleanup.
- Windows Debug NavSearchBar demo build passed with zero errors. Three existing
  warnings remain visible in `windows-build.log`.
- Windows RTS attempt 1 succeeded. Demo process 16808 was left running.
- All eight in-process checks passed, including MAUI creation/recreation reaching
  the portable override, duplicate prevention, and focus restrictions established
  before event publication.
- The actual Menu button starts unfocused and rejects an explicit native keyboard
  focus request. Windows UI Automation reports it enabled, unfocused and not
  keyboard-focusable. The startup screenshot has no Menu focus border.
- Installed Windows/test packages under `C:\Users\tgreg\.nuget\packages` were
  checked against nuget.org provenance, NuGet content hashes, archive SHA512 hashes
  and installed archive contents. No package retrieval, Git writes or remote
  operations were performed. No NuGet package was generated or published.
- Windows-specific focus behavior is guarded by `#if WINDOWS`; the portable
  contract and remaining lifecycle code use shared APIs. Android and iOS were
  not built or run for this increment.

The demo preserves the concurrent maintainer edit that exposes `MenuButton`.

## Separate Deck build blocker

The additional Deck Windows build reaches pre-existing missing
`IOnePageMappable.DerivedOnePageInterface` implementations in OPDeck, OPDeckHost
and OPMenuDrawer. These guarded, unrelated members were left unchanged.
`deck-build.log` records the errors. Deck is not part of the successful
NavSearchBar demo dependency graph and its output was not deployed or launched.

## Reproduction

From Portable.Mappable, restore the check project with the existing
`verification/NuGet.WinForms.Offline.Config`, then verify installed packages with
`verify-packages.ps1 -Assets <project.assets.json paths>`.

Build the checks with:

```powershell
dotnet build verification/platform-component-created/PlatformComponent.Checks.csproj --no-restore -c Debug /p:SignAssembly=false /p:GeneratePackageOnBuild=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors=
```

Run the resulting `PlatformComponent.Checks.exe` directly. Do not use a socket-based
test host. The TRX result is in `TestResults/lifecycle.trx`.

Build the sibling NavSearchBar demo for `net10.0-windows10.0.19041.0` using the same
Debug properties. After a successful build, its
`verification/platform-component-created/start-demo.ps1` performs one launch-only
RTS attempt. It refuses to stop an existing demo or launch a duplicate. Its
`-CaptureOnly` switch recaptures the existing instance. Launch failures return
control rather than silently retrying.

The script sets `ONEPAGE_PLATFORM_COMPONENT_EVIDENCE` only for the child launch,
restores its own environment, and saves runtime assertions, UI Automation state
and the window screenshot in the sibling NavSearchBar verification directory.
Ordinary demo launches perform no runtime probes or evidence file writes.
