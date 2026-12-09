using IVSoftware.Portable;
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
        /// Resolves the font family and member CSS name from the declared enum type and value.
        /// </summary>
        public OnePageGlyphAttribute(TGlyph glyph)
        {
            FontFamily = typeof(TGlyph).ToCssFontName();
            GlyphName = glyph.GetCssNameAttribute()?.Name ?? glyph.ToString();
        }

        public OnePageGlyphAttribute(char literal)
        {
            Symbol = literal;
        }

        /// <summary>
        /// Retains the catalog owner independently of the decorated OnePage identity.
        /// </summary>
        public override Type GlyphType => typeof(TGlyph);

        public char Symbol { get; }
    }
}
