using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Disposable;
using static IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests.SelectionFixtures.Nemesis_ResolverSelectionFixtures;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies convention, ordered hints, and ordered candidates in OnePage type selection.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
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
            Assert.AreSame(typeof(INemesis_Conventional), resolved.OnePageDerivedType);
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
            Assert.AreSame(typeof(INemesis_Weighted), resolved.OnePageDerivedType);
            Assert.AreSame(typeof(Nemesis_ExplicitWeighted), resolved.BestUI);
            Assert.AreSame(typeof(Nemesis_ExplicitWeightedImpl), resolved.BestImpl);
            Assert.AreNotEqual(typeof(Nemesis_Weighted), resolved.BestUI, "The conventional interface family must not displace the concrete anchor.");
        }
    }

    [TestMethod]
    public void OrderedCandidatesProposeTheFirstQualifyingTypeForEachRole()
    {
        int constructions = Nemesis_SelectionMappable.ConstructionCount;
        var forward = Framework.OnePageTypeResolver.Resolve(OrderedCandidateDeclarations.Forward, typeof(INemesis_Hinted));
        var reverse = Framework.OnePageTypeResolver.Resolve(OrderedCandidateDeclarations.Reverse, typeof(INemesis_Hinted));
        var conflictingUnary = Framework.OnePageTypeResolver.Resolve(OrderedCandidateDeclarations.ConflictingUnary, typeof(INemesis_Hinted));

        string actual = string.Join("\n", Snapshot(forward), Snapshot(reverse), Snapshot(conflictingUnary));
        string expected = """
            Forward | INemesis_Hinted | Nemesis_PriorityPlatform | Nemesis_PriorityPortable
            Reverse | INemesis_Hinted | Nemesis_LaterPlatform | Nemesis_LaterPortable
            ConflictingUnary | INemesis_Hinted | Nemesis_LaterPlatform | Nemesis_PriorityPortable
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), actual);
        Assert.AreSame(typeof(Nemesis_PriorityPlatform), forward.BestUI);
        Assert.AreSame(typeof(Nemesis_PriorityPortable), forward.BestImpl);
        Assert.AreSame(typeof(Nemesis_LaterPlatform), reverse.BestUI);
        Assert.AreSame(typeof(Nemesis_LaterPortable), reverse.BestImpl);
        Assert.AreSame(typeof(Nemesis_LaterPlatform), conflictingUnary.BestUI);
        Assert.AreSame(typeof(Nemesis_PriorityPortable), conflictingUnary.BestImpl);
        Assert.AreEqual(constructions, Nemesis_SelectionMappable.ConstructionCount);
    }

    [TestMethod]
    public void NamedCandidatesSkipAnUnavailablePlatformAndDiscoverTheComponentContract()
    {
        int constructions = Nemesis_SelectionMappable.ConstructionCount;
        var resolved = Framework.OnePageTypeResolver.Resolve(NamedCandidateDeclarations.AvailableFallback, basedOn: null);

        string actual = Snapshot(resolved);
        string expected = "AvailableFallback | INemesis_Hinted | Nemesis_PriorityPlatform | Nemesis_PriorityPortable";
        Assert.AreEqual(expected, actual);
        Assert.AreSame(typeof(INemesis_Hinted), resolved.OnePageDerivedType);
        Assert.AreSame(typeof(Nemesis_PriorityPlatform), resolved.BestUI);
        Assert.AreSame(typeof(Nemesis_PriorityPortable), resolved.BestImpl);
        Assert.AreEqual(constructions, Nemesis_SelectionMappable.ConstructionCount);
    }

    [TestMethod]
    public void ExhaustedRolesReachPreviewAndTheHandlerCanCompleteTheProposal()
    {
        int constructions = Nemesis_SelectionMappable.ConstructionCount;
        var observations = new List<string>();
        var requests = new List<PreviewTypeEventArgs>();
        using (var observation = this.WithOnDispose(
            onInit: (_, _) => Framework.PreviewType += OnPreview,
            onDispose: (_, _) => Framework.PreviewType -= OnPreview))
        {
            var partial = Framework.OnePageTypeResolver.Resolve(ExhaustedCandidateDeclarations.MissingPlatform, typeof(INemesis_Hinted));
            var empty = Framework.OnePageTypeResolver.Resolve(ExhaustedCandidateDeclarations.MissingBoth, basedOn: null);

            string actual = string.Join("\n", observations);
            string expected = """
                MissingPlatform | null | Nemesis_PriorityPortable
                MissingBoth | null | null
                """;
            Assert.AreEqual(expected.ReplaceLineEndings("\n"), actual);
            Assert.AreSame(partial, requests[0]);
            Assert.AreSame(empty, requests[1]);
            Assert.AreSame(typeof(Nemesis_LaterPlatform), partial.BestUI);
            Assert.AreSame(typeof(Nemesis_PriorityPortable), partial.BestImpl);
            Assert.IsNull(empty.BestUI);
            Assert.IsNull(empty.BestImpl);
        }

        var next = Framework.OnePageTypeResolver.Resolve(ExhaustedCandidateDeclarations.MissingPlatform, typeof(INemesis_Hinted));
        Assert.IsNull(next.BestUI, "A type supplied to an earlier preview must not carry over to a later request.");
        Assert.AreSame(typeof(Nemesis_PriorityPortable), next.BestImpl);
        Assert.AreEqual(constructions, Nemesis_SelectionMappable.ConstructionCount);

        void OnPreview(object? sender, PreviewTypeEventArgs request)
        {
            requests.Add(request);
            observations.Add($"{request.OnePageId} | {request.BestUI?.Name ?? "null"} | {request.BestImpl?.Name ?? "null"}");
            if (Equals(request.OnePageId, ExhaustedCandidateDeclarations.MissingPlatform))
            {
                request.BestUI = typeof(Nemesis_LaterPlatform);
            }
        }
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
        => $"{resolved.OnePageId} | {resolved.OnePageDerivedType?.Name ?? "null"} | {resolved.BestUI?.Name ?? "null"} | {resolved.BestImpl?.Name ?? "null"}";
}
