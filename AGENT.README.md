# Gabriel's Mappable field guide

Updated December 12, 2026. This is an agent working guide, also included in the
NuGet. It supplements developer instructions; it does not grant permission to
edit protected declarations, change architecture, publish or change Git state.
Source paths below are relative to this repository, not a promise that source
files accompany an installed package.

## My working model

I scaffold behavior on the portable side and presentation on the native side.
The common contract is the meeting point. The XML model is where the retained
objects become addressable; it is not a serialized copy of the UI.

- `IOnePageName : IOnePageMappable` is shared by both laterals.
- `OPNameImpl : OPMappableImpl, IOnePageName` owns portable behavior.
- `OPName : NativeControl, IOnePageName, IOnePagePlatformContext` presents it.
- `IOnePagePortableContext` is a role implemented by the portable base. Do not
  derive the shared component interface from it and accidentally require the
  platform to implement the portable role too.
- The app's BindingContext is its business model. Do not replace it with the
  portable peer merely to obtain framework behavior.

## Canonical scaffold, not a second implementation

Use `IVSoftware.OnePage.Portable.Mappable/snippets/opportable.snippet` and the
sibling MAUI Mappable project's `snippets/opmaui.snippet`. Use the same bare
component name in both. They supersede old generic scaffolds such as opplatform.
Read specialized components for their behavior; do not copy their unrelated
glyph, layout, input or navigation policy into a generic component.

The portable template supplies a shared contract and two constructors. It leaves
the application's component behavior in a partial class. Keep portable code free
of MAUI types and platform dependencies. Put application configuration enums
together in the app's existing Enums.cs.

## Follow the two construction paths

Platform first: the native constructor creates `new OPNameImpl(this)`, then
retains that exact portable object and completes reciprocal attachment.
Portable first: the base resolves the component's contracts and declaration
metadata, raises preview arbitration, and invokes the chosen platform type's
public constructor accepting `IOnePagePortableContext`.

Do not construct a second Impl during portable-first attachment. The platform
must retain the supplied instance. Reaffirming the same peer is benign; replacing
an attached peer or affirmatively assigning null rejects. No discovered peer is
different: headless construction is valid, and later attachment can drain the
existing offline queue.

Common.TypeCache is the existing inventory. It sees eligible loaded types;
a project reference does not prove the platform assembly has loaded. Keep
discoverable component classes public. A preview may supply an absent platform
choice; it must be installed before the construction that needs it.

Current preview input is an IOnePageMappable instance. Candidate arrays preserve
the discovery result; BestPortableContext and BestPlatformContext express choices.
A closed concrete member declaration is authoritative for that class; an interface
declaration anchors its implementers. Without member authority, discovery examines
the instance's most-derived component interfaces. Do not restore the retired
BestUI/BestImpl resolver or invent a second cache.

## Bind and admit the actual objects

XBoundObject supplies BuildNestedEnum, runtime enum/object bindings and the
underlying DualKeyLookup. OnePage supplies its OPID vocabulary and integration.
Reuse those owners instead of writing another enum walker or object registry.

`Framework.Model` is one stable public XElement root. Configuration can populate
it without replacing it. `XOP` is a component node; `XBA` is its retained bound
attribute. Its tag can expose the platform lateral while that lateral forwards
back to the same portable owner. XML text does not preserve that live tag.

Assign the declared OnePageId through the public owner before setting PXOP.
Admission can adopt an existing canonical XOP for that identity. Verify reference
identity as well as XML shape; adding an already-parented XAttribute by cloning
would discard the bound attribute's runtime semantics.

The OnePage lookup wrapper is OPDualKeyLookupImpl. Framework can upgrade a plain
DualKeyLookup when it is bound. Observe the retained owner, not a retired original
instance, when checking vetoes or lookup changes.

## Keep PCI with its owner

The portable peer retains one authority provider per property. Preserve the
existing RequestAuthority scopes and normal notifications. Component properties
supply value semantics; the platform helper interprets native/bindable provenance
and declared exchanges. Do not implement platform synchronization in the README
or replace native controls to make a sample easier.

The MAUI scaffold preserves native inheritance, overrides the native property
stream, projects through the existing helpers, and reports native component
lifetimes after attachment and initialization. Handler availability is not layout
completion, visibility or readiness. Read the sibling MAUI guide before changing
that sequence.

## Source anchors and proof

- `IVSoftware.OnePage.Portable.Mappable/OPMappableImpl.cs`: construction,
  identity, canonical admission, offline replay and peer attachment.
- `IVSoftware.OnePage.Portable.Mappable/OPMappableImpl.Synchronization.cs`:
  declared property exchange and retained synchronization tokens.
- `IVSoftware.OnePage.Portable.Mappable/Events/PreviewTypeEventArgs.cs`:
  instance discovery and candidate roles.
- `IVSoftware.OnePage.Portable.Mappable/PortableFrameworkExtensions.Merge.cs`:
  actual-node transfer and lookup ownership.
- The published Interface package owns the contracts; Common owns type inventory.
- `verification/MAPPABLE-BETA3-VALIDATION.md`: all 99 included solution tests
  passed after the surgical headless correction. That is source test evidence,
  not a signed package release or Android/iOS runtime certificate.

Check AGENTS.md and enclosing Agent annotations before edits. The maintainer
explicitly authorized the headless constructor guard and current snippet/docs
ticket; that is not standing permission for other protected implementation edits.
Use direct executable test runners, canonical installed dependencies, unsigned
Debug verification and visible warnings under the canonical First Principles.
