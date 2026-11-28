[◀ OnePage README](../README.md)

# The Framework Model

`Framework.Model` is the shared portable `XElement` root for the application's
OnePage model. Every participant can obtain it directly. Its identity lasts for
the process: it is the same object before configuration is installed, while the
application runs, and across sleep and resume.

That stable identity lets an early observer subscribe to the root before the
enum graph exists and keep the subscription afterward. Reading the root does
not build a graph or establish configuration readiness. The composition owner
supplies the completed declarations before operations that depend on them.

## Compose once and retain the published root

The following is a complete example for a fresh process. Its enum declarations
belong together in the application's `Enums.cs`; they are shown alongside the
entry point here so the whole sequence is visible.

```csharp
using System;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace OnePageExamples.FrameworkModel
{
    public enum AppViews { Home, Tools }
    public enum Tools { Inspect, Edit }

    public static class Program
    {
        public static void Main()
        {
            XElement publishedRoot = Framework.Model;
            XElement graph = typeof(AppViews).BuildNestedEnum().WithOPNames();
            DualKeyLookup lookup = graph.To<DualKeyLookup>();
            XElement inspectNode = lookup[Tools.Inspect];

            Framework.CopyModel(graph);

            Console.WriteLine(ReferenceEquals(publishedRoot,
                Framework.Model));                                  // True
            Console.WriteLine(ReferenceEquals(lookup,
                Framework.Model.To<DualKeyLookup>()));               // True
            Console.WriteLine(ReferenceEquals(inspectNode,
                Framework.Model.To<DualKeyLookup>()[Tools.Inspect])); // True
            Console.WriteLine(ReferenceEquals(inspectNode.Parent,
                lookup[AppViews.Tools]));                            // True
            Console.WriteLine(graph.HasAttributes || graph.HasElements); // False
        }
    }
}
```

`CopyModel` returns `void`. Despite its name, it does not clone the live graph:
it moves the source root's attributes and nodes into `Framework.Model`. The
original source root is emptied. The generated descendants, their bound
attributes, and the `DualKeyLookup` remain the actual objects created by
XBoundObject; the published root itself is retained.

Use `Framework.Model` after installation rather than retaining the emptied
source root as an alternate application model. Do not install a freshly built
replacement graph on navigation or resume. Configuration is a once-only
composition step; presenting or revisiting a component uses the retained model.

The source must carry its enum `Type` and `DualKeyLookup` bindings. Installation
also requires that its root attribute names do not collide with attributes
already on the published root. An incomplete, conflicting, or replacement
configuration is rejected before transfer. Calling `CopyModel` with
`Framework.Model` itself is benign; it does not rebuild anything.

## Components join canonical identities

An enum model gives a declared identity one canonical node. A portable component
can begin life with its own provisional XOP, then join the model through `PXOP`.
When the requested parent already contains the component's declared OPID,
admission adopts that existing node and transfers compatible provisional content
to it. Set `PXOP` to the intended **parent**, not to the node the component is
supposed to adopt.

This graph-only example illustrates admission without installing or replacing
the process model:

```csharp
using System;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Laterals;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace OnePageExamples.Admission
{
    public enum Entries { Home }

    public static class AdmissionExample
    {
        public static bool UsesDeclaredNode()
        {
            XElement graph = typeof(Entries).BuildNestedEnum().WithOPNames();
            DualKeyLookup lookup = graph.To<DualKeyLookup>();
            XElement declared = lookup[Entries.Home];
            var portable = new OnePageMappableImpl { OPID = Entries.Home };

            portable.PXOP = graph;

            return ReferenceEquals(portable.XOP, declared)
                && ReferenceEquals(portable.DKL, lookup)
                && Equals(lookup[portable.XOP], Entries.Home);
        }
    }
}
```

The same parent-admission rule applies beneath the installed canonical root.
Preserving its declared node keeps enum lookup and attached runtime objects in
agreement. A component's provisional node may yield to that declared node;
consumers should obtain the admitted node through its current `XOP`.

## Inspect the live model

The model remains ordinary LINQ to XML. Traverse `Elements()` and
`Descendants()`, inspect `Parent`, or subscribe to `Changing` and `Changed` at
the root. These are `System.Xml.Linq` events, including notifications from
descendants. They describe XML changes; the composition owner still determines
when a multi-step operation is complete.

Runtime bindings add meaning to that structure. `root.To<DualKeyLookup>()`
retrieves the lookup bound to the root. `node.ToOPID()` retrieves the enum bound
to a node's `opid` attribute. Printed XML is useful evidence of structure, but a
parse of that text does not restore the bound objects.

The root is portable and available independently of a platform presenter,
application instance, or dependency-injection lookup. It is the common place
where OnePage participants meet, while application business state and
higher-level presentation and navigation policy retain their own owners.

## Implementation and verification

[Framework](../IVSoftware.OnePage.Portable.Mappable/Framework.cs) owns the stable
root and installation preflight.
[PortableFrameworkExtensions](../IVSoftware.OnePage.Portable.Mappable/PortableFrameworkExtensions.cs)
implements identity vocabulary and bound-content transfer.
[OnePageMappableImpl](../IVSoftware.OnePage.Portable.Mappable/Laterals/OnePageMappableImpl.cs)
owns provisional-to-canonical admission.
[Nemesis_ModelTests](../IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests/Nemesis_ModelTests.cs)
checks retained root subscriptions, original nodes and attributes, lookup
identity, admission, and rejection without partial mutation.
