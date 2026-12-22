using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Enums
{
    /// <summary>
    /// Groups related OnePage teaching examples across declarations.
    /// </summary>
    [Flags]
    public enum OnePageSkill
    {
        /// <summary>
        /// Traces a glyph from the active configuration and member declaration to the rendered icon.
        /// </summary>
        [AgentSkill<OnePageSkill>(
            OnePageSkill.GlyphResolution,
            "Check zero. Is a glyph expected? Check for an explicit Glyph, then trace the effective configuration to the item's enum type and member. Inspect the glyph attribute the control reads. If the wrong enum is active, see OnePageSkill.BindableConfiguration. If no glyph is supplied, check the expected fallback before investigating fonts.",
            "Verify that the active app configuration resolves IVSoftware.GlyphProvider.Portable.",
            "Check that the app includes the exact .ttf file as a MauiFont, including any nested font folder.",
            "Trace the selected UseOnePage extension and the ConfigureFonts callback in MauiProgram. Match the AddFont filename and alias to the file and the glyph enum's CSS font name.",
            "Verify that the assembly defining the glyph enum embeds the matching config.json.",
            "Check the resolved code point against the catalog and confirm the native control renders the expected icon.")]
        GlyphResolution = 1,

        /// <summary>
        /// Guides MAUI controls that expose a portable owner's configuration to XAML.
        /// </summary>
        [AgentSkill<OnePageSkill>(
            OnePageSkill.BindableConfiguration,
            "Keep Configure operations and ConfigurationChanged on IOnePageConfigurable. Opt in to IOnePageBindableConfiguration when a platform needs writable configuration state.",
            "Use Configuration for an enum type (x:Type) and Preset for an enum member (x:Static). Preserve internal setters on component-specific properties.",
            "Check that the MAUI control declares both bindable properties and forwards them through its existing PortableContext to an owner that implements IOnePageBindableConfiguration.",
            "Trace each setter to the action it applies. Verify type and preset independently, including binding updates and repeated assignments.")]
        BindableConfiguration = 2
    }
}
