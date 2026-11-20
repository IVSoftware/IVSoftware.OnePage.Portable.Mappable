namespace IVSoftware.OnePage.Portable.Enums;

/// <summary>
/// Supplies a unique temporary identity before an application declaration is adopted.
/// </summary>
public enum OnePageAutoIncrementId { Create }

/// <summary>
/// Do we merge the next two?
/// </summary>
/// <remarks>
/// These are shared XML names; their declarations do not install deck or manager implementations.
/// </remarks>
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

    /// <summary>
    /// Reusable singleton node which, once put into the DKL, should not
    /// allow its controls to be disposed even if it becomes unparented.
    /// It's designed for dynamic configuration of Clickable Stacks and Content.
    /// </summary>
    cache,

    tbd,
    unary,
    opinput,
    invalid,
    view,

    /// <summary>
    /// Names a discovered model XElement.
    /// </summary>
    xop,

    /// <summary>
    /// Names the manager that owns globals and independently scoped decks.
    /// </summary>
    mgr,
}

/// <summary>
/// Names shared OnePage XML attributes without installing their bound implementations.
/// </summary>
public enum StdOnePageXAttributeName
{
    /// <summary>
    /// Identifies the root configuration enum supplied to UseOnePage; view instances are retained under opview.
    /// </summary>
    type,

    /// <summary>
    /// Identifies the model's bidirectional identity lookup.
    /// </summary>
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

    /// <summary>
    /// Names the command resolved from a declared clickable sink.
    /// </summary>
    opcommand,

    /// <summary>
    /// Names the clickable sink bound laterally to a canonical operation node.
    /// </summary>
    opclickablesink,

    /// <summary>
    /// Names the portable application context supplied to a declared command.
    /// </summary>
    opcontext,

    /// <summary>
    /// Retains the portable OnePage implementation on its canonical model node.
    /// </summary>
    opimpl,

    /// <summary>
    /// Names the deck's configuration enum type.
    /// </summary>
    oproot,
}

public enum StdOnePageModalResult
{
    OK, Cancel, Apply, Save, Close, Back, Retry, Yes, No
}

public enum OnePageFrameworkState
{
    ResourcesPending,
    ResourcesLoaded,
}