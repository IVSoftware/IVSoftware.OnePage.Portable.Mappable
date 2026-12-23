using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Collections;

public enum OPDualKeyLookupID {  Create, }

/// <summary>
/// Identifies the published XBoundObject lookup as a OnePage lookup.
/// </summary>
/// <remarks>
/// XBoundObject owns both dictionary views and their enumeration. The explicit
/// EnumKeys projection preserves OnePage's existing interface over the SDK key view.
/// </remarks>
[AgentSkill(
    "Self-binding by composition",
    "The inner implementation supplies the XOP. The outer object owns the identity.",
    "Suppress inner self-binding and bind the owner after its delegate has been assigned.",
    "Verify that XBA.Tag is the owner by reference, even when the XML looks correct.")]
public class OPDualKeyLookupImpl
    : DualKeyLookup
    , IOnePageDualKeyLookup
    , IOnePageMappable
{
    readonly IOnePageMappable @base = new _base_();

    public OPDualKeyLookupImpl()
    {
        Ready = InitializeAsync();
    }

    public Task Ready { get; }

    private async Task InitializeAsync()
    {
        await @base.Ready;
        this.WithSelfBind(StdOnePageXAttributeName.opdkl);
    }

    public Enum OnePageId { get => @base.OnePageId; set => @base.OnePageId = value; }

    public XElement XOP => @base.XOP;

    public XElement PXOP { get => @base.PXOP; set => @base.PXOP = value; }

    public IOnePageDualKeyLookup? DKL => @base.DKL;

    public Type? DerivedOnePageInterface => @base.DerivedOnePageInterface;

    public IOnePagePortableContext PortableContext => @base.PortableContext;

    public IOnePagePlatformContext? PlatformContext => @base.PlatformContext;

    private class _base_ : OPMappableImpl
    {
        /// <summary>
        /// Leave the XOP available for the dictionary to bind itself.
        /// </summary>
        protected override Task InitializeAsync() => Task.CompletedTask;

        /// <summary>
        /// Provides a stable default identity allocated once per instance.
        /// </summary>
        /// <remarks>
        /// The property initializer calls Auto() once during construction.
        /// An expression-bodied getter would allocate on every read, changing
        /// OnePageId while its backing field remains null.
        /// </remarks>
        public override Enum DefaultOnePageId { get; } = OPDualKeyLookupID.Create.Auto();
    }

    public event PropertyChangedEventHandler PropertyChanged
    {
        add
        {
            @base.PropertyChanged += value;
        }

        remove
        {
            @base.PropertyChanged -= value;
        }
    }

    /// <summary>
    /// Withdraws a mapped node from both indexes while preserving its bound OPID.
    /// </summary>
    public bool Remove(XElement key)
    {
        if (this[key] is null) return false;
        this[key] = null!;
        return true;
    }

    /// <summary>
    /// Withdraws a mapped OPID from both indexes while preserving the node and its identity.
    /// </summary>
    public bool Remove(Enum key)
    {
        if (this[key] is null) return false;
        this[key] = null!;
        return true;
    }
}
