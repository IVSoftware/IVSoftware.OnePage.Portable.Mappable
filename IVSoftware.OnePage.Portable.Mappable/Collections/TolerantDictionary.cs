using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
namespace IVSoftware.OnePage.Portable.Mappable.Collections
{
    /// A dictionary that tolerates missing keys by returning default(TValue) instead of throwing,  
    /// and safely overrides Remove to avoid exceptions on missing keys.
    public class TolerantDictionary<TKey, TValue> : Dictionary<TKey, TValue> where TKey : notnull
    {
        public new TValue? this[TKey key]
        {
            get => TryGetValue(key, out var value) ? value : default;
            set => base[key] = value!;
        }

        public new bool Remove(TKey key)
        {
            if (ContainsKey(key))
            {
                return base.Remove(key);
            }
            return false;
        }
    }

}
