using System.Reflection;
using System.Runtime.Loader;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Prisma.Nemesis.Fixtures;
using IVSoftware.Portable.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SharedCommon = IVSoftware.Portable.Common.Common;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

/// <summary>
/// Verifies exact-name activation, checked overrides, and Common's later-loaded inventory.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
[TestClass]
public sealed class Nemesis_DiscoveryTests
{
    [TestMethod]
    public void ExactNamesAmbiguityAndExplicitOverridesRetainPortableActivationOwnership()
    {
        localSubtestExactNameAndHints();
        localSubtestRealAmbiguity();
        localSubtestOverrideAndEventOrder();
        localSubtestVetoAndInvalidOverride();

        #region S U B T E S T S
        void localSubtestExactNameAndHints()
        {
            var portable = new Nemesis_DiscoveredPeerImpl();
            var activation = new ActivatePlatformTypeEventArgs(portable);
            CollectionAssert.AreEquivalent(new[] { typeof(Nemesis_DiscoveredPeer) }, activation.Candidates);
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeer), activation.BestMatch);
            Assert.IsFalse(activation.Candidates.Contains(typeof(Nemesis_DiscoveredPeerDescendant)));

            var hinted = new Nemesis_HintedImpl();
            Assert.IsNotNull(hinted.PlatformContext);
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeer), hinted.PlatformContext.GetType());
            Assert.AreSame(hinted, hinted.PlatformContext.PortableContext);
        }

        void localSubtestRealAmbiguity()
        {
            var portable = new Nemesis_AmbiguousPeerImpl();
            var activation = new ActivatePlatformTypeEventArgs(portable);
            CollectionAssert.AreEquivalent(new[]
            {
                typeof(Fixtures.Left.Nemesis_AmbiguousPeer),
                typeof(Fixtures.Right.Nemesis_AmbiguousPeer),
            }, activation.Candidates);
            Assert.IsNull(activation.BestMatch);
            Assert.IsNull(portable.PlatformContext,
                "Ambiguity must remain headless unless the developer explicitly selects an implementation.");
        }

        void localSubtestOverrideAndEventOrder()
        {
            var events = new List<string>();
            ActivatePlatformTypeEventArgs? selected = null;
            object? activationSender = null;
            void localSelect(object? sender, ActivatePlatformTypeEventArgs e)
            {
                if (sender is Nemesis_AmbiguousPeerImpl)
                {
                    activationSender = sender;
                    selected = e;
                    events.Add("activation:" + e.Candidates.Length);
                    e.BestMatch = typeof(Fixtures.Left.Nemesis_AmbiguousPeer);
                }
            }
            void localObserve(object? sender, EventArgs e)
            {
                if (sender is Nemesis_AmbiguousPeerImpl && e is ActivatePlatformTypeEventArgs)
                {
                    Assert.AreSame(selected, e);
                    events.Add("framework:" + ((ActivatePlatformTypeEventArgs)e).BestMatch!.Namespace!.Split('.').Last());
                }
            }
            Framework.ActivatePlatformType += localSelect;
            Framework.FrameworkEventRaised += localObserve;
            try
            {
                var portable = new Nemesis_AmbiguousPeerImpl();
                Assert.AreSame(portable, activationSender);
                Assert.IsNotNull(portable.PlatformContext);
                Assert.AreEqual(typeof(Fixtures.Left.Nemesis_AmbiguousPeer), portable.PlatformContext.GetType());
                Assert.AreSame(portable, portable.PlatformContext.PortableContext);
                CollectionAssert.AreEqual(new[] { "activation:2", "framework:Left" }, events);
            }
            finally
            {
                Framework.ActivatePlatformType -= localSelect;
                Framework.FrameworkEventRaised -= localObserve;
            }
        }

        void localSubtestVetoAndInvalidOverride()
        {
            void localVeto(object? sender, ActivatePlatformTypeEventArgs e)
            {
                if (sender is Nemesis_DiscoveredPeerImpl) e.BestMatch = null;
            }
            Framework.ActivatePlatformType += localVeto;
            try
            {
                Assert.IsNull(new Nemesis_DiscoveredPeerImpl().PlatformContext);
            }
            finally
            {
                Framework.ActivatePlatformType -= localVeto;
            }
            Assert.IsNotNull(new Nemesis_DiscoveredPeerImpl().PlatformContext,
                "A veto must not be cached as the permanent result of later discovery.");

            void localInvalid(object? sender, ActivatePlatformTypeEventArgs e)
            {
                if (sender is Nemesis_AmbiguousPeerImpl) e.BestMatch = typeof(string);
            }
            Framework.ActivatePlatformType += localInvalid;
            try
            {
                Assert.ThrowsExactly<InvalidOperationException>(() => new Nemesis_AmbiguousPeerImpl());
            }
            finally
            {
                Framework.ActivatePlatformType -= localInvalid;
            }
        }
        #endregion S U B T E S T S
    }

    [TestMethod]
    public void CommonInventoryDiscoversAndConstructsARealLaterLoadedPair()
    {
        const string assemblyName = "IVSoftware.OnePage.Portable.Prisma.Nemesis.LateLoad.Fixture";
        const string implementationName = "IVSoftware.OnePage.Portable.Prisma.Nemesis.LateLoad.Nemesis_LatePeerImpl";
        const string platformName = "IVSoftware.OnePage.Portable.Prisma.Nemesis.LateLoad.Nemesis_LatePeer";
        var inventory = SharedCommon.TypeCache;
        Assert.IsFalse(inventory.ContainsKey(implementationName));
        Assert.IsFalse(ActivatePlatformTypeEventArgs.PortableTypeCache.Any(type => type.FullName == implementationName));
        Assert.IsFalse(AppDomain.CurrentDomain.GetAssemblies().Any(assembly => assembly.GetName().Name == assemblyName));
        string path = Path.Combine(AppContext.BaseDirectory, "late-load", assemblyName + ".dll");
        Assert.IsTrue(File.Exists(path), "The solution build must include the controlled late-load fixture.");

        var fixture = AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
        var implementation = fixture.GetType(implementationName, throwOnError: true)!;
        var platform = fixture.GetType(platformName, throwOnError: true)!;
        Assert.AreSame(inventory, SharedCommon.TypeCache);
        Assert.IsTrue(inventory.TryGetValue(implementationName, out var cachedImplementation));
        Assert.IsTrue(inventory.TryGetValue(platformName, out var cachedPlatform));
        Assert.AreSame(implementation, cachedImplementation);
        Assert.AreSame(platform, cachedPlatform);
        Assert.IsTrue(ActivatePlatformTypeEventArgs.PortableTypeCache.Contains(implementation));
        Assert.IsTrue(ActivatePlatformTypeEventArgs.PlatformTypeCache.Contains(platform));

        var portable = (IOnePagePortableContext)Activator.CreateInstance(implementation)!;
        Assert.IsNotNull(portable.PlatformContext);
        Assert.AreEqual(platform, portable.PlatformContext.GetType());
        Assert.AreSame(portable, portable.PlatformContext.PortableContext);
        Assert.AreSame(portable.XOP, portable.PlatformContext.XOP);
        Assert.AreEqual(portable.OnePageId, portable.PlatformContext.OnePageId);
    }
}
