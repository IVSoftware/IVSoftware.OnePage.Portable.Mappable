using IVSoftware.Portable.Xml.Linq.XBoundObject.Modeling;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Events
{
    public class FrameworkEventSender(object? sender, Enum eventId)
    {
        public object? Sender => sender;

        public Enum EventId => eventId;
        public FrameworkEventSender(object? sender, StdFrameworkEventId eventId)
            : this(sender, (Enum)eventId) { }
    }
}
