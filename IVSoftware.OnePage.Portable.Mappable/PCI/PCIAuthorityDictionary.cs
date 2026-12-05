using IVSoftware.Portable.Disposable;
using System.Collections.Generic;

namespace IVSoftware.OnePage.Portable.Mappable.PCI
{
    /// <summary>
    /// Identifies the endpoint that first claimed a synchronous property-change epoch.
    /// </summary>
    public enum Provenance
    {
        Bindable, 
        Native,
        Portable,
        Platform,
    }

    /// <summary>
    /// Names shared context entries retained for the current property-change epoch.
    /// </summary>
    public enum StdProvenanceDictionaryValue
    {
        LastNativeUpdateValue,

        RaiseConfigurationChanged,
    }

    /// <summary>
    /// Retains one authority provider per property for a portable/platform peer pair.
    /// </summary>
    public class PCIAuthorityDictionary : Dictionary<string, AuthorityEpochProvider<Provenance>>
    {
        public new AuthorityEpochProvider<Provenance> this[string key]
        {
            get
            {
                if (!TryGetValue(key, out var provider))
                {
                    provider = new AuthorityEpochProvider<Provenance>();
                    base[key] = provider;
                }
                return provider;
            }
        }
    }
}
