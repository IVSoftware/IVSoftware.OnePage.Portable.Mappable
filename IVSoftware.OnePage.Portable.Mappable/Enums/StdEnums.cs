using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Enums
{
    /// <summary>
    /// Canonical choices for names of XElements in OnePage
    /// </summary>
    public enum StdOnePageXElementName
    {
        // XBound types
        root,
        node,

        #region O N E    P A G E    T Y P E S

        /// <summary>
        /// OnePage Mappable
        /// </summary>
        opm,

        /// <summary>
        /// OnePageId
        /// </summary>
        opid,

        /// <summary>
        /// OnePage Lateral
        /// </summary>
        opl,

        /// <summary>
        /// OnePaheClickable
        /// </summary>
        opc,

        /// <summary>
        /// OnePageView
        /// </summary>
        opv,
        #endregion O N E    P A G E    T Y P E S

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

#if true
        /// <summary>
        /// Reusable singleton node which, once put into the DKL, should not
        /// allow its controls to be disposed even if it becomes unparented. 
        /// It's designed for dynamic configuration of Clickable Stacks and Content.
        /// </summary>
        cache,
#endif

        tbd,
        unary,
        opinput,
        invalid,
        view,
        xop,
    }

    /// <summary>
    /// Canonical choices for names of XAttributes in OnePage
    /// </summary>
    public enum StdOnePageXAttributeName
    {
        type,

        dualkeylookup,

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
        /// OnePageCollectionSource instance (limit 1)
        /// </summary>
        opcs,
    }
}
