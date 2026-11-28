[◀ OnePage README](../README.md)

# Nested Enums 101

OnePage starts with identities. An enum value identifies a participant; related
enum groups give those identities a discoverable hierarchy. That hierarchy is
operative: it becomes the model that components join and consumers inspect.

"Nested enums" describes the resulting model. The C# declarations can be flat.
When a member's name matches another enum type's name, XBoundObject discovers
that enum's members beneath it. Keep application OnePage configuration enums
together in `Enums.cs`, in portable application code.

## From declarations to a model

This complete example builds and inspects a local graph. It does not install an
application configuration or construct a platform view.

```csharp
using System;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace OnePageExamples.NestedEnums
{
    public enum DemoViews { Home, Scan, Settings }
    public enum Scan { QRCode, Barcode }
    public enum Settings { Apply, Cancel }

    public static class Program
    {
        public static void Main()
        {
            XElement graph = typeof(DemoViews).BuildNestedEnum().WithOPNames();
            DualKeyLookup lookup = graph.To<DualKeyLookup>();
            XElement scanner = lookup[Scan.QRCode];
            Enum identity = lookup[scanner];

            Console.WriteLine(graph);
            Console.WriteLine(Equals(Scan.QRCode, identity));           // True
            Console.WriteLine(ReferenceEquals(scanner.Parent,
                lookup[DemoViews.Scan]));                            // True
            Console.WriteLine(Equals(scanner.ToOPID(), Scan.QRCode)); // True
        }
    }
}
```

The declaration `DemoViews.Scan` leads to the enum type `Scan`; its values become
children of that node. `DemoViews.Settings` similarly leads to `Settings`.
`DemoViews.Home` has no matching child enum and remains a leaf. The default
discovery scope is the root enum's assembly and namespace. Keep names
unambiguous within that scope and avoid relationships that recurse back into
themselves.

`BuildNestedEnum()` belongs to XBoundObject. It creates the graph, binds the root
enum `Type` and a `DualKeyLookup` to its root, and binds an enum value to each
descendant node. `WithOPNames()` then changes those identity attributes from
`id` to OnePage's `opid` vocabulary without rebuilding the nodes or lookup.

The important shape is:

```text
DemoViews
├─ Home
├─ Scan
│  ├─ QRCode
│  └─ Barcode
└─ Settings
   ├─ Apply
   └─ Cancel
```

These identities do not all have to represent views. An application can also
declare command groups and result groups. Their interpretation belongs to the
consumer of the declaration; hierarchy alone does not turn every child into a
navigation destination or prescribe a Back operation.

## The binding is more than the printed XML

A printed node can look like this:

```xml
<node opid="[Scan.QRCode]" />
```

At runtime, `opid` is an `XBoundAttribute`. Its `Tag` contains the actual enum
value; its XML value supplies readable diagnostic text. `ToOPID()` reads that
bound enum, not the bracketed string. `DualKeyLookup` supplies both directions:
`lookup[Scan.QRCode]` returns the node, and `lookup[node]` returns its identity.
Enum type participates in identity, so equal numbers or matching member names
in different enum types do not make them the same OPID.

Serializing and parsing this XML preserves its text and hierarchy, but does not
recreate its runtime tags or lookup object. Build the live graph from its
declarations; use XML output to inspect it.

## Give the application one canonical model

Local graphs are useful for exploration and portable tests. Application
composition installs its completed graph once with
`Framework.CopyModel(typeof(DemoViews).BuildNestedEnum().WithOPNames())`.
Continue through `Framework.Model` afterward. The installation moves the graph's
contents into that stable root, preserving its live nodes and bindings.

[The framework model guide](framework-model.md) explains that lifetime and shows
a complete installation example. The portable foundation supplies identity,
model admission, and lateral composition; higher-level consumers give those
declarations their presentation and operation meanings.

## Implementation and verification

[PortableFrameworkExtensions](../IVSoftware.OnePage.Portable.Mappable/PortableFrameworkExtensions.cs)
implements `WithOPNames()` and `ToOPID()`.
[Nemesis_ModelTests](../IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests/Nemesis_ModelTests.cs)
exercises bidirectional identity lookup, distinct enum types, canonical-node
adoption, and preservation of the generated graph during installation.
