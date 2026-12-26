using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Common.Attributes;

namespace IVSoftware.OnePage.Portable.Mappable.Agent.Staged
{
    /// <summary>
    /// Identifies coding conventions that help developers trace OnePage examples.
    /// </summary>
    [NotFlags]
    public enum IVSCodeStyleAgentSkill
    {
        /// <summary>
        /// Makes the expected outcome and observed value easy to compare in dense tests.
        /// </summary>
        [AgentSkill<IVSCodeStyleAgentSkill>(IVSCodeStyleAgentSkill.NamedAssertionArguments,
            "Group assertions by the step they verify. Keep setup, action and observations visually distinct.",
            "For Assert.AreEqual and Assert.AreSame, place expected:, actual: and any message: on separate lines indented one level.",
            "Align the closing ); with Assert. Use the parameter names of the chosen overload, including notExpected: for Assert.AreNotSame.",
            "Keep short single-value checks on one line. Preserve the reviewed limits and the order of evaluation.")]
        NamedAssertionArguments,

        /// <summary>
        /// Keeps a typed lesson available while its shared contract awaits release.
        /// </summary>
        [AgentSkill<IVSCodeStyleAgentSkill>(IVSCodeStyleAgentSkill.StagePendingInterfaceSkills,
            "When the published Interface lacks a skill, place it in the consuming package under the intended namespace with a .Staged suffix.",
            "Keep one definition. Once the shared package supplies the skill, update references, remove the staged type and verify source and package consumers.")]
        StagePendingInterfaceSkills,

        /// <summary>
        /// Checks whether an ambiguous reference signals that a staged declaration has shipped upstream.
        /// </summary>
        [AgentSkill<IVSCodeStyleAgentSkill>(IVSCodeStyleAgentSkill.ResolveStagedAmbiguity,
            "On a failed build (NBOK), check ambiguous references such as CS0104 for a .Staged namespace.",
            "Identify the dependency and version supplying the other declaration. Compare the contract and behavior of both declarations, including enum values and guidance.",
            "If the canonical declaration is compatible and available to all supported consumers, switch references and retire the redundant staged declaration and unused imports.",
            "Avoid aliases that hide unfinished migration. If compatibility or availability is uncertain, keep the staged declaration and report the gap.",
            "Verify both source and NuGet consumers after migration.")]
        ResolveStagedAmbiguity,

        /// <summary>
        /// Keeps operation-specific sequencing encapsulated in its owning member.
        /// </summary>
        [AgentSkill<IVSCodeStyleAgentSkill>(IVSCodeStyleAgentSkill.LocalMethodEncapsulation,
            "Keep helpers for one constructor, method or accessor inside that owning member instead of adding separately callable class methods.",
            "Place local methods in the lfx Local Methods region (#region L o c a l F x), after the main execution path.",
            "Name each local method with local followed by PascalCase, such as localGetDeckHost.",
            "Preserve ownership, ordering and the public surface. Do not expose initialization or admission steps as independent operations.")]
        LocalMethodEncapsulation
    }
}
