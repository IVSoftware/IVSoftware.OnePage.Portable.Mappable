using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System;

namespace IVSoftware.OnePage.Portable.Mappable.Events
{
    /// <summary>
    /// Carries the supplied enum identity through component-event dispatch.
    /// </summary>
    /// <remarks>
    /// This payload does not create a component, assign its identity, or replay initialization.
    /// </remarks>
    public class CreateComponentEventArgs(Enum opid) : EventArgs
    {
        /// <summary>
        /// Retains the enum identity supplied by the event raiser.
        /// </summary>
        public Enum OnePageId { get; } = opid;
    }
}
