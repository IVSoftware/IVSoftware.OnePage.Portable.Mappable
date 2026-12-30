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

**On a serious note:** We strive to avoid breaking changes in all but the most dire circumstances. However, we reserve the right to introduce breaking changes in any prerelease prior to the stable release of 1.0.0.

# Build a OnePage component with OPMappableImpl

**[Install the Visual Studio code snippets](#install-the-snippets)**

Picking up where the [OnePage Interface README](https://www.nuget.org/packages/IVSoftware.OnePage.Portable.Interface/1.0.0-rc.1#readme-body-tab)
left off, we'll use Visual Studio code snippets to build a OnePage component
that derives from `OPMappableImpl`.

Start with **`opportable`**, the Visual Studio code snippet included in this
package. It generates the shared interface and portable implementation.
If you're building for .NET MAUI, the **`opmaui`** code snippet from
`IVSoftware.OnePage.Maui.Mappable` generates the matching native control.

For this example, type **`opportable`** in your portable project, press
**Tab** twice and enter **`StatusView`** for the component name. You can
now use the generated `OPStatusViewImpl` in a portable test or in your app.

```csharp
var status = new OPStatusViewImpl();
await status.Ready;

Console.WriteLine(status.OnePageId);
Console.WriteLine(status.XOP);
```

The first line of output identifies this instance. The second shows the XML
element that connects it to other OnePage components. Its bound attributes
hold live objects, so you can inspect the same component in the debugger.

## What did the snippet generate?

Here are the essential declarations from the expansion, with the partial class
declarations combined and the customization hooks omitted.

```csharp
public enum OPStatusViewId { Create }

public interface IOnePageStatusView : IOnePageMappable { }

public partial class OPStatusViewImpl
    : OPMappableImpl, IOnePageStatusView, IOnePagePortableContext
{
    public OPStatusViewImpl() : this(null) { }

    public OPStatusViewImpl(IOnePagePlatformContext? platformContext)
        : base(platformContext) { }

    public override Enum DefaultOnePageId { get; } =
        OPStatusViewId.Create.Auto();
}
```

The initializer allocates an ID once. Reading the property again returns the
same ID. Add your behavior in another partial class and expose what both sides
need through `IOnePageStatusView`.

OnePage lets you implement the interface yourself. **`OPMappableImpl`** supplies
identity, self-binding, initialization and platform discovery when you want
that foundation.

## Await component initialization

The base constructor self-binds before calling `InitializeAsync`. Ordinary
components resolve their XOP through the selected tab's lookup even before
XML parent admission. Read XOP again after XAML assigns a declared identity,
since the component may have adopted an existing declaration.

`Ready` tracks portable initialization. Await the base hook in an override.
Initialization can start during construction. The native view has its own
layout and rendering lifecycle.

## How does the platform find its partner?

The portable implementation can run headlessly. When you add a MAUI view,
expand `opmaui` from **IVSoftware.OnePage.Maui.Mappable** with the same name.
The view keeps its native base class and your app keeps its binding context.

- **Start from the view.** `new OPStatusView()` passes the control to the
  portable constructor. That exact instance becomes its platform peer.
- **Start from the portable component.** `new OPStatusViewImpl()` starts
  self-binding and can infer a unique compatible peer from loaded assemblies.
  The native constructor receives the existing portable instance.
- **Choose explicitly.** Subscribe to the static `Framework.PreviewType`
  event at startup to resolve a missing or ambiguous choice before construction.

For portable-first construction, make sure the platform assembly is loaded
before discovery. A MAUI builder extension can initialize one representative
type without constructing a view.

```csharp
System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(
    typeof(OPStatusView).TypeHandle);
```

Discovering a peer and joining the model are separate steps. A portable binding
can still point to the implementation after a view attaches. Use
`status.PlatformContext` to reach the peer.

## Give the component a place in the model

Assign a declared `OnePageId` before setting `PXOP` when the application owns
the key. `Framework.Model` is the shared root. Genesis reconciles the identities
of objects bound to the same node and distributes the winning ID to them.
An OPID is a key, never an index.

A scoped dual-key lookup lets you go from ID to element and back. Two scopes
can each have their own `Settings`. Use `[DualKeyLookupIgnore]` when an enum
member should keep its identity without occupying a lookup entry.

## Install the snippets

This package targets .NET Standard 2.0 and uses **OnePage.Portable.Interface
1.0.0-rc.1**. Its five Visual Studio shortcuts are `opportable`, `opbvp`,
`opsvp`, `oplfx` and `opregionendregion`.

Run the Interface package's `tools/Install-IVSSnippets.ps1` to discover
restored templates. For manual installation, open **Tools > Code Snippets
Manager > Visual C# > Import** and select `snippets/opportable.snippet` and
`snippets/one-page.snippet` in this restored package. Type a shortcut and
press **Tab** twice.

## For coding agents

Start with `AGENT.README.md` at the package root and the typed guidance on
`IVSoftware.OnePage.Portable.Mappable.AgentSkill`. Use the installed templates
and published NuGet contracts for component generation. Keep application
behavior portable and native presentation in the platform project.
