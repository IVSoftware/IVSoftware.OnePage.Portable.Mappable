# IVSoftware.OnePage.Portable.Mappable

Build the behavior first, and let the native UI be its presentation.
OnePage gives a component a portable home through `OPMappableImpl`, so identity,
model participation and shared behavior can be developed and tested without a
platform control.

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

## Canonical snippets

This package includes `snippets/opportable.snippet`. Its matching MAUI template,
`snippets/opmaui.snippet`, ships in **IVSoftware.OnePage.Maui.Mappable**.
Together they supersede the older generic lateral scaffolds, including
`opplatform`, for new Mappable components.

In Visual Studio, use **Tools > Code Snippets Manager > Visual C# > Import**.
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

Either side can start a pair: `new OPStatusViewImpl()` can discover the native
peer, or `new OPStatusView()` can supply its portable peer. Without a discovered
platform candidate the portable object remains valid. Set its declared
`OnePageId` before assigning `PXOP` to admit it to the intended model scope.

Add component behavior in your own partial class. Keep identity, canonical-node
admission and peer ownership with the existing foundation.

## Current namespaces and lateral selection

Shared contracts, declaration attributes and provenance live under
`IVSoftware.OnePage.Portable.Interface.Mappable`, including its `.Attributes`
and `.PCI` namespaces. `OPMappableImpl`, `Framework` and preview event arguments
belong to `IVSoftware.OnePage.Portable.Mappable` and its implementation namespaces.

Discovery inspects declarations and implemented component contracts using Common's
type inventory. A unique candidate can fill each role; ambiguity remains visible
for the application's `Framework.PreviewType` arbitration. A platform assembly
must be loaded to participate. Discovery, construction and model admission are
separate operations.

`AsTolerantPlatformContext<TInterface>` and
`AsInsistentPlatformContext<TInterface>` require an interface type argument.
The packaged C# analyzer reports OPMAP001 for concrete arguments, including
concrete types inferred from a receiver. Use an explicit interface argument or
an interface-typed receiver. Forwarding generic parameters must retain
`[InterfaceOnly]`. This source check complements the existing runtime guards.

See the packaged `AGENT.README.md` for the implementation field guide and
`RELEASE-NOTES.md` for the prepared beta.3 changes.
