using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Policies;
using System.Globalization;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Mappable.Collections;
using IVSoftware.OnePage.Portable.Interface.Mappable.Common;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Nemesis-generated verification of identity binding, canonical merging, and original bound-object preservation.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - These checks exercise the maintained helpers without replacing their policy, precedence, or lookup rules.
/// </remarks>
[TestClass]
public sealed class Nemesis_MergeAndIdentityTests
{
    [TestMethod]
    public async Task CustomDeckIdsFollowTheirOwnersRegardlessOfAdmissionOrder()
    {
        using var te = this.OnePageTestableEpoch();
        var model = new XElement("model");
        var first = new OPDualKeyLookupImpl();
        var second = new OPDualKeyLookupImpl();
        await Task.WhenAll(first.Ready, second.Ready);

        // Zero has a named enum member but the XML must retain its numeric spelling.
        SetAndVerify(first, 0);
        SetAndVerify(first, 42);
        SetAndVerify(second, 7);
        model.Add(first.XOP, second.XOP);

        CollectionAssert.AreEqual(
            expected: new XElement[] { first.XOP, second.XOP },
            actual: model.Elements().ToArray(),
            message: "Physical order belongs to the model owner."
        );
        CollectionAssert.AreEqual(
            expected: new Enum[] { (OPDualKeyLookupID)42, (OPDualKeyLookupID)7 },
            actual: model.Elements().Select(node => node.ToOPID()).ToArray()
        );

        static void SetAndVerify(OPDualKeyLookupImpl owner, uint id)
        {
            var node = owner.XOP;
            var binding = node.Attribute("opid");
            Assert.IsNotNull(binding);
            int notifications = 0;
            owner.PropertyChanged += Observe;
            try
            {
                node.WithCustomAutoId<OPDualKeyLookupID>(id);
                Assert.AreEqual(
                    expected: (Enum)(OPDualKeyLookupID)id,
                    actual: owner.OnePageId,
                    message: "The live deck must adopt the custom OPID."
                );
                Assert.AreEqual(
                    expected: owner.OnePageId,
                    actual: node.ToOPID()
                );
                Assert.AreEqual(
                    expected: $"[OPDualKeyLookupID.{id}]",
                    actual: binding.Value
                );

                node.WithCustomAutoId<OPDualKeyLookupID>(id);
                Assert.AreSame(
                    expected: binding,
                    actual: node.Attribute("opid")
                );
                Assert.AreEqual(
                    expected: 1,
                    actual: notifications,
                    message: "Reaffirming the same ID must not repeat the notification."
                );
            }
            finally
            {
                owner.PropertyChanged -= Observe;
            }

            void Observe(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
            {
                if (e.PropertyName == nameof(owner.OnePageId)) notifications++;
            }
        }
    }

    [TestMethod]
    public async Task CustomAutoIdPreservesAnExistingDeclaration()
    {
        var owner = new OPDualKeyLookupImpl();
        await owner.Ready;
        owner.OnePageId = MergeId.Root;
        var node = owner.XOP;
        var before = Snapshot(node);
        var binding = node.Attribute("opid");

        Assert.ThrowsExactly<EUDContractException>(() => node.WithCustomAutoId<OPDualKeyLookupID>(42));

        Assert.AreEqual(
            expected: (Enum)MergeId.Root,
            actual: owner.OnePageId
        );
        Assert.AreEqual(
            expected: owner.OnePageId,
            actual: node.ToOPID()
        );
        Assert.AreSame(
            expected: binding,
            actual: node.Attribute("opid")
        );
        Assert.AreEqual(
            expected: before,
            actual: Snapshot(node)
        );
    }

    [TestMethod]
    public void FluentIdentityBindingPreservesAliasRulesAndTheOriginalAttribute()
    {
        XElement? absent = null;
        Enum declared = MergeId.Root;
        var created = absent.WithBoundOPID(declared, includeText: true);
        Assert.AreEqual("<tbd text=\"Root\" opid=\"[MergeId.Root]\" />", Snapshot(created));
        Assert.AreSame(declared, created.ToOPID(out var createdAttribute));
        Assert.AreSame(created.Attribute("opid"), createdAttribute);

        Enum auto = MergeId.Create.Auto(0x10005001);
        Enum otherAuto = MergeId.Create.Auto(0x10005002);
        var node = new XElement("component").WithBoundOPID(auto);
        var original = (XBoundAttribute)node.Attribute("opid")!;
        var changes = new List<(object? Sender, XObjectChange Change)>();
        int repeatedObjectBindings = 0;
        node.Changed += (sender, args) => changes.Add((sender, args.ObjectChange));
        XBoundAttribute.ObjectBound += Bound;
        try
        {
            Assert.AreSame(node, node.WithBoundOPID(auto, includeText: true));
            Assert.AreSame(node, node.WithBoundOPID(otherAuto, includeText: true));
            Assert.AreSame(auto, node.ToOPID(), "An incoming auto alias must not replace the existing bound ID.");
            Assert.AreEqual(0, changes.Count);
            Assert.IsNull(node.Attribute("text"), "includeText applies only to the initial binding.");

            Assert.AreSame(node, node.WithBoundOPID(declared, includeText: true));
            Assert.AreSame(original, node.Attribute("opid"));
            Assert.AreSame(declared, original.Tag);
            Assert.AreEqual("<component opid=\"[MergeId.Root]\" />", Snapshot(node));
            Assert.AreEqual(1, changes.Count);
            Assert.AreSame(original, changes[0].Sender);
            Assert.AreEqual(XObjectChange.Value, changes[0].Change);
            Assert.AreEqual(0, repeatedObjectBindings, "An upgrade retags the original XBA rather than binding a replacement.");
        }
        finally
        {
            XBoundAttribute.ObjectBound -= Bound;
        }

        void Bound(object? sender, ObjectBoundEventArgs args)
        {
            if (ReferenceEquals(sender, node)) repeatedObjectBindings++;
        }
    }

    [TestMethod]
    public void DeclaredIdentityRejectionCanBeThrownOrHandledWithoutChangingTheBinding()
    {
        var node = new XElement("component").WithBoundOPID(MergeId.Root);
        var original = node.Attribute("opid");
        var before = Snapshot(node);
        int xmlChanges = 0;
        node.Changed += (_, _) => xmlChanges++;

        Assert.ThrowsExactly<EUDContractException>(() => node.WithBoundOPID(MergeId.Other, includeText: true));
        Assert.AreEqual(before, Snapshot(node));
        Assert.AreSame(original, node.Attribute("opid"));

        var diagnostics = new List<Throw>();
        using var observation = node.WithOnDispose(
            onInit: (_, _) => Throw.BeginThrowOrAdvise += Handle,
            onDispose: (_, _) => Throw.BeginThrowOrAdvise -= Handle);

        Assert.AreSame(node, node.WithBoundOPID(MergeId.Other, includeText: true));
        Assert.AreEqual(1, diagnostics.Count, "The handled branch must still report the intended policy violation.");
        Assert.IsInstanceOfType<EUDContractException>(diagnostics[0].Exception);
        Assert.AreEqual(before, Snapshot(node));
        Assert.AreSame(original, node.Attribute("opid"));
        Assert.AreEqual(0, xmlChanges);
        Assert.AreEqual((Enum)MergeId.Root, node.ToOPID());

        void Handle(object? sender, Throw args)
        {
            if (ReferenceEquals(sender, node) && Equals(args.PolicyError, EUDContractPolicy.ImmutableViolation))
            {
                diagnostics.Add(args);
                args.Handled = true;
            }
        }
    }

    [TestMethod]
    public void CanonicalMergeMovesActualAttributesDescendantsAndTheirSubscriptions()
    {
        var portable = new object();
        var descendantObject = new object();
        var source = new XElement("component").WithBoundOPID(MergeId.Create.Auto(0x10005003));
        source.SetBoundAttributeValue(portable, "peer", "portable-object");
        var peerAttribute = source.Attribute("peer");
        var child = new XElement("child");
        child.SetBoundAttributeValue(descendantObject, "detail", "child-object");
        var detailAttribute = child.Attribute("detail");
        var text = new XText("payload");
        var comment = new XComment("tail");
        source.Add(child, text, comment);
        var retiringParent = new XElement("retiring", source);

        var destination = new XElement("tbd").WithBoundOPID(MergeId.Root);
        var destinationId = destination.Attribute("opid");
        destination.Add(new XAttribute("existing", "kept"), new XElement("existing"));
        var host = new XElement("host", destination);
        int descendantNotifications = 0;
        child.Changed += (_, _) => descendantNotifications++;

        Assert.AreSame(destination, source.MergeTo(destination));
        string expected = "<host><component opid=\"[MergeId.Root]\" existing=\"kept\" peer=\"portable-object\"><existing /><child detail=\"child-object\" />payload<!--tail--></component></host>";
        Assert.AreEqual(expected, Snapshot(host));
        Assert.AreEqual("<retiring />", Snapshot(retiringParent));
        Assert.AreSame(destinationId, destination.Attribute("opid"));
        Assert.AreSame(peerAttribute, destination.Attribute("peer"));
        Assert.AreSame(portable, ((XBoundAttribute)destination.Attribute("peer")!).Tag);
        Assert.AreSame(child, destination.Element("child"));
        Assert.AreSame(detailAttribute, child.Attribute("detail"));
        Assert.AreSame(descendantObject, ((XBoundAttribute)child.Attribute("detail")!).Tag);
        Assert.AreSame(text, destination.Nodes().OfType<XText>().Single());
        Assert.AreSame(comment, destination.Nodes().OfType<XComment>().Single());
        Assert.IsNull(source.Parent);

        child.SetAttributeValue("changed", "yes");
        Assert.AreEqual(1, descendantNotifications, "The moved node must retain its existing event subscriptions.");
    }

    [TestMethod]
    public void MergeIdentityPrecedenceKeepsTheWinningOriginalAttribute()
    {
        Enum firstAuto = MergeId.Create.Auto(0x10005004);
        Enum secondAuto = MergeId.Create.Auto(0x10005005);
        var cases = new (string Name, Enum Source, Enum Destination, bool SourceWins, string ExpectedId)[]
        {
            ("declared-over-auto", MergeId.Root, firstAuto, true, "Root"),
            ("auto-under-declared", firstAuto, MergeId.Root, false, "Root"),
            ("equal-declared", MergeId.Root, MergeId.Root, false, "Root"),
            ("destination-auto", firstAuto, secondAuto, false, secondAuto.ToString()),
        };
        var trace = new List<string>();
        foreach (var item in cases)
        {
            var source = new XElement("source").WithBoundOPID(item.Source);
            var destination = new XElement("destination").WithBoundOPID(item.Destination);
            var sourceAttribute = source.Attribute("opid");
            var destinationAttribute = destination.Attribute("opid");
            Assert.AreSame(destination, source.MergeTo(destination));
            Assert.AreEqual(item.ExpectedId, destination.ToOPID()!.ToString());
            Assert.AreSame(item.SourceWins ? sourceAttribute : destinationAttribute, destination.Attribute("opid"));
            trace.Add($"{item.Name}:{destination.ToOPID()}:{(ReferenceEquals(sourceAttribute, destination.Attribute("opid")) ? "source" : "destination")}");
        }

        string expected = "declared-over-auto:Root:source\nauto-under-declared:Root:destination\nequal-declared:Root:destination\n"
            + $"destination-auto:{secondAuto}:destination";
        Assert.AreEqual(expected, string.Join("\n", trace));
    }

    [TestMethod]
    public void NullAndSelfMergesLeaveTheCanonicalNodeUntouched()
    {
        var peer = new object();
        var destination = new XElement("tbd").WithBoundOPID(MergeId.Root);
        destination.SetBoundAttributeValue(peer, "peer", "original");
        var child = new XElement("child");
        destination.Add(child);
        var parent = new XElement("host", destination);
        var binding = destination.Attribute("peer");
        var before = Snapshot(parent);
        int changes = 0;
        parent.Changed += (_, _) => changes++;
        XElement? absent = null;

        Assert.AreSame(destination, absent.MergeTo(destination));
        Assert.AreSame(destination, destination.MergeTo(destination));
        Assert.AreEqual(before, Snapshot(parent));
        Assert.AreEqual(0, changes);
        Assert.AreSame(parent, destination.Parent);
        Assert.AreSame(binding, destination.Attribute("peer"));
        Assert.AreSame(peer, ((XBoundAttribute)binding!).Tag);
        Assert.AreSame(child, destination.Element("child"));
    }

    [TestMethod]
    public void KnownMergeRejectionsPrecedeRenamingOrTransferringAnyXml()
    {
        var source = new XElement("source", new XAttribute("first", "would-transfer"), new XElement("child"))
            .WithBoundOPID(MergeId.Root);
        var destination = new XElement("tbd").WithBoundOPID(MergeId.Other);
        string before = Snapshot(source) + "\n" + Snapshot(destination);
        int changes = 0;
        source.Changed += (_, _) => changes++;
        destination.Changed += (_, _) => changes++;
        Assert.ThrowsExactly<EUDContractException>(() => source.MergeTo(destination));
        Assert.AreEqual(before, Snapshot(source) + "\n" + Snapshot(destination));
        Assert.AreEqual(0, changes);

        int handled = 0;
        using var observation = source.WithOnDispose(
            onInit: (_, _) => Throw.BeginThrowOrAdvise += Handle,
            onDispose: (_, _) => Throw.BeginThrowOrAdvise -= Handle);
        Assert.AreSame(source, source.MergeTo(destination));
        Assert.AreEqual(1, handled);
        Assert.AreEqual(before, Snapshot(source) + "\n" + Snapshot(destination));
        Assert.AreEqual(0, changes);

        var innerDestination = new XElement("tbd");
        var enclosingSource = new XElement("source", innerDestination);
        var enclosingBefore = Snapshot(enclosingSource);
        Assert.ThrowsExactly<EUDContractException>(() => enclosingSource.MergeTo(innerDestination));
        Assert.AreEqual(enclosingBefore, Snapshot(enclosingSource));
        Assert.AreSame(enclosingSource, innerDestination.Parent);

        void Handle(object? sender, Throw args)
        {
            if (ReferenceEquals(sender, source) && Equals(args.PolicyError, EUDContractPolicy.ImmutableViolation))
            {
                handled++;
                args.Handled = true;
            }
        }
    }

    [TestMethod]
    public void OrdinaryAttributeCollisionRetainsTheEstablishedDebugReleaseRule()
    {
        var source = new XElement("component", new XAttribute("first", "source"), new XAttribute("collision", "source"), new XElement("child"));
        var destination = new XElement("tbd", new XAttribute("collision", "destination"));
        var before = Snapshot(source) + "\n" + Snapshot(destination);
        int changes = 0;
        source.Changed += (_, _) => changes++;
        destination.Changed += (_, _) => changes++;
#if DEBUG
        Assert.ThrowsExactly<EUDContractException>(() => source.MergeTo(destination));
        Assert.AreEqual(before, Snapshot(source) + "\n" + Snapshot(destination));
        Assert.AreEqual(0, changes, "Debug rejects a later collision before the earlier unique attribute or placeholder name changes.");
#else
        Assert.AreSame(destination, source.MergeTo(destination));
        Assert.AreEqual("<component collision=\"destination\" first=\"source\"><child /></component>", Snapshot(destination));
        Assert.AreEqual("destination", destination.Attribute("collision")!.Value);
#endif
    }

    [TestMethod]
    public void OfflineLookupMovesItsOriginalBindingAndRebasesTheRetiringRoot()
    {
        var source = new XElement("component").WithBoundOPID(MergeId.Root);
        var child = new XElement("child").WithBoundOPID(MergeId.Child);
        source.Add(child);
        var lookup = new OfflineDualKeyLookup { [MergeId.Root] = source, [MergeId.Child] = child };
        source.SetBoundAttributeValue(lookup, nameof(StdOnePageXAttributeName.opdkl), "offline");
        var originalBinding = source.Attribute(nameof(StdOnePageXAttributeName.opdkl));
        var destination = new XElement("tbd").WithBoundOPID(MergeId.Root);

        Assert.AreSame(destination, source.MergeTo(destination));
        Assert.AreEqual("<component opid=\"[MergeId.Root]\" opdkl=\"offline\"><child opid=\"[MergeId.Child]\" /></component>", Snapshot(destination));
        Assert.AreSame(originalBinding, destination.Attribute(nameof(StdOnePageXAttributeName.opdkl)));
        Assert.AreSame(lookup, ((XBoundAttribute)originalBinding!).Tag);
        Assert.AreSame(destination, lookup[MergeId.Root]);
        Assert.AreEqual((Enum)MergeId.Root, lookup[destination]);
        Assert.IsNull(lookup[source]);
        Assert.AreSame(child, lookup[MergeId.Child]);
        Assert.AreEqual((Enum)MergeId.Child, lookup[child]);
        Assert.AreSame(child, destination.Element("child"));

        var rejected = new XElement("component").WithBoundOPID(MergeId.Root);
        var privateBridge = new OfflineDualKeyLookup { [MergeId.Root] = rejected };
        rejected.SetBoundAttributeValue(privateBridge, nameof(StdOnePageXAttributeName.opdkl), "offline");
        var candidate = new XElement("tbd").WithBoundOPID(MergeId.Root);
        string before = Snapshot(rejected) + "\n" + Snapshot(candidate);
        int vetoes = 0;
        privateBridge.BeforeModifyMapping += (_, args) =>
        {
            Assert.AreSame(rejected, args.OldXEL);
            Assert.AreSame(candidate, args.NewXEL);
            vetoes++;
            args.Cancel = true;
        };
        Assert.AreSame(rejected, rejected.MergeTo(candidate));
        Assert.AreEqual(1, vetoes);
        Assert.AreEqual(before, Snapshot(rejected) + "\n" + Snapshot(candidate));
        Assert.AreSame(rejected, privateBridge[MergeId.Root]);
        Assert.AreEqual((Enum)MergeId.Root, privateBridge[rejected]);
        Assert.IsNull(privateBridge[candidate]);
    }

    [TestMethod]
    public void ReceivingOwnerSeesTheCompletedCandidateAndKeepsItsFinalMappingChoice()
    {
        var selected = new XElement("selected");
        var receiving = new OPDualKeyLookupImpl { [MergeId.Root] = selected };
        var destination = new XElement("tbd").WithBoundOPID(MergeId.Root);
        var host = new XElement("host", selected, destination);
        host.SetBoundAttributeValue(receiving, nameof(StdOnePageXAttributeName.opdkl), "owner");
        var originalTag = new object();
        var source = new XElement("component").WithBoundOPID(MergeId.Root);
        source.SetBoundAttributeValue(originalTag, "peer", "original-peer");
        var originalPeerAttribute = source.Attribute("peer");
        var child = new XElement("child").WithBoundOPID(MergeId.Child);
        source.Add(child);
        var offline = new OfflineDualKeyLookup { [MergeId.Root] = source, [MergeId.Child] = child };
        source.SetBoundAttributeValue(offline, nameof(StdOnePageXAttributeName.opdkl), "offline");
        int decisions = 0;
        receiving.BeforeModifyMapping += (_, args) =>
        {
            Assert.AreEqual((Enum)MergeId.Root, args.OldID);
            Assert.AreSame(selected, args.OldXEL);
            Assert.AreSame(destination, args.NewXEL);
            Assert.AreEqual("component", args.NewXEL.Name.LocalName);
            Assert.AreSame(originalPeerAttribute, args.NewXEL.Attribute("peer"));
            Assert.AreSame(originalTag, ((XBoundAttribute)args.NewXEL.Attribute("peer")!).Tag,
                "The EUD must inspect the completed candidate's original live tag.");
            Assert.AreSame(destination, child.Parent, "Receiving lookup decisions follow actual XML transfer.");
            decisions++;
            args.Cancel = true;
        };

        Assert.AreSame(destination, source.MergeTo(destination));
        Assert.AreEqual(1, decisions);
        Assert.AreSame(selected, receiving[MergeId.Root], "The owner's per-entry decision remains authoritative.");
        Assert.AreEqual((Enum)MergeId.Root, receiving[selected]);
        Assert.AreSame(child, receiving[MergeId.Child], "A veto must not discard later nonconflicting mappings.");
        Assert.AreEqual((Enum)MergeId.Child, receiving[child]);
        Assert.IsNull(destination.Attribute(nameof(StdOnePageXAttributeName.opdkl)), "The shared ancestor owner replaces the offline binding.");
        Assert.IsNull(source.Attribute(nameof(StdOnePageXAttributeName.opdkl)));
        Assert.AreSame(receiving, destination.AncestorOfType<DualKeyLookup>());
        Assert.AreSame(originalPeerAttribute, destination.Attribute("peer"));
        Assert.AreSame(child, destination.Element("child"));
        Assert.AreEqual("<host opdkl=\"owner\"><selected /><component opid=\"[MergeId.Root]\" peer=\"original-peer\"><child opid=\"[MergeId.Child]\" /></component></host>", Snapshot(host));
    }

    [TestMethod]
    public void AutoIdentityAndNameConventionsRetainTheirExplicitCompatibilityBounds()
    {
        uint before = Framework.GetAutoIncrementUINT();
        var explicitAuto = MergeId.Create.Auto(0x10005006);
        uint after = Framework.GetAutoIncrementUINT();
        Assert.AreEqual(before + 1, after, "A supplied testValue must not consume the shared auto sequence.");
        Assert.AreEqual(typeof(MergeId), explicitAuto.GetType());
        Assert.IsTrue(explicitAuto.IsAuto());
        Assert.IsFalse(MergeId.Root.IsAuto());
        var first = MergeId.Create.Auto();
        var second = OtherMergeId.Create.Auto();
        Assert.AreEqual(Convert.ToUInt32(first) + 1, Convert.ToUInt32(second));
        Assert.AreEqual(typeof(OtherMergeId), second.GetType());

        var priorCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            string actual = string.Join("\n",
                typeof(OnePageHTTPItem).ToLowerCaseNameFromUpperCaseCharacters(),
                typeof(OnePageHTTPItemImpl).ToLowerCaseNameFromUpperCaseCharacters(),
                typeof(OnePageHTTPItemImpl).ToLowerCaseNameFromUpperCaseCharacters(stripOnePage: true),
                typeof(OnePageHTTPItemImpl).ToLowerCaseNameFromUpperCaseCharacters(stripImpl: false),
                typeof(OnePageHTTPItemImpl<int>).ToLowerCaseNameFromUpperCaseCharacters(),
                $"empty={typeof(Impl).ToLowerCaseNameFromUpperCaseCharacters().Length}");
            Assert.AreEqual("ophttpi\nophttpi\nhttpi\nophttpii\nophttpii\nempty=0", actual);

            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            Assert.AreEqual("ophttpı", typeof(OnePageHTTPItemImpl).ToLowerCaseNameFromUpperCaseCharacters(),
                "The literal port uses current-culture lowercasing; verification must not silently impose invariant casing.");
        }
        finally
        {
            CultureInfo.CurrentCulture = priorCulture;
        }
    }

    private static string Snapshot(XElement element) => element.ToString(SaveOptions.DisableFormatting);

    private enum MergeId { Create, Root, Other, Child }
    private enum OtherMergeId { Create }

    /// <summary>
    /// Nemesis-generated nongeneric type supplies an uppercase-name convention witness.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    private sealed class OnePageHTTPItem { }

    /// <summary>
    /// Nemesis-generated portable-style name supplies an Impl-stripping witness.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    private sealed class OnePageHTTPItemImpl { }

    /// <summary>
    /// Nemesis-generated generic name exposes the existing arity-suffix convention.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    private sealed class OnePageHTTPItemImpl<T> { }

    /// <summary>
    /// Nemesis-generated stripped name exposes the existing empty-label boundary.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    private sealed class Impl { }
}
