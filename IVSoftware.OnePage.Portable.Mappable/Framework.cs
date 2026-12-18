using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable.Staged;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using System;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable
{
    namespace Staged
    {
        public interface IOnePageFramework { }

        /// <summary>
        /// Carries the proposed bound attribute for OnePage credential initialization.
        /// </summary>
        /// <remarks>
        /// This payload does not restore XBA to IOnePageMappable.
        /// Runtime event dispatch and attachment are responsibilities of the implementation.
        /// </remarks>
        public class InitializingXBAEventArgs : EventArgs
        {
            /// <summary>
            /// Retains the proposed attribute before an initialization handler customizes it.
            /// </summary>
            public InitializingXBAEventArgs(XBoundAttribute xbaProposed)
            {
                XBA = xbaProposed ?? throw new ArgumentNullException(nameof(xbaProposed));
            }

            /// <summary>
            /// Gets or replaces the proposed attribute before it is attached to the model.
            /// </summary>
            public XBoundAttribute XBA { get; set; }
        }

    }
    /// <summary>
    /// Preserves static OnePage entry points while one instance owns framework state and behavior.
    /// </summary>
    [Agent(AgentGuidance.ExplicitlyNotApproved)]
    public static partial class Framework
    {
        private static readonly OnePageFramework _instance;

        /// <summary>
        /// Creates the fixed framework owner on first framework access.
        /// </summary>
        static Framework()
        {
            _instance = new OnePageFramework();
        }

        /// <summary>
        /// Exposes the fixed framework owner through its portable contract.
        /// </summary>
        public static IOnePageFramework Instance => _instance;

        /// <summary>
        /// Exposes the same canonical model root as the framework instance.
        /// </summary>
        public static XElement Model => _instance.Model;

        /// <summary>
        /// Retains the instance's shared suspension host for existing token helpers.
        /// </summary>
        internal static DisposableHost DHostSuspendObjectChanges => _instance.DHostSuspendObjectChanges;

        /// <summary>
        /// Reports whether the shared owner has suspended reactions to XML changes.
        /// </summary>
        public static bool IsSuspendObjectChanges => _instance.IsSuspendObjectChanges;

        /// <summary>
        /// Reconciles bound participants through the shared framework owner.
        /// </summary>
        internal static bool TryArbitrateOPIDs(XElement xop) => _instance.TryArbitrateOPIDs(xop);

        /// <summary>
        /// Adds an enum declaration hierarchy to the shared model.
        /// </summary>
        public static XElement AddDeck<TDeck>() where TDeck : struct => _instance.AddDeck<TDeck>();

        /// <summary>
        /// Registers a dedicated handler with the shared framework owner.
        /// </summary>
        public static void RegisterEventHandler((Type ArgumentType, EventHandler Handler) registration)
            => _instance.RegisterEventHandler(registration);

        /// <summary>
        /// Forwards subscriptions to the instance's application-wide event stream.
        /// </summary>
        public static event EventHandler? FrameworkEventRaised
        {
            add => _instance.FrameworkEventRaised += value;
            remove => _instance.FrameworkEventRaised -= value;
        }

        /// <summary>
        /// Preserves typed static senders while dispatching through the shared framework owner.
        /// </summary>
        public static T RaiseEvent<T>(FrameworkEventSender? sender, T args, [CallerMemberName] string? caller = null) where T : EventArgs
            => _instance.RaiseEvent(sender, args, caller);

        /// <summary>
        /// Gets or changes the shared framework resource readiness state.
        /// </summary>
        public static FrameworkState FrameworkState
        {
            get => _instance.FrameworkState;
            set => _instance.FrameworkState = value;
        }
    }
}
