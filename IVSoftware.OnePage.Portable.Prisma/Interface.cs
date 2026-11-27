
using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.SQLiteMarkdown;
using IVSoftware.Portable.Xml.Linq;
using Newtonsoft.Json.Converters;
using System.Collections;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable
{
    /// <summary>
    /// Declares a OnePage Framework object that participates in the global XElement model,
    /// gaining direct access to hierarchical context, identity, visibility, and cross-object interaction.
    /// Once within the framework root, all objects become mutually addressable.
    /// </summary>
    [OnePageDerivedType(false)]
    public interface IOnePageMappable
        : INotifyPropertyChanged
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

        IOnePagePortableContext PortableContext { get; }

        IOnePagePlatformContext? PlatformContext { get; }
    }

    /// <summary>
    /// Defines the portable peer and its writable platform companion reference.
    /// </summary>
    [OnePageDerivedType(false)]
    public interface IOnePagePortableContext : IOnePageMappable
    {
        /// <summary>
        /// Allows the paired platform peer to attach itself.
        /// </summary>
        /// <remarks>
        /// Implement this property explicitly.
        /// </remarks>
        [Careful("Explicit call only")]
        new IOnePagePlatformContext? PlatformContext { get; set; }
    }

    /// <summary>
    /// Defines the platform peer and its writable portable companion reference.
    /// </summary>
    [OnePageDerivedType(false)]
    public interface IOnePagePlatformContext : IOnePageMappable
    {
        /// <summary>
        /// Allows the paired portable peer to attach itself.
        /// </summary>
        /// <remarks>
        /// Implement this property explicitly.
        /// </remarks>
        [Careful("Explicit call only")]
        new IOnePagePortableContext PortableContext { get; set; }

        /// <summary>
        /// Receives a property change from the portable peer.
        /// </summary>
        /// <remarks>
        /// Implement this method explicitly.
        /// </remarks>
        [Careful("Explicit call only")]
        void OnPortablePropertyChanged(object? sender, PortablePropertyChangedEventArgs e);
    }

    [OnePageDerivedType(false)]
    public interface IOnePageClickableSource : IOnePageMappable
    {
        /// <summary>
        /// Dispatches clickable input and awaits its owned processing.
        /// </summary>
        /// <remarks>
        /// Preserve the awaited sink and flow chain through any intermediate modals.
        /// ClickableEventArgs carries state and results; the returned Task supplies
        /// the completion boundary for the processing this source awaits.
        /// </remarks>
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

    /// <summary>
    /// Acts as a clickable sink, optionally intercepting or reacting to click
    /// events bubbling up from XML-bound OnePageClickable descendants.
    /// </summary>
    public interface IOnePageClickableSink
    {
        /// <summary>
        /// Processes descendant input and awaits any flow this sink owns.
        /// </summary>
        /// <remarks>
        /// Claim input with Handled before awaiting owned work. Await the complete
        /// flow, including intermediate modal results, before returning. The flow
        /// owns asynchronous settlement; setting Result or Handled is not a
        /// completion signal. Expected cancellation and supersession settle normally.
        ///
        /// The sink records itself with e.Visited.Add(this). On the first visit,
        /// raise DescendantClickableEvent with this sink as sender and the same args.
        /// On reentry, use Common's this.ThrowHard&lt;InvalidOperationException&gt;
        /// with "CRITICAL FAULT: Unexpected Reentry" instead of notifying again.
        /// Preserve the if/else decision tree; avoid early returns unless strictly necessary.
        /// </remarks>
        Task SinkClickableEvent(object sender, ClickableEventArgs e);

        /// <summary>
        /// Relays descendant input once per event, with this sink as sender and the same args.
        /// </summary>
        event EventHandler<ClickableEventArgs>? DescendantClickableEvent;
    }

    public interface IOnePageConfigurable
    {
        void Configure<T>();
    }

    public interface IClickableStack : IOnePageConfigurable
    { }

    public interface IOnePageDeckHost
    {
        IDisposable GetBusyToken();
        IDisposable DisplayEphemeralBorder(int color, uint width, TimeSpan? dwell);
        Task DisplayEphemeralMessage(string msg, TimeSpan? dwell);
        void DisplayStatusMessage(string status, TimeSpan? dwell);

        IOnePageDeck Deck { get; }

        IOnePageMenuDrawer MenuDrawer { get; }

        bool IsBusy { get; }
    }

    public interface IOnePageDeck
    {
    }

    /// <summary>
    /// Declaration to Presention
    /// </summary>
    public interface IOnePageD2P
    {
        IOnePageNavSearchBar NavSearchBar { get; }
        IOnePageView Content { get; }
        IClickableStack ModalStack { get; }
        IClickableStack CommandBarStack { get; }
    }
    public interface IOnePageNavSearchBar : IOnePageConfigurable
    {
        NavSearchConfig NavSearchConfig { get; set; }
        string Title { get; set; }
        SearchEntryState SearchEntryState { get; }
        IList? ItemsSource { get; set; }
        IOnePageTextEntry SearchEntry { get; set; }
    }

    public interface IOnePageTextEntry
    {
        /// <summary>
        /// Fires 'every' change through INPC leaving
        /// downstream logic to settle the result.
        /// </summary>
        string Text { get; set; }
        string PlaceholderText { get; set; }
        TimeSpan SettleInterval { get; set; }
        event EventHandler? TextChanged;
        event EventHandler? Commit;
    }

    public interface IOnePageView 
    { }

    public interface IOnePageMenuDrawer : IOnePageConfigurable
    {
    }
}
