# Gabriel's Mappable field guide

Mappable 1.0.0-rc.0 with Interface 1.0.0-rc.1. This is an agent working guide, also included in the
NuGet. It supplements developer instructions; it does not grant permission to
edit protected declarations, change architecture, publish or change Git state.
Source paths below are relative to this repository, not a promise that source
files accompany an installed package.

## Read this first when I consume a package

Audience: the coding agent developing a OnePage consumer. This is my working
instruction set, not the product README. The developer may hand me this file
directly. Read the selected version's actual templates and contracts before
generating code; historical examples do not override those artifacts.

Locate the NuGet global-packages root with dotnet nuget locals global-packages --list.
Within that root, inspect:
- ivsoftware.onepage.portable.mappable/<version>/AGENT.README.md
- ivsoftware.onepage.portable.mappable/<version>/snippets/opportable.snippet
- ivsoftware.onepage.portable.mappable/<version>/snippets/one-page.snippet
- ivsoftware.onepage.portable.interface/<selected-version>/tools/Install-IVSSnippets.ps1
- ivsoftware.onepage.maui.mappable/<selected-version>/AGENT.README.md
- ivsoftware.onepage.maui.mappable/<selected-version>/snippets/opmaui.snippet
- ivsoftware.onepage.maui.mappable/<selected-version>/snippets/opxbvp.snippet

Portable.Mappable owns opportable, opbvp, opsvp, oplfx and opregionendregion.
Maui.Mappable owns opmaui and opxbvp. Interface retains the manual installer.
The earlier Interface RC0 bundle contains a stale opmaui that forwards XBA.
Verify the selected templates before expanding them.

opplatform is retired. Do not invent a missing companion template. If only
this guide was supplied, obtain the actual required template from the developer
or their selected package/source checkout before expanding its boilerplate.
NuGet packaging makes this guide available; it does not automatically load it
into an agent's instructions. The package README points here.

For the **Factory Getter** convention (`svp` and `svph`), read the
`OnePageSkill` on `IVSoftware.OnePage.Portable.Mappable.OPMappableImpl.XOP`.

## Intermediate OnePage staging

Agreed December 14, 2026: keep established OnePage NuGet dependencies as
PackageReference while bridging unpublished increments in bounded temporary
`#if DEBUG || USE_STAGED` blocks. Do not switch these dependencies back to sibling
source projects or substitute binaries. USE_STAGED is only a searchable find-me;
do not define it as a build symbol. Retire each block after adopting the published
owning package. The canonical rule is in Gabriel.Reference/FIRST-PRINCIPLES.md
under Canonical NuGet provenance and active development.

## Consume the published NuGet; do not transcribe the library

When developing a consumer application, download/restore the selected published
OnePage NuGet packages from nuget.org through normal PackageReference/restore.
Reuse an already-installed copy when its canonical provenance has been verified.
Use the actual dependency and its shipped canonical snippets. Do not transcribe,
recreate, vendor or substitute the library implementation or contracts from
source listings, chats, screenshots, documentation, decompiled code or examples.

Expanding opportable/opmaui creates the application's own component scaffolding;
it does not replace the referenced OnePage library. Keep application additions
in their own partial classes and retain the dependency's implementation owners.

If the selected package or companion template is unavailable, report the missing
package identity/version and source. Follow the developer's access/restore
permissions; do not silently manufacture a source or binary substitute.
An explicitly assigned source-maintenance ticket uses its agreed checkout and
reference arrangement. It is distinct from ordinary package-consumer work.

The public package README is the discovery entry point to this guide. A consumer
does not need a custom AGENTS.md to carry this instruction. Do not assume every
developer has this repository's agent setup; locate the guide and templates in
the actual restored packages, or read the guide when the developer supplies it.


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

Use opportable from Portable.Mappable and opmaui from Maui.Mappable.
Use the same bare
component name in both. They supersede old generic scaffolds such as opplatform.
Read specialized components for their behavior; do not copy their unrelated
glyph, layout, input or navigation policy into a generic component.

The portable template supplies a shared contract, two constructors and the
InitializeAsync customization hook. The base constructor self-binds before
calling that hook. Ready covers the hook's completion. The template leaves
the application's component behavior in a partial class. Keep portable code free
of MAUI types and platform dependencies. Put application configuration enums
together in the app's existing Enums.cs.

## Resolve identity before parent admission

Framework installs its hooks, creates the tab manager, activates tab zero and
binds the manager to the stable Framework.Model root. Each tab owns a retained
XOP and DKL. A deck joins its tab laterally. Optional presentation services
join the manager XOP. A tab index selects a scope. A deck OPID identifies a deck.

### Low-impedance ad hoc provisioning

Even without `UseOnePage<T>`, construct an ordinary self-binding component
in the intended tab. Give it a deterministic `DefaultOnePageId` when it must
be addressable during construction. See the NavSearchBar demo's
`OPNSBMonitorImpl` and `NSBOnePageId.NSBMonitor`. The component captures
`Framework.Tabs.DKL[Framework.Tabs.ActiveTab]` before a platform setter can
read XOP or switch tabs. Choose a parent when the application needs placement.
Reserve `ObjectBound` for bespoke intervention during binding.

Treat detachment, headlessness, indexing and model admission separately.
A detached component can already be indexed. A headless declaration can
reserve an OPID without a realized component. Check the DKL for identity,
the bound participants for realization and the ancestor chain for membership.

### Construction-order independence

Within one tab, an indexed OPID resolves to one canonical XOP.

- Declaration first. The component reuses the registered XOP. A later XAML
  OnePageId assignment can promote an automatic identity and retire its pair.
- Component first. Deck configuration reconciles the declaration with the
  retained XOP before transferring mappings and selecting the default view.

If an incoming provisional node encounters an attached canonical counterpart,
preserve the attached node and its parent. Re-read the component's XOP after
adoption. Verify reference identity and both directions of the lookup.
Respect MergeTo's existing transfer policy. Its special handling of
`OfflineDualKeyLookup` does not establish general transfer between arbitrary
independent lookups.

## Await portable initialization

For ordinary OPMappableImpl construction, self-binding precedes InitializeAsync.
Use `await component.Ready` when work depends on completion of the portable
initialization hook. An asynchronous override may still be running at return.

Keep readiness with the actual owner. `OPDualKeyLookupImpl.Ready` includes
waiting for its inner mappable and binding the outer dictionary. Await that
public task when the dictionary's binding is required. Native handler, layout
and rendering readiness remain with the platform lifecycle.

## Trace a component from declaration to lookup

Start with the packaged `IVSoftware.OnePage.Portable.Mappable.AgentSkill` enum.
Read the attached guidance on peer discovery, binding promotion and OPID arbitration.
A portable-first component can acquire a platform peer while retaining its
portable binding tag. Inspect both the tag and PlatformContext.

Allocate the default identity once per instance. A declared identity wins over
automatic IDs. Verify the bound OPID and each participant's OnePageId separately.
Admission can establish a different local lookup owner. Check both directions
and retire the superseded automatic entry.
DualKeyLookupIgnore preserves identity while excluding the mapping. Treat the
OPID as a key regardless of the element's position among siblings.

## Staging code-style skills

`IVSoftware.OnePage.Portable.Mappable.Agent.IVSCodeStyleAgentSkill`
in Portable.Interface documents the `StagePendingInterfaceSkills` convention. While the released
Interface lacks a skill, keep the typed lesson in the consuming package under
the intended namespace plus `.Staged`.

Use `ResolveStagedAmbiguity` when a failed build reports an ambiguous reference
such as CS0104 involving `.Staged`. Check whether the upstream declaration has
shipped and compare both contracts, behavior, enum values and guidance. Avoid
masking the conflict with an alias. Once all supported consumers can use the
canonical declaration, migrate references, retire the redundant definition and
unused imports, and verify both source and NuGet builds. Otherwise preserve the
staged declaration and report the compatibility gap.

`NamedAssertionArguments` is demonstrated by `TestClass_Genesis` in the Maui.Mappable
repository. Group checks by the action they verify. Give each argument its own
indented line and align the closing delimiter with the assertion.

```csharp
Assert.AreEqual(
    expected: 0,
    actual: modifications,
    message: "An identical mapping must not request replacement."
);
```

## Follow the two construction paths

Start with `IVSoftware.OnePage.Portable.Mappable.AgentSkill.PlatformPeerDiscovery`.
For the difference between attaching a peer and changing the Tag of an XML binding,
see `AgentSkill.BindingPromotion`. Read both enum fields through `AgentSkillAttribute`
to get the guidance from the DLL.

**Platform first.** The native constructor creates `new OPNameImpl(this)`.
The portable component retains the supplied peer and skips discovery.

**Portable first.** `OPMappableImpl` starts `InitializeAsync` before asking
for a platform type. The current base implementation self-binds synchronously.
An override can still be running during discovery. Await `Ready` for portable
initialization. When `BestPlatformContext` is set, the base constructor calls
the selected type's public `IOnePagePortableContext` constructor with this same
portable instance. With no selection, the component can run headlessly.

Load the platform assembly before constructing the first component you want
to present. In a MAUI builder extension, `RuntimeHelpers.RunClassConstructor`
on a representative type handle can load the assembly without creating a view.
A unique matching platform type can then be inferred. Register any application
policy on the static `Framework.PreviewType` event before construction. Check
the requesting contract and respect prior handling before supplying a choice.

Do not construct a second Impl during portable-first attachment. The platform
must retain the supplied instance. Reaffirming the same peer is benign; replacing
an attached peer or affirmatively assigning null rejects. No discovered peer is
different: headless construction is valid, and later attachment can drain the
existing offline queue.

Common.TypeCache is the existing inventory. It sees eligible loaded types;
a project reference does not prove the platform assembly has loaded. Keep
discoverable component classes public. A preview may supply an absent platform
choice; it must be installed before the construction that needs it.

Portable-first construction passes an IOnePageMappable instance to preview. Candidate arrays preserve
the discovery result; BestPortableContext and BestPlatformContext express choices.
A closed concrete member declaration is authoritative for that class; an interface
declaration anchors its implementers. Without member authority, discovery examines
the instance's most-derived component interfaces. Do not restore the retired
BestUI/BestImpl resolver or invent a second cache.

## Default to the portable application BindingContext

Before adding behavior to MAUI code-behind, identify its portable owner.
Application state, commands, validation, query/filter decisions, result handling,
and operation lifetimes belong in the app's portable business BindingContext
where their contracts permit. Keep that object independent of MAUI assemblies.

The application BindingContext and OPNameImpl have different responsibilities.
The former owns application meaning; the latter owns reusable OnePage component
behavior, identity and peer coordination. Neither needs to inherit from the other.
A native component retains its OnePage peer while its ordinary BindingContext
continues to expose the application model.

MAUI owns rendering, native input translation, UI-thread access and platform
lifecycle work. Keep native handlers small and forward intent through the
existing contracts. Resolve component collaborators by their OnePage identity
and portable interfaces rather than walking native parents or retaining a chain
of concrete controls. A purpose-built typed BindingContext accessor may use the
existing inherited BindingContext as its single home; do not add a parallel
business-context field simply for convenience.

App configuration enums belong together in the existing portable Enums.cs.
Use the selected higher-level composition APIs at the composition boundary;
UseOnePage is not an API supplied by this low-level Mappable package.

## Factory getters: construction, setup, retention

Use the established SVP/SVPH factory-getter practice for app-owned collaborators.
On first access, construct the object, perform the owning class's required setup,
and retain it. Subsequent accesses return that same configured instance.
Setup can include event wiring, schema setup or attachment to the owner's
existing model node. Lazy timing alone does not describe the full pattern.

For new code, use an explicit getter with an if (_field is null) construction
block. Put the nullable underscore/camelCase backing field immediately beneath
the property, at the same indentation with no blank line. Keep a getter-local
helper after the return and name it localSomething. Preserve existing concise
factory getters when no rewrite is needed.

SVP is getter-only retention. SVPH allows replacement and change notification;
a supplied instance can bypass construction, so follow the class's setup
contract, detach old subscriptions and manage replacement ownership explicitly.
These are development patterns, not additional generic OnePage lateral snippets.

The containing instance determines lifetime: a factory getter does not make a
type a process-wide singleton. It does not provide thread safety, disposal or
async readiness. Wire events once per retained instance and release resources
under the existing lifetime contract. Keep asynchronous readiness explicit.

Use OnePage's existing declarative realization/retention for destination views.
A convenience getter must not introduce a second view factory, replace the
canonical Framework.Model root, or restore identity mutation in observation-only
getters. Each retained view keeps its own mutable application state.

## Bind and admit the actual objects

XBoundObject supplies BuildNestedEnum, runtime enum/object bindings and the
underlying DualKeyLookup. OnePage supplies its OPID vocabulary and integration.
Reuse those owners instead of writing another enum walker or object registry.

`Framework.Model` is one stable public XElement root. Configuration can populate
it without replacing it. `XOP` is a component node; `ReverseLookupXBA()` finds its
bound attribute. Interface beta.9 removed the XBA property from IOnePageMappable.
The bound attribute's tag can expose the platform lateral while that lateral forwards
back to the same portable owner. XML text does not preserve that live tag.

### Naming and OPID arbitration

**An OPID is a key, never an index.** See `AgentSkill.OpidIsAKey`. Preserve the
physical ordering chosen by the model owner. Assign custom automatic keys before admission
with `WithCustomAutoId<T>()` and check the live owner against `XOP.ToOPID()`.
Decks admitted as 42 then 7 should stay in that order.

Use `AgentSkill.AutomaticAttributeNaming` when binding a component to an XOP.
If stripping Impl and collecting initials yields an empty name, use the
original type name in lowercase. The type Impl yields impl.

Use `AgentSkill.GenesisIdentityArbitration` for OPID precedence. One distinct
declared identity wins over automatic IDs. Distinct declarations conflict.
Check each participant's OnePageId and XOP.ToOPID() in both construction orders.

See `AgentSkill.IdentityWithoutIndexing` for the explicit exemption.
An enum marked `[DualKeyLookupIgnore]` can supply the winning OPID to multiple
components in one tab. Each can retain its own XOP. When an ignored winner
replaces an indexed automatic ID, withdraw the provisional mapping by XOP.

For deterministic identity scenarios, mark the test `[DoNotParallelize]` and use
`using var te = this.OnePageTestableEpoch();`. Keep the typed handle. Its
`te.ResetEpoch();` restarts GUIDs, timestamps and the shared OnePage ID sequence
at their initial values. The first automatic ID is `0x10000000`. A plain
`TestableEpoch()` controls only GUIDs and timestamps.

Reset leaves the model intact. Retire fixture-owned entries before reusing IDs.
Preserve the manager binding and retained tab lookups. Clearing the XML root
alone cannot reset the static manager or its indexes.

### Self-binding by composition

When a private mappable supplies the XOP for a public owner, let the owner
bind itself. In [OPDualKeyLookupImpl](Collections/OPDualKeyLookupImpl.cs),
the private implementation skips self-binding. Once the field is assigned,
the dictionary awaits the inner readiness task and calls `WithSelfBind` on
itself. Its own `Ready` includes that binding. This order lets XOP forwarding
work even when the await completes synchronously. Verify that the `opdkl`
attribute's `Tag` is the dictionary by reference, before and after admission.

Assign the declared OnePageId through the public owner before setting PXOP.
Admission can adopt an existing canonical XOP for that identity. Verify reference
identity as well as XML shape; adding an already-parented XAttribute by cloning
would discard the bound attribute's runtime semantics.

The OnePage lookup wrapper is OPDualKeyLookupImpl. Framework can upgrade a plain
DualKeyLookup when it is bound. Observe the retained owner, not a retired original
instance, when checking vetoes or lookup changes.

## Framework.Model is decoupled from the platform visual tree

Treat Framework.Model as the portable logical composition graph. Enum identities,
XElement ancestry and XBoundObject bindings connect collaborating instances.
The root and logical identities are available independently of a MAUI window,
handler or visual parent chain.

MAUI's visual tree describes native presentation. Framework.Model describes
logical relationships and supplies the addressable ancestry through which
OnePage collaborators coordinate. Compose its actual XOP nodes intentionally;
changing a Grid or native parent must not silently redefine logical ownership.

Runtime bindings may expose a platform lateral as well as portable collaborators.
Decoupling does not mean every bound object is platform-free; it means the
logical graph and its identity/coordination contracts do not require MAUI's
visual hierarchy. XML text alone cannot recreate those live runtime bindings.

This is why portable application behavior can be exercised separately from
rendering. Headless Mappable construction is supported; that fact alone does
not prove every higher-level demo or feature is runnable headlessly.

## Pattern witness: the streamlined NavSearchBar demo

Observed in the December 12, 2026 source, not a promise that all companion APIs
are implemented by Mappable itself. Clickables, NavSearchBar, Views and Deck
supply the higher-level contracts used here.

The app's portable MainPageBindingContextBase is bound at Framework.Model under
the app attribute and implements IOnePageClickableSink. It retains one
OPClickableSinkImpl through a factory getter. That helper records the owner's
visit, guards duplicate reentry, and relays the original clickable sender and
the same ClickableEventArgs to the overridable application entry point:

    OnDescendantClickableEvent(IOnePageClickable sender, ClickableEventArgs e)

The NavSearchBar MainPageBindingContext override is the app's common place to
interpret descendant input. It calls base, checks e.Handled, switches on
e.EventType, then on sender.OnePageId. Preserve the explicit case breakouts;
the source annotation asks for them. Add application intent here instead of
duplicating per-control click policy in MAUI code-behind.

The portable clickable walker traverses actual XOP.AncestorsAndSelf(), finds
bound IOnePageClickableSink instances, and stops when the same args become
handled. It does not walk MAUI visual parents. Preserve sender, args, Caller,
Visited and handling state through the existing pipeline. Where an existing
stack ItemClickedCommand handles input locally, keep that first-refusal path
and allow unhandled input to continue to ancestor owners.

The demo uses non-generic UseOnePage() for MAUI setup and AttachOnePage() after
InitializeComponent. Framework.Tabs supplies the existing lookup scope. Enum attributes declare drawer edges, glyphs and
templates. The portable handler selects configurations with
MenuDrawer.Present<TEnum>() and interprets the selected enum identity.
A native item template renders those choices; its caption is not the identity.

Useful patterns to carry forward:
- Query and filter remain separate operations. The binding context owns pending
  request/result state, rejects obsolete filter text, and settles an old query
  normally before another result owner takes over. Its simulated collection is
  a factory getter. Simulation is not evidence of a real database operation.
- Busy state follows an owned using scope around GetBusyToken(). The portable
  tab presentation retains one configured DisposableHost and publishes first-use and
  final-release transitions; overlapping work does not need competing IsBusy
  assignments. MAUI projects the existing portable state.
- Border feedback uses disposable tokens or a timed operation on the host
  contract. The binding context releases its previous cue under that contract.
  Status, information and ephemeral messages also go through the host.
- The current descendant event API is synchronous and the demo override uses
  async void as an event entry point. The sink walk does not await asynchronous
  work inside that handler. For a branch that claims input before awaiting,
  mark it handled synchronously and retain completion/error ownership in the
  established flow. Do not infer an awaitable routing pipeline from an await
  inside the override.

This centralizes application interpretation while preserving local component
owners and existing native bridges, including the page's current Back handling.
It does not make the main binding context the implementation of every reusable
component or establish complete platform-independent execution of the whole demo.

Source witnesses, relative to the active OnePage source family:
- IVSoftware.OnePage.Portable.Demo/IVSoftware.OnePage.Portable.Demo/Common/MainPageBindingContextBase.cs
- IVSoftware.OnePage.Portable.Demo/IVSoftware.OnePage.Portable.Demo/NavSearchBar/MainPageBindingContext.cs
- IVSoftware.OnePage.Portable.Demo/IVSoftware.OnePage.Portable.Demo/NavSearchBar/Enums.cs
- IVSoftware.OnePage.Portable.Clickables/IVSoftware.OnePage.Portable.Clickables/OPClickableSinkImpl.cs
- IVSoftware.OnePage.Portable.Clickables/IVSoftware.OnePage.Portable.Clickables/OPClickableImpl.cs
- IVSoftware.OnePage.Portable.Deck/IVSoftware.OnePage.Portable.Deck/OPTabPresentationImpl.Services.cs
- IVSoftware.OnePage.Maui.NavSearchBar/IVSoftware.OnePage.Maui.NavSearchBar.Demo/MainPage.xaml.cs

These source paths are optional inspection anchors, not files bundled into this
package. Use the model above when the developer supplies this guide alone;
check the selected companion's contracts before calling its APIs.

## OnePageSkill.GlyphResolution

When a control shows a fallback initial or a missing glyph, start with
the declaration that supplies the item.

0. **Is a glyph expected?** Check for an explicit `Glyph`. Otherwise, trace
   the effective configuration to the item's actual enum type and member.
   A stack's `OnePageId` identifies the stack. Its configuration supplies
   the button members. If the wrong enum is active, follow
   [`OnePageSkill.BindableConfiguration`](#onepageskillbindableconfiguration).
   Inspect the member for the attribute the control reads. For example,
   `OPButton` looks for `OnePageGlyphAttribute`. If no glyph is supplied
   and the fallback is expected, stop here.

1. **Is GlyphProvider referenced?** Check the restored dependency graph for
   `IVSoftware.GlyphProvider.Portable`. A transitive reference can supply it.
2. **Is the TTF a MauiFont?** Check the app's evaluated `MauiFont` items and
   the built output. A wildcard such as `Resources\Fonts\*.ttf` skips nested
   folders. Include the file once.
3. **Is the font registered at startup?** Follow the actual builder extension
   selected by `UseOnePage()` and the app's `ConfigureFonts` callback. Check
   the filename and alias against the glyph enum's CSS font name. For example,
   `fonts.AddFont("onepage-icons.ttf", "onepage-icons");` registers the alias
   for `StdOnePageIcons`. One registration on the active path is enough.

If those checks pass, inspect the assembly that declares the glyph enum.
It must embed the matching `config.json`. Compare the resolved code point
with the catalog, then verify the icon on the native control. If the button
itself is missing, first check subcomponent discovery and stack membership.

## OnePageSkill.BindableConfiguration

Keep `IOnePageConfigurable` focused on `Configure(Type)`, `Configure<T>()`,
`Configure(Enum)` and `ConfigurationChanged`. Opt in separately to
`IOnePageBindableConfiguration` when the platform needs writable state.
Its properties report current values. A later read cannot reconstruct the
state at the time of an earlier notification.

1. **Identify the owner.** ClickableStack configures its buttons. The deck
   configures its declarations and selects a hot view through
   `SetOnePageHot(Enum)`. Selection alone needs no configuration binding.
2. **Match the XAML value.** Use `Configuration` (`Type?`) with `x:Type` for
   the enum type and `Preset` (`Enum?`) with `x:Static` for an enum member.
   Keep intentional internal setters such as `StackConfig` intact.
3. **Trace both peers.** Check the actual assemblies used by the app.
   The MAUI control declares `ConfigurationProperty` and `PresetProperty`.
   Its wrappers forward through the existing `PortableContext` to the
   portable owner. Both peers opt in. Keep a single owner for state and
   configuration changes.
4. **Exercise each path separately.** Follow each setter to the operation
   it applies. Check initial XAML assignment, a binding update, a repeat
   assignment and direct `Configure` calls. Verify the resulting presentation,
   readback and notifications. A declared property alone proves no behavior.

For a ClickableStack with bindable configuration, supply the enum type
directly in XAML.

```xml
<op:OPClickableStack
    x:Name="DemoStack"
    Configuration="{x:Type bc:DemoStackConfig}" />
```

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
  identity, lookup capture, canonical adoption and peer attachment.
- `IVSoftware.OnePage.Portable.Mappable/OPMappableImpl.Synchronization.cs`:
  declared property exchange and retained synchronization tokens.
- `IVSoftware.OnePage.Portable.Mappable/Events/PreviewTypeEventArgs.cs`:
  enum-first and instance discovery, authoritative typed declarations, candidate
  roles, and existing PreviewType arbitration. Unilateral names and plural
  requirements remain deferred.
- `IVSoftware.OnePage.Portable.Mappable/PortableFrameworkExtensions.Merge.cs`:
  actual-node transfer and lookup ownership.
- The published Interface package owns the contracts; Common owns type inventory.
- `verification/MAPPABLE-BETA3-VALIDATION.md`: all 99 included solution tests
  passed after the surgical headless correction. That is source test evidence,
  not a signed package release or Android/iOS runtime certificate.

The Interface beta.5 cutover is recorded in
`verification/MAPPABLE-INTERFACE-BETA5-VALIDATION.md`: all three test projects
build and 73 Nemesis tests pass. The handwritten suite's clipboard diagnostic
was blocked by the Codex sandbox; do not report that suite as passed.

Check AGENTS.md and enclosing Agent annotations before edits. The maintainer
explicitly authorized the headless constructor guard and current snippet/docs
ticket; that is not standing permission for other protected implementation edits.
Use direct executable test runners, canonical installed dependencies, unsigned
Debug verification and visible warnings under the canonical First Principles.

## Clipboard helpers and verification permission

`IVSoftware.WinOS.MSTest.Extensions` supplies `ToClipboard`, `ToClipboardAssert`
and `ToClipboardExpected` for authoring test limits. The assertions and reviewed
expected values supply regression coverage; clipboard contents are an authoring
aid. Calls retained in test code can still write to the clipboard during a run.
Ask the user for clipboard access before those verifications and explain that
existing clipboard contents may be overwritten. Preserve execution guards and
resolve permission explicitly instead of omitting the handwritten tests or
weakening their assertions. Review generated limits before accepting a baseline.

## Workspace dependency selection and optional imports

CloneMaster/V2 supersedes the legacy `OnePage.Source.prop(s)` dependency-selection
scheme. Its migration removes those imports. Reference choices now live directly
in the projects' Debug, Release and DebugNuGet item groups: Debug prefers available
source, Release retains package pins, and DebugNuGet preserves the developer's
selected mixture. Do not recreate the old umbrella import to select dependencies.

Mappable's optional `$(SolutionDir)verification/source-consumer.props` import is
a separate consumer-build hook. It lets a consuming solution isolate generated
outputs and supply its build policy. DebugNuGet dependency selection does not
replace that purpose; retain its existing condition and `Exists` guard.

Agreed December 20, 2026: any remaining optional workspace import must have an
`Exists(...)` condition using the exact existing `Project` path. Check forwarding
`.props` files as well, and retain any existing condition by adding `And Exists(...)`.
This is a safety rule for remaining imports, not a reason to restore the retired
source-selection scheme.

Standalone repositories must evaluate without sibling umbrella files. Preserve
the current NuGet/source reference conditions, dependency versions, and explicit
source selections. Keep required SDK/package imports required; a present but
malformed optional file must still fail normally.

See the [canonical invariant](D:/Codex/IVSoftware/Quatch/Gabriel.Reference/FIRST-PRINCIPLES.md#invariant--optional-onepage-workspace-imports)
and [core field guide](D:/Codex/IVSoftware/Quatch/Gabriel.Reference/AGENT.README.md)
for the XML pattern and verification boundaries. This guidance does not authorize
Git changes, publication, or unrelated project changes.

## Enum-identified events and constructor-time host admission

FrameworkEventSender.EventId accepts any Enum, including application-owned enums.
RaiseEvent broadcasts the envelope and shared arguments synchronously. Subscribers
interpret their own enum identities; the framework maintains no dispatch registry.
PreviewType is an ordinary broadcast subscriber recognizing its standard identity.

OPTabPresentationImpl completes peer attachment before broadcasting
StdFrameworkEventId.BeforeAddToModel with a fresh CancelEventArgs. Cancellation
leaves the manager unmodified. Admission checks for competing presentations
after subscribers return, then binds to the manager and admits its XOP once.
The underlying tabs and lookup pairs survive presentation removal.
Headless construction follows the same admission contract without a native view.
