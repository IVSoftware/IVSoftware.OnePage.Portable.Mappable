using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Events;
using System.ComponentModel;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class Framework
{
    /// <summary>
    /// Gives the application a synchronous veto before automatic model attachment.
    /// </summary>
    public static event CancelEventHandler? BeforeAttachToModel;

    private static void OnBeforeAttachToModel(object? sender, EventArgs args)
    {
        if (sender is FrameworkEventSender { EventId: StdFrameworkEventId.BeforeAttachToModel } &&
            args is CancelEventArgs cancellation)
            BeforeAttachToModel?.Invoke(sender, cancellation);
    }

    /// <summary>
    /// Admits a detached portable component through its existing parent-assignment contract.
    /// </summary>
    /// <remarks>
    /// Existing parentage is preserved. Cancellation leaves the component detached;
    /// a later explicit request may retry. Subscribers see the portable component
    /// through FrameworkEventSender.Sender and the proposed parent in the arguments.
    /// </remarks>
    public static bool TryAttachToModel(IOnePageMappable component, XElement parent)
    {
        if (component is null) throw new ArgumentNullException(nameof(component));
        if (parent is null) throw new ArgumentNullException(nameof(parent));
        if (component.XOP.Parent is { } current) return ReferenceEquals(current, parent);
        if (ReferenceEquals(component.XOP, parent)) return false;

        var args = RaiseEvent(new FrameworkEventSender(component, StdFrameworkEventId.BeforeAttachToModel),
            new BeforeAttachToModelEventArgs(component, parent));
        if (args.Cancel) return false;

        // A subscriber may have completed admission itself; never reparent it.
        if (component.XOP.Parent is { } attached) return ReferenceEquals(attached, parent);
        component.PXOP = parent;
        return ReferenceEquals(component.XOP.Parent, parent);
    }
}
