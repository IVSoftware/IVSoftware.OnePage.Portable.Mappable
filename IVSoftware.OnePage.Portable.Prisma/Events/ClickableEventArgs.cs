using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Events
{
    public enum ClickableEventType
    {
        Pressed,
        Clicked,
        LongPressed,
        Released,
    }

    [Flags]
    public enum OnePageModifier
    {
        Shift = 0x100000,
        Control = 0x200000,
        Alt = 0x40000,
    }

    public class ClickableEventArgs : EventArgs
    {
        public ClickableEventArgs(ClickableEventType eventType)
            : this(Empty, eventType) { }

        public ClickableEventArgs(EventArgs nativeEventArgs, ClickableEventType eventType)
        {
            NativeEventArgs = nativeEventArgs;
            EventType = eventType;
        }

        public ClickableEventType EventType { get; }
        public EventArgs NativeEventArgs { get; }
        public bool Handled { get; set; }
        public HashSet<IOnePageClickableSink> Visited { get; } = new();
    }
}
