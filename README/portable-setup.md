# Start with the portable foundation

[README](../README.md) · [Tenets](tenets-anyone.md)

The smallest OnePage example needs an enum identity, an XML model, and a portable
component. It does not need a window. Start there, then connect platform
presentation when the application needs it.

## Which name goes where?

| Name | Meaning |
| --- | --- |
| `IVSoftware.OnePage.Portable.Mappable` | The maintained repository, solution, source project, assembly name, and package ID. |
| `IVSoftware.OnePage.Portable` | The preserved root public namespace and the planned listed umbrella package ID. |
| `IVSoftware.OnePage.Portable.StdImpl` | The namespace containing `OnePageMappableImpl`. |

The library targets .NET Standard 2.0. Its source verification applications target
.NET 10. A compatible consumer can use the portable library without referencing a
MAUI, WinForms, WPF, or application-domain assembly.

## Use the maintained source

Open [IVSoftware.OnePage.Portable.Mappable.sln](../IVSoftware.OnePage.Portable.Mappable.sln).
For source development, reference the maintained library project from your
portable consumer, just as the included test projects do. Keep that checkout
arrangement reproducible; source development does not require generating a new
package for every edit.

The [project declaration](../IVSoftware.OnePage.Portable.Mappable/IVSoftware.OnePage.Portable.Mappable.csproj)
defines the selected dependencies and package version. A package declaration is
not evidence that a version has been published. When consuming a released
package, use its actual published version and the same public namespaces.

The dependencies have distinct jobs:

| Owner | Responsibility used here |
| --- | --- |
| XBoundObject | Enum nesting, runtime object bindings, and `DualKeyLookup`. |
| Common | Shared type inventory, discovery support, and policy diagnostics. |
| Threading | The declared threading support dependency. |

TypeExchangeAbstractions is not required by the current foundation. Its typed
portable/platform contracts already supply the lateral connection.

## Your first portable component

This example can run in a console application that references the library. Keep
the enum declaration in the application's `Enums.cs` when incorporating it into
an existing OnePage application.

```csharp
using System;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.StdImpl;

namespace FirstOnePage;

public enum Pages { Home }

public sealed class HomeImpl : OnePageMappableImpl
{
    public string Greeting => "Hello, OnePage";
}

public static class Program
{
    public static void Main()
    {
        var home = new HomeImpl { OPID = Pages.Home };

        Console.WriteLine(home.Greeting);
        Console.WriteLine(home.XOP.ToOPID());
        Console.WriteLine(home.PlatformContext is null);
    }
}
```

In a console host containing no matching platform peer, this prints the greeting,
`Home`, and `True`. The component has a bound enum identity and executable portable
behavior before it joins an application model. A platform peer is optional.

Continue with [Nested Enums 101](nested-enums-101.md) to declare a hierarchy, then
[Framework.Model](framework-model.md) to install it and
[identity and laterals](identity-and-laterals.md) to admit a component to its
canonical node.

## Where does `UseOnePage` fit?

`UseOnePage<TConfig>` is the application-composition entry point described in the
broader OnePage architecture. It is not a method supplied by this low-level RC.
Do not substitute the historical `RunDiscovery<T>()` or `Framework.Home` examples
for this package's current APIs.

At that composition boundary, XBoundObject's existing `BuildNestedEnum` operation
builds the configuration. The completed graph populates the stable portable
`Framework.Model`; presenters consume that model. The
[Framework.Model guide](framework-model.md) demonstrates the low-level operation
without claiming that a platform startup extension has been implemented here.

## Verify the source checkout

From the repository root, the maintained verification entry point is:

```powershell
& .\verification\run.ps1
```

The script restores from installed dependencies, checks their provenance, builds
with unsigned Debug assemblies and visible warnings, and runs the handwritten and
Nemesis suites through the direct executable MSTest runner. It returns on failure.
The declared canonical packages must already be installed; missing packages do
not authorize a local substitute.

Read [the verification receipt](../verification/VERIFICATION.md) for the dependency
versions and results actually checked. The receipt records the earlier
RC-dependency run and final verification against canonical Common `1.1.2`.
Portable source checks do not establish Android or iOS runtime behavior.
