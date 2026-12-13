# Release notes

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
- Retain the packaged interface-only analyzer and current instance-discovery
  contract; refresh verification around those contracts instead of restoring
  retired resolver APIs.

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
