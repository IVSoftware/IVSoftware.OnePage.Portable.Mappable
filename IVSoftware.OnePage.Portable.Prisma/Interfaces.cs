
using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Xml.Linq;
using System.ComponentModel;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable
{
    /// <summary>
    /// Declares a OnePage Framework object that participates in the global XElement model,
    /// gaining direct access to hierarchical context, identity, visibility, and cross-object interaction.
    /// Once within the framework root, all objects become mutually addressable.
    /// </summary>
    [OnePageDerivedType(false)]
    public interface IOnePageMappable : INotifyPropertyChanged
    {
        /// <summary>
        /// Identity of a mappable object — treated as immutable once validation conditions are met.
        /// </summary>
        /// <remarks>
        /// Auto-generated IDs remain mutable until replaced.  
        /// An ID is considered immutable when: XOP.Parent is not null && !OnePageId.IsAuto().
        /// </remarks>
        Enum OnePageId { get; set; }

        /// <summary>
        /// The XElement that contains OnePage identity information
        /// and often features multiple XBoundAttributes that expose
        /// related interfaces for the common OnePageID.
        /// </summary>
        XElement XOP { get; }

        /// <summary>
        /// - get: Returns XOP.Parent ?? XOP 
        /// - set: Adds unique OnePageId to parent or merges with existing.
        /// </summary>
        XElement PXOP { get; set; }

        /// <summary>
        /// O(1) Navigation with cached access to the XBound opid attribute.
        /// </summary>
        DualKeyLookup? DKL { get; }
    }

    /// <summary>
    /// Enable bilateral construction between a portable-platform pairing.
    /// </summary>
    [OnePageDerivedType(false)]
    public interface IOnePageLateral : IOnePageMappable
    {
        [Careful("Intended to be implemented as explicit only.")]
        IOnePagePortableContext? PortableContext { get; set; }

        [Careful("Intended to be implemented as explicit only.")]
        IOnePagePlatformContext? PlatformContext { get; set; }

        void RaisePortablePropertyChanged(PlatformPropertyChangedEventArgs e);
    }

    /// <summary>
    /// Explicit lateral contract
    /// </summary>
    [OnePageDerivedType(false)]
    public interface IOnePagePortableContext : IOnePageLateral
    { 
        /// <summary>
        /// Allows a paired partner to raise a property changed notification.
        /// </summary>
        /// <remarks>
        /// Intended to be exposed as explicit only.
        /// </remarks>
        void OnPlatformPropertyChanged(PlatformPropertyChangedEventArgs e);
    }

    [OnePageDerivedType(false)]
    public interface IOnePagePlatformContext : IOnePageLateral
    {
        /// <summary>
        /// Allows a paired partner to inject itself.
        /// </summary>
        /// <remarks>
        /// Intended to be exposed as explicit only.
        /// </remarks>
        new IOnePagePortableContext? PortableContext { get; }

        /// <summary>
        /// Allows portable lateral to track native property changes.
        /// </summary>
        void RaisePortablePropertyChanged(PlatformPropertyChangedEventArgs e);
    }

    [OnePageDerivedType(false)]
    public interface IOnePageClickableSource : IOnePageMappable
    {
        Task PerformClickableEvent(object? sender, ClickableEventArgs e);
        OnePageModifier Modifiers { get; }
    }

    public interface IOnePageClickable : IOnePageClickableSource
    {
        event EventHandler? Clicked;
        event EventHandler? Pressed;
        event EventHandler? LongPressed;
        event EventHandler? Released;

        bool WidthTracksHeight { get; set; }

        /// <summary>
        /// Gets or sets the font, using the native font property on a platform peer.
        /// </summary>
        string FontFamily { get; set; }
    }

    public interface IOnePageClickableSink
    {
        Task SinkClickableEvent(object sender, ClickableEventArgs e);
        event EventHandler<ClickableEventArgs>? DescendantClickableEvent;
    }
}
