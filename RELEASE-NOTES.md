# Release notes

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
