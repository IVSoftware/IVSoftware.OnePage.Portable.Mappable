# Release notes

## 1.0.0-beta.6

- **Await portable initialization.** `OPMappableImpl.Ready` gives startup code an
  explicit point to await before using an initialized component. For a component
  generated from `opportable`:

  ```csharp
  var component = new OPStatusViewImpl();
  await component.Ready;
  ```

- Correct startup timing: the readiness task is available throughout construction
  and is signaled after the component's `InitializeAsync` work finishes.
- Improve Genesis synchronization as model nodes and bound objects join the
  framework. Identity arbitration and scoped dual-key lookup updates keep the
  selected OPID and its XOP lookup coordinated.
- Preserve composed dictionary self-binding through the public
  `OPDualKeyLookupImpl` owner after its inner initialization is ready.
- Retain Interface `1.0.0-beta.9` and XBoundObject `2.1.3-beta.0`. Interface
  continues to own the canonical snippets and manual installer.

Verification for this preparation covers version metadata, project XML and
documentation. Build, test and signed-package verification remain separate;
historical results below apply to their recorded increments. Beta releases
provide no stable API guarantee; publication remains a separate step.

## 1.0.0-beta.5 — prepared December 20, 2026

- Depend on published `IVSoftware.OnePage.Portable.Interface` `1.0.0-beta.9`
  and `IVSoftware.Portable.Xml.Linq.XBoundObject` `2.1.3-beta.0`.
- Expose the initialization task through `Ready`; the base initialization hook
  owns self-binding. Composed dictionaries bind the public owner after their
  inner delegate is available.
- Retain the static `Framework` model owner and current OPID arbitration and
  upgrade handling.
- Use Interface's glyph catalog and retire the former direct GlyphProvider
  dependency and redundant glyph resource.
- Consolidate shipped snippets and the manual installer in Interface beta.9.
  Its curated bundle provides `opportable`, `opmaui`, `opxbvp`, `opbvp`, `opsvp`,
  `oplfx`, and `opregionendregion`. Mappable's older `opportable` and `bvp` files
  remain in source and are excluded from this package.
- Correct conflicting dependency, namespace, construction and snippet clauses
  in the existing README and field guide. Preserve the beta disclaimer.

Beta releases provide no stable API guarantee. The historical beta.4 and beta.3
test results below do not validate this increment. Final build, package and
consumer verification are separate publication gates. The December 20 readiness
check compiled the library in unsigned Debug, then stopped on the handwritten
fixture's missing `IOnePageMappable.Ready` implementation. No test suite ran and
no signed beta.5 archive was generated. The source checkout records the exact
scope in `verification/MAPPABLE-BETA5-READINESS.md`.

## 1.0.0-beta.4 — prepared December 14, 2026

- Depend on published `IVSoftware.OnePage.Portable.Interface` `1.0.0-beta.5`.
- Make `OPMappableImpl.DKL` virtual with public get/set accessors and an
  `IOnePageDualKeyLookup` backing field. Preserve lazy ancestor discovery and
  property-change notification; scope owners can override or assign the provider.
- Refresh opportable from the authored bundle, including the contract literal,
  OP credential declarations, DefaultOnePageId and XBA overrides. Refresh bvp
  from the authored ivsoftware-21 bundle and retain current Interface imports.
- Read `[OnePageType<T>]` from `Interface.Mappable.Attributes`; retain original
  `[OnePage<T>]` declarations and ThrowHard handling for conflicting declarations.
- Add `PreviewTypeEventArgs(Enum opid)`, sharing discovery with the existing
  instance constructor and preserving PreviewType arbitration before construction.
- Keep unilateral names and plural requirements as deferred metadata; compile
  out HasOrderedCandidates. No ordered-alternative resolver is introduced.
- Include the canonical bvp snippet alongside opportable.
- Retain canonical XML-name enums, the InterfaceOnly analyzer removal, and
  canonical snippet guidance from this release's earlier preparation.

Earlier cutover validation on ASTRALIS: the library and all three included test projects built
in unsigned Debug. All 73 Nemesis tests passed (62 portable, 11 WinForms),
including the combined bootstrap/default/generic-type annotation. The handwritten
runner aborted because its existing clipboard diagnostic was denied by the
Codex sandbox; a complete solution-suite pass is not claimed. Existing warnings
remain visible. See `verification/MAPPABLE-INTERFACE-BETA5-VALIDATION.md`.

That test result predates the final virtual DKL accessor change and authored
snippet refresh. Final preparation checked the audit-call compatibility, source
XML, package item rules, and snippet expansion statically. The developer's fresh
signed Release BOK and regenerated beta.4 package are the publication handoff;
do not reuse an older package built before these changes.

No signed Release/package generation, deployment, publication, or app launch
was performed for this cutover. Historical beta.3 results below are separate.

## 1.0.0-beta.3 — prepared December 12, 2026

- Restore documented headless construction: absence of a discovered platform peer
  no longer becomes an invalid null assignment. Explicit null assignment still
  rejects, and later valid attachment retains the original node/binding and
  replays pending state once.
- Package the canonical `opportable` scaffold with current Interface imports,
  shared `IOnePageName` contracts and `OPNameImpl` naming, paired with `opmaui`
  from IVSoftware.OnePage.Maui.Mappable.
- Add concise OnePage onboarding and a packaged AGENT.README.md field guide for
  portable ownership, declarative enums, XBoundObject and lateral scaffolding.
- Retained the interface-only analyzer at that checkpoint; it is removed in the
  beta.4 changes above. The instance-discovery contract remains unchanged.

Validation: all 99 tests in the four included developer-solution suites passed
on ASTRALIS after the headless correction. Generated snippet verification is
recorded separately under verification/snippets. Platform runtime and signed
Release/package verification are separate from that unit-test result.

Prepared source is not evidence of NuGet publication.

## 1.0.0-beta.2

- Expose validated OnePageId assignment and PXOP admission through IOnePageMappable.
- Assign the declared OPID before setting PXOP so admission can adopt the existing
  canonical XOP for that identity.
- Custom IOnePageMappable implementations provide both setters; platform peers
  can forward them to their portable context.
