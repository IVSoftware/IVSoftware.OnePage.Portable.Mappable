using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Common.Attributes;

namespace IVSoftware.OnePage.Portable.Mappable;

/// <summary>
/// Names individual lessons about the portable Mappable implementation.
/// </summary>
[NotFlags]
public enum AgentSkill
{
    /// <summary>
    /// Explains how a portable component acquires its platform peer.
    /// </summary>
    [AgentSkillAttribute<AgentSkill>(AgentSkill.PlatformPeerDiscovery,
        "Retain a supplied platform peer. A platform-first constructor passes itself to the portable implementation.",
        "For portable-first discovery, load the platform assembly before construction. A unique compatible platform type can be inferred.",
        "Subscribe to Framework.PreviewType before construction to resolve an ambiguous or missing choice in the application.",
        "The selected type needs a public constructor accepting IOnePagePortableContext. Retain that same portable instance.",
        "Headless operation is valid when no platform peer is selected.")]
    PlatformPeerDiscovery
}
