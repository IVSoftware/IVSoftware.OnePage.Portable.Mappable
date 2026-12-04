using IVSoftware.OnePage.Portable.Mappable.Attributes;
using System;
using System.Collections.Generic;
using System.Text;
using static IVSoftware.Portable.GlyphProvider;

namespace IVSoftware.OnePage.Portable.Mappable.Enums
{

    /// <summary>
    /// Controls visibility and behavior of elements in the navigation search bar.
    /// </summary>
    [Flags]
    public enum NavSearchConfigFlag
    {
        /// <summary>
        /// No elements are visible.
        /// </summary>
        None = 0x00000000,

        /// <summary>
        /// Displays the Back navigation button.
        /// </summary>
        BackNavigate = 0x00010000,

        /// <summary>
        /// Displays the Title element in the navigation bar.
        /// </summary>
        Title = 0x00020000,

        /// <summary>
        /// A configuration that provides Query behavior only.
        /// </summary>
        [OnePageGlyph(typeof(IconBasics), nameof(IconBasics.Search))]
        Query = 0x00040000,

        /// <summary>
        /// A configuration that provides Filter behavior only.
        /// </summary>
        [OnePageGlyph(typeof(IconBasics), nameof(IconBasics.Filter))]
        Filter = 0x00100000,

#if false
        /// <summary>
        /// Displays the Clear button for clearing input.
        /// </summary>
        Clear = 0x00200000,
#endif

        /// <summary>
        /// Displays the Menu button for navigation options.
        /// </summary>
        [OnePageGlyph(cssName: "menu")]
        Menu = 0x00400000,
    }


    /// <summary>
    /// Flags-based enum controlling the visibility and behavior of elements in the navigation search bar.
    /// </summary>
    [Flags]
    public enum NavSearchConfig
    {
        Hidden = 0,

        /// <summary>
        /// Combines the Title and Menu elements.
        /// </summary>
        TitleAndMenu = NavSearchConfigFlag.Title | NavSearchConfigFlag.Menu,

        /// <summary>
        /// A configuration that provides both Query and Filter state-based behaviors.
        /// 
        /// This configuration interacts with:
        /// - <c>SearchEntryMode { Query, QueryAndFilter }</c> (bindable enum).
        /// - <c>SearchEntryState { Empty, Query, Filter }</c> (internal state-tracking enum).
        ///
        /// Behavior:
        /// - When typing starts, the Clear button appears, changing the state from <c>Empty</c> to <c>Clear</c>.
        /// - Committing the input triggers a query, with subsequent behavior determined by <c>SearchEntryMode</c>.
        ///
        /// <c>QueryAndFilter</c> Mode:
        /// - The state advances to <c>Filter</c>, making the Filter button visible via <c>NavSearchConfig.Filter</c>.
        /// - In this mode, "SelectAll" occurs, and tapping the Filter button clears the search text.
        /// - Text changes filter the current query result instead of initiating a new query.
        /// - First tap on the Clear button reverts to Query mode without clearing the text.
        /// - A second tap on Clear resets everything to <c>Empty</c>.
        /// </summary>
        QueryAndFilter = NavSearchConfigFlag.Query | NavSearchConfigFlag.Filter,

        /// <summary>
        /// Combines the Filter functionality with the Menu button.
        /// </summary>
        FilterOnlyWithMenu = NavSearchConfigFlag.Filter | NavSearchConfigFlag.Menu,

        /// <summary>
        /// Combines the Search functionality with the Menu button. When
        /// both are visible, the search placeholder text becomes "Search
        /// {Title}" and the Title label is hidden.
        /// </summary>
        QueryOnlyWithMenu = NavSearchConfigFlag.Query | NavSearchConfigFlag.Menu,

        /// <summary>
        /// Combines advanced Search and Query behavior with the Menu button.
        /// When both are visible, the search placeholder text becomes "Search
        /// {Title}" and the Title label is hidden.
        /// </summary>
        QueryAndFilterWithMenu = QueryAndFilter | NavSearchConfigFlag.Menu,

        /// <summary>
        /// Presents a back arrow icon.
        /// </summary>
        BackNavigate = NavSearchConfigFlag.BackNavigate,
    }
}
