> [!WARNING]
> ```text
>             VERSION 1.0.0 — BETA
>        MORE BETA VERSIONS ARE COMING
>
> ALL METHODS AND PROPERTIES IN THIS PACKAGE --
>        EVEN THOSE BASED ON REAL CODE --
>           ARE ENTIRELY FICTIONAL.
>
>    REFERENCES TO PUBLISHED NUGET BUNDLES
>        IN THE REAL IVS ECOSYSTEM ARE
>            IMPERSONATED...POORLY.
>
>       THE FOLLOWING CODEBASE CONTAINS
>  COARSE WORKING ASSUMPTIONS AND DUE TO ITS BETA
>       NATURE IT SHOULD NOT BE ADOPTED
>                  BY ANYONE.
> ```

# IVSoftware.OnePage.Portable.Mappable

The standalone .NET Standard 2.0 foundation for OnePage identity and lateral
composition. The repository, solution, library project, assembly, and NuGet package
are `IVSoftware.OnePage.Portable.Mappable`. Public namespaces remain
`IVSoftware.OnePage.Portable` and its descendants; Prisma remains the generation label.

Permanent repository home: https://github.com/IVSoftware/IVSoftware.OnePage.Portable.Mappable.git.

The November 28, 2026 breakout separates five portable packages: Mappable,
Clickables, Deck, NavSearchBar, and Views. The IVSoftware.OnePage.Portable
umbrella references those sibling source projects under OnePage (Prisma).
Clickables owns the extracted clickable implementations and sink walker; Views
owns the existing standard-view placeholder. Deck and NavSearchBar are package
scaffolds. Shared contracts and enum vocabulary remain in this foundation.
This source cutover does not publish packages.

For active development alongside the legacy Hello World ecosystem, see the
[Hello World source coexistence arrangement](README/hello-world-source-cutover.md).

The package owns `OPMappableImpl`, the portable/platform contracts, OPID and
XOP admission, low-level notifications, optional automatic lateral discovery and
construction, and the stable canonical `Framework.Model` root. Content decks,
managers, navigation policy, platform controls, and application domain models
remain with higher-level owners.

Type discovery uses `IVSoftware.Portable.Common` and its maintained TypeCache,
with the exclusion policy supplied by the selected Common version. Enum graph
construction uses the existing `IVSoftware.Portable.Xml.Linq.XBoundObject`
`BuildNestedEnum` API. OnePage supplies
its identity integration; it does not supply a parallel enum builder or type cache.

The application business model remains independent of the framework contexts.
The foundation has no platform UI dependency and permits portable-only use.
An absent platform lateral is normal. Actual iOS compilation, trimming/AOT, and
runtime behavior require platform validation beyond this portable increment.

## Extracted portable owners

IVSoftware.OnePage.Portable.Clickables now owns OnePageClickableImpl,
OnePageClickableSinkImpl, and the internal sink walker. Its source references
this Mappable foundation; Mappable has no reverse reference. Shared clickable
interfaces, event arguments and input enums remain here. The gesture, interop
and routing tests now live in IVSoftware.OnePage.Portable.Clickables.Nemesis.Tests
in the Clickables solution and reference its implementation project directly.

IVSoftware.OnePage.Portable.Views now owns OnePageStdViewImpl, preserving its
namespace and placeholder status. TypeResolve.IsValid recognizes that reserved
type by its simple name so Mappable does not depend on the Views assembly.

The foundation retains version 1.0.0-beta.2. The new portable component projects
start at 1.0.0-beta.0. These source changes require consumer rebuilds and do not
replace or publish any previously released artifact.

## Contract resolution

`Framework.OnePageTypeResolver.Resolve(opid, contractType)` is the canonical
portable entry point. It chooses a concrete representation before a platform
owner constructs it. The resolver uses Common's loaded-type inventory and has
no independent type cache or platform UI dependency.

For an interface, eligible concrete implementers are considered regardless of
class name. Base types shadowed by more-derived candidates are removed; a unique
remaining type wins. The preference overload accepts
`OnePageLateralPreference.PreferUI` (the default) or `PreferImpl`. Preference only
arbitrates a valid pair containing one exclusive platform context and one
exclusive portable context. It does not resolve unrelated or same-role branches
by taking the first match.

`OnePageDiscoveryHintAttribute` supplies ordered explicit names. Declaration-enum
hints precede the supplied concrete class's hints. Every resolution then raises
the static `Framework.PreviewType` event through `Framework.RaiseEvent` with its
identity, requested contract, compatible concrete candidates and proposed type.
The application may replace `BestUI` or clear it to veto the proposal. The final
choice must be concrete and implement the requested contract.

The top-level `OnePageTypeResolver` remains a thin adapter for callers that
inject an inventory or subscribe to an instance preview. That local event runs
before the application-wide event and uses the same static resolution core.
These APIs live in the maintained foundation; Components no longer supplies a
second resolver or preview-argument type.

## Staged XML vocabulary correction for the next version

The working source restores the OP HelloWorld element and attribute declarations,
including their inline comments, member summaries, and remarks. The element enum
retains the original 26 names in their original order, followed by the existing
Components names `xop` and `mgr`. The attribute enum retains the original eight
names followed by the five additions already used by Components, for 13 names.
Attribute declaration order supplies the established printed XML order through
`SortAttributes<StdOnePageXAttributeName>()`.

The names are shared vocabulary. Declaring `deck`, `mgr`, `opcommand`, or `oproot`
does not import their implementations or move behavioral ownership into this
foundation. The original comments are preserved rather than replaced with short
member-name descriptions.

This correction is prepared in source for the next version bump. The project
now declares 1.0.0-beta.2; this breakout does not publish a package. The
November 18 source adoption described below now lets the four participating
Components/ESP consumers use this maintained source without repackaging the beta.
Build verification disables package generation. At the next package checkpoint,
choose a new version, verify its package and update published-package consumers
under the normal approval rules. A source build does not establish package
correctness or publication.

## OnePage principles and getting started

[Tenets of OnePage](README/tenets-anyone.md) preserves the existing five tenets,
with narrowly scoped corrections for the Prisma generation. Enum nesting is the
operative principle; the three-layer deck represents DirectContent, Outgoing, and
Incoming conceptually. These describe the framework as a whole, while this
portable foundation supplies its low-level identity and lateral contracts.

Start with a portable component, discover the nested enum model, then connect the
two. Each guide explains one part of that path:

| Guide | What you will learn |
| --- | --- |
| [Portable setup](README/portable-setup.md) | Project/package names, a first portable component, source consumption, and the verification entry point. |
| [Nested Enums 101](README/nested-enums-101.md) | How enum nesting reveals a hierarchy and how to inspect its bound identities and lookup. |
| [Framework.Model](README/framework-model.md) | The stable shared root, one-time configuration, and preservation of live model objects. |
| [Identity and laterals](README/identity-and-laterals.md) | OPID, XOP, parent admission, optional platform peers, discovery, and notifications. |
| [From identity to presentation](README/composition.md) | Application binding context, conceptual decks/managers, retained state, and operation ownership. |

The maintainer [README source collection](README/documentation-sources.md) records
the canonical baseline, preserved explanations, and how these guides fill the
historical documentation gaps. Older API examples remain subject to Prisma review.

## Source development and verification

Open `IVSoftware.OnePage.Portable.Mappable.sln` for the maintained foundation and
Nemesis peers. The verification projects reference the library source directly.

The [WinForms Nemesis bench](IVSoftware.OnePage.Portable.Mappable.WinForms.Nemesis.Tests/README.md)
adds real native Button/TextBox lateral verification alongside the portable Nemesis
suite. Both Nemesis suites are included in this solution; the handwritten project
currently remains outside it and is reported separately. Run the native and portable
checks with `verification/run-winforms-nemesis.ps1`; its README describes the optional
handwritten run, installed-package verification and platform limits.

As of November 18, 2026, OPC Portable, OPC MAUI, ESP Portable and ESP MAUI also
reference this project directly instead of the `IVSoftware.OnePage.Portable`
`1.0.0-beta` package. Keep the maintained foundation and both Components
checkouts as siblings under `Quatch`; the ESP repositories remain beneath the
sibling `EchoesSyncProxy` directory. Their explicit relative `ProjectReference`
paths define the reproducible arrangement. Both Components `.slnx` files and
both ESP solutions include the foundation in the IDE build.

The foundation retains its standalone build settings. An explicitly selected
consuming solution can supply its existing `verification/source-consumer.props`
through the conditional import in the project. This is the source-development
arrangement, not a new package feed, package-store override or generated wrapper.

The handwritten baseline preserves the applicable HelloWorld `Test_GenXOP`
method, including its two Subtests and inline XML expectations. Its project README
records the source and intentionally omitted platform/obsolete/high-level suites.
Additional generated coverage is kept in a separately named Nemesis peer project.

Verification uses the direct executable MSTest runner, installed canonical
nuget.org packages, unsigned Debug assemblies, and visible compiler warnings.
`verification/NuGet.Offline.Config` is an invocation-only source configuration
for installed-package verification; it does not redirect package storage or
provide a substitute feed. The normal repository source is nuget.org.

The package configuration follows SQLiteMarkdown's metadata, versioning, README,
icon, MIT license, embedded symbols, and external Release signing conventions.
Iterative verification disables package generation. The earlier RC packaging
checkpoint is recorded in `verification/VERIFICATION.md`. No new package is
generated, installed, copied to a feed or published by the source-adoption work.

See `verification/VERIFICATION.md` for executed checks and the source-extraction
delta. The current foundation build and direct runners passed one handwritten
and eighteen peer tests, including seven resolver tests. Those portable results
do not establish component or native application behavior, Android/iOS runtime
behavior, or package publication.
