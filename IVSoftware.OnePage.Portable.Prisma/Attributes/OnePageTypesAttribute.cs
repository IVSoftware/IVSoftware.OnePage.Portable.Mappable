namespace IVSoftware.OnePage.Portable.Attributes
{
    [AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
    public class OnePageTypesAttribute : OnePageAttribute
    {
        public OnePageTypesAttribute(Type type, params Type[] types)
        {
            _types.Add(type);
            _types.AddRange(types);
        }
        private List<Type> _types = new();
        public IReadOnlyList<Type> Types => _types;
    }


}
