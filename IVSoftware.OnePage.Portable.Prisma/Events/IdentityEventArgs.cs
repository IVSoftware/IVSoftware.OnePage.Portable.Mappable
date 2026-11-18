using System.ComponentModel;

namespace IVSoftware.OnePage.Portable.Events;

/// <summary>
/// Permits a derived portable peer to preload its declared identity during construction.
/// </summary>
public class InitializingIdentityEventArgs : EventArgs
{
    public InitializingIdentityEventArgs(Enum onePageId) => OnePageId = onePageId;
    public Enum OnePageId { get; set; }
}

/// <summary>
/// Carries the identity whose low-level component creation event is being raised.
/// </summary>
public class CreateComponentEventArgs : EventArgs
{
    public CreateComponentEventArgs(Enum opid) => OnePageId = opid;
    public Enum OnePageId { get; }
}

/// <summary>
/// Marks a property notification originating at the portable lateral.
/// </summary>
public class PortablePropertyChangedEventArgs : PropertyChangedEventArgs
{
    public PortablePropertyChangedEventArgs(object? sender, string? propertyName) : base(propertyName) => Sender = sender;
    public object? Sender { get; }
}

/// <summary>
/// Marks a platform notification forwarded by its portable lateral.
/// </summary>
public class PlatformPropertyChangedEventArgs : PropertyChangedEventArgs
{
    public PlatformPropertyChangedEventArgs(PropertyChangedEventArgs e) : base(e.PropertyName) { }
}
