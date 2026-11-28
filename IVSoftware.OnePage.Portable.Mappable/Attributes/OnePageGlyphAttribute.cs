using IVSoftware.OnePage.Portable.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Attributes
{

    [AttributeUsage(AttributeTargets.Field)]
    public class OnePageGlyphAttribute : OnePageAttribute
    {
        public OnePageGlyphAttribute(string cssFamily, string cssName)
            : this(cssName)
        {
            FontFamily = cssFamily;
        }
        public OnePageGlyphAttribute(string cssName)
        {
            GlyphName = cssName;
        }
        public OnePageGlyphAttribute(OnePageIcon glyph)
        {

        }
        public OnePageGlyphAttribute(Type type, string member)
        {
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
