using System.Runtime.Versioning;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Laterals;
using IVSoftware.OnePage.Portable.Prisma.Nemesis.Fixtures;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

/// <summary>
/// Verifies canonical model ownership, identity admission, and preflight rejection without mutation.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
[TestClass]
public sealed class Nemesis_ModelTests
{
    [TestMethod]
    public void CanonicalAdmissionMovesBoundObjectsAndPromotesAlreadyAdmittedAutoIdentity()
    {
        localSubtestCanonicalNodeAdoption();
        localSubtestAdmitBeforeDeclaredIdentity();

        #region S U B T E S T S
        void localSubtestCanonicalNodeAdoption()
        {
            var graph = typeof(NemesisRoot).BuildNestedEnum().WithOPNames();
            var lookup = graph.To<DualKeyLookup>();
            var canonical = lookup[NemesisChildren.First];
            var identityBinding = canonical.Attribute("opid");
            int count = lookup.Count;
            var portable = new Nemesis_HeadlessImpl { OnePageId = NemesisChildren.First };
            var provisional = portable.XOP;
            var payload = new object();
            provisional.SetBoundAttributeValue(payload, "payload", "[payload]");
            var payloadBinding = provisional.Attribute("payload");
            var ownerBinding = provisional.Attributes().OfType<XBoundAttribute>()
                .Single(attribute => ReferenceEquals(attribute.Tag, portable));
            var child = new XElement("note", "retained");
            provisional.Add(child);

            portable.PXOP = canonical.Parent!;

            Assert.AreSame(canonical, portable.XOP);
            Assert.AreSame(identityBinding, canonical.Attribute("opid"));
            Assert.AreSame(payloadBinding, canonical.Attribute("payload"));
            Assert.AreSame(payload, ((XBoundAttribute)payloadBinding!).Tag);
            Assert.AreSame(ownerBinding, canonical.Attributes().OfType<XBoundAttribute>()
                .Single(attribute => ReferenceEquals(attribute.Tag, portable)));
            Assert.AreSame(child, canonical.Element("note"));
            Assert.AreSame(canonical, child.Parent);
            Assert.AreSame(lookup, portable.DKL);
            Assert.AreSame(canonical, lookup[NemesisChildren.First]);
            Assert.AreEqual(NemesisChildren.First, lookup[canonical]);
            Assert.AreEqual(count, lookup.Count);
            Assert.IsNull(provisional.Parent);

            string actual = new XElement("canonical",
                new XAttribute("identity", portable.XOP.ToOPID()!.ToString()),
                new XAttribute("payload", payloadBinding!.Value),
                portable.XOP.Elements()).ToString();
            string expected = @"
<canonical identity=""First"" payload=""[payload]"">
  <note>retained</note>
</canonical>";
            Assert.AreEqual(XElement.Parse(expected).ToString(), actual);
            Assert.AreSame(canonical, child.Parent,
                "Formatting the review snapshot must not detach the retained child.");
        }

        void localSubtestAdmitBeforeDeclaredIdentity()
        {
            var scope = CreateScope("scope");
            var lookup = scope.To<DualKeyLookup>();
            var portable = new Nemesis_HeadlessImpl();
            var automatic = portable.OnePageId;
            var identityBinding = portable.XOP.Attribute("opid");
            portable.PXOP = scope;
            Assert.AreSame(portable.XOP, lookup[automatic]);

            portable.OnePageId = NemesisIdentity.Home;
            Assert.IsNull(lookup[automatic]);
            Assert.AreSame(portable.XOP, lookup[NemesisIdentity.Home]);
            Assert.AreEqual(NemesisIdentity.Home, lookup[portable.XOP]);
            Assert.AreSame(identityBinding, portable.XOP.Attribute("opid"));
            Assert.AreEqual(NemesisIdentity.Home, portable.XOP.ToOPID());

            // Equal captions and underlying values in different enum types remain distinct identities.
            var other = new Nemesis_HeadlessImpl { OnePageId = NemesisOtherIdentity.Home };
            other.PXOP = scope;
            Assert.AreNotSame(portable.XOP, other.XOP);
            Assert.AreSame(other.XOP, lookup[NemesisOtherIdentity.Home]);
            Assert.AreEqual(NemesisOtherIdentity.Home, lookup[other.XOP]);
            Assert.AreEqual(2, lookup.Count);
            Assert.HasCount(2, lookup.EnumKeys);
        }
        #endregion S U B T E S T S
    }

    [TestMethod]
    public void IdentityScopeAndMergeRejectionsLeaveTheOriginalOwnersIntact()
    {
        localSubtestDeclaredIdentityCollision();
        localSubtestAcquiredScope();
        localSubtestCrossBranchAdmissionCollision();
        localSubtestMergeConflict();

        #region S U B T E S T S
        void localSubtestDeclaredIdentityCollision()
        {
            var scope = CreateScope("scope");
            var lookup = scope.To<DualKeyLookup>();
            var occupied = new Nemesis_HeadlessImpl { OnePageId = NemesisIdentity.Home };
            occupied.PXOP = scope;
            var candidate = new Nemesis_HeadlessImpl();
            candidate.PXOP = scope;
            var automatic = candidate.OnePageId;
            var identityBinding = candidate.XOP.Attribute("opid");
            string before = scope.ToString();

            Assert.ThrowsExactly<InvalidOperationException>(() => candidate.OnePageId = NemesisIdentity.Home);
            Assert.AreEqual(before, scope.ToString());
            Assert.AreEqual(automatic, candidate.OnePageId);
            Assert.AreEqual(automatic, candidate.XOP.ToOPID());
            Assert.AreSame(identityBinding, candidate.XOP.Attribute("opid"));
            Assert.AreSame(candidate.XOP, lookup[automatic]);
            Assert.AreSame(occupied.XOP, lookup[NemesisIdentity.Home]);
            Assert.AreEqual(2, lookup.Count);

            occupied.OnePageId = NemesisIdentity.Home;
            occupied.PXOP = scope;
            Assert.ThrowsExactly<InvalidOperationException>(() => occupied.OnePageId = NemesisIdentity.Other);
            Assert.ThrowsExactly<InvalidOperationException>(() => occupied.PXOP = CreateScope("other"));
            Assert.AreEqual(before, scope.ToString());
        }

        void localSubtestAcquiredScope()
        {
            var firstScope = CreateScope("first");
            var secondScope = CreateScope("second");
            var left = new XElement("left");
            var right = new XElement("right");
            firstScope.Add(left, right);
            var portable = new Nemesis_HeadlessImpl();
            portable.PXOP = left;
            var lookup = portable.DKL;
            var node = portable.XOP;

            portable.PXOP = right;
            Assert.AreSame(node, portable.XOP);
            Assert.AreSame(right, node.Parent);
            Assert.AreSame(lookup, portable.DKL);
            string firstBefore = firstScope.ToString();
            string secondBefore = secondScope.ToString();

            Assert.ThrowsExactly<InvalidOperationException>(() => portable.PXOP = secondScope);
            Assert.AreSame(right, portable.PXOP);
            Assert.AreSame(right, node.Parent);
            Assert.AreSame(lookup, portable.DKL);
            Assert.AreSame(node, lookup![portable.OnePageId]);
            Assert.AreEqual(firstBefore, firstScope.ToString());
            Assert.AreEqual(secondBefore, secondScope.ToString());
        }

        void localSubtestCrossBranchAdmissionCollision()
        {
            var firstScope = CreateScope("first");
            var validScope = CreateScope("valid");
            var occupiedBranch = new XElement("occupied");
            var attemptedBranch = new XElement("attempted");
            firstScope.Add(occupiedBranch, attemptedBranch);
            var occupied = new Nemesis_HeadlessImpl { OnePageId = NemesisIdentity.Home };
            occupied.PXOP = occupiedBranch;
            var candidate = new Nemesis_HeadlessImpl { OnePageId = NemesisIdentity.Home };
            var provisional = candidate.XOP;
            int notifications = 0;
            candidate.PropertyChanged += (_, _) => notifications++;
            string before = firstScope.ToString();
            var lookup = firstScope.To<DualKeyLookup>();

            Assert.ThrowsExactly<InvalidOperationException>(() => candidate.PXOP = attemptedBranch);
            Assert.AreEqual(before, firstScope.ToString());
            Assert.AreSame(provisional, candidate.XOP);
            Assert.IsNull(provisional.Parent);
            Assert.AreSame(provisional, candidate.PXOP);
            Assert.IsNull(candidate.DKL, "Rejected admission must not acquire the attempted lookup scope.");
            Assert.AreSame(occupied.XOP, lookup[NemesisIdentity.Home]);
            Assert.AreEqual(1, lookup.Count);
            Assert.AreEqual(0, notifications);

            candidate.PXOP = validScope;
            Assert.AreSame(provisional, candidate.XOP);
            Assert.AreSame(validScope, candidate.XOP.Parent);
            Assert.AreSame(validScope.To<DualKeyLookup>(), candidate.DKL);
            Assert.AreSame(candidate.XOP, candidate.DKL![NemesisIdentity.Home]);
        }

        void localSubtestMergeConflict()
        {
            var scope = CreateScope("scope");
            var lookup = scope.To<DualKeyLookup>();
            var canonical = new XElement("node", new XAttribute("collision", "target"))
                .WithBoundOPID(NemesisIdentity.Home);
            scope.Add(canonical);
            lookup[NemesisIdentity.Home] = canonical;
            var candidate = new Nemesis_HeadlessImpl { OnePageId = NemesisIdentity.Home };
            candidate.XOP.SetAttributeValue("collision", "source");
            var provisional = candidate.XOP;
            string sourceBefore = provisional.ToString();
            string targetBefore = scope.ToString();

            Assert.ThrowsExactly<InvalidOperationException>(() => candidate.PXOP = scope);
            Assert.AreSame(provisional, candidate.XOP);
            Assert.AreSame(provisional, candidate.PXOP);
            Assert.IsNull(provisional.Parent);
            Assert.AreEqual(sourceBefore, provisional.ToString());
            Assert.AreEqual(targetBefore, scope.ToString());
            Assert.AreSame(canonical, lookup[NemesisIdentity.Home]);
        }
        #endregion S U B T E S T S
    }

    [TestMethod]
    public void CanonicalRootInstallationRetainsTheOriginalGraphObjectsAndEarlySubscribers()
    {
        var root = Framework.Model;
        Assert.IsFalse(root.Has<DualKeyLookup>(), "Reading the root alone must not build an enum graph.");
        var earlyNode = new XElement("early");
        var earlyAttribute = new XAttribute("early-setting", "retained");
        root.Add(earlyNode, earlyAttribute);
        int changed = 0;
        EventHandler<XObjectChangeEventArgs> observer = (_, _) => changed++;
        root.Changed += observer;
        try
        {
            string initial = root.ToString();
            Assert.ThrowsExactly<InvalidOperationException>(() => Framework.CopyModel(new XElement("incomplete")));
            Assert.AreEqual(initial, root.ToString());

            var graph = typeof(NemesisRoot).BuildNestedEnum().WithOPNames();
            var lookup = graph.To<DualKeyLookup>();
            var nodes = graph.Descendants().ToArray();
            var attributes = graph.Attributes().ToArray();
            var identityBindings = nodes.Select(node => node.Attribute("opid")).ToArray();
            var conflicting = new XAttribute(attributes[0].Name, "conflict");
            root.Add(conflicting);
            string sourceBefore = graph.ToString();
            string targetBefore = root.ToString();
            Assert.ThrowsExactly<InvalidOperationException>(() => Framework.CopyModel(graph));
            Assert.AreEqual(sourceBefore, graph.ToString());
            Assert.AreEqual(targetBefore, root.ToString());
            conflicting.Remove();

            Framework.CopyModel(graph);

            Assert.AreSame(root, Framework.Model);
            Assert.AreSame(root, earlyNode.Parent);
            Assert.AreSame(earlyAttribute, root.Attribute("early-setting"));
            Assert.AreSame(lookup, root.To<DualKeyLookup>());
            Assert.AreEqual(typeof(NemesisRoot), root.To<Type>());
            Assert.IsGreaterThan(0, changed);
            Assert.IsFalse(graph.HasAttributes);
            Assert.IsFalse(graph.HasElements);
            foreach (var attribute in attributes) Assert.AreSame(root, attribute.Parent);
            for (int index = 0; index < nodes.Length; index++)
            {
                var node = nodes[index];
                var identity = node.ToOPID();
                Assert.IsNotNull(identity);
                Assert.AreSame(node, lookup[identity]);
                Assert.AreEqual(identity, lookup[node]);
                Assert.AreSame(identityBindings[index], node.Attribute("opid"));
                Assert.AreSame(root, node.Ancestors().Last());
            }

            string installed = root.ToString();
            Framework.CopyModel(root);
            Assert.AreEqual(installed, root.ToString());
            var replacement = typeof(NemesisRoot).BuildNestedEnum().WithOPNames();
            string replacementBefore = replacement.ToString();
            Assert.ThrowsExactly<InvalidOperationException>(() => Framework.CopyModel(replacement));
            Assert.AreEqual(installed, root.ToString());
            Assert.AreEqual(replacementBefore, replacement.ToString());
            Assert.AreSame(root, Framework.Model);
        }
        finally
        {
            root.Changed -= observer;
        }
    }

    [TestMethod]
    public void PublicSurfaceRemainsPortableAndContainsTheLowLevelFoundationOnly()
    {
        var assembly = typeof(OnePageMappableImpl).Assembly;
        Assert.AreEqual("IVSoftware.OnePage.Portable", assembly.GetName().Name);
        var framework = assembly.GetCustomAttributes(typeof(TargetFrameworkAttribute), false)
            .Cast<TargetFrameworkAttribute>().Single();
        Assert.AreEqual(".NETStandard,Version=v2.0", framework.FrameworkName);
        Assert.IsTrue(assembly.GetExportedTypes().All(type =>
            type.Namespace?.StartsWith("IVSoftware.OnePage.Portable", StringComparison.Ordinal) == true));
        Assert.IsFalse(assembly.GetExportedTypes().Any(type =>
            type.Name.Contains("ContentDeck", StringComparison.Ordinal)
            || type.Name.Contains("ContentPresenter", StringComparison.Ordinal)));
        Assert.IsFalse(assembly.GetReferencedAssemblies().Any(reference =>
            reference.Name?.StartsWith("Microsoft.Maui", StringComparison.Ordinal) == true
            || reference.Name?.StartsWith("IVSoftware.OnePage.Components", StringComparison.Ordinal) == true));
    }

    private static XElement CreateScope(string name)
    {
        var scope = new XElement(name);
        scope.SetBoundAttributeValue(new DualKeyLookup(), "dualkeylookup");
        return scope;
    }
}
