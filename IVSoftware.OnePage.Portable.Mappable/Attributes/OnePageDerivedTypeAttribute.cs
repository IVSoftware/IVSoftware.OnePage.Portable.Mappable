using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    /// <summary>
    /// Includes or excludes an interface from OnePageDerivedType discovery.
    /// </summary>
    /// <remarks>
    /// The context markers opt out so discovery can identify the more specific component interface.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Interface)]
    public class OnePageDerivedTypeAttribute : OnePageAttribute
    {
        public OnePageDerivedTypeAttribute(bool value)
        {
            Value = value;
        }
        public bool Value { get; } = true;
    }
#if false
#endif
}
