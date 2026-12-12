using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable.Disposable;
using System.ComponentModel;
using System.Reflection;

namespace IVSoftware.OnePage.Portable.Mappable
{
    partial class OPMappableImpl
    {
        /// <summary>
        /// Resolves only a validated, declared peer exchange to its platform and portable property identities.
        /// </summary>
        public (string Platform, string Portable)? GetDeclaredPlatformPropertyExchange(
            IOnePagePlatformContext platform, string? propertyName, Func<string, bool> hasNativeBinding)
        {
            if (ReferenceEquals(platform, PlatformContext) && propertyName is { Length: > 0 } &&
                FindTypeExchangeProperties(platform, propertyName, hasNativeBinding) is { } exchange)
                return (exchange.Platform.Name, exchange.Portable.Name);
            return null;
        }

        /// <summary>
        /// Exchanges a declared platform property with this portable owner under the caller's authority.
        /// </summary>
        /// <remarks>
        /// The platform adapter supplies native-binding validation; this base has no MAUI dependency.
        /// The caller retains the property authority until the receiving setter's notifications finish.
        /// </remarks>
        public bool SynchronizePlatformProperty(IOnePagePlatformContext platform, string? propertyName,
            Provenance provenance, Func<string, bool> hasNativeBinding)
        {
            if (!ReferenceEquals(platform, PlatformContext) ||
                propertyName is not { Length: > 0 } ||
                provenance is not (Provenance.Native or Provenance.Bindable or Provenance.Portable) ||
                FindTypeExchangeProperties(platform, propertyName, hasNativeBinding) is not { } exchange)
            {
                return false;
            }

            // Direction comes from the winning epoch, not the returning notification's sender.
            return provenance == Provenance.Portable
                ? CopyProperty(this, exchange.Portable, platform, exchange.Platform)
                : CopyProperty(platform, exchange.Platform, this, exchange.Portable);
        }

        /// <summary>
        /// Keeps two explicitly named collaborator properties synchronized until the returned token is disposed.
        /// </summary>
        /// <remarks>
        /// The source supplies the initial value. The component owns the token and disposes it before
        /// replacing either collaborator. Notifications and setters run synchronously on the owner's thread.
        /// </remarks>
        protected IDisposable SynchronizeProperties(INotifyPropertyChanged source, string sourcePropertyName,
            INotifyPropertyChanged target, string targetPropertyName)
        {
            if (source is null) throw new ArgumentNullException(nameof(source));
            if (target is null) throw new ArgumentNullException(nameof(target));
            var sourceProperty = FindWritableProperty(source.GetType(), sourcePropertyName)
                ?? throw new ArgumentException("A public readable, writable source property is required.", nameof(sourcePropertyName));
            var targetProperty = FindWritableProperty(target.GetType(), targetPropertyName)
                ?? throw new ArgumentException("A public readable, writable target property is required.", nameof(targetPropertyName));
            if (sourceProperty.PropertyType != targetProperty.PropertyType)
            {
                throw new ArgumentException("Exchanged properties must have the same type.", nameof(targetPropertyName));
            }

            return new PropertyExchange(source, sourceProperty, target, targetProperty);
        }

        /// <summary>
        /// Resolves opted-in platform properties through the generic attribute's portable contract.
        /// </summary>
        private (PropertyInfo Platform, PropertyInfo Portable)? FindTypeExchangeProperties(
            IOnePagePlatformContext platform, string propertyName, Func<string, bool> hasNativeBinding)
        {
            if (platform is not IOnePageTypeExchangeAbstraction) return null;
            foreach (var contract in platform.GetType().GetInterfaces())
            {
                if (!typeof(IOnePageTypeExchangeAbstraction).IsAssignableFrom(contract)) continue;
                foreach (var property in contract.GetProperties())
                {
                    if (!IsWritableProperty(property)) continue;
                    var declaration = property.GetCustomAttributes(inherit: false)
                        .SingleOrDefault(attribute =>
                            attribute.GetType() is { IsGenericType: true } attributeType &&
                            attributeType.GetGenericTypeDefinition() == typeof(OnePageTypeExchangeAbstractionAttribute<>));
                    if (declaration is null) continue;

                    var declarationType = declaration.GetType();
                    var portableContract = declarationType.GetGenericArguments()[0];
                    var portableName = (string)declarationType
                        .GetProperty(nameof(OnePageTypeExchangeAbstractionAttribute<object>.PropertyName))!.GetValue(declaration)!;
                    var requiresBinding = (bool)declarationType
                        .GetProperty(nameof(OnePageTypeExchangeAbstractionAttribute<object>.HasNativeBinding))!.GetValue(declaration)!;
                    if ((property.Name != propertyName && portableName != propertyName) ||
                        !portableContract.IsInstanceOfType(this) ||
                        (requiresBinding && !hasNativeBinding(property.Name))) continue;

                    var portableProperty = FindWritableProperty(portableContract, portableName);
                    if (portableProperty is not null && portableProperty.PropertyType == property.PropertyType)
                    {
                        return (property, portableProperty);
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Finds public instance accessors, including properties declared by inherited interfaces.
        /// </summary>
        private static PropertyInfo? FindWritableProperty(Type type, string propertyName) =>
            new[] { type }.Concat(type.GetInterfaces())
                .SelectMany(contract => contract.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                .FirstOrDefault(property => property.Name == propertyName && IsWritableProperty(property));

        /// <summary>
        /// Excludes indexers and properties lacking either public accessor.
        /// </summary>
        private static bool IsWritableProperty(PropertyInfo property) =>
            property.GetIndexParameters().Length == 0 &&
            property.GetMethod?.IsPublic == true && property.SetMethod?.IsPublic == true;

        /// <summary>
        /// Applies a changed value through the destination setter so its ordinary notifications remain intact.
        /// </summary>
        private static bool CopyProperty(object source, PropertyInfo sourceProperty,
            object target, PropertyInfo targetProperty)
        {
            var value = sourceProperty.GetValue(source);
            if (Equals(value, targetProperty.GetValue(target))) return false;
            targetProperty.SetValue(target, value);
            return true;
        }

        /// <summary>
        /// Owns a collaborator pair's subscriptions and one authority epoch for each synchronous exchange.
        /// </summary>
        private sealed class PropertyExchange : IDisposable
        {
            private enum Endpoint { Source, Target }
            private readonly INotifyPropertyChanged _source;
            private readonly INotifyPropertyChanged _target;
            private readonly PropertyInfo _sourceProperty;
            private readonly PropertyInfo _targetProperty;
            private readonly AuthorityEpochProvider<Endpoint> _authority = new();
            private bool _disposed;

            /// <summary>
            /// Subscribes both endpoints and initializes the target from the source.
            /// </summary>
            public PropertyExchange(INotifyPropertyChanged source, PropertyInfo sourceProperty,
                INotifyPropertyChanged target, PropertyInfo targetProperty)
            {
                _source = source;
                _target = target;
                _sourceProperty = sourceProperty;
                _targetProperty = targetProperty;
                _source.PropertyChanged += OnSourceChanged;
                _target.PropertyChanged += OnTargetChanged;
                try { Synchronize(Endpoint.Source); }
                catch
                {
                    // A failed initial setter must not strand either subscription.
                    Dispose();
                    throw;
                }
            }

            /// <summary>
            /// Copies source changes, including an all-properties notification.
            /// </summary>
            private void OnSourceChanged(object? sender, PropertyChangedEventArgs e)
            {
                if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == _sourceProperty.Name)
                    Synchronize(Endpoint.Source);
            }

            /// <summary>
            /// Copies target changes, including an all-properties notification.
            /// </summary>
            private void OnTargetChanged(object? sender, PropertyChangedEventArgs e)
            {
                if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == _targetProperty.Name)
                    Synchronize(Endpoint.Target);
            }

            /// <summary>
            /// Settles one exchange while its returning notifications remain in the same authority epoch.
            /// </summary>
            private void Synchronize(Endpoint origin)
            {
                if (_disposed || !_authority.IsZero()) return;
                using (_authority.RequestAuthority(origin))
                {
                    if (origin == Endpoint.Source)
                    {
                        CopyProperty(_source, _sourceProperty, _target, _targetProperty);
                        // Reflect any normalization or rejection performed by the receiving setter.
                        CopyProperty(_target, _targetProperty, _source, _sourceProperty);
                    }
                    else
                    {
                        CopyProperty(_target, _targetProperty, _source, _sourceProperty);
                        CopyProperty(_source, _sourceProperty, _target, _targetProperty);
                    }
                }
            }

            /// <summary>
            /// Releases both subscriptions without changing either collaborator's value.
            /// </summary>
            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                _source.PropertyChanged -= OnSourceChanged;
                _target.PropertyChanged -= OnTargetChanged;
            }
        }
    }
}
