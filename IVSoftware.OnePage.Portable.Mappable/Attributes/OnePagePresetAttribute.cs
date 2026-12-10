using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class OnePagePresetAttribute : OnePageAttribute
    {
        public OnePagePresetAttribute(Type buttons)
        {
            Value = buttons;
        }
        public Type Value { get; set; }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class OnePagePresetAttribute<T> : OnePageAttribute
    {
        public Type Value => typeof(T);
    }
}
