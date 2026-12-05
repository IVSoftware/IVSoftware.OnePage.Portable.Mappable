using IVSoftware.Portable;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{

    [AttributeUsage(AttributeTargets.Field)]
    public class OnePageGlyphAttribute : OnePageAttribute
    {
        public OnePageGlyphAttribute() { }

        public OnePageGlyphAttribute(string cssFamily, string cssName)
            : this(cssName)
        {
            FontFamily = cssFamily;
        }
        public OnePageGlyphAttribute(string cssName)
        {
            GlyphName = cssName;
        }

        /// <summary>
        /// Resolves a typed glyph declaration through the enum and member CSS names.
        /// </summary>
        public OnePageGlyphAttribute(Type type, string member)
        {
            if (type is null)
                throw new ArgumentNullException(nameof(type));
            if (!type.IsEnum)
                throw new ArgumentException("Type must be an enum.", nameof(type));

            var glyph = (Enum)Enum.Parse(type, member);
            FontFamily = type.ToCssFontName();
            GlyphName = glyph.GetCssNameAttribute()?.Name ?? glyph.ToString();
        }

        public string FontFamily
        {
            get =>
                string.IsNullOrEmpty(_fontFamily)
                ? "onepage-icons"
                : _fontFamily;
            set
            {
                if (!Equals(_fontFamily, value))
                {
                    _fontFamily = value;
                }
            }
        }
        string _fontFamily = string.Empty;

        public string GlyphName
        {
            get =>
                string.IsNullOrEmpty(_glyphName)
                ? "help-circled-alt"
                : _glyphName;
            set
            {
                if (!Equals(_glyphName, value))
                {
                    _glyphName = value;
                }
            }
        }
        string _glyphName = string.Empty;
    }
}
