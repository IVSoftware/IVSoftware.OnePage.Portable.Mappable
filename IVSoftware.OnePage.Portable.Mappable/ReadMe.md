# IVSoftware.OnePage.Portable.Mappable

Give your component a portable home. `OPMappableImpl` supplies its OnePage identity,
XML model node, peer attachment, and Property Changed Interop (PCI), leaving your
class free to concentrate on its own behavior.

## Use the snippet

The package includes `snippets/opportable.snippet`. Find it in the restored package
folder, normally beneath `%USERPROFILE%\.nuget\packages`.

In Visual Studio, open **Tools > Code Snippets Manager**, select **Visual C#**, and
import the file. Then type `opportable` in your C# file and press **Tab** twice.
Replace `Name` with your component name, such as `StatusView`, and add
`using IVSoftware.OnePage.Portable.Mappable;` to the file's using directives.
The [Visual Studio import guide](https://learn.microsoft.com/en-us/visualstudio/ide/walkthrough-creating-a-code-snippet?view=visualstudio)
walks through the same steps.

## Write it yourself

This is the complete starting point for the portable side:

```csharp
using IVSoftware.OnePage.Portable.Mappable;

public enum StatusViewId { Create, }

public interface IStatusView : IOnePageMappable, IOnePagePortableContext
{
}

public class StatusViewImpl : OPMappableImpl, IStatusView
{
    public StatusViewImpl() : this(null) { }

    public StatusViewImpl(IOnePagePlatformContext? platform) : base(platform)
    {
    }
}
```

Add your component's properties and behavior here. The inherited
`OnPropertyChanged()` helper enters the shared PCI pipeline; the base retains
ownership of identity, the model, and notifications.

The parameterless constructor asks OnePage to discover a platform peer. The other
constructor retains an existing peer, so either side can start the pair. A portable
component can also run headless when no platform peer is found.

For a MAUI presentation, use the matching `StatusView` name with the `opmaui`
snippet supplied by **IVSoftware.OnePage.Maui.Mappable**.


## Namespace policy

`IVSoftware.OnePage.Portable.Mappable` owns the shared contracts, `Framework`,
and `OPMappableImpl`. Functional subnamespaces, including `.Attributes`, `.Events`,
`.Enums`, and `.PCI`, remain beneath `.Mappable`. The capability name stays singular.
Consumers of this source revision must update imports from the former shared root.

The MAUI Mappable assembly registers these portable namespaces with the common
OnePage XAML URI. This portable package retains no MAUI dependency.
