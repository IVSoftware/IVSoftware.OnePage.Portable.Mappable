using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Attributes


    [AttributeUsage(AttributeTargets.Field)]
public class OnePageGlyphAttribute : OnePageAttribute
{
    public OnePageGlyphAttribute(Type type, string member)
    {
    }
    public OnePageGlyphAttribute(string cssFamily, string cssName)
    {
        FontFamily = cssFamily;
        GlyphName = cssName;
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
