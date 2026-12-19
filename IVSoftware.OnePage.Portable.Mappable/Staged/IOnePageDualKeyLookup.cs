using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.Portable.Xml.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Staged
{
    public interface IOnePageDualKeyLookup 
        : IOnePageMappable
        , Interface.Mappable.IOnePageDualKeyLookup
        , IDualKeyLookup 
    {
    }
}
