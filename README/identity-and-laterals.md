# Identity and lateral composition

OnePage gives a component an enum identity and a place in an inspectable XML
model. Its portable behavior can execute on its own. A platform counterpart,
when present, shares that identity and model node through portable contracts.
The application's business model keeps its ordinary `BindingContext` or
`DataContext`; it does not have to become a framework base class.

This guide describes the low-level Prisma RC. It does not require a content
deck, manager, native control, or application navigation policy.

## OPID, XOP, PXOP, and DKL

| Name | Meaning | Practical consequence |
| --- | --- | --- |
| `OPID` | The component's enum-valued OnePage identity. | The declaring enum type is part of identity. Equal names or underlying integers in different enum types remain distinct. |
| `XOP` | The component's current `XElement` node. | Read this property after admission: a provisional node can yield to an existing canonical node. |
| `PXOP` | The parent under which the component is admitted. | Assign the intended parent, not the component's own declared node. Before admission, its getter returns `XOP` itself. |
| `DKL` | The nearest containing `DualKeyLookup`, when available. | It relates enum identities and canonical nodes in both directions. A standalone component can have no lookup. |

An `opid` is an `XBoundAttribute` whose runtime value is the actual enum object.
The text shown in the XML is useful for inspection; matching captions or parsing
that text does not replace the bound identity. Other bound attributes can retain
the component and its collaborators. Saving XML text does not serialize those
runtime objects.

The [mappable contracts](../IVSoftware.OnePage.Portable.Prisma/Interfaces.cs) and
[identity extensions](../IVSoftware.OnePage.Portable.Prisma/PortableFrameworkExtensions.cs)
define these operations.

## From provisional identity to canonical admission

`OnePageMappableImpl` starts with an automatically allocated enum value and its
own provisional node. This makes the object usable before its declared place in
the application model is known. It may then adopt a declared identity once;
reaffirming that same declared identity is harmless, while changing it to a
different declared identity violates the identity contract.

When the configuration already contains the desired identity, use this order:

1. Construct the portable component.
2. Set `OPID` to the declared enum member.
3. Find that identity's canonical node in the configuration lookup.
4. Set `PXOP` to the canonical node's parent.
5. Read `XOP` again to obtain the admitted canonical node.

Admission finds the matching child under that parent and merges the provisional
content into it. The existing identity binding, actual bound objects, and child
nodes are retained rather than recreated from XML text. If no matching child
exists, admission adds the component's node under the requested parent.

Setting identity before admission matters when a lookup already reserves that
identity. Admitting the automatic identity first and then assigning an occupied
declared identity is a collision, not a request to adopt the occupied node.
The implementation also supports promotion after admission when the declared
identity is unoccupied; that is a different situation.

Admission respects lookup scope. An identity already owned elsewhere in the same
lookup cannot be admitted as another canonical node. Conflicting bound
attributes are not silently overwritten. Once a declared component is admitted,
`PXOP` is not a general-purpose relocation API; an acquired lookup scope is also
retained. Reaffirming the current parent remains harmless.

These rules are implemented in
[OnePageMappableImpl](../IVSoftware.OnePage.Portable.Prisma/Laterals/OnePageMappableImpl.cs)
and exercised by
[the model peer tests](../IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests/Nemesis_ModelTests.cs).

## A portable-only example

This complete console example builds an isolated configuration graph and admits
one portable component into its declared node. It uses the current public APIs;
no platform implementation is supplied. Keep application configuration enums
together in `Enums.cs` when incorporating the example into an application.

```csharp
using System;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Laterals;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

public enum ExampleRoot { ExampleViews }
public enum ExampleViews { Details }

public static class Program
{
    public static void Main()
    {
        var graph = typeof(ExampleRoot).BuildNestedEnum().WithOPNames();
        var lookup = graph.To<DualKeyLookup>();
        var canonical = lookup[ExampleViews.Details];

        var component = new OnePageMappableImpl
        {
            OPID = ExampleViews.Details
        };
        var provisional = component.XOP;

        component.PXOP = canonical.Parent!;

        Console.WriteLine(ReferenceEquals(canonical, component.XOP));
        Console.WriteLine(!ReferenceEquals(provisional, component.XOP));
        Console.WriteLine(ReferenceEquals(lookup, component.DKL));
        Console.WriteLine(Equals(component.OPID, lookup[component.XOP]));
        Console.WriteLine(component.PlatformContext is null);
    }
}
```

Each line prints `True` in this portable-only example. The graph stays local to
the example. Application composition installs its completed configuration into
the stable `Framework.Model` root; reading that root alone neither builds a
configuration nor creates components.

## Keep identity reads observational

This section describes the current staged
[OnePageMappableImpl](../IVSoftware.OnePage.Portable.Prisma/StdImpl/OnePageMappableImpl.cs)
and [InitializingIdentityEventArgs](../IVSoftware.OnePage.Portable.Prisma/Events/InitializingIdentityEventArgs.cs).
It records the source contract for the almost-literal OPHW migration; the older
examples and discovery descriptions elsewhere in this guide are not verification
of that staged implementation.

`OnePageId` must remain a pure read of `_onePageId`:

```csharp
get => _onePageId;
```

Reading identity must not allocate a replacement identity, bind an attribute,
choose a type, construct a counterpart, or raise a notification. The constructor,
resolver, model inspection, and diagnostic code can all read identity before
initialization is complete. If a getter silently initializes or promotes it,
those reads become hidden mutation points, and their order can change the
construction cascade. A field read makes observation safe without making it a
second initialization mechanism.

This distinction has direct OPHW history. Commit
[6d75c14, "inprog Initializing/Initialized events"](https://github.com/IVSoftware/IVSoftware.OnePage.Portable/commit/6d75c144982d4f1c949b5ef6cad0e87c87f25021)
removed the deck manager's `OnePageId` override that assigned its declared ID
inside the getter. It moved that assignment into an overridable
`OnIdentityInitializing` phase and made the base property nonvirtual. The event
arguments were initially ordinary `EventArgs`; the current typed arguments let
an override supply an identity explicitly. Preserve that separation when
porting or specializing the class.

### Construction order and the explicit identity phase

The current source performs these steps on its normal construction paths:

1. Field initialization supplies the automatic identity and provisional `XOP`.
2. The parameterless constructor performs type resolution and, when selected,
   constructs and attaches the platform counterpart. The overload accepting a
   platform counterpart attaches that supplied object directly.
3. The constructor calls the virtual `OnIdentityInitializing` with the current
   `OnePageId` in `InitializingIdentityEventArgs.OnePageId`.
4. The base initializing method assigns `OnePageId = e.OnePageId`, then raises
   the public `IdentityInitializing` event.
5. The constructor calls the virtual `OnIdentityInitialized`. Its base method
   calls `XOP.SetBoundOPID(OnePageId)` through the existing OPID rules, then raises
   `IdentityInitialized`.

Thus a counterpart can be constructed before the explicit identity phase. These
virtual calls also occur before the derived constructor body. Neither the
getter nor the lifecycle names promise that every collaborator is ready, that
the whole cascade is atomic, or that access from multiple threads is
synchronized. They identify deliberate points in the existing sequential
construction flow.

A derived implementation can choose the argument before calling the base
initializing method:

```csharp
protected override void OnIdentityInitializing(InitializingIdentityEventArgs e)
{
    e.OnePageId = ExampleViews.Details;
    base.OnIdentityInitializing(e);
}
```

It can also call the base first and then assign `OnePageId` explicitly, as the
OPHW deck manager does. That ordering is observably different: the public
`IdentityInitializing` event has already run when the later setter runs.
Assignments remain subject to the existing setter and OPID rules in either
case.

The setter owns the side effects: an allowed change stores the new enum, invokes
`SetBoundOPID`, and raises property notification. Reaffirming the stored value
is benign. The getter owns none of that work. Existing bound-identity and alias
rules still apply; this invariant does not impose a new universal equality
between the field and every previously bound or merged `XOP` identity.

The public initializing event currently observes the argument **after** the
base method applies it. Editing only `e.OnePageId` in an event handler does not
cause the base method to apply that edit again. A handler can make an explicit
allowed property assignment, but the argument is not a deferred commit token.
Subscriptions attached after construction do not receive a replay of either
initial identity event.

### Observations for future verification

These are verification targets derived from the source contract, not checks
executed for this documentation change:

- Repeated identity reads, with no intervening assignment, return the stored
  enum without XML changes, property notifications, lifecycle events, another
  automatic ID allocation, or counterpart construction.
- Both constructor paths reach the two identity phases in the documented order;
  an attached counterpart is already available to the initializing override.
  A normal portable-only construction still reaches both phases.
- A fresh component whose override chooses a declared argument before the base
  call exposes that choice to `IdentityInitializing` and receives its initial
  bound OPID through the existing binding rules.
- A post-base assignment has its distinct notification order. Changing only the
  public event argument is not reapplied, and a late subscription receives no
  initialization replay.
- Identity assignment still follows the existing benign-reentry, immutability,
  and alias behavior. A read-only observation must not be what triggers any of
  those decisions.

## Explicit component events and legacy initialization catch-up

The current staged
[CreateComponentEventArgs](../IVSoftware.OnePage.Portable.Prisma/Events/CreateComponentEventArgs.cs)
retains the caller's enum in its read-only `OnePageId` property, preserving the
OPHW payload behavior. It does not create a component or assign that identity
to an instance. Construction, notification timing, and the payload are separate
concerns.

The current
[OnePageMappableImpl](../IVSoftware.OnePage.Portable.Prisma/StdImpl/OnePageMappableImpl.cs)
has an ordinary field-backed `CreateComponent` event and an explicit instance
`RaiseEvent` method. The method first recognizes
[`MappableEventType.CreateComponent`](../IVSoftware.OnePage.Portable.Prisma/Enums/MappableEventType.cs),
or otherwise recognizes a `CreateComponentEventArgs` argument. It invokes the
instance event synchronously with the supplied sender and original arguments,
sets `handled` to true, and returns those same arguments. When both forms match,
dispatch occurs once. `handled` records recognition of the route, including when
no handler is attached; it does not assert that a component was constructed.
An unrecognized event returns unchanged with `handled == false`.

This instance dispatch does not call the separate static
[`Framework.RaiseEvent`](../IVSoftware.OnePage.Portable.Prisma/Framework.cs)
dispatcher. The constructor's `IdentityInitializing` and `IdentityInitialized`
hooks also do not raise `CreateComponent`. Adding a subscriber alone does not
run it, replay initialization, or defer it until an origin-token scope ends.

The legacy
[OnePageStdMappableOR custom accessor](../../../OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/Laterals/OnePageStdMappableOR.cs)
supplies different timing. It waits for an active `OriginTokenHost` to dispose,
then either invokes the newly added handler immediately when identity exists,
or retains that handler for the first identity assignment. Without an active
token scope, it makes that decision synchronously during subscription. The
first identity assignment raises the retained delegates; an auto-to-declared
identity promotion deliberately does not raise them again. This is initialization
catch-up for each subscriber, with construction-scope deferral where needed.
It is not background scheduling. The newer explicit instance event preserves
its own dispatch behavior; copying the payload does not install the OR accessor
or its token subsystem.

Future verification should observe the following. These are source-derived
targets, not passing test claims for this increment:

- The payload retains the supplied enum, including its declaring enum type,
  without changing a component's `OnePageId` or `XOP`.
- `MappableEventType` dispatch and typed-argument dispatch each invoke an attached
  handler once, retain the exact sender and argument objects, and return the same object.
  Supplying both discriminators still invokes once.
- Recognized dispatch sets `handled` when there are no subscribers; unknown
  arguments with no recognized event name leave it false and notify nobody.
- Subscribing after construction produces no catch-up invocation. Constructor
  identity hooks do not raise the component event, and instance component
  dispatch does not emit a framework broadcast.

## Portable and platform counterparts

`IOnePageMappable` describes identity, model admission, lookup, and property
notifications. Its two context properties expose whichever counterparts are
present:

- `IOnePagePortableContext` owns executable portable behavior and can retain a
  `PlatformContext`.
- `IOnePagePlatformContext` exposes the platform counterpart through portable
  contracts. A platform adapter can delegate identity, `XOP`, `PXOP`, and `DKL`
  to its retained `PortableContext`.

`OnePageMappableImpl.PortableContext` returns the implementation itself. A
portable-only instance normally has `PlatformContext == null`. The interface
contracts do not require an ordinary application's binding context to inherit
from either counterpart, and the low-level implementation does not set a native
`BindingContext` or `DataContext`.

The counterparts form a direct typed relationship. They do not need to find one
another through an application's business-model binding. The
[lateral fixtures](../IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests/Nemesis_Fixtures.cs)
show both construction directions using portable stand-ins for native controls.

### ReverseLookupXBA is the bilateral construction linchpin

**Preserve the original peer binding across the portable/platform handoff.**
The canonical
[`ReverseLookupXBA`](../IVSoftware.OnePage.Portable.Prisma/PortableFrameworkExtensions.cs)
is central to that contract. It finds the existing `XBoundAttribute` by the
actual object in its `Tag`: either the supplied mappable itself or its current
`PlatformContext`. The typed parameter is the shared `IOnePageMappable`
contract. Portable and platform markers must participate in that contract;
similar properties, assignable presentation types, or matching XML labels do
not establish that the same component is bound.

Once the peer binding exists, a handoff retains that exact attribute object.
Its `Tag` can become the platform counterpart while the portable implementation
remains the behavior owner. Both construction directions must preserve those
object relationships. Creating a second peer attribute or another portable
implementation would split the component's identity instead of completing its
bilateral connection. When no peer binding exists yet, attachment creates the
first one; subsequent handoffs preserve it.

The current helper preserves OPHW's first-match rule over the current `XOP`'s
direct bound attributes, in attribute order, using reference equality. It does
not traverse other nodes or change the matching rule to enforce uniqueness.
It is a lookup, not a constructor, type resolver, or attachment operation.

The surrounding construction contract remains essential. For portable-first
construction, the selected platform type's public constructor accepting exactly
`IOnePagePortableContext` must retain the supplied portable instance. For
platform-first construction, the adapter retains the portable specialization it
creates with the supplied platform counterpart; that portable constructor
adopts the counterpart and skips discovery. The lookup does not establish
those reciprocal references by itself.

When replacing an attached platform counterpart,
[`PlatformContext`](../IVSoftware.OnePage.Portable.Prisma/StdImpl/OnePageMappableImpl.cs)
must capture the binding **before** changing the stored platform reference.
Otherwise the helper cannot recognize the attribute whose `Tag` is the previous
counterpart. The setter then retags that captured attribute rather than adding
a competing binding under the new counterpart's name.

Concrete future verification targets are below. They record the source contract;
they have not been executed for this documentation increment:

- In each construction direction, the platform retains the original portable
  instance, `portable.PortableContext` remains that same implementation, and
  `portable.PlatformContext` identifies the original platform counterpart.
- Both counterparts expose the same canonical `XOP`. An existing peer attribute
  survives the handoff by reference, with its `Tag` referring to the platform
  counterpart afterward. Initial attachment without a binding creates only one.
- Construction does not add a second portable implementation or an extra peer
  attribute, and reaffirming the same counterpart does not create either one.
- Replacing the platform counterpart retags the original attribute by reference;
  the retired counterpart is no longer the peer exposed by that binding.

## Optional discovery and the constructor contract

The parameterless `OnePageMappableImpl` constructor asks for an optional platform
type through `ActivatePlatformTypeEventArgs`. Its conventional name comes from
the portable type name: for example, `DetailsImpl` seeks `Details`.
`OnePageDiscoveryHintAttribute` can supply ordered explicit names.

Discovery reads Common's maintained loaded-type inventory and filters it to
concrete, closed classes implementing `IOnePagePlatformContext`. A unique
matching name supplies `BestMatch`. An ambiguous name leaves it unset; a
differently named subclass does not silently replace the conventional match.
This is type discovery, separate from XBoundObject's enum nesting and XML graph
construction.

`Framework.ActivatePlatformType` gives the developer the existing arbitration
point before construction: inspect `Candidates`, choose `BestMatch`, or set it
to `null` to leave the component portable-only. A temporary subscription should
be removed when its owner no longer needs it. No new route registry or separate
type cache is required.

If a type is selected, it must have a **public instance constructor accepting
exactly `IOnePagePortableContext`**. That constructor receives the portable
instance already being created and should retain it. A parameterless
constructor, a constructor taking a concrete implementation, or one taking a
more specialized interface does not satisfy this activation signature. The
selected type must also implement `IOnePagePlatformContext` and be concrete and
closed. Invalid selections are contract violations; no selection is normal.

For platform-first construction, the adapter retains the portable specialization
it constructs through `OnePageMappableImpl(IOnePagePlatformContext)`. That
overload adopts the supplied platform object and skips discovery, so it does not
construct a second platform counterpart. Avoid using portable-backed adapter
properties before that reciprocal connection has been established.

See [activation and name matching](../IVSoftware.OnePage.Portable.Prisma/Events/ActivatePlatformTypeEventArgs.cs)
and [discovery peer tests](../IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests/Nemesis_DiscoveryTests.cs).
The current dependency graph uses Common and XBoundObject for these respective
jobs; it has no TypeExchangeAbstractions dependency.

## Attachment does not mean visible

Assigning `PlatformContext` connects the counterparts, subscribes to platform
notifications, and makes the existing model binding UI-forward when applicable.
It does not select a view, place a native control, or make it visible.

The attached platform object must have no portable owner yet or refer back to
the same portable instance. Reassigning the same platform object does not add a
second subscription. Replacing it transfers the subscription and bound reference
to the new platform object; it does not dispose the old object. Although the
property is nullable to represent absence, assigning `null` after attachment is
not a supported detach operation.

Use `PortableContext` when portable behavior is needed and `PlatformContext`
when platform presentation is needed. A UI-forward model binding does not erase
the portable counterpart or consume the application business model's binding
context. Historical `PreferUI`, `GetInterops`, `OriginToken`, `IOnePageImpl`,
and `IOnePageUI` examples are not the APIs for establishing this RC's pair.

## Notification origins and ownership

The low-level implementation preserves where a property notification came from:

| Notification | What observers receive |
| --- | --- |
| The portable implementation calls its protected `OnPropertyChanged` helper. | `PortablePropertyChangedEventArgs`, with the portable origin and property name. |
| The attached platform counterpart raises an ordinary property notification. | The portable event forwards it as `PlatformPropertyChangedEventArgs`, retaining the original event sender and property name. |
| A portable-origin marker returns through the platform counterpart. | The portable forwarder ignores that returned marker instead of echoing it. |

There is also a synchronous reentry guard around platform forwarding. It does
not supply UI-thread dispatch, general asynchronous synchronization, or automatic
copying of arbitrary property values. Those operations remain with the relevant
behavior and presentation owners.

`WithPropertyChangedInterop` is a convenience subscription to `PropertyChanged`,
not a second binding engine. Its caller owns the subscription lifetime. Replacing
a platform counterpart removes the old platform event subscription, so later
notifications from that old object no longer flow through the portable peer.

The marker types are defined in
[IdentityEventArgs.cs](../IVSoftware.OnePage.Portable.Prisma/Events/IdentityEventArgs.cs).
[Lateral peer tests](../IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests/Nemesis_LateralTests.cs)
exercise portable-only execution, reciprocal construction, replacement, and
notification feedback. These portable checks do not establish Android or iOS
runtime behavior.
