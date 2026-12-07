using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Events
{
    public class ConfigurationChangedEventArgs : EventArgs
    {
        public ConfigurationChangedEventArgs(Type configuration) => Configuration = configuration;
        public ConfigurationChangedEventArgs(Enum preset)
        {
            Preset = preset;
            if (preset is null)
            {
                this.ThrowHard<ArgumentNullException>(nameof(preset));
            }
            else
            {
                if (preset.GetOnePageAttribute<OnePagePresetAttribute>()?.Value is { IsEnum: true } type)
                {
                    Configuration = type;
                }
                else
                {
                    Configuration = preset.GetType();
                }
            }
        }
        public Type Configuration { get; } = typeof(object);
        public Enum? Preset { get; }
    }
}
