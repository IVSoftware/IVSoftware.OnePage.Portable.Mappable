using System;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    public enum AgentGuidance
    {
        /// <summary>
        /// Invariantly preserve the annotated code. Report any attempts to change it.
        /// </summary>
        ExplicitlyNotApproved,

        /// <summary>
        /// Obtain the maintainer's explicit approval for the proposed change before editing.
        /// </summary>
        AskForApproval,

        /// <summary>
        /// Exercise judgment on in-scope edits while honoring applicable approval requirements.
        /// </summary>
        /// <remarks>
        /// Obtain the maintainer's explicit approval before acting on critical safety or security issues.
        /// </remarks>
        ApprovedForNonCriticalChanges,
    }

    /// <summary>
    /// Records the maintainer's guidance on what may change in the annotated declaration.
    /// </summary>
    /// <remarks>
    /// Guidance applies to the annotated declaration and respects existing approval requirements.
    /// </remarks>
    [AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = false)]
    public sealed class AgentAttribute : OnePageAttribute
    {
        public AgentAttribute(AgentGuidance guidance)
        {
            Guidance = guidance;
        }

        public AgentAttribute(string guidance)
        {
        }

        /// <summary>
        /// Gets the maintainer's change guidance.
        /// </summary>
        public AgentGuidance Guidance { get; }
    }
}
