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
                this.ThrowHard<ArgumentException>($"{nameof(PreviewTypeEventArgs)} requires non-null IOnePageMappable in CTor.");
            }
            else
            {
                if(opm.OnePageId.GetType().GetOnePageTypeFromAttribute() is { } type)
                { }
                if (
                    opm.OnePageId.GetType()
                    .GetCustomAttributes()
                    .Select(attribute => attribute.GetType())
                    .SingleOrDefault(type =>
                        type.IsGenericType &&
                        type.GetGenericTypeDefinition() == typeof(OnePageAttribute<>))
                is { } attributeType)
                {
                    Type modelType = attributeType.GetGenericArguments()[0];
                    // Use modelType here.
                }
            }
        }

        IOnePageMappable _opm;

        /// <summary>
        /// Gets the component interface derived from the request's discovery anchor.
        /// </summary>
        public Type? DerivedOnePageInterface { get; }


        private Weight localInitWeightFlags(Type? weightedType)
        {
            Weight weight = 0; 
            if (weightedType is not null)
            {
                weight |= Weight.NotNull;
                if (!weightedType.IsAbstract) weight |= Weight.Concrete;
            }
            return weight;
        }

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
        /// Gets whether the enum member declares ordered alternatives for the requested roles.
        /// </summary>
        public bool HasOrderedCandidates { get; }

        // End User Dev may choose to override these.
        public Type? BestUI
        {
            get => throw new NotImplementedException();
            set
            {
                throw new NotImplementedException();
            }
        }

        public Type? BestImpl
        {
            get => throw new NotImplementedException();
            set
            {
                throw new NotImplementedException();
            }
        }
    }
}
