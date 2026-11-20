using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace IVSoftware.OnePage.Portable.Events
{
    /// <summary>
    /// Lightweight marker class to signify a property changed 
    /// event initiated by Impl lateral in portable code.
    /// </summary>
    public class PortablePropertyChangedEventArgs : PropertyChangedEventArgs
    {
        public PortablePropertyChangedEventArgs(object? sender, string? propertyName)
            : base(propertyName) => Sender = sender;

        public object? Sender { get; }
    }

    /// <summary>
    /// Lightweight marker class to signify a property changed 
    /// event initiated by UI lateral in portable code.
    /// </summary>
    public class PlatformPropertyChangedEventArgs : PropertyChangedEventArgs
    {
        public PlatformPropertyChangedEventArgs(PropertyChangedEventArgs e)
            : base(e.PropertyName) { }
    }
}
