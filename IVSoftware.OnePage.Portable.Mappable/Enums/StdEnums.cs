using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Mappable.Enums
{
    /// <summary>
    /// Canonical choices for names of XElements in OnePage
    /// </summary>
    public enum StdOnePageXElementName
    {
        // XBound types
        root,

        /// <summary>
        /// OnePage Mappable
        /// </summary>
        xop,

        command,
        config,
        deck,
        impl,
        menuitem,
        model,
        nav,
        result,
        type,

        /// <summary>
        /// Used by OnePageDeckManager to track a single 'component' node per OnePageComponent enum value.
        /// </summary>
        /// <remarks>
        /// Platforms may attempt to cast this element via To&lt;T&gt;, where T could be a View or Control.
        /// To ensure reliable casting, the 'component' element should remain clean and monolithic—avoid mixing types.
        /// </remarks>
        component,

        /// <summary>
        /// The single backing store for all of the above.
        /// </summary>
        components,

        /// <summary>
        /// Clickable
        /// </summary>
        modal,

        /// <summary>
        ///  Clickable
        /// </summary>
        action,

        /// <summary>
        /// Reusable singleton node which, once put into the DKL, should not
        /// allow its controls to be disposed even if it becomes unparented. 
        /// It's designed for dynamic configuration of Clickable Stacks and Content.
        /// </summary>
        cache,

        invalid,

        /// <summary>
        /// Created by the WithBoundOPID() extension.
        /// </summary>
        tbd,
    }

    /// <summary>
    /// Canonical choices for names of XAttributes in OnePage
    /// </summary>
    public enum StdOnePageXAttributeName
    {
        type,

        dualkeylookup,

        /// <summary>
        /// OnePage Mappable
        /// </summary>
        opm,

        /// <summary>
        /// OnePage Id
        /// </summary>
        opid,

        /// <summary>
        /// OnePage Collection Id
        /// </summary>
        opcid,

        /// <summary>
        /// Ad hoc XElement created for parameterless CTORs.
        /// </summary>
        placeholder,

        /// <summary>
        /// IOnePageView instance (limit 1)
        /// </summary>
        opview,

        /// <summary>
        /// IOnePageClickable instance (limit 1)
        /// </summary>
        opclickable,

        /// <summary>
        /// IOnePageClickable instance (limit 1)
        /// </summary>
        opbutton,

        /// <summary>
        /// OnePageCollectionSource instance (limit 1)
        /// </summary>
        opcs,

        /// <summary>
        /// OnePageClickableStack instance (limit 1)
        /// </summary>
        opstk,

        /// <summary>
        /// OnePageNavSearchBar instance (limit 1)
        /// </summary>
        opnsb,

        /// <summary>
        /// OnePageMenuDrawer instance (limit 1)
        /// </summary>
        opmd,
    }
}
