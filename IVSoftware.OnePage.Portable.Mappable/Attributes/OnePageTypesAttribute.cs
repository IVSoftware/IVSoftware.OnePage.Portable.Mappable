namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    /// <summary>
    /// Declares a discovery anchor or ordered type alternatives for a OnePage identity.
    /// </summary>
    /// <remarks>
    /// A single Type participates in conventional anchor weighting. Multiple Types or
    /// an ordered list of names propose the first eligible candidate for each role.
    /// Names let a portable declaration refer to types that may be absent in the current host.
    /// PreviewType can replace a proposal or supply one for an unresolved role.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
    public class OnePageTypesAttribute : OnePageAttribute
    {
        public OnePageTypesAttribute(Type type, params Type[] types)
        {
            Types = Array.AsReadOnly(new[] { type }.Concat(types).ToArray());
        }

        public OnePageTypesAttribute(string name, params string[] fallbackNames)
        {
            Names = Array.AsReadOnly(new[] { name }.Concat(fallbackNames).ToArray());
        }

        public IReadOnlyList<Type> Types { get; } = Array.Empty<Type>();
        public IReadOnlyList<string> Names { get; } = Array.Empty<string>();
    }


}
