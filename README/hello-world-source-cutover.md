# Hello World source coexistence

The Hello World (HW / OPHW / OG) ecosystem retains its legacy implementation
under `IVSoftware.OnePage.HW.Portable` and descendant namespaces. Its portable
assembly and root namespace use that same identity. The separately existing
`IVSoftware.Portable.OnePage` namespace family retains its identities; it is not
merged into the renamed family.

The maintained Mappable project remains the owner of the
`IVSoftware.OnePage.Portable` namespace; its assembly is now
`IVSoftware.OnePage.Portable.Mappable`. Adding its project reference
makes Prisma available without moving existing Hello World type bindings,
navigation, models, or behavior to Prisma.

Keep these repositories in the following relative checkout layout:

```text
IVSoftware/
  OnePage/
    IVSoftware.OnePage.HelloWorld/
    IVSoftware.OnePage.Portable/
    IVSoftware.Portable.OnePageA/
    IVSoftware.WinForms.OnePage/
  Quatch/
    IVSoftware.OnePage.Portable.Mappable/
```

All 39 project files in the four legacy repositories directly reference
`Quatch/IVSoftware.OnePage.Portable.Mappable/IVSoftware.OnePage.Portable.Mappable/IVSoftware.OnePage.Portable.Mappable.csproj`
through relative paths. All five legacy solutions include this maintained
project, including the secondary CollectionViews solution. Prisma's own test
project already references it. The November 28, 2026 rename aligns the maintained
repository and project filenames with Mappable; the legacy portable project's
solution display name distinguishes its HW identity. Earlier verification below
records the assembly identities used at that time.

This is source coexistence for active development, not a switch to a published
NuGet package. Existing dependency declarations, target frameworks, source feeds,
and external signing requirements remain in force. Shared SQLite and Collections
source dependencies outside these five repositories retain their existing layout.
The neighboring `IVSoftware.OnePage.HelloWorld.Proto.OR` archive and verification
staging copies are outside this cutover.

Namespace availability is distinct from compilation or runtime verification.
The secondary CollectionViews solution contains preexisting missing project paths,
and older projects outside the main solution can have their own target-framework
constraints. This cutover does not authorize general repairs to those projects.
Android verification does not establish an iOS build or runtime result.

## Verification on November 20, 2026

On ASTRALIS, the complete `IVSoftware.OnePage.HelloWorld.sln` Debug build
succeeded with 0 errors and 191 warnings. A comparison of 493 tracked source,
XAML, resource, project, and solution files against their local HEAD revisions
found only the intended namespace changes and reference/identity metadata.
This includes explicitly qualifying three MAUI files' relative
`Portable.SimpleAndFriendly` references to retain their legacy bindings.

All 39 legacy project files directly reference the maintained candidate; all
five legacy solutions include it. The updated Hello World WinForms application
was launched, verified responding, captured, and left running. Its runtime graph
contains `IVSoftware.OnePage.HW.Portable` and Prisma's
`IVSoftware.OnePage.Portable` as separate assemblies. No Git state changes or
remote writes were performed.

The Windows-hosted solution build compiled configured Android, Apple-targeted
C#, and Windows outputs. No Android deployment or Apple-host/device runtime
verification was performed. The six older project files outside the main solution
received reference preparation and the static audit, not a separate full build.
The two preexisting missing project paths in the CollectionViews solution remain
documented above.
