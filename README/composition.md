# From identity to presentation

[README](../README.md) · [Tenets](tenets-anyone.md)

OnePage begins with an enum identity. Enum nesting reveals the structure that
contains that identity. The portable model can then carry a component's behavior
and its connection to an optional platform representation.

These are complementary responsibilities. An application's data model still
describes its own records and operations. The platform view still renders native
controls. OnePage supplies the identity and coordination that let them cooperate.

## Keep the application's binding context

The ordinary `BindingContext`, or `DataContext` on platforms using that name,
remains the application's connection to its business model. Framework behavior
must coexist with it.

In the broader Prisma composition, portable component behavior and the framework
runtime connection are independently optional concerns. Adding one does not
require the other or displace the application's binding context. The low-level
`IOnePagePortableContext` and `IOnePagePlatformContext` contracts describe lateral
participation; they do not make the application's model a platform object.

[Identity and laterals](identity-and-laterals.md) explains the current RC contracts
and the behavior they supply before any platform presentation is attached.

## A deck makes selection visible

The conceptual deck has three layers representing:

| Layer | Role |
| --- | --- |
| `DirectContent` | Persistent, design-time content, when supplied. |
| `Outgoing` | The superimposed hot view transitioning out. |
| `Incoming` | The superimposed hot view transitioning in. |

`OnePageHot` expresses the selected identity. The incoming and outgoing roles can
change between transitions. Keeping the outgoing presentation until the incoming
one is ready preserves visual continuity; animation can then express that same
transfer. Selection policy and animation details have different owners.

The three-layer explanation is a first approximation of the deck. It describes
what the roles mean, without committing this package to a particular set of
physical slots, concrete controls, or transition interfaces. This low-level
foundation supplies identity and lateral participation; a deck supplies the
higher-level presentation behavior.

## A manager coordinates a working surface

A manager provides the common coordination scope for its working surface. It
connects destination selection and shared feedback while retained destinations
keep their own state.

When a destination uses the D2P composition, its own controls and view-specific
state remain with that retained representation. D2P means
declaration-to-presentation. A destination can instead be a simple custom view;
it need not acquire a search bar, a collection, or query/filter behavior.

For example, searching Containers for “Garage,” switching to Items to search for
“wrench,” and returning to Containers should retain “Garage.” Reusing component
implementations does not require sharing those mutable instances between views.

Feedback that serves the whole working surface belongs to the manager's common
scope. That describes ownership, not a requirement for a process-wide singleton
or a particular native layout. Concrete manager and presenter APIs belong to
their own higher-level packages.

## Structure does not decide every interaction

The discovered enum tree establishes identity and containment. Drawer membership,
gesture order, command meaning, and modal return behavior require their own
declarations and operation owners; none follows automatically from a node's place
in the tree.

Back is a neutral return from the modal context. An explicit Save, Apply, or
Cancel result is interpreted by the owning flow. Structural nesting alone does
not establish rollback, persistence, or a universal parent-pop rule.

The portable model, a visible platform view, an accepted local edit, and confirmed
cloud persistence are distinct outcomes. These presentation concepts do not turn
the OnePage foundation into an application data or synchronization owner.

## Clickable sinks own visits and descendant notification

`WalkSinksAsync` awaits sinks along the source's XML ancestry and stops when input
is handled. Each participating sink owns its entry in `ClickableEventArgs.Visited`
and its `DescendantClickableEvent` notification. The walker does not record visits.

The reusable `StdImpl.OnePageClickableSinkImpl` implements the OG decision tree:

```csharp
public virtual Task SinkClickableEvent(object sender, ClickableEventArgs e)
{
    if (e.Visited.Add(this))
    {
        DescendantClickableEvent?.Invoke(this, e);
    }
    else
    {
        this.ThrowHard<InvalidOperationException>(
            "CRITICAL FAULT: Unexpected Reentry");
    }

    return Task.CompletedTask;
}
```

`ThrowHard` comes from `IVSoftware.Portable.Common.Exceptions`. A duplicate visit
is an unexpected reentry fault, not ordinary cancellation. Even if Common's fault
notification is intercepted, the duplicate branch does not notify subscribers again.
Preserve the explicit `if/else` decision-tree style; avoid early returns unless
strictly necessary.

The event sender is the notifying sink; subscribers receive the same event args.
`Visited` records membership, not an ordered history. The set lives with that event
and is not cleared by the relay. This reusable sink does not automatically attach
itself to an XOP or replace an existing sink.

The flow owns asynchronous completion, including intermediate modal interactions.
`ClickableEventArgs` is timing agnostic: `Handled` claims input, and a non-null
flow-defined `Enum? Result` also implies handled input. Neither property signals
completion, and the args own no TCS. A sink owning a flow awaits it through its
returned `Task`; the relay's synchronous event notification alone does not await
asynchronous subscribers. Source and sink contract signatures remain unchanged.
