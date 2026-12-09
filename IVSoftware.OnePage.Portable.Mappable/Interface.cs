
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
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable
{
    /// <summary>
    /// Declares a OnePage Framework object that participates in the global XElement model,
    /// gaining direct access to hierarchical context, identity, visibility, and cross-object interaction.
    /// Once within the framework root, all objects become mutually addressable.
    /// </summary>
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
        [OnePageImmutable]
        Enum OnePageId { get; set; }

        XBoundAttribute XBA { get; }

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

        Type? DerivedOnePageInterface { get; }

        IOnePagePortableContext PortableContext { get; }

        IOnePagePlatformContext? PlatformContext { get; }
    }

    /// <summary>
    /// Defines the portable peer and its writable platform companion reference.
    /// </summary>
    public interface IOnePagePortableContext
        : INotifyPropertyChanged
    {
        /// <summary>
        /// Allows the paired platform peer to attach itself.
        /// </summary>
        /// <remarks>
        /// Implement this property explicitly.
        /// </remarks>
        [OnePageImmutable]
        [OnePageGuidance("Explicit call site is recommended.")]
        IOnePagePlatformContext? PlatformContext { get; set; }

        /// <summary>
        /// Retains the shared per-property authority providers for this peer pair.
        /// </summary>
        PCIAuthorityDictionary PCIAuthorities { get; }

        [OnePageGuidance("Explicit call site is recommended.")]
        void RaiseEvent<T>(object? sender, T e);
    }

    /// <summary>
    /// Defines the platform peer and its writable portable companion reference.
    /// </summary>
    public interface IOnePagePlatformContext
        : INotifyPropertyChanged
    {
        /// <summary>
        /// Announces each native component lifetime after platform initialization completes.
        /// </summary>
        /// <remarks>
        /// Raised on the platform UI thread after reciprocal peer attachment.
        /// Native availability does not imply layout completion or visibility.
        /// </remarks>
        event EventHandler? PlatformComponentCreated;

        /// <summary>
        /// Allows the paired portable peer to attach itself.
        /// </summary>
        /// <remarks>
        /// Implement this property explicitly.
        /// </remarks>
        [OnePageImmutable, OnePageGuidance("Explicit call site is recommended.")]
        IOnePagePortableContext PortableContext { get; set; }
    }

    /// <summary>
    /// Sentinel interface to define properties using <see cref="OnePageTypeExchangeAbstractionAttribute"/>
    /// </summary>
    public interface IOnePageTypeExchangeAbstraction { }

    public interface IOnePageConfigurable
    {
        void Configure(Type type);
        void Configure<T>() where T : struct, Enum;
        void Configure(Enum preset);

        event EventHandler<ConfigurationChangedEventArgs> ConfigurationChanged;
    }
}
