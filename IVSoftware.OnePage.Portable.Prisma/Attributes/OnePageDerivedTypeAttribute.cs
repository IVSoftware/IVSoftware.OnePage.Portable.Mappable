using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Attributes
{
    /// <summary>
    /// Used mainly to disqualify a given interface as a candidate 
    /// for DType (derived IOnePageMappable), e.g. interfaces like
    /// IOnePageUI and IOnePageImpl which are considered intermediate
    /// and not candidates for the GetDerivedIMappable extension.
    /// </summary>
    [AttributeUsage(AttributeTargets.Interface)]
    public class OnePageDerivedTypeAttribute : OnePageAttribute
    {
        public OnePageDerivedTypeAttribute(bool value)
        {
            Value = value;
        }
        public bool Value { get; } = true;
    }
}
