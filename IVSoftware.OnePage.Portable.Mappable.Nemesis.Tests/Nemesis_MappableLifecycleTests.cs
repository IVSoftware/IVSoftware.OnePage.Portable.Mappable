using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Common;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies retained peer ownership, binding identity and the current native authority boundary.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; replaces archived replaceable-peer and retired component-dispatch scenarios.
/// - The production implementation remains unchanged; failures expose its current behavior.
/// </remarks>
[TestClass]
public sealed class Nemesis_MappableLifecycleTests
{
    [TestMethod]
    public void BothConstructionDirectionsRetainTheOriginalPortableOwnerAndBoundAttribute()
    {
        var platformFirst = new NemesisPlatformLateral();
        AssertPair(platformFirst.PortableContext, platformFirst, platformSupplied: true);
        var portableFirst = new NemesisPlatformLateralImpl();
        Assert.IsInstanceOfType<NemesisPlatformLateral>(portableFirst.PlatformContext);
        AssertPair(portableFirst, (NemesisPlatformLateral)portableFirst.PlatformContext, platformSupplied: false);
        Assert.AreNotSame(platformFirst.PortableContext, portableFirst);
        Assert.AreNotSame(platformFirst.XOP, portableFirst.XOP);

        static void AssertPair(OPMappableImpl portable, NemesisPlatformLateral platform, bool platformSupplied)
        {
            Assert.AreSame(portable, portable.PortableContext);
            Assert.AreSame(portable, platform.PortableContext);
            Assert.AreSame(platform, portable.PlatformContext);
            Assert.AreSame(portable.XOP, platform.XOP);
            var binding = portable.ReverseLookupXBA();
            Assert.IsNotNull(binding);
            Assert.AreSame(binding, platform.ReverseLookupXBA());
            Assert.AreSame(binding, portable.XOP.Attribute(binding.Name));
            if (platformSupplied)
            {
                Assert.AreSame(platform, binding.Tag);
            }
            else
            {
                Assert.AreSame(portable, binding.Tag);
            }

            Assert.AreSame(binding, binding.WithPreferredContext(out var result));
            Assert.AreEqual(platformSupplied
                ? UpgradeContextResult.PlatformContextAlreadyFound
                : UpgradeContextResult.UpgradedToPlatformContext, result);
            Assert.AreSame(platform, binding.Tag);
            Assert.AreSame(binding, portable.ReverseLookupXBA());
        }
    }

    [TestMethod]
    public void ReaffirmingTheSamePeerIsBenignAndReplacingItRejectsWithoutMutation()
    {
        var original = new NemesisPlatformLateral();
        var portable = original.PortableContext;
        var replacement = new NemesisPlatformLateral();
        var before = portable.XOP.ToString(SaveOptions.DisableFormatting);
        int changes = 0;
        portable.PropertyChanged += (_, _) => changes++;
        var context = (IOnePagePortableContext)portable;
        context.PlatformContext = original;
        Assert.AreEqual(0, changes);
        Assert.ThrowsExactly<EUDContractException>(() => context.PlatformContext = replacement);
        Assert.AreSame(original, portable.PlatformContext);
        Assert.AreSame(original, portable.ReverseLookupXBA()?.Tag);
        Assert.AreSame(portable, original.PortableContext);
        Assert.AreEqual(before, portable.XOP.ToString(SaveOptions.DisableFormatting));
        Assert.AreEqual(0, changes);
    }

    /// <summary>
    /// Preserves explicit null rejection for both headless and attached instances.
    /// </summary>
    /// <remarks>
    /// The constructor fix permits absence of a discovered peer, not a request to
    /// clear the peer. Rejection must preserve identity, XML, binding and notifications.
    /// </remarks>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ExplicitNullPeerAssignmentStillRejectsWithoutMutation(bool attached)
    {
        OPMappableImpl portable = attached
            ? new NemesisPlatformLateral().PortableContext
            : new NemesisPreviewSuppliedImpl();
        var context = (IOnePagePortableContext)portable;
        var platform = portable.PlatformContext;
        var node = portable.XOP;
        var binding = portable.ReverseLookupXBA();
        Assert.IsNotNull(binding);
        var tag = binding.Tag;
        var identity = portable.OnePageId;
        var before = node.ToString(SaveOptions.DisableFormatting);
        int notifications = 0;
        portable.PropertyChanged += (_, _) => notifications++;

        Assert.ThrowsExactly<InvalidOperationException>(() => context.PlatformContext = null);

        Assert.AreSame(platform, portable.PlatformContext);
        Assert.AreSame(node, portable.XOP);
        Assert.AreSame(binding, portable.ReverseLookupXBA());
        Assert.AreSame(tag, binding.Tag);
        Assert.AreSame(identity, portable.OnePageId);
        Assert.AreEqual(before, node.ToString(SaveOptions.DisableFormatting));
        Assert.AreEqual(0, notifications);
    }

    /// <summary>
    /// Retains headless state and replays its pending notification on later attachment.
    /// </summary>
    /// <remarks>
    /// Skipping the constructor's absent-peer assignment must leave the existing
    /// offline queue intact. Later attachment retains the original node and binding
    /// and drains the queued identity notification exactly once.
    /// </remarks>
    [TestMethod]
    public void HeadlessConstructionRetainsPendingStateUntilOneLaterPeerAttaches()
    {
        var portable = new NemesisPreviewSuppliedImpl();
        Assert.IsNull(portable.PlatformContext);
        var node = portable.XOP;
        var binding = portable.ReverseLookupXBA();
        Assert.IsNotNull(binding);
        Assert.AreSame(portable, binding.Tag);
        var changes = new List<string?>();
        portable.PropertyChanged += (_, e) => changes.Add(e.PropertyName);
        portable.OnePageId = HeadlessIdentity.Component;
        CollectionAssert.AreEqual(new[] { nameof(portable.OnePageId) }, changes);
        changes.Clear();

        var platform = new NemesisPlatformLateral(portable);

        Assert.AreSame(platform, portable.PlatformContext);
        Assert.AreSame(portable, platform.PortableContext);
        Assert.AreSame(node, portable.XOP);
        Assert.AreSame(binding, portable.ReverseLookupXBA());
        Assert.AreSame(portable, binding.Tag);
        Assert.AreSame(binding, platform.ReverseLookupXBA());
        Assert.AreEqual((Enum)HeadlessIdentity.Component, portable.OnePageId);
        CollectionAssert.AreEqual(new[] { nameof(portable.PlatformContext), nameof(portable.OnePageId) }, changes);
        changes.Clear();
        ((IOnePagePortableContext)portable).PlatformContext = platform;
        Assert.IsEmpty(changes, "Reaffirmation must not replay the drained queue.");
        Assert.AreSame(portable, binding.Tag);

        Assert.AreSame(binding, binding.WithPreferredContext(out var result));
        Assert.AreEqual(UpgradeContextResult.UpgradedToPlatformContext, result);
        Assert.AreSame(platform, binding.Tag);
        Assert.AreSame(binding, portable.ReverseLookupXBA());
    }

    private enum HeadlessIdentity { Component }

    [TestMethod]
    public void IdentityReadsPreserveStoredEnumXmlAndNotifications()
    {
        var portable = new NemesisPlatformLateral().PortableContext;
        var identity = portable.OnePageId;
        var node = portable.XOP;
        var before = node.ToString(SaveOptions.DisableFormatting);
        int notifications = 0;
        portable.PropertyChanged += (_, _) => notifications++;
        node.Changed += (_, _) => notifications++;
        var marker = Framework.GetAutoIncrementUINT();
        for (int index = 0; index < 32; index++) Assert.AreSame(identity, portable.OnePageId);
        Assert.AreEqual(unchecked(marker + 1), Framework.GetAutoIncrementUINT());
        Assert.AreSame(node, portable.XOP);
        Assert.AreEqual(before, node.ToString(SaveOptions.DisableFormatting));
        Assert.AreEqual(0, notifications);
    }

    [TestMethod]
    public void NativeNotificationsRequireNativeAuthorityAndPreserveTheirSenderAndArguments()
    {
        var platform = new NemesisPlatformLateral();
        var portable = platform.PortableContext;
        var observed = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        portable.PropertyChanged += (sender, e) => observed.Add((sender, e));
        var args = new PropertyChangedEventArgs("NativeValue");
        portable.OnPlatformPropertyChanged(platform, args);
        Assert.IsEmpty(observed, "Unqualified native notifications must not enter portable publication.");
        using (portable.PCIAuthorities[args.PropertyName!].RequestAuthority(Provenance.Native))
            portable.OnPlatformPropertyChanged(platform, args);
        Assert.HasCount(1, observed);
        Assert.AreSame(platform, observed[0].Sender);
        Assert.AreSame(args, observed[0].Args);
    }
}
