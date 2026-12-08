using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    public class OnePageTypeExchangeAbstractionAttribute : OnePageAttribute
    {
        public OnePageTypeExchangeAbstractionAttribute(string? portable = null)
        {
            Portable = portable;
        }

        public OnePageTypeExchangeAbstractionAttribute(bool hasNativeBinding, string? portable = null)
        {
            Portable = portable;
            HasNativeBinding = hasNativeBinding;
        }
        public string? Portable { get; }
        public bool HasNativeBinding { get; } = true;
    }
}
