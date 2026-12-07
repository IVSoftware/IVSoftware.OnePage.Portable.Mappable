using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable.Common;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using static IVSoftware.Portable.Common.Common;

namespace IVSoftware.OnePage.Portable.Mappable.Events
{
    /// <summary>
    /// Self-raising event that initiates discovery of minimally-derived concrete types.
    /// </summary>
    public class PreviewTypeEventArgs : HandledEventArgs
    {
        public PreviewTypeEventArgs(IOnePageMappable opm)
        {
            _opm = opm;
            if (opm is null)
            {
                this.ThrowHard<ArgumentException>(
                    $"{nameof(PreviewTypeEventArgs)} requires non-null IOnePageMappable in CTor.");
            }
            else
            {
                // Short circuit on authoritative member attribute
                if (opm.OnePageId.GetOnePageTypeFromAttribute() is { } typeFromMember)
                {
                    if(typeFromMember.IsInterface)
                    {

                    }
                    else if (typeFromMember.IsClass && !typeFromMember.IsAbstract)
                    {

                    }
                }
                // Collect the instance's interfaces derived from IOnePageMappable.
                var onePageInterfaces = opm
                    .GetType()
                    .GetInterfaces()
                    .Where(interfaceType =>
                        interfaceType != typeof(IOnePageMappable) &&
                        typeof(IOnePageMappable).IsAssignableFrom(interfaceType))
                    .ToArray();

                // Depth zero identifies interfaces with no more-derived interface
                // in this instance's set. Unrelated branches can each have depth zero.
                var interfacesWithDepth = onePageInterfaces
                    .Select(interfaceType => new
                    {
                        Type = interfaceType,
                        Depth = localGetDepth(interfaceType),
                    })
                    .OrderBy(entry => entry.Depth)
                    .ToArray();

                DerivedOnePageInterfaces = interfacesWithDepth
                    .Select(entry => entry.Type)
                    .ToArray();

                var depthZeroInterfaces = interfacesWithDepth
                    .Where(entry => entry.Depth == 0)
                    .Select(entry => entry.Type)
                    .ToArray();

                // Discover concrete implementations through the existing type cache.
                // A candidate must implement at least one depth-zero interface.
                var concreteCandidates = 
                    TypeCache
                    .Values
                    .Where(candidate =>
                        candidate.IsClass &&
                        !candidate.IsAbstract &&
                        !candidate.ContainsGenericParameters &&
                        depthZeroInterfaces.Any(anchor =>
                            anchor.IsAssignableFrom(candidate)))
                    .Distinct()
                    .ToArray();

                // Retain all matches; Best selection belongs to the next ticket.
                PortableContexts = concreteCandidates
                    .Where(candidate =>
                        typeof(IOnePagePortableContext).IsAssignableFrom(candidate))
                    .ToArray();

                PlatformContexts = concreteCandidates
                    .Where(candidate =>
                        typeof(IOnePagePlatformContext).IsAssignableFrom(candidate))
                    .ToArray();

                BestPortableContext = PortableContexts.Length == 1
                    ? PortableContexts[0]
                    : null;

                BestPlatformContext = PlatformContexts.Length == 1
                    ? PlatformContexts[0]
                    : null;

                #region L o c a l F x

                // Measure down from the most-derived interfaces, which have depth zero.
                int localGetDepth(Type interfaceType)
                    => onePageInterfaces
                        .Where(other =>
                            other != interfaceType &&
                            interfaceType.IsAssignableFrom(other))
                        .Select(other => localGetDepth(other) + 1)
                        .DefaultIfEmpty(0)
                        .Max();

                #endregion L o c a l F x
            }
        }

        IOnePageMappable _opm;

        [Flags]
        enum Weight
        {
            NotNull       = 0x1,
            IsLessDerived = 0x2,
            Concrete      = 0x4,
        }
        public Enum OnePageId => _opm.OnePageId;

        /// <summary>
        ///  Fluent self-raise.
        /// </summary>
        public static PreviewTypeEventArgs Raise(PreviewTypeEventArgs e, bool @throw = false)
        {
            return global::IVSoftware.OnePage.Portable.Mappable.Framework.RaiseEvent(e);
        }

        /// <summary>
        /// Gets the component interface derived from the request's discovery anchor.
        /// </summary>
        public Type BestDerivedOnePageInterface { get; } = typeof(IOnePageMappable);
        public Type[] DerivedOnePageInterfaces { get; } = [];


        /// <summary>
        /// Gets whether the enum member declares ordered alternatives for the requested roles.
        /// </summary>
        public bool HasOrderedCandidates { get; }

        // End User Dev may choose to override these.
        public Type? BestPortableContext { get; set; }
        public Type? BestPlatformContext { get; set; }

        public Type[] PlatformContexts { get; } = [];
        public Type[] PortableContexts { get; } = [];
    }
}
