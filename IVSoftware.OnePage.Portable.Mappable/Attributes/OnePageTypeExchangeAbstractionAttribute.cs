using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    public class OnePageTypeExchangeAbstractionAttribute : OnePageAttribute
    {
        public OnePageTypeExchangeAbstractionAttribute(string native, string? portable = null)
        {
            Native = native;
            Portable = portable ?? native;
        }
        public string Native { get; }
        public string Portable { get; }
    }
}
