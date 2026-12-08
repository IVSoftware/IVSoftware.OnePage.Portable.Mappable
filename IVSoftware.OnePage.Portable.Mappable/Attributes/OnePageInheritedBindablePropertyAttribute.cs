using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    public class OnePageInheritedBindablePropertyAttribute : OnePageAttribute
    {
        public OnePageInheritedBindablePropertyAttribute(string native, string? portable = null)
        {
            Native = native;
            Portable = portable ?? native;
        }
        public string Native { get; }
        public string Portable { get; }
    }
}
