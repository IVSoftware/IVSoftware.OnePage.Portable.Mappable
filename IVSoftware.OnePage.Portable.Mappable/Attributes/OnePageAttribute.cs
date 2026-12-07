using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    /// <summary>
    /// Identifies metadata interpreted by the portable OnePage foundation.
    /// </summary>
    public abstract class OnePageAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Class | AttributeTargets.Field)]
    public sealed class OnePageAttribute<T> : OnePageAttribute 
    {
        public OnePageAttribute()
        {
            Type = typeof(T);
        }

        public Type Type { get; }
    }
}
