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
| OPID / `OnePageId` | The component's enum-valued OnePage identity. | The declaring enum type is part of identity. Equal names or underlying integers in different enum types remain distinct. |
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
2. Set `OnePageId` to the declared enum member.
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
            OnePageId = ExampleViews.Details
        };
        var provisional = component.XOP;

        component.PXOP = canonical.Parent!;

        Console.WriteLine(ReferenceEquals(canonical, component.XOP));
        Console.WriteLine(!ReferenceEquals(provisional, component.XOP));
        Console.WriteLine(ReferenceEquals(lookup, component.DKL));
        Console.WriteLine(Equals(component.OnePageId, lookup[component.XOP]));
        Console.WriteLine(component.PlatformContext is null);
    }
}
```

Each line prints `True` in this portable-only example. The graph stays local to
the example. Application composition installs its completed configuration into
the stable `Framework.Model` root; reading that root alone neither builds a
configuration nor creates components.

`OnePageMappableImpl` also exposes the virtual `OnIdentityInitializing` and
`OnIdentityInitialized` lifecycle. A specialization can set
`InitializingIdentityEventArgs.OnePageId` before calling the base initializing
method. These callbacks run during construction; handlers attached after
construction do not observe that first initialization. The object-initializer
example avoids requiring a specialization merely to supply an identity.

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
