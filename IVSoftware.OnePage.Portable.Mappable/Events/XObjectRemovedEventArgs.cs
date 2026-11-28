using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Events
{
    public class XObjectRemovedEventArgs : XObjectChangeEventArgs
    {
        public XObjectRemovedEventArgs(XElement pxel) : base(XObjectChange.Remove)
            => PXEL = pxel;

        public XElement PXEL { get; }
    }
}
