using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Staged
{
    public enum ModelChangeAuthority
    {
        /// <summary>
        /// Change is taking place prior to joining the Framework.Model
        /// </summary>
        Bootstrap,

        /// <summary>
        /// Protects remove-rename-add cycle for renaming XAttributes.
        /// </summary>
        RenameAttribute,

        /// <summary>
        /// Protects remove-sort-add cycle for sorting XAttributes.
        /// </summary>
        SortAttributes,

        /// <summary>
        /// Protects work performed in response to XBoundAttribute.ObjectBound (XBA Added)
        /// </summary>
        ObjectBound,

        /// <summary>
        /// Protects work performed in response to XBoundAttribute.BoundObjectChanged (Tag property change)
        /// </summary>
        BoundObjectChanged,
    }
}
