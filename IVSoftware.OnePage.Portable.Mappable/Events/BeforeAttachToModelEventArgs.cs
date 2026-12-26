using IVSoftware.OnePage.Portable.Interface.Mappable;
using System.ComponentModel;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Events;

/// <summary>
/// Allows the application to veto a portable component's proposed model parent.
/// </summary>
public sealed class BeforeAttachToModelEventArgs(IOnePageMappable component, XElement parent) : CancelEventArgs
{
    public IOnePageMappable Component { get; } = component;
    public XElement Parent { get; } = parent;
}
