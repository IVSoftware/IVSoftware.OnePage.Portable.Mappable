# IVSoftware.OnePage.Portable — Prisma RC

The standalone .NET Standard 2.0 foundation for OnePage identity and lateral
composition. The project and repository use the Prisma generation label;
the assembly, NuGet package, and public namespace are `IVSoftware.OnePage.Portable`.

Permanent repository home: https://github.com/IVSoftware/IVSoftware.OnePage.Portable.Prisma.git.

The package owns `OnePageMappableImpl`, the portable/platform contracts, OPID and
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

Open `IVSoftware.OnePage.Portable.Prisma.sln`. Its handwritten and Nemesis peer
projects reference the library source directly. No existing component or app is
rewired to this source in this increment.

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
Iterative verification disables package generation. The final RC packaging
checkpoint writes `IVSoftware.OnePage.Portable.1.0.0-rc.nupkg` to the library's
normal build output; it is not installed, copied to a feed, or published.

See `verification/VERIFICATION.md` for executed checks and the source-extraction
delta. This increment stops at BOK; consumer adoption is a separate ticket.
