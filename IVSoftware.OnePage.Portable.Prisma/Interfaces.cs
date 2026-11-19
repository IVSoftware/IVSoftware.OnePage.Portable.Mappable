using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable;

public enum MappableEventType { CreateComponent }

/// <summary>
/// Delivers awaitable input through the same identity on either clickable lateral.
/// </summary>
public interface IOnePageClickable : IOnePageMappable
{
    /// <summary>
    /// Preserves the source and native input while the portable owner settles delivery.
    /// </summary>
    Task PerformClickableEventAsync(object sender, EventArgs nativeEventArgs, OnePageClickableEventType eventType);
}

/// <summary>
/// Shares a component's enum identity, canonical node, and optional lateral contexts.
/// </summary>
[OnePageDerivedType(false)]
public interface IOnePageMappable : INotifyPropertyChanged
{
    /// <summary>
    /// Promotes a temporary identity once and preserves the declared identity thereafter.
    /// </summary>
    Enum OPID { get; set; }

    /// <summary>
    /// Exposes the component's current canonical model node.
    /// </summary>
    XElement XOP { get; }

    /// <summary>
    /// Admits or merges the component beneath its parent; an unattached component returns itself.
    /// </summary>
    XElement PXOP { get; set; }

    /// <summary>
    /// Shares the nearest containing lookup after admission.
    /// </summary>
    DualKeyLookup? DKL { get; }

    /// <summary>
    /// Completes low-level lookup registration when the component joins the model.
    /// </summary>
    void OnFrameworkAddedXOP(DualKeyLookup? dklScope);

    IOnePagePortableContext? PortableContext { get; }
    IOnePagePlatformContext? PlatformContext { get; }
}

/// <summary>
/// Owns executable portable behavior independently of the optional platform peer.
/// </summary>
[OnePageDerivedType(false)]
public interface IOnePagePortableContext : IOnePageMappable
{
    T RaiseEvent<T>(object? sender, T e, Enum? stdEventName) where T : EventArgs;
    T RaiseEvent<T>(object? sender, T e) where T : EventArgs;
    T RaiseEvent<T>(object? sender, T e, out bool handled) where T : EventArgs;
    T RaiseEvent<T>(object? sender, T e, Enum? stdEventName, out bool handled) where T : EventArgs;

    /// <summary>
    /// Attaches a platform peer without consuming the application's binding context.
    /// </summary>
    new IOnePagePlatformContext? PlatformContext { get; set; }

    event EventHandler<InitializingIdentityEventArgs>? IdentityInitializing;
    event EventHandler? IdentityInitialized;
}

/// <summary>
/// Exposes the platform half of a low-level lateral pair through portable contracts.
/// </summary>
[OnePageDerivedType(false)]
public interface IOnePagePlatformContext : IOnePageMappable { }
