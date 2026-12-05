
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.SQLiteMarkdown;
using IVSoftware.Portable.Xml.Linq;
using Newtonsoft.Json.Converters;
using System.Collections;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable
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
    public interface IOnePagePortableContext
        : IOnePageMappable
    {
        /// <summary>
        /// Allows the paired platform peer to attach itself.
        /// </summary>
        /// <remarks>
        /// Implement this property explicitly.
        /// </remarks>
        [Careful("Explicit call only")]
        new IOnePagePlatformContext? PlatformContext { get; set; }

        /// <summary>
        /// Retains the shared per-property authority providers for this peer pair.
        /// </summary>
        PCIAuthorityDictionary PCIAuthorities { get; }
    }

    /// <summary>
    /// Defines the platform peer and its writable portable companion reference.
    /// </summary>
    [OnePageDerivedType(false)]
    public interface IOnePagePlatformContext
        : IOnePageMappable
    {
        /// <summary>
        /// Allows the paired portable peer to attach itself.
        /// </summary>
        /// <remarks>
        /// Implement this property explicitly.
        /// </remarks>
        [Careful("Explicit call only")]
        new IOnePagePortableContext PortableContext { get; set; }
    }

    public interface IOnePageConfigurable
    {
        void Configure(Type type);
        void Configure<T>() where T : struct, Enum;

        event EventHandler ConfigurationChanged;
    }

    /// <summary>
    /// Declaration to Presention
    /// </summary>
    public interface IOnePageD2P
        : IOnePageMappable
    {        
#if false
        IOnePageNavSearchBar NavSearchBar { get; }
        IOnePageView Content { get; }
        IClickableStack ModalStack { get; }
        IClickableStack CommandBarStack { get; }
#endif
    }
    public interface IOnePageNavSearchBar 
        : IOnePageMappable
        , IOnePageConfigurable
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

    public interface IOnePageMenuDrawer 
        : IOnePageMappable
        , IOnePageConfigurable
    {
    }
}
