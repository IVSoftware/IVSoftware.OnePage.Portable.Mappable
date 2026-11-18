# Tenets of OnePage

These are the framework-wide tenets of OnePage. The Prisma portable RC supplies
identity, XML model, and lateral contracts. Decks, managers, view selection, and
transitions belong to higher-level composition. The three-layer deck explanation
below describes transition roles without fixing their physical implementation.

## Tenet 1: Visibility Can Be Expressed as Identity

> In any well-formed OnePage collection—such as a deck of views—only one element is "hot" at a time.  
> This active state is declaratively represented by an enum value.  
> The mapping from enum to visibility is not incidental; it is the core binding.  
> The enum doesn’t merely describe the view—it selects it.

### Interpretation

- `IsVisible` is not a behavior—it is a reflection of state.
- Enum-driven identity forms the *source of truth*.
- `OneHot` is a declarative property, not an imperative effect.
- Visual models (e.g., a deck of cards) reinforce the principle: each has a distinct identity, and only one is pulled face-up to the top of the deck.
- Enum-driven identity is fluid across otherwise unrelated enum types—
a pattern known as enum polymorphism—to rotate views, simulate interaction, or coordinate states.

### Implications

- Minimal runtime logic required—binding handles the heavy lifting.
- Declarative, portable, and easily testable.
- Avoids boilerplate visibility toggling.
- Enables consistent UI behavior across platforms.
- Reduces coupling between platform views and portable logic.

> **This is not just a way to manage visibility—  
> it is the OnePage way.**

___

## Tenet 2: Hierarchy Is Identity, Discovered

> Navigation is not a sequence of pushed views—it is the shape of the application itself.  
> OnePage does not simulate a stack; it reveals a tree.

### Interpretation

- View hierarchy emerges naturally from enum nesting.
- Enum values represent views. Nested enums express containment.
- Navigation structure is described declaratively—by the shape of the nested enum model.

Nesting is the operative principle: related enum declarations can be flat in C#
and nested in the discovered model.

### Mechanics

- XBoundObject's `BuildNestedEnum` discovers that nesting and builds it into an `XElement` tree.
- Each node is bound to a OnePage ID (enum value) via `XBoundAttribute`.
- The configuration root is bound to a `DualKeyLookup` for O(1) access in either direction:
  - From enum → node
  - From node → enum

### Benefits

- No fragile stacks or complex routers required to describe the hierarchy. Operation-owned return history remains a separate concern.
- Portable logic and platform views align naturally—no glue code required.
- Fully introspectable. Fully testable. Human-readable.
- Declarative structure ensures consistency between UI and business model.

> **Hierarchy is not constructed—it is revealed.**

___

## Tenet 3: Transitions Are Declarative, Not Procedural

> View changes are not effects to be performed—they are *states to be expressed*.  
> OnePage orchestrates transitions through declarative intent.

### Interpretation

- The `OnePageHot` property expresses which view should be visible.
- The deck represents three roles in the transition lifecycle:
  - `DirectContent`: the persistent, design-time content, when supplied.
  - `Outgoing`: the superimposed hot view transitioning out.
  - `Incoming`: the superimposed hot view transitioning in.
- These are not views to be added or removed—they are *roles*, contextually assigned.

### Layout Model

- A OnePage deck has three layers, represented conceptually as:
  1. **Base Layer:** `DirectContent`
  2. **Middle Layer:** `Outgoing`
  3. **Top Layer:** `Incoming`

- Incoming and outgoing are roles that can change between transitions. The presentation owner supplies their realization and animation.

- Only one view is "hot" at a time—the one that matches `OnePageHot`.

### Implications

- Transition logic is reduced to a single state expression.
- Portable implementations remain unaware of animation details.
- Platform components can add polish (animations, effects) without extra glue.
- Design-time surfaces stay intact—no overrides or special cases.

> **Transitions are not something you perform—they are something you express.**

___

## Tenet 4: Replaceable by Design

> OnePage defines what a component should do, but not how it should do it.  
> Every functional element—from buttons to transitions—is described by an interface.

### Interpretation

- Every part of the system has a contract. The Prisma portable foundation exposes `IOnePageMappable`, `IOnePagePortableContext`, and `IOnePagePlatformContext`; higher-level components supply their own contracts.
- Default implementations are provided, but never enforced.
- Portable logic targets the interface, not the concrete class.

### Implications

- Developers can substitute alternate implementations without modifying the framework.
- Composition and inheritance are both supported: use `is-a` or `has-a`, depending on context.
- Platform features (like animations) can be composed through contracts supplied by their presentation owner.

> **Flexibility is not an escape hatch—it is the default.**

___

## Tenet 5: Testable from the Ground Up

> Components are decoupled not just for flexibility—but for verification.  
> OnePage enables unit testing at every level of abstraction, without platform dependencies.

### Interpretation

- Portable implementations reference only portable interfaces.
- Platform components are optional and swappable—they do not gate logic execution.
- Even view-layer interactions (e.g., visibility, hot transitions) can be tested using mocks.

### Implications

- Unit tests can be written in portable test projects.
- No UI framework is required to simulate view state or behavior.
- Test coverage extends seamlessly from business logic to UI coordination.

> **If a component has a contract, it can be tested.**


---

### Ready to Dip a Toe In?

If you've made it this far, you're probably itching to try it for yourself. But first, a few natural questions may arise:

- *How do I define a deck using enums?*
- *Where do I put portable logic vs. UI controls?*
- *Do I need special attributes or can I just start typing?*
- *How do I build the model from enums and wire up a UI control?*
- *Can I really get navigation, overlays, and buttons without writing visibility code?*

You're not alone. The answers are both simpler and richer than you might expect.

> 💡 When you're ready for a Hello World,  
> 👉 [**Click here**](nested-enums-101.md) to start working with **Nested Enums 101**—  
> and see the magic of OnePage begin.

___

## Appendix: Emerging Patterns (Probationary)

The following ideas and code snippets are preserved as historical, probationary
patterns. `PreferUI`, `GetInterops`, `IOnePageImpl`, and `IOnePageUI` are prototype
names, not APIs supplied by the Prisma portable RC. Platform attachment can
provide a UI-facing bound reference, but attachment does not establish visibility
or a permanent binding.

### Visibility-as-Contract (VAC)

> A declarative preference—expressed at strategic call sites—that binds or instantiates visual identity on demand, promoting that lateral as the canonical reference point from then on.

- **Trigger**: Called intentionally (not event-driven)
- **Effect**: Elevates `IOnePageImpl` to `IOnePageUI` where valid
- **Caching**: The XBoundAttribute.Tag can refer to the attached platform lateral; that attachment is replaceable
- **Outcome**: Accessors can prefer the attached visual lateral; this does not itself select or show a view

#### Example: Visibility-biased iteration

```csharp
public IEnumerator<IOnePageClickable> GetEnumerator()
    => _clickables.PreferUI().GetEnumerator();
```

- A call may realize or bind the platform lateral.
- Later calls can reuse that lateral; bound does not mean visible.

> "Visibility is not a behavior—it is a contract, honored at call sites."

---

### Genesis Echo

> A structural activation pattern that mimics Genesis, but is driven by portable logic rather than passive XML change.

- **Origin**: `PreferUI` internally calls `GetInterops`
- **Scope**: Binds or instantiates on demand, within a valid deck context
- **Key Difference**: Genesis responds to change; this **requests realization**
- **Philosophical Note**: Genesis is the first breath. Genesis Echo is the **will to be seen**.

> "If Genesis is the heartbeat, Genesis Echo is the choice to appear."

```csharp
var ui = mappable.PreferUI();
```

> This moment may silently instantiate a platform lateral, changing the live model.

