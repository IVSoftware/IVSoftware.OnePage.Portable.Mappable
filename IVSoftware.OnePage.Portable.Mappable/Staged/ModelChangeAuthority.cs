using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Staged
{
    public enum ModelChangeAuthority
    {
        RenameAttribute,

        SortAttributes,
        BoundObjectChanged,
        ObjectBound,
        Bootstrap,
    }
}
