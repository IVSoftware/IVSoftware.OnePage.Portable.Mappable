using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Events;
using static IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests.SelectionFixtures.Nemesis_ResolverSelectionFixtures;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

/// <summary>
/// Verifies the copied OPHW naming, ordered-hint and declaration-arbitration rules.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - These checks characterize preserved rules without adopting a new resolver policy.
/// </remarks>
[TestClass]
public sealed class Nemesis_ResolverSelectionTests
{
    [TestMethod]
    public void ConventionalInterfaceAndEitherConcreteLateralResolveTheSamePair()
    {
        int constructions = Nemesis_SelectionMappable.ConstructionCount;
        var fromInterface = new PreviewTypeEventArgs(ConventionalOrigin.Interface, typeof(INemesis_Conventional));
        var fromPortable = new PreviewTypeEventArgs(ConventionalOrigin.Portable, typeof(Nemesis_ConventionalImpl));
        var fromPlatform = new PreviewTypeEventArgs(ConventionalOrigin.Platform, typeof(Nemesis_Conventional));

        string actual = string.Join("\n", Snapshot(fromInterface), Snapshot(fromPortable), Snapshot(fromPlatform));
        string expected = """
            Interface | INemesis_Conventional | Nemesis_Conventional | Nemesis_ConventionalImpl
            Portable | INemesis_Conventional | Nemesis_Conventional | Nemesis_ConventionalImpl
            Platform | INemesis_Conventional | Nemesis_Conventional | Nemesis_ConventionalImpl
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), actual);
        foreach (var resolved in new[] { fromInterface, fromPortable, fromPlatform })
        {
            Assert.AreSame(typeof(INemesis_Conventional), resolved.DType);
            Assert.AreSame(typeof(Nemesis_Conventional), resolved.BestUI);
            Assert.AreSame(typeof(Nemesis_ConventionalImpl), resolved.BestImpl);
        }
        Assert.AreEqual(constructions, Nemesis_SelectionMappable.ConstructionCount, "Resolution must not construct either peer.");
    }

    [TestMethod]
    public void OrderedHintsChooseTheFirstAvailableNameIndependentlyForEachRole()
    {
        var hints = typeof(ForwardHintOrder).GetOnePageAttribute<OnePageDiscoveryHintAttribute>();
        Assert.IsNotNull(hints);
        CollectionAssert.AreEqual(
            new[] { "Nemesis_MissingSelectionHint", "Nemesis_PriorityPlatform", "Nemesis_PriorityPortable", "Nemesis_LaterPlatform", "Nemesis_LaterPortable" },
            hints.Names,
            "Comma-separated and separate arguments must retain declared preference order.");

        var forward = new PreviewTypeEventArgs(ForwardHintOrder.View, typeof(INemesis_Hinted));
        var reverse = new PreviewTypeEventArgs(ReverseHintOrder.View, typeof(INemesis_Hinted));

        string actual = string.Join("\n", Snapshot(forward), Snapshot(reverse));
        string expected = """
            View | INemesis_Hinted | Nemesis_PriorityPlatform | Nemesis_PriorityPortable
            View | INemesis_Hinted | Nemesis_LaterPlatform | Nemesis_LaterPortable
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), actual);
        Assert.AreSame(typeof(Nemesis_PriorityPlatform), forward.BestUI);
        Assert.AreSame(typeof(Nemesis_PriorityPortable), forward.BestImpl);
        Assert.AreSame(typeof(Nemesis_LaterPlatform), reverse.BestUI);
        Assert.AreSame(typeof(Nemesis_LaterPortable), reverse.BestImpl);
        Assert.AreEqual((Enum)ForwardHintOrder.View, forward.OnePageId);
        Assert.AreEqual((Enum)ReverseHintOrder.View, reverse.OnePageId);
    }

    [TestMethod]
    public void AHintForOneRoleLeavesTheOtherRoleToTheNamingConvention()
    {
        var resolved = new PreviewTypeEventArgs(PlatformOnlyHint.View, typeof(INemesis_Hinted));

        string actual = Snapshot(resolved);
        string expected = "View | INemesis_Hinted | Nemesis_PriorityPlatform | Nemesis_HintedImpl";
        Assert.AreEqual(expected, actual);
        Assert.AreSame(typeof(Nemesis_PriorityPlatform), resolved.BestUI);
        Assert.AreSame(typeof(Nemesis_HintedImpl), resolved.BestImpl);
    }

    [TestMethod]
    public void ConcreteDeclarationAndConcreteCallerAnchorEachOutweighTheSharedInterface()
    {
        var declaredConcrete = new PreviewTypeEventArgs(DeclaredAnchor.ConcreteDeclaration, typeof(INemesis_Weighted));
        var concreteCaller = new PreviewTypeEventArgs(DeclaredAnchor.InterfaceDeclaration, typeof(Nemesis_ExplicitWeightedImpl));

        string actual = string.Join("\n", Snapshot(declaredConcrete), Snapshot(concreteCaller));
        string expected = """
            ConcreteDeclaration | INemesis_Weighted | Nemesis_ExplicitWeighted | Nemesis_ExplicitWeightedImpl
            InterfaceDeclaration | INemesis_Weighted | Nemesis_ExplicitWeighted | Nemesis_ExplicitWeightedImpl
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), actual);
        foreach (var resolved in new[] { declaredConcrete, concreteCaller })
        {
            Assert.AreSame(typeof(INemesis_Weighted), resolved.DType);
            Assert.AreSame(typeof(Nemesis_ExplicitWeighted), resolved.BestUI);
            Assert.AreSame(typeof(Nemesis_ExplicitWeightedImpl), resolved.BestImpl);
            Assert.AreNotEqual(typeof(Nemesis_Weighted), resolved.BestUI, "The conventional interface family must not displace the concrete anchor.");
        }
    }

    [TestMethod]
    public void MultipleDeclaredTypesUseTheCallerAnchorRatherThanTheFirstListedType()
    {
        var declarations = DeclaredAnchor.MultipleDeclarations.GetOnePageAttribute<OnePageTypesAttribute>();
        Assert.IsNotNull(declarations);
        CollectionAssert.AreEqual(
            new[] { typeof(Nemesis_ExplicitWeightedImpl), typeof(Nemesis_HintedImpl) },
            declarations.Types.ToArray());

        // The copied rule only supplies a knownType for exactly one declaration.
        // With several declarations, basedOn remains the selection anchor.
        var resolved = new PreviewTypeEventArgs(DeclaredAnchor.MultipleDeclarations, typeof(INemesis_Conventional));

        string actual = Snapshot(resolved);
        string expected = "MultipleDeclarations | INemesis_Conventional | Nemesis_Conventional | Nemesis_ConventionalImpl";
        Assert.AreEqual(expected, actual);
        Assert.AreSame(typeof(INemesis_Conventional), resolved.DType);
        Assert.AreSame(typeof(Nemesis_Conventional), resolved.BestUI);
        Assert.AreSame(typeof(Nemesis_ConventionalImpl), resolved.BestImpl);
    }

    [TestMethod]
    public void OnePageNameFallsBackToItsOnePageStdFamily()
    {
        var resolved = new PreviewTypeEventArgs(StandardFallback.View, typeof(IOnePageResolverSelectionFallback));

        string actual = Snapshot(resolved);
        string expected = "View | IOnePageResolverSelectionFallback | OnePageStdResolverSelectionFallback | OnePageStdResolverSelectionFallbackImpl";
        Assert.AreEqual(expected, actual);
        Assert.AreSame(typeof(OnePageStdResolverSelectionFallback), resolved.BestUI);
        Assert.AreSame(typeof(OnePageStdResolverSelectionFallbackImpl), resolved.BestImpl);
    }

    private static string Snapshot(PreviewTypeEventArgs resolved)
        => $"{resolved.OnePageId} | {resolved.DType?.Name ?? "null"} | {resolved.BestUI?.Name ?? "null"} | {resolved.BestImpl?.Name ?? "null"}";
}
