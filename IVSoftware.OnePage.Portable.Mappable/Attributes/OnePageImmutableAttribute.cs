using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    /// <summary>
    /// Declares that a OnePage property is immutable once set.
    /// </summary>
    /// <remarks>
    /// This attribute declares intent; it does not enforce immutability.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Property)]
    public class OnePageImmutableAttribute : OnePageAttribute { }
}
