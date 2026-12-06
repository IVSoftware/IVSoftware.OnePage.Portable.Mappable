using IVSoftware.Portable;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    [AttributeUsage(AttributeTargets.Field)]
    public abstract class OnePageGlyphAttribute : OnePageAttribute
    {
        /// <summary>
        /// Identifies the glyph enum whose assembly owns the catalog configuration.
        /// </summary>
        public abstract Type GlyphType { get; }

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
