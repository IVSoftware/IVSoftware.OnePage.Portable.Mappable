using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    /// <summary>Declares a platform property for exchange with its portable peer.</summary>
    /// <remarks>Apply to a property on an IOnePageTypeExchangeAbstraction interface.</remarks>
    public class OnePageTypeExchangeAbstractionAttribute : OnePageAttribute
    {
        /// <summary>Declares an exchange without requiring a native binding.</summary>
        public OnePageTypeExchangeAbstractionAttribute(string? portable = null)
        {
            // Null keeps the platform property name on the portable side.
            Portable = portable;
        }

        /// <summary>Declares an exchange with an explicit native-binding requirement.</summary>
        public OnePageTypeExchangeAbstractionAttribute(bool hasNativeBinding, string? portable = null)
        {
            Portable = portable;
            // This metadata describes the binding; it does not create one.
            HasNativeBinding = hasNativeBinding;
        }

        /// <summary>Gets the portable property name, or null to use the platform property name.</summary>
        /// <remarks>The current MAUI exchange supports matching property names only.</remarks>
        public string? Portable { get; }

        /// <summary>Gets whether the exchange requires a native binding; defaults to false.</summary>
        public bool HasNativeBinding { get; } = false;
    }
}
