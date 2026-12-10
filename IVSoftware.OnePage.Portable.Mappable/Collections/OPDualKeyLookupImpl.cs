using System.Collections;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Collections;

/// <summary>
/// Presents XBoundObject's live lookup through both read-only dictionary directions.
/// </summary>
/// <remarks>
/// - Both dictionary views read the same inherited lookup; they retain no copied mappings.
/// - Direct and non-generic enumeration use enum-to-element order.
/// - Cast to the reverse dictionary for element-to-enum enumeration.
/// </remarks>
public class OPDualKeyLookupImpl : DualKeyLookup, IOnePageDualKeyLookup
{
    IEnumerable<Enum> IOnePageDualKeyLookup.EnumKeys => EnumKeys;
    IEnumerable<Enum> IReadOnlyDictionary<Enum, XElement>.Keys => EnumKeys;
    IEnumerable<XElement> IReadOnlyDictionary<Enum, XElement>.Values
        => EnumKeys.Select(key => ((IReadOnlyDictionary<Enum, XElement>)this)[key]);
    IEnumerable<XElement> IReadOnlyDictionary<XElement, Enum>.Keys
        => ((IReadOnlyDictionary<Enum, XElement>)this).Values;
    IEnumerable<Enum> IReadOnlyDictionary<XElement, Enum>.Values => EnumKeys;

    XElement IReadOnlyDictionary<Enum, XElement>.this[Enum key]
        => TryGetValue(key, out var value) ? value : throw new KeyNotFoundException();
    Enum IReadOnlyDictionary<XElement, Enum>.this[XElement key]
        => TryGetValue(key, out var value) ? value : throw new KeyNotFoundException();

    public bool ContainsKey(Enum key) => EnumKeys.Contains(key);
    public bool ContainsKey(XElement key) => this[key] is not null;

    public bool TryGetValue(Enum key, out XElement value)
    {
        if (ContainsKey(key) && this[key] is { } found)
        {
            value = found;
            return true;
        }
        value = null!;
        return false;
    }

    public bool TryGetValue(XElement key, out Enum value)
    {
        if (this[key] is { } found)
        {
            value = found;
            return true;
        }
        value = null!;
        return false;
    }

    public IEnumerator<KeyValuePair<Enum, XElement>> GetEnumerator()
        => EnumKeys.Select(key => new KeyValuePair<Enum, XElement>(key,
            ((IReadOnlyDictionary<Enum, XElement>)this)[key])).GetEnumerator();

    IEnumerator<KeyValuePair<XElement, Enum>> IEnumerable<KeyValuePair<XElement, Enum>>.GetEnumerator()
        => EnumKeys.Select(key => new KeyValuePair<XElement, Enum>(
            ((IReadOnlyDictionary<Enum, XElement>)this)[key], key)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
