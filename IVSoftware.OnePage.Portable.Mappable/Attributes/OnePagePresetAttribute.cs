using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public class OnePagePresetAttribute : OnePageAttribute
    {
        public OnePagePresetAttribute(Type buttons)
        {
            Value = buttons;
        }
        public Type Value { get; set; }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public sealed class OnePagePresetAttribute<T> : OnePagePresetAttribute
    {
        /// <summary>
        /// Supplies the configuration type through the shared preset attribute contract.
        /// </summary>
        public OnePagePresetAttribute() : base(typeof(T)) { }
    }
}
