using System;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    /// <summary>
    /// Declares a glyph using its enum type and value while retaining the shared glyph attribute contract.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class OnePageGlyphAttribute<TGlyph> : OnePageGlyphAttribute
        where TGlyph : struct, Enum
    {
        /// <summary>
        /// Resolves the font family and member CSS name through the existing typed glyph declaration.
        /// </summary>
        public OnePageGlyphAttribute(TGlyph glyph)
            : base(typeof(TGlyph), glyph.ToString())
        {
        }
    }
}
