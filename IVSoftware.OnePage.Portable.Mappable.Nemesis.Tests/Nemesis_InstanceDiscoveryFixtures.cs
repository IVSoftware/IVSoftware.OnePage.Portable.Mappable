using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Supplies isolated public candidate families for the current instance discovery contract.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - Requests supply metadata without invoking OPMappableImpl's construction-time discovery.
/// </remarks>
public static class Nemesis_InstanceDiscoveryFixtures
{
    public enum Identity
    {
        Ordinary, Other,
        [OnePage<Nemesis_LeafPlatform>] DeclaredClass,
        [OnePage<ILeaf>] DeclaredInterface,
        [OnePage<IAmbiguous>] DeclaredAmbiguous,
        [OnePage<Nemesis_AbstractPortable>] AbstractDeclaration,
    }

    public interface IBase : IOnePageMappable { }
    public interface ILeaf : IBase { }
    public interface ILeft : IOnePageMappable { }
    public interface IRight : IOnePageMappable { }
    public interface IAmbiguous : IOnePageMappable { }
    public interface IAbsent : IOnePageMappable { }

    /// <summary>
    /// Counts candidate construction and supplies only the metadata discovery consumes.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; no native UI or production construction is simulated here.
    /// </remarks>
    public abstract class Nemesis_Metadata : IOnePageMappable
    {
        protected Nemesis_Metadata() { Constructions++; XBA = new("probe", this); }
        public static int Constructions { get; private set; }
        public Enum OnePageId { get; set; } = Identity.Ordinary;
        public XElement XOP { get; } = new("probe");
        public XElement PXOP { get; set; } = new("parent");
        public XBoundAttribute XBA { get; }
        public Type? DerivedOnePageInterface => GetType().GetDerivedIMappable();
        public IOnePageDualKeyLookup? DKL => null;
        public IOnePagePortableContext PortableContext => this as IOnePagePortableContext
            ?? throw new InvalidOperationException("Metadata-only request has no portable peer.");
        public IOnePagePlatformContext? PlatformContext { get; set; }
        public event PropertyChangedEventHandler? PropertyChanged
        {
            add => throw new InvalidOperationException("Discovery must not subscribe to requests.");
            remove => throw new InvalidOperationException("Discovery must not subscribe to requests.");
        }
    }

    /// <summary>
    /// Marks a candidate as portable without providing a second discovery implementation.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; candidate methods are never used by metadata discovery.
    /// </remarks>
    public abstract class Nemesis_PortableCandidate : Nemesis_Metadata, IOnePagePortableContext
    {
        public IOnePagePCIAuthorityDictionary PCIAuthorities { get; } = new PCIAuthorityDictionary();
        public void RaiseEvent<T>(object? sender, T e)
            => throw new InvalidOperationException("Discovery must not dispatch candidate events.");
    }

    /// <summary>
    /// Marks a candidate as platform-owned without creating a native control.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; native lifecycle subscriptions are forbidden in metadata discovery.
    /// </remarks>
    public abstract class Nemesis_PlatformCandidate : Nemesis_Metadata, IOnePagePlatformContext
    {
        IOnePagePortableContext IOnePagePlatformContext.PortableContext
        {
            get => throw new InvalidOperationException("Discovery must not attach candidates.");
            set => throw new InvalidOperationException("Discovery must not attach candidates.");
        }
        public event EventHandler? PlatformComponentCreated
        {
            add => throw new InvalidOperationException("Discovery must not subscribe to candidates.");
            remove => throw new InvalidOperationException("Discovery must not subscribe to candidates.");
        }
    }

    /// <summary>
    /// Supplies a request with a single most-derived interface.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_LeafRequest : Nemesis_Metadata, ILeaf { }

    /// <summary>
    /// Supplies the unique portable implementation of the leaf contract.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_LeafPortable : Nemesis_PortableCandidate, ILeaf { }

    /// <summary>
    /// Supplies the unique platform implementation of the leaf contract.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_LeafPlatform : Nemesis_PlatformCandidate, ILeaf { }

    /// <summary>
    /// Supplies two unrelated interface branches on one request.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_BranchRequest : Nemesis_Metadata, ILeft, IRight { }

    /// <summary>
    /// Supplies one role from the left branch.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_LeftPortable : Nemesis_PortableCandidate, ILeft { }

    /// <summary>
    /// Supplies the other role from the right branch.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_RightPlatform : Nemesis_PlatformCandidate, IRight { }

    /// <summary>
    /// Supplies a request whose contract has several candidates for each role.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_AmbiguousRequest : Nemesis_Metadata, IAmbiguous { }

    /// <summary>
    /// Supplies the first ambiguous portable candidate.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_AmbiguousPortableA : Nemesis_PortableCandidate, IAmbiguous { }

    /// <summary>
    /// Supplies the second ambiguous portable candidate.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_AmbiguousPortableB : Nemesis_PortableCandidate, IAmbiguous { }

    /// <summary>
    /// Supplies the first ambiguous platform candidate.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_AmbiguousPlatformA : Nemesis_PlatformCandidate, IAmbiguous { }

    /// <summary>
    /// Supplies the second ambiguous platform candidate.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_AmbiguousPlatformB : Nemesis_PlatformCandidate, IAmbiguous { }

    /// <summary>
    /// Supplies an abstract candidate that must be excluded.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public abstract class Nemesis_AbstractPortable : Nemesis_PortableCandidate, IAmbiguous { }

    /// <summary>
    /// Supplies an open generic candidate that must be excluded.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_OpenPortable<T> : Nemesis_PortableCandidate, IAmbiguous { }

    /// <summary>
    /// Supplies a valid contract with no portable or platform candidates.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; metadata fixture.
    /// </remarks>
    public sealed class Nemesis_AbsentRequest : Nemesis_Metadata, IAbsent { }
}
