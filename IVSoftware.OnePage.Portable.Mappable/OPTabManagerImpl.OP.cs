using IVSoftware.OnePage.Portable.Interface.Framework;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System;
using System.ComponentModel;

namespace IVSoftware.OnePage.Portable.Mappable;

/// <summary>
/// Supplies the manager's provisional OnePage identity.
/// </summary>
public enum OPTabManagerId
{
    /// <summary>
    /// Allocates a unique automatic identity during construction.
    /// </summary>
    Global,
}

/// <summary>
/// Owns this component's portable behavior through the shared mappable base.
/// </summary>
[Agent(AgentGuidance.ExplicitlyNotApproved)]
public partial class OPTabManagerImpl
    : OPMappableImpl
    , IOnePagePortableContext
{
    /// <summary>
    /// Discovers the platform peer through the shared construction pipeline.
    /// </summary>
    internal OPTabManagerImpl() : this(null) { }

    /// <summary>
    /// Retains the supplied platform peer without discovering another.
    /// </summary>
    [Agent(AgentGuidance.ExplicitlyNotApproved)]
    private OPTabManagerImpl(IOnePagePlatformContext? platformContext)
        : base(platformContext)
    { }

    /// <summary>
    /// Provides a stable default identity allocated once per manager.
    /// </summary>
    /// <remarks>
    /// The property initializer calls Auto() once during construction.
    /// An expression-bodied getter would allocate on every read, changing
    /// OnePageId while its backing field remains null.
    /// </remarks>
    public override Enum DefaultOnePageId { get; } = OPTabManagerId.Global;

    private string DebuggerDisplay => OnePageId.ToFullKey();

    /// <summary>
    /// Exposes the platform peer through the shared component contract.
    /// </summary>
    [Agent(AgentGuidance.ExplicitlyNotApproved)]
    public new IOnePageTabManager? PlatformContext
    {
        get => (IOnePageTabManager?)base.PlatformContext;
    }

    /// <summary>
    /// Keeps component-specific reactions within the shared property authority epoch.
    /// </summary>
    [Agent(AgentGuidance.ExplicitlyNotApproved)]
    protected override void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        var auth = PCIAuthorities[e.PropertyName ?? string.Empty];
        using (auth.RequestAuthority(Provenance.Portable))
        {
            base.OnPropertyChanged(sender, e);
        }
    }
}
