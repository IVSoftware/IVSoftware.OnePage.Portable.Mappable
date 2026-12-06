using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class OnePageModalPresetAttribute : OnePageAttribute
    {
        public OnePageModalPresetAttribute(Type buttons)
        {
            Value = buttons;
        }
        public Type Value { get; set; }
    }
}
