using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Common.Exceptions;

namespace IVSoftware.OnePage.Portable.StdImpl
{
    /// <summary>
    /// Records sink visits and relays descendant input once per event.
    /// </summary>
    /// <remarks>
    /// The sink owns visit tracking and notification; the walker only routes input.
    /// This relay owns no asynchronous flow. Specializations await any flow they own
    /// through SinkClickableEvent without adding completion state to the event args.
    /// </remarks>
    public class OnePageClickableSinkImpl : IOnePageClickableSink
    {
        /// <summary>
        /// Notifies subscribers on the first visit and reports reentry through Common.
        /// </summary>
        public virtual Task SinkClickableEvent(object sender, ClickableEventArgs e)
        {
            if (e.Visited.Add(this))
            {
                DescendantClickableEvent?.Invoke(this, e);
            }
            else
            {
                this.ThrowHard<InvalidOperationException>(
                    "CRITICAL FAULT: Unexpected Reentry");
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Relays descendant input with this sink as sender and the original event args.
        /// </summary>
        public event EventHandler<ClickableEventArgs>? DescendantClickableEvent;
    }
}
