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
    PlatformPeerDiscovery,

    /// <summary>
    /// Distinguishes attaching a platform peer from promoting an existing XML binding.
    /// </summary>
    [AgentSkillAttribute<AgentSkill>(AgentSkill.BindingPromotion,
        "A supplied platform peer can become the binding Tag during self-binding.",
        "Portable-first construction self-binds before discovery. Attaching a peer later preserves the portable Tag.",
        "Use PlatformContext to reach the peer without changing the binding. Portable consumers may still look up the implementation by Tag.",
        "When a platform Tag is required, call WithPreferredContext on the existing binding after attachment. It promotes that binding in place.",
        "Inspect Tag for the live object. The XML value can still name the original implementation.")]
    BindingPromotion,

    /// <summary>
    /// Derives a bound attribute name from the component type.
    /// </summary>
    [AgentSkillAttribute<AgentSkill>(AgentSkill.AutomaticAttributeNaming,
        "WithSelfBind derives the name by default. For SetBoundAttributeValue use name: component.GetType().ToLowerCaseNameFromUpperCaseCharacters().",
        "The default strips a terminal Impl and lowercases the uppercase letters. OPButtonImpl yields opb and OPTViewImpl yields optv.",
        "Honor explicit contract names. Check for collisions when multiple types share initials.")]
    AutomaticAttributeNaming,

    /// <summary>
    /// Explains how Genesis selects an OPID and how to verify its distribution.
    /// </summary>
    [AgentSkillAttribute<AgentSkill>(AgentSkill.GenesisIdentityArbitration,
        "Allocate a default Auto() identity once per instance. The counter is shared across enum types. Use IsAuto() to recognize automatic IDs.",
        "Check the bound XOP identity and the OnePageId of each bound mappable. A single distinct declared ID wins over automatic IDs. Distinct declarations conflict.",
        "With only automatic IDs, prefer the current bound ID, then the first available candidate.",
        "Exercise both join orders. Attach a prebound XOP to Framework.Model or add a bound attribute to an attached XOP.",
        "Verify XOP.ToOPID() and the OnePageId of each participant separately. A changed XML snapshot alone cannot establish distribution.")]
    GenesisIdentityArbitration,

    /// <summary>
    /// Distinguishes identity distribution on a detached component from indexing at admission.
    /// </summary>
    [AgentSkillAttribute<AgentSkill>(AgentSkill.GenesisBeforeAdmission,
        "Use the self-bound XOP of a component to exercise Genesis before admission. A plain XElement lacks the component bootstrap subscription.",
        "When a declared peer joins that detached XOP, check the winning OPID on the node and both participants while the receiving lookup is still empty.",
        "Add the same XOP to the attached deck. For an indexable winner, verify the ID resolves to that exact node. The superseded automatic ID has no entry.")]
    GenesisBeforeAdmission,

    /// <summary>
    /// Explains how reusable OnePage identities participate in Genesis without claiming a lookup entry.
    /// </summary>
    [AgentSkillAttribute<AgentSkill>(AgentSkill.IdentityWithoutIndexing,
        "DualKeyLookupIgnore on an enum excludes its values from lookup indexing. Genesis still arbitrates and distributes the winning OPID.",
        "Verify two components can share a declared value such as ApplyCancel.Apply in one deck. Each retains its own XOP and bound OPID.",
        "When an ignored declaration supersedes an indexed automatic ID, withdraw the temporary mapping by XOP. An ignored write alone leaves the old key behind.",
        "Check both lookup directions and the live component identities. Direct admission is silent. Only the superseded mapping produces a removal.")]
    IdentityWithoutIndexing,

    /// <summary>
    /// An OPID is a key, never an index.
    /// </summary>
    [AgentSkillAttribute<AgentSkill>(AgentSkill.OpidIsAKey,
        "An OPID is a key, never an index. Preserve the physical order chosen by the model owner.",
        "Resolve components by their typed identity in the appropriate scope. IDs may be sparse or assigned out of order.",
        "Exercise deck IDs 42 and 7 in that order. Verify each deck reports the same value through OnePageId and XOP.ToOPID() without sorting or renumbering.")]
    OpidIsAKey
}
