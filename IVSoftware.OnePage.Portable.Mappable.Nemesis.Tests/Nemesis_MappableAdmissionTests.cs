using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Policies;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Mappable.Common;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Nemesis-generated verification of real mappable admission and rejection ownership.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - Local XML graphs exercise public setters without changing Framework.Model or production code.
/// - Diagnostic output records unsettled post-exception ownership without blessing it as a contract.
/// </remarks>
[TestClass]
public sealed class Nemesis_MappableAdmissionTests
{
    public TestContext TestContext { get; set; } = null!;

    private enum NemesisAdmissionIdentity { Existing, New }

    [TestMethod]
    public void CanonicalAdmissionAndNewAdmissionKeepTheActualNodesAndBindings()
    {
        var existing = new NemesisPlatformLateral().PortableContext;
        Enum existingId = existing.OnePageId;
        existing.XOP.WithBoundOPID(existingId);
        var provisional = existing.XOP;
        var payload = new object();
        provisional.SetBoundAttributeValue(payload, "collaborator");
        var collaborator = provisional.Attribute("collaborator");
        var child = new XElement("child", new XAttribute("value", "kept"));
        provisional.Add(child);

        var canonical = new XElement("tbd").WithBoundOPID(existingId);
        var canonicalId = canonical.Attribute("opid")!;
        var parent = new XElement("parent", canonical);
        var notifications = new List<string?>();
        existing.PropertyChanged += Observe;
        existing.PXOP = parent;

        Assert.AreSame(canonical, existing.XOP);
        Assert.AreSame(parent, existing.PXOP);
        Assert.AreSame(parent, canonical.Parent);
        Assert.AreSame(canonicalId, canonical.Attribute("opid"));
        Assert.AreSame(existingId, canonical.ToOPID());
        Assert.AreSame(collaborator, canonical.Attribute("collaborator"));
        Assert.AreSame(payload, ((XBoundAttribute)collaborator!).Tag);
        Assert.AreSame(child, canonical.Element("child"));
        Assert.AreSame(canonical, child.Parent);
        var binding = existing.ReverseLookupXBA();
        Assert.IsNotNull(binding);
        Assert.AreSame(binding, canonical.Attribute(binding.Name));
        CollectionAssert.AreEqual(new[] { nameof(existing.PXOP) }, notifications.ToArray());

        var fresh = NewComponent(NemesisAdmissionIdentity.New);
        var freshNode = fresh.XOP;
        var freshId = freshNode.Attribute("opid");
        fresh.PXOP = parent;
        Assert.AreSame(freshNode, fresh.XOP);
        Assert.AreSame(freshNode, parent.Elements().Last());
        Assert.AreSame(freshId, fresh.XOP.Attribute("opid"));
        Assert.AreSame(parent, freshNode.Parent);

        string actual = parent.ToString(SaveOptions.DisableFormatting).Replace(canonicalId.Value, "[auto]");
        // Current construction owns an xop and its retained platform binding before admission.
        string expected = "<parent><xop opid=\"[auto]\" npl=\"[NemesisPlatformLateral]\" collaborator=\"[Object]\"><child value=\"kept\" /></xop><xop opid=\"[NemesisAdmissionIdentity.New]\" npl=\"[NemesisPlatformLateral]\" /></parent>";
        Assert.AreEqual(expected, actual);

        void Observe(object? sender, PropertyChangedEventArgs args)
        {
            Assert.AreSame(existing, sender);
            notifications.Add(args.PropertyName);
        }
    }

    [TestMethod]
    public void UnboundIdentityRejectsAdmissionWithoutMutatingTheNodes()
    {
        var component = new NemesisPlatformLateral().PortableContext;
        var parent = new XElement("parent");
        var provisional = component.XOP;
        var identity = component.OnePageId;
        Assert.IsNotNull(provisional.ToOPID(), "Ordinary initialization supplies the initial identity binding.");
        provisional.Attribute("opid")!.Remove();
        Assert.IsNull(provisional.ToOPID(), "This rejection scenario requires an actually unbound identity.");
        string provisionalBefore = provisional.ToString(SaveOptions.DisableFormatting);
        string before = parent.ToString(SaveOptions.DisableFormatting);
        int policies = 0, notifications = 0;
        component.PropertyChanged += (_, _) => notifications++;

        Throw.BeginThrowOrAdvise += Handle;
        try
        {
            component.PXOP = parent;
        }
        finally
        {
            Throw.BeginThrowOrAdvise -= Handle;
        }

        Assert.AreEqual(1, policies, "Admission must reach the identity policy owner exactly once.");
        Assert.AreEqual(0, notifications);
        Assert.AreSame(identity, component.OnePageId);
        Assert.AreSame(provisional, component.XOP);
        Assert.AreSame(provisional, component.PXOP);
        Assert.IsNull(provisional.Parent);
        Assert.AreEqual(provisionalBefore, provisional.ToString(SaveOptions.DisableFormatting));
        Assert.AreEqual(before, parent.ToString(SaveOptions.DisableFormatting));

        void Handle(object? sender, Throw args)
        {
            if (ReferenceEquals(sender, component) && Equals(args.PolicyError, EUDContractPolicy.IdError))
            {
                policies++;
                args.Handled = true;
            }
        }
    }

#if DEBUG
    [TestMethod]
    public void HandledPreflightCollisionRestoresReportedParentWithoutChangingEitherTree()
    {
        var component = Collision(out var provisional, out var parent);
        string sourceBefore = provisional.ToString(SaveOptions.DisableFormatting);
        string targetBefore = parent.ToString(SaveOptions.DisableFormatting);
        int policies = 0, notifications = 0;
        component.PropertyChanged += (_, _) => notifications++;

        Throw.BeginThrowOrAdvise += Handle;
        try
        {
            component.PXOP = parent;
        }
        finally
        {
            Throw.BeginThrowOrAdvise -= Handle;
        }

        Assert.AreEqual(1, policies);
        Assert.AreEqual(0, notifications);
        Assert.AreSame(provisional, component.XOP);
        Assert.AreSame(provisional, component.PXOP);
        Assert.IsNull(provisional.Parent);
        Assert.AreEqual(sourceBefore, provisional.ToString(SaveOptions.DisableFormatting));
        Assert.AreEqual(targetBefore, parent.ToString(SaveOptions.DisableFormatting));

        void Handle(object? sender, Throw args)
        {
            if (ReferenceEquals(sender, provisional) && Equals(args.PolicyError, EUDContractPolicy.ImmutableViolation))
            {
                policies++;
                args.Handled = true;
            }
        }
    }

    [TestMethod]
    [TestCategory("Diagnostic")]
    public void UnhandledPreflightCollisionRejectsBeforeXmlTransferAndReportsOwnerState()
    {
        var component = Collision(out var provisional, out var parent);
        string sourceBefore = provisional.ToString(SaveOptions.DisableFormatting);
        string targetBefore = parent.ToString(SaveOptions.DisableFormatting);

        Assert.ThrowsExactly<EUDContractException>(() => component.PXOP = parent);
        Assert.AreSame(provisional, component.XOP);
        Assert.IsNull(provisional.Parent);
        Assert.AreEqual(sourceBefore, provisional.ToString(SaveOptions.DisableFormatting));
        Assert.AreEqual(targetBefore, parent.ToString(SaveOptions.DisableFormatting));

        // Post-exception PXOP ownership has not been settled as a contract. Record the
        // actual public state for review rather than freezing a suspected defect as expected.
        TestContext.WriteLine("Known preflight rejection: XOP remains provisional and detached.");
        TestContext.WriteLine($"Reported PXOP remains provisional: {ReferenceEquals(provisional, component.PXOP)}");
        TestContext.WriteLine($"Reported PXOP is rejected target: {ReferenceEquals(parent, component.PXOP)}");
    }

    private static OPMappableImpl Collision(out XElement provisional, out XElement parent)
    {
        var component = NewComponent(NemesisAdmissionIdentity.Existing);
        provisional = component.XOP;
        provisional.Add(new XAttribute("shared", "source"));
        var canonical = new XElement("tbd", new XAttribute("shared", "destination"))
            .WithBoundOPID(component.OnePageId);
        parent = new XElement("parent", canonical);
        return component;
    }
#endif

    /// <summary>
    /// Verifies optional, discovered, and PreviewType-supplied peers through explicit requests.
    /// </summary>
    /// <remarks>
    /// Each isolated scenario constructs a headless portable owner, explicitly raises
    /// preview arbitration, and materializes the selected platform type. Construction
    /// counts and peer/node identity distinguish these separate operations.
    /// </remarks>
    [TestMethod]
    [TestCategory("Regression")]
    public void PlatformConstructionCoversOptionalDiscoveredAndPreviewSuppliedScenarios()
    {
        const string childMarker = "NEMESIS_PRISMA_CONSTRUCTION_SCENARIO";
        string? requested = Environment.GetEnvironmentVariable(childMarker);
        if (requested is not null)
        {
            VerifyConstructionScenario(requested);
            return;
        }

        // Keep a production Debug.Fail visible and fatal in the child; do not install
        // a listener or suppress the assertion. Collect every child result before asserting
        // so one termination cannot hide another scenario or contaminate its resolver cache.
        var failures = new List<string>();
        foreach (string scenario in new[] { "PortableOnly", "Discovered", "PreviewSupplied" })
        {
            var result = RunConstructionChild(childMarker, scenario);
            TestContext.WriteLine($"SCENARIO {scenario}: exited={result.Exited}; exit={result.ExitCode}");
            TestContext.WriteLine(result.Output);
            TestContext.WriteLine(result.Error);
            if (!result.Exited || result.ExitCode != 0)
                failures.Add($"{scenario}: exited={result.Exited}; exit={result.ExitCode}");
        }
        Assert.IsEmpty(failures, "Construction scenarios failed:\n" + string.Join("\n", failures));
    }

    private (bool Exited, int ExitCode, string Output, string Error) RunConstructionChild(string marker, string scenario)
    {
        var start = new ProcessStartInfo(Environment.ProcessPath!)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        // Child runners must write synthetic evidence in the writable temporary area.
        start.ArgumentList.Add("--results-directory");
        start.ArgumentList.Add(Path.Combine(Path.GetTempPath(), "IVS.Nemesis.Mappable", Guid.NewGuid().ToString("N"), scenario));
        start.Environment[marker] = scenario;
        start.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
        start.Environment["TESTINGPLATFORM_TELEMETRY_OPTOUT"] = "1";
        start.ArgumentList.Add("--filter");
        start.ArgumentList.Add($"FullyQualifiedName={GetType().FullName}.{nameof(PlatformConstructionCoversOptionalDiscoveredAndPreviewSuppliedScenarios)}");
        start.ArgumentList.Add("--no-progress");
        start.ArgumentList.Add("--no-ansi");
        start.ArgumentList.Add("--timeout");
        start.ArgumentList.Add("10s");
        using var child = Process.Start(start)!;
        var output = child.StandardOutput.ReadToEndAsync();
        var error = child.StandardError.ReadToEndAsync();
        bool exited = child.WaitForExit(15000);
        if (!exited)
        {
            child.Kill(entireProcessTree: true);
            child.WaitForExit();
        }
        return (exited, child.ExitCode, output.GetAwaiter().GetResult(), error.GetAwaiter().GetResult());
    }

    private void VerifyConstructionScenario(string scenario)
    {
        // Write to the child pipe directly: MSTest's captured Console buffer is lost
        // on FailFast. This witness survives without intercepting production diagnostics.
        using var witness = new StreamWriter(Console.OpenStandardOutput(), new System.Text.UTF8Encoding(false), 1024, leaveOpen: true)
        {
            AutoFlush = true,
        };
        int previews = 0;
        Type? initialProposal = null;
        int platformCount = NemesisPlatformLateral.ConstructionCount;
        using (var local = this.WithOnDispose(
            onInit: (_, _) => Framework.PreviewType += Preview,
            onDispose: (_, _) => Framework.PreviewType -= Preview))
        {
            witness.WriteLine($"{scenario}: construct:start; preview handler subscribed");
            OPMappableImpl portable = scenario switch
            {
                "PortableOnly" => new Nemesis_PortableOnlyImpl(),
                "Discovered" => new NemesisPlatformLateralImpl(),
                "PreviewSupplied" => new NemesisPreviewSuppliedImpl(),
                _ => throw new AssertFailedException($"Unknown construction scenario: {scenario}"),
            };
            Assert.IsTrue(portable.Ready.IsCompletedSuccessfully);
            Assert.AreEqual(0, previews, "Portable construction does not initiate discovery.");
            Assert.IsNull(portable.PlatformContext);
            Assert.AreEqual(platformCount, NemesisPlatformLateral.ConstructionCount);
            var originalNode = portable.XOP;
            var originalBinding = portable.ReverseLookupXBA();
            Assert.IsNotNull(originalBinding);
            var proposal = new PreviewTypeEventArgs(portable);
            Assert.AreEqual(0, previews, "Candidate inspection is separate from preview arbitration.");
            Assert.AreSame(proposal, PreviewTypeEventArgs.Raise(null, proposal));
            Assert.AreEqual(1, previews, "Every proposal must reach the static preview arbitration point.");
            Assert.AreSame(portable, portable.PortableContext);
            Assert.IsNull(portable.PlatformContext, "Preview arbitration does not construct or attach a peer.");
            Assert.AreEqual(platformCount, NemesisPlatformLateral.ConstructionCount);

            if (scenario == "PortableOnly")
            {
                Assert.IsNull(initialProposal);
                Assert.IsNull(proposal.BestPlatformContext);
                Assert.IsNull(portable.PlatformContext);
                Assert.AreEqual(platformCount, NemesisPlatformLateral.ConstructionCount);
            }
            else
            {
                if (scenario == "Discovered") Assert.AreSame(typeof(NemesisPlatformLateral), initialProposal);
                else Assert.IsNull(initialProposal, "The injected scenario must start without a discovered platform proposal.");
                Assert.AreSame(typeof(NemesisPlatformLateral), proposal.BestPlatformContext);
                var platform = Activator.CreateInstance(proposal.BestPlatformContext!, new object[] { portable })
                    as NemesisPlatformLateral;
                Assert.IsNotNull(platform);
                Assert.AreEqual(platformCount + 1, NemesisPlatformLateral.ConstructionCount);
                Assert.AreSame(portable, platform.PortableContext);
                Assert.AreSame(portable.XOP, platform.XOP);
                Assert.AreSame(portable.PXOP, platform.PXOP);
                Assert.AreSame(portable.OnePageId, platform.OnePageId);
                Assert.AreSame(platform, portable.PlatformContext);
                Assert.AreEqual(scenario == "Discovered" ? 1 : 0, NemesisPlatformLateralImpl.ConstructionCount);
                Assert.AreEqual(scenario == "PreviewSupplied" ? 1 : 0, NemesisPreviewSuppliedImpl.ConstructionCount);
            }
            Assert.AreSame(originalNode, portable.XOP);
            Assert.AreSame(originalBinding, portable.ReverseLookupXBA());
            witness.WriteLine($"{scenario}: completed; previews={previews}; platforms={NemesisPlatformLateral.ConstructionCount - platformCount}");
        }

        void Preview(object? sender, PreviewTypeEventArgs args)
        {
            previews++;
            initialProposal = args.BestPlatformContext;
            witness.WriteLine($"{scenario}: preview; initial={initialProposal?.Name ?? "null"}");
            if (scenario == "PreviewSupplied") args.BestPlatformContext = typeof(NemesisPlatformLateral);
        }
    }

    private static OPMappableImpl NewComponent(NemesisAdmissionIdentity identity)
    {
        var component = new NemesisPlatformLateral().PortableContext;
        // Establish identity through its public owner before admission.
        component.OnePageId = identity;
        return component;
    }
}
