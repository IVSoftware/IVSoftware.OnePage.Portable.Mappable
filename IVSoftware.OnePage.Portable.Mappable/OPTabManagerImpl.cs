using IVSoftware.OnePage.Portable.Interface.Framework;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.Collections.ObjectModel;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable;

public partial class OPTabManagerImpl : IOnePageTabManager
{
    protected override void BootstrapGenesis(object sender, XObjectChangeEventArgs e)
    {
        switch (e.ObjectChange)
        {
            case XObjectChange.Add:
                XElement? xop = sender as XElement ?? (sender as XAttribute)?.Parent;
                if (xop is not null)
                {
                    using (Framework.ModelChangeAuthorityHost.RequestAuthority(ModelChangeAuthority.Bootstrap))
                    {
                        if (Framework.ModelChangeAuthorityHost.Authority == ModelChangeAuthority.Bootstrap)
                        {
                            Framework.Model.SetBoundAttributeValue(
                                this,
                                nameof(StdOnePageXAttributeName.optm),
                                text: $"[{OnePageId.ToFullKey()}]");
                        }
                        ActivateTab(0);
                    }
                }
                break;
            default:
                break;
        }
    }

    /// <summary>
    /// Identifies the active tab, or -1 while the manager is empty.
    /// </summary>
    public int ActiveTab => _activeTab;
    private int _activeTab = -1;

    /// <summary>
    /// Selects an existing tab or creates and activates a new tab when index >= Count.
    /// </summary>
    /// <remarks>
    /// - Defaults to tab zero, creating it if necessary.
    /// - Pass uint.MaxValue to force creation of a new tab.
    /// - Returns the index of the activated tab.
    /// </remarks>
    public int ActivateTab(uint index = 0)
    {
        int result;
        if (index < Count)
        {
            result = (int)index;
            if (_activeTab != result)
            {
                _activeTab = result;
                OnPropertyChanged(nameof(ActiveTab));
            }
        }
        else
        {
            // CreateTab owns activation and property change notifications.
            result = localCreateTab();
        }
        return result;
        #region L o c a l F x
        /// <summary>
        /// Adds a fresh lookup scope below this manager and selects it.
        /// </summary>
        int localCreateTab()
        {
            var tab = new OPTabImpl();
            int index = Count;
            _tabs.Add(index, tab.XOP);
            _lookups.Add(index, tab.DKL);
            _activeTab = index;
            XOP.Add(tab.XOP);

            OnPropertyChanged(nameof(Tab));
            OnPropertyChanged(nameof(DKL));
            OnPropertyChanged(nameof(Count));
            OnPropertyChanged(nameof(ActiveTab));
            return index;
        }
        #endregion L o c a l F x
    }

    /// <summary>
    /// Exposes live lookup scopes while the inherited mappable contract retains its scalar lookup.
    /// </summary>
    public new IReadOnlyDictionary<int, IOnePageDualKeyLookup> DKL =>
        _lookupView ??= new ReadOnlyDictionary<int, IOnePageDualKeyLookup>(_lookups);
    private ReadOnlyDictionary<int, IOnePageDualKeyLookup>? _lookupView;
    private readonly Dictionary<int, IOnePageDualKeyLookup> _lookups = new();

    /// <summary>
    /// Retains the original XML nodes across activation changes.
    /// </summary>
    public IReadOnlyDictionary<int, XElement> Tab =>
        _tabView ??= new ReadOnlyDictionary<int, XElement>(_tabs);
    private ReadOnlyDictionary<int, XElement>? _tabView;
    private readonly Dictionary<int, XElement> _tabs = new();

    /// <summary>
    /// Counts all tabs created by this manager.
    /// </summary>
    public int Count => _tabs.Count;
}
