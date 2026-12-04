using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Events
{
    /// <summary>
    /// Lightweight marker class to signify a property changed 
    /// event initiated by Impl lateral in portable code.
    /// </summary>
    [DebuggerDisplay("{PropertyName}")]
    public class PortablePropertyChangedEventArgs : PropertyChangedEventArgs
    {
        public PortablePropertyChangedEventArgs(object? sender, string? propertyName)
            : base(propertyName) => Sender = sender;
        public PortablePropertyChangedEventArgs(object? sender, PropertyChangedEventArgs e)
            : base(e.PropertyName) { }

        public object? Sender { get; }
    }

    /// <summary>
    /// Lightweight marker class to signify a property changed 
    /// event initiated by UI lateral in portable code.
    /// </summary>
    [DebuggerDisplay("{PropertyName}")]
    public class PlatformPropertyChangedEventArgs : PropertyChangedEventArgs
    {
        public PlatformPropertyChangedEventArgs(object? sender, string? propertyName)
            : base(propertyName) { }
        public PlatformPropertyChangedEventArgs(object? sender, PropertyChangedEventArgs e)
            : base(e.PropertyName) { }

        public object? Sender { get; }
    }
}
