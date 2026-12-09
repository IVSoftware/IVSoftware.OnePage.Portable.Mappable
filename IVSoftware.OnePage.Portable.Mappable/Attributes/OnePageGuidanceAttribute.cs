using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    public class OnePageGuidanceAttribute(string guidance) : OnePageAttribute
    {
        public string Guidance => guidance;
    }
    public class OnePageSnippetGuidanceAttribute(string guidance) : OnePageAttribute
    {
        public string Guidance => guidance;
    }
}
