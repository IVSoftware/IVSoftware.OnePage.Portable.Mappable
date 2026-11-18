namespace IVSoftware.OnePage.Portable.Enums;

/// <summary>
/// Supplies a unique temporary identity before an application declaration is adopted.
/// </summary>
public enum OnePageAutoIncrementId { Create }

/// <summary>
/// Names low-level identity and composition nodes without defining presentation policy.
/// </summary>
public enum StdOnePageXElementName
{
    root, node, opm, opid, opl, model, type, tbd, unary, opinput, invalid, view,
}

/// <summary>
/// Names shared bound attributes used by identity and lateral composition.
/// </summary>
public enum StdOnePageXAttributeName
{
    type, dualkeylookup, opid, placeholder, opview,
}
