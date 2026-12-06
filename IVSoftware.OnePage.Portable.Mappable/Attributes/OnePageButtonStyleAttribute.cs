using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    public enum OnePageButtonStyle
    {
        Button,
        Link,
    }

    [AttributeUsage(AttributeTargets.Enum, AllowMultiple = false, Inherited = false)]
    public class OnePageButtonStyleAttribute : OnePageAttribute
    {
        public OnePageButtonStyleAttribute(OnePageButtonStyle style)
        {
            Style = style;
        }

        public OnePageButtonStyle Style { get; }
    }
}
