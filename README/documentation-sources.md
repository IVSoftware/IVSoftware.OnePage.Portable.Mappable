# OnePage README source collection

Local documentation intake, November 18, 2026. This collection preserves the
existing explanations for the Prisma generation. It is a source map and review
record, not a new specification or evidence of completed consumer migration.

## Preserved tenets

[Tenets of OnePage](tenets-anyone.md) carries forward the existing five tenets
and their voice. The baseline is
[the canonical portable tenets](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/tenets-anyone.md).
The original file remains unchanged.

The locally available history establishes the same content through these moves:

- OnePageA commit `aa5611b`, July 8, 2025: `README/tenets-anyone.md`.
- Portable commit `a7e9ee9`, August 19, 2025:
  `IVSoftware.OnePage.Portable/ReadMe/tenets-anyone.md`.
- Portable commit `245e6b2`, August 20, 2025: the final rename into the current
  `IVSoftware.OnePage.Portable/README` directory.

The content blob is `ffee00a8f6d972591461d099bf5820ec534df79c` in each case.
The baseline file's SHA-256 is
`B394103F5FE1CC4AD4D1D2C430709ABC42D335F9D233C46579B55D56077901C0`.
No competing text revision was found among the available local refs. The exact
`IVSoftware.Portable.OnePageA.Proto.OR` checkout shown in the supplied screenshot
is unavailable locally; this intake does not claim to have inspected its remote
contents or established which version is latest online.

The Prisma copy changes only factual or scope problems:

- Distinguish framework-wide tenets from this low-level package's responsibilities.
- Use XBoundObject's current `BuildNestedEnum` vocabulary and preserve enum
  nesting as the operative principle. Declarations can be flat in C# and nested
  in the discovered model; the configuration root need not be named `deck`.
- Preserve the conceptual three-layer deck: `DirectContent`, `Outgoing`, and
  `Incoming`. These express transition roles without fixing physical slot names
  or a manager implementation. Operation-owned return history remains separate
  from the declared hierarchy.
- Use the RC's actual portable/platform interface names in the contract examples.
- Retain VAC and Genesis Echo as probationary historical material. Their prototype
  API spellings are not current RC APIs; attachment is replaceable and does not
  establish that a view is visible or that later access has no cost.
- Restore the original tutorial invitation now that Nested Enums 101 has a substantive Prisma guide.

## Existing explanations to carry forward

These are local source documents to consult, not a direction to replace them
with newly written summaries. API examples require checking against the selected
Prisma package before they become current usage instructions.

| Source | Material to preserve | Review boundary |
| --- | --- | --- |
| [Portable main README](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/README.md) | Enum identity as visible selection; make-before-break continuity; flat enum declarations projected into XML. | Historical package and attribute names; incomplete links; higher-level presentation examples. |
| [Behavioral tenets](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/tenets-behavioral.md) | Executable portable logic; optional platform laterals; developer arbitration; origin/reentry rationale; canonical identity. | Earlier interface, construction, discovery, and routing APIs. Preserve the explanation before adapting examples. |
| [OnePage from the Ground Up](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/onepage-from-the-ground-up.md) | Inspectable `XElement` structure; root change observation; enum identity; portable/platform peers. | Old modal exit assumptions, startup APIs, and detailed deck/manager mechanics. |
| [Interop](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/interop.md) | XOP identity; portable-only execution; complementary laterals; composition and inheritance. | Older interfaces, constructor requirements, and synchronization examples. |
| [Code patterns](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/code-patterns.md) | Constructor/notification rationale and the portable component's identity. | Earlier type names and binding-context comparisons. The application business model retains its ordinary binding connection. |
| [Property-change propagation](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/property-change-propagation.md) | Explicit notification forwarding and origin handling. | Older `InteropClass` and generic examples; material for a later developer guide. |
| [Dimension principles](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/dimension-principles.md) | Portable/platform sizing boundary and predictable presentation. | Historical sizing prescriptions are not Prisma RC guarantees. |
| [Info text](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/info-text.md) | Contextual guidance, opt-out, and guidance receding as it is learned. | Old persistence and display owners; current eligibility and preferences remain application-owned. |
| [OnePageStd mappable](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/OnePageStd/onepage-std-mappable.md) | Historical identity/mappable documentation. | Check every concrete class and API against the RC before reuse. |
| [Demo FAQs](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/demo.faqs.md) | Explanations grounded in a user's interaction with the demo. | App-specific sample-data, query, clear-button, and guidance promises remain demo history. |
| [WinForms developer README](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.HelloWorld/IVSoftware.OnePage.Winforms.Controls/README.WinForms.Developer.md) | Portable contract versus platform presentation reasoning. | Prototype evidence; platform control recipes do not define portable policy. |
| [HelloWorld README](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.HelloWorld/README.md) | The intended small-step introductory experience. | Historical MAUI bootstrap and attributes need review before reuse. |

The [WinForms.OnePage README](D:/Codex/IVSoftware/OnePage/IVSoftware.WinForms.OnePage/README.md)
repeats a MAUI tutorial despite its WinForms title. The
[HelloWorld.Proto.OR README](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.HelloWorld.Proto.OR/README.md)
has no substantive content. Neither is a stronger documentation baseline.

## Prisma sources and current boundaries

- [Standalone RC README](../README.md) and
  [portable contracts](../IVSoftware.OnePage.Portable.Prisma/Interfaces.cs):
  establish this package's current scope and public interface names.
- [Framework](../IVSoftware.OnePage.Portable.Prisma/Framework.cs):
  the canonical portable `Framework.Model` keeps its root identity.
- [OnePageMappableImpl](../IVSoftware.OnePage.Portable.Prisma/Laterals/OnePageMappableImpl.cs):
  current identity, admission, and lateral attachment behavior.
- [Components.Portable README](D:/Codex/IVSoftware/Quatch/IVSoftware.SasQuatch.Components.Portable/README.md):
  modern ownership and model explanations mixed with dated implementation records.
- [Components.MAUI README](D:/Codex/IVSoftware/Quatch/IVSoftware.SasQuatch.Components.MAUI/README.md):
  platform presentation evidence. Older framework-in-`BindingContext` passages
  precede the current independent-context direction.
- [First Principles](D:/Codex/IVSoftware/Quatch/Gabriel.Reference/FIRST-PRINCIPLES.md):
  current agreed shared-model, application-context, and composition ownership.

Decks and managers can be explained by the coordination they provide. The deck's
three layers represent `DirectContent`, `Outgoing`, and `Incoming` conceptually.
Physical slot names, construction, manager classes, and transition mechanisms
remain unspecified. Existing component/app migration remains separate from the
standalone portable RC.

## Tutorial and link gaps

The older portable main README links to paths that no longer match its file
layout. Its `Needs Review` directory contains these incomplete destinations:

| Existing file | Intake finding |
| --- | --- |
| [nested-enums-101.md](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/Needs%20Review/nested-enums-101.md) | Only a back link; no tutorial content. The tenets' old relative link also missed this location. |
| [framework-model.md](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/Needs%20Review/framework-model.md) | Minimal stub; not a usable current guide. |
| [use-one-page.md](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/Needs%20Review/use-one-page.md) | Minimal stub; not a verified Prisma bootstrap guide. |
| [one-page-frame.md](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/Needs%20Review/one-page-frame.md) | Minimal stub; no current frame contract established. |
| [one-page-frame-dictionary.md](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/Needs%20Review/one-page-frame-dictionary.md) | Historical draft requiring separate review. |
| [component-host-pattern.md](D:/Codex/IVSoftware/OnePage/IVSoftware.OnePage.Portable/IVSoftware.OnePage.Portable/README/Needs%20Review/component-host-pattern.md) | Historical host-pattern draft requiring separate review. |

The historical files remain unchanged. The current guides below fill the useful
reader gaps from the maintained RC's source and existing test scenarios.

## Guides added for the Prisma generation

| Historical gap | Current guide and boundary |
| --- | --- |
| Nested Enums 101 | [The new tutorial](nested-enums-101.md) demonstrates enum nesting, bound identity, and lookup using the existing XBoundObject API. |
| Framework model | [Framework.Model](framework-model.md) explains early root availability, one-time installation, and retained runtime objects. |
| Bootstrap / use-one-page | [Portable setup](portable-setup.md) provides a portable starting point and explains where broader UseOnePage composition belongs. It supplies no unimplemented startup extension. |
| Mappable / interop / component host | [Identity and laterals](identity-and-laterals.md) documents the current contracts, canonical admission, optional discovery, and notification ownership. |
| Frame / frame dictionary | [Composition](composition.md) explains deck and manager roles conceptually; the [nesting guide](nested-enums-101.md) explains current DualKeyLookup use. Historical frame classes are not presented as RC APIs. |

The examples were reviewed against the maintained source and existing tests; this
documentation increment does not claim a new build or execution of those snippets.
The [verification receipt](../verification/VERIFICATION.md) records executed
results and the final-dependency validation boundary. No remote repository or
public-disclosure verification was performed.
