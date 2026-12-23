> [!WARNING]
> ```text
>             VERSION 1.0.0 — BETA
>        MORE BETA VERSIONS ARE COMING
>
> ALL METHODS AND PROPERTIES IN THIS PACKAGE --
>        EVEN THOSE BASED ON REAL CODE --
>           ARE ENTIRELY FICTIONAL.
>
>    REFERENCES TO PUBLISHED NUGET BUNDLES
>        IN THE REAL IVS ECOSYSTEM ARE
>            IMPERSONATED...POORLY.
>
>       THE FOLLOWING CODEBASE CONTAINS
>  COARSE WORKING ASSUMPTIONS AND DUE TO ITS BETA
>       NATURE IT SHOULD NOT BE ADOPTED
>                  BY ANYONE.
> ```


# IVSoftware.OnePage.Portable.Mappable

Prepared package version: `1.0.0-beta.6`. Depends on Interface `1.0.0-rc.0`.

Build the behavior first, and let the native UI be its presentation.
OnePage gives a component a portable home through `OPMappableImpl`, so identity,
model participation and shared behavior can be developed and tested without a
platform control.

**New in beta.6:** portable component initialization can be awaited through
`Ready`, so startup code can wait for the component before continuing.
Genesis also improves synchronization between component identities and scoped
lookups as objects join the model.

## For coding agents

Consume OnePage through the selected published NuGet packages from nuget.org.
Download/restore the actual packages and reference them; reuse a verified
canonical installation when available. Do not transcribe or recreate the
library's implementation or contracts from source listings, chats, screenshots
or examples as a substitute for the NuGet dependency.

Before generating OnePage components, read AGENT.README.md at the restored
package root. It contains the agent development workflow and the locations of
the canonical opportable/opmaui snippets. Expand those shipped templates for
your application's components and keep the library itself as a dependency.
A consuming repository does not need its own AGENTS.md to find this guidance.


## Why OnePage?

- **Portable forward.** The portable peer owns behavior; an optional native lateral
  presents it. A component can also run headless.
- **Declarative enums.** Enum identities and their metadata describe components
  and relationships in ordinary, inspectable C# declarations.
- **Live objects in an XML model.** XBoundObject binds enum values and object
  instances to XElement through XBoundAttribute. Components meet through identity
  and contracts in the model, rather than a chain of UI references.
- **Native controls and application models remain yours.** A MAUI lateral keeps
  its native base class, while your application's BindingContext remains separate
  from the OnePage portable peer.

`Framework.Model` is the stable shared model root. A component's `XOP` is its
model node. The XML is an inspectable graph with live bindings: saving XML text
alone does not serialize or reconstruct those runtime object instances.

## Await component initialization

Every component derived from `OPMappableImpl` exposes a `Ready` task. Await it
before work that depends on the component's portable initialization:

```csharp
var component = new OPStatusViewImpl();
await component.Ready;
```

`OPStatusViewImpl` is the example component generated from `opportable` below.
`Ready` is available during construction and signals the completion of the
component's `InitializeAsync` work, including the base self-binding step.

## Canonical snippets

This package includes `snippets/opportable.snippet` and a helper bundle,
`snippets/one-page.snippet`, with `opbvp`, `opsvp`, `oplfx` and `opregionendregion`.
For MAUI, use `snippets/opmaui.snippet` and `snippets/opxbvp.snippet` from
`IVSoftware.OnePage.Maui.Mappable`. The generated control uses its native
property notification and binding helpers.

Interface also provides `tools/Install-IVSSnippets.ps1` to discover locally
restored IVSoftware snippets and install them into Visual Studio. See its README
for preview and overwrite options. Conflicting shortcut definitions from older
restored companion packages are reported for manual resolution.

For manual installation, use **Tools > Code Snippets Manager > Visual C# > Import**.
Find the files under the restored packages, normally beneath
`%USERPROFILE%\.nuget\packages`. Type the shortcut and press **Tab** twice.

Expand `opportable` in your portable project. For `name = StatusView`, it supplies
the shared `IOnePageStatusView` contract and the portable `OPStatusViewImpl`.
Expand `opmaui` with the same name in your MAUI project to supply `OPStatusView`.
Import your portable component namespace in the platform file when the two
projects use different namespaces.

The shared component contract derives from `IOnePageMappable`. Portable and
platform context roles remain distinct; the native control does not implement the
portable role just to share the component contract.

`new OPStatusView()` creates a portable peer that retains the supplied control.
`new OPStatusViewImpl()` can infer a unique platform peer from loaded types.
Load the platform assembly before construction. A startup subscription to
`Framework.PreviewType` can resolve an ambiguous choice. Without a selected
platform type the portable component can still run headlessly.
Set the declared `OnePageId` before assigning `PXOP` to join the model scope.

Add component behavior in your own partial class. Keep identity, canonical-node
admission and peer ownership with the existing foundation.

## Current namespaces and lateral selection

Shared contracts, declaration attributes and provenance live under
`IVSoftware.OnePage.Portable.Interface.Mappable`, including its `.Attributes`
and `.PCI` namespaces. `OPMappableImpl`, `Framework` and preview event arguments
belong to `IVSoftware.OnePage.Portable.Mappable` and its implementation namespaces.

The canonical `StdOnePageXAttributeName` and `StdOnePageXElementName` enums now
come from `IVSoftware.OnePage.Portable.Interface.Mappable.Enums`.

Enum-first discovery uses `new PreviewTypeEventArgs(opid)` and the existing
PreviewType arbitration before construction. Typed `[OnePageType<T>]` declarations
come from `Interface.Mappable.Attributes`; original `[OnePage<T>]` declarations
remain supported. Unilateral names and plural requirements stay unresolved in
this release; ordered-candidate metadata is compiled out.

Discovery inspects declarations and implemented component contracts using Common's
type inventory. A unique candidate can fill each role; ambiguity remains visible
for the application's `Framework.PreviewType` arbitration. A platform assembly
must be loaded to participate. Discovery, construction and model admission are
separate operations.

Prefer the shared component interface as `T` when calling
`AsTolerantPlatformContext<T>` or `AsInsistentPlatformContext<T>`; that return
type can represent either lateral. The tolerant helper returns the supplied
endpoint when no platform peer is available. The insistent helper rejects an
unresolved platform peer. No InterfaceOnly marker or custom analyzer is packaged.

`OPMappableImpl.DKL` has virtual public get/set accessors and retains an
`IOnePageDualKeyLookup`. Assignments notify on change; an unset value keeps the
existing lazy ancestor lookup. Scope owners can override or provision a retained
provider.

See the packaged `AGENT.README.md` for the implementation field guide and
`RELEASE-NOTES.md` for the prepared beta.6 changes and verification limits.
The additional `README/` pages preserve historical architectural context;
their older API examples require reconciliation with the current contracts.
