namespace IVSoftware.OnePage.Portable.Mappable.Attributes
{
    /// <summary>
    /// Accepts one or more discovery names to be used during type resolution.
    /// Names may be passed as separate strings or as a single comma-delimited string.
    /// </summary>
    /// <remarks>
    /// In the absence of this attribute, a OnePage heuristic provides for discovery
    /// of a concrete IOnePageUI when a lateral is initiated in the portable code.
    /// *This means the portable module compiles without having to be platform aware*
    ///  Late binding follows these rules to identify the concrete class to activate:
    ///  1. First there is a portable class SomeClassImpl : ISomeClass
    ///     a. The heuristic removes "Impl" to form a common base string.
    ///     b. It will also remove a leading "I" if it's working from an interface.
    ///  2. Now it just has to reflect the app domain.
    ///     a. The common string must be an exact match for a concrete Type.Name
    ///     b. Close doesn't count.It's Equals not Contains.
    ///     c. Concrete type must implement ISomeClass and IOnePageUI
    /// But what if we want to test an alternative platform control, or for some
    /// other reason the concrete type doesn't fit the mold? For that we offer
    /// the OnePageDiscoveryHintAttribute, which short circuits the heuristic. 
    /// - Access versions or protos like SomeClassProto
    /// - You can even include a namespace, like WinForms.SomeClassAlt
    /// </remarks>
    [OnePageCanonical("OnePage discovery")]
    [AttributeUsage(AttributeTargets.Enum | AttributeTargets.Class)]
    public class OnePageDiscoveryHintAttribute : OnePageAttribute
    {
        public OnePageDiscoveryHintAttribute(string primary, params string[] fallbackNames)
        {
            var parsed =
                (new[] { primary })
                .Concat(fallbackNames)
                .SelectMany(s => s.Split(','))
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToArray();

            Names = parsed;
        }
        public string[] Names { get; }
    }


}
