using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    /// <summary>
    /// Flags representing layout or behavioral constraints used by platform-specific stacks.
    /// Designed for extensibility across future container or interaction modes.
    /// </summary>

    [Flags]
    public enum Usage
    {
        VerticalStackOrientation = 0x01,
        HorizontalStackOrientation = 0x02,
    }

    /// <summary>
    /// Declarative constraint indicating which platform-specific usage modes 
    /// are valid for the associated enum value. Based on extensible <see cref="Usage"/> flags.
    /// </summary>

    [AttributeUsage(AttributeTargets.Enum)]
    public class OnePageConstraintAttribute : OnePageAttribute
    {
        public OnePageConstraintAttribute(Usage value = 0)
            => Value = value;

        public Usage Value { get; set; } = 0;
    }
}
