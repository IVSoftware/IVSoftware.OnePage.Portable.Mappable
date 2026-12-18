using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Events
{
    /// <summary>
    /// Identifies a zero recognized through the auto-ID enum convention.
    /// </summary>
    public sealed class AutoIdDetectionEventArgs : EventArgs
    {
        public AutoIdDetectionEventArgs(Enum opid, bool isAuto)
        {
            OnePageId = opid;
            IsAuto = isAuto;
        }

        public Enum OnePageId { get; }
        public bool IsAuto { get; set; }
    }
}
