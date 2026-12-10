using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.Portable.Disposable;
using System.Collections.Generic;

namespace IVSoftware.OnePage.Portable.Mappable.PCI
{

    /// <summary>
    /// Retains one authority provider per property for a portable/platform peer pair.
    /// </summary>
    public class PCIAuthorityDictionary : Dictionary<string, AuthorityEpochProvider<Provenance>>, IOnePagePCIAuthorityDictionary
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
