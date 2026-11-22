using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Common;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.OnePage.Portable.StdImpl;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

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
        var existing = NewComponent();
        existing.OnePageId = NemesisAdmissionIdentity.Existing;
        var provisional = existing.XOP;
        var payload = new object();
        provisional.SetBoundAttributeValue(payload, "collaborator");
        var collaborator = provisional.Attribute("collaborator");
        var child = new XElement("child", new XAttribute("value", "kept"));
        provisional.Add(child);

        var canonical = new XElement("tbd").WithBoundOPID(NemesisAdmissionIdentity.Existing);
        var canonicalId = canonical.Attribute("opid");
        var parent = new XElement("parent", canonical);
        var notifications = new List<string?>();
        existing.PropertyChanged += Observe;
        existing.PXOP = parent;

        Assert.AreSame(canonical, existing.XOP);
        Assert.AreSame(parent, existing.PXOP);
        Assert.AreSame(parent, canonical.Parent);
        Assert.AreSame(canonicalId, canonical.Attribute("opid"));
        Assert.AreSame(collaborator, canonical.Attribute("collaborator"));
        Assert.AreSame(payload, ((XBoundAttribute)collaborator!).Tag);
        Assert.AreSame(child, canonical.Element("child"));
        Assert.AreSame(canonical, child.Parent);
        CollectionAssert.AreEqual(new[] { nameof(existing.PXOP) }, notifications.ToArray());

        var fresh = NewComponent();
        fresh.OnePageId = NemesisAdmissionIdentity.New;
        var freshNode = fresh.XOP;
        var freshId = freshNode.Attribute("opid");
        fresh.PXOP = parent;
        Assert.AreSame(freshNode, fresh.XOP);
        Assert.AreSame(freshNode, parent.Elements().Last());
        Assert.AreSame(freshId, fresh.XOP.Attribute("opid"));
        Assert.AreSame(parent, freshNode.Parent);

        string actual = parent.ToString(SaveOptions.DisableFormatting);
        string expected = "<parent><opm opid=\"[NemesisAdmissionIdentity.Existing]\" nap=\"[Nemesis_AdmissionPlatform]\" collaborator=\"[Object]\"><child value=\"kept\" /></opm><opm nap=\"[Nemesis_AdmissionPlatform]\" opid=\"[NemesisAdmissionIdentity.New]\" /></parent>";
        Assert.AreEqual(expected, actual);

        void Observe(object? sender, PropertyChangedEventArgs args)
        {
            Assert.AreSame(existing, sender);
            notifications.Add(args.PropertyName);
        }
    }

    [TestMethod]
    public void HandledImmutableChangesPreserveAdmittedOwnershipAndIdentity()
    {
        var component = NewComponent();
        component.OnePageId = NemesisAdmissionIdentity.Existing;
        var parent = new XElement("parent");
        component.PXOP = parent;
        var admitted = component.XOP;
        var idAttribute = admitted.Attribute("opid");
        string before = parent.ToString(SaveOptions.DisableFormatting);
        int policies = 0, notifications = 0;
        component.PropertyChanged += (_, _) => notifications++;

        Throw.BeginThrowOrAdvise += Handle;
        try
        {
            component.PXOP = new XElement("other-parent");
            component.OnePageId = NemesisAdmissionIdentity.New;
        }
        finally
        {
            Throw.BeginThrowOrAdvise -= Handle;
        }

        Assert.AreEqual(2, policies, "Both rejected assignments must actually reach the policy owner.");
        Assert.AreEqual(0, notifications);
        Assert.AreEqual((Enum)NemesisAdmissionIdentity.Existing, component.OnePageId);
        Assert.AreEqual((Enum)NemesisAdmissionIdentity.Existing, admitted.ToOPID());
        Assert.AreSame(parent, component.PXOP);
        Assert.AreSame(parent, admitted.Parent);
        Assert.AreSame(admitted, component.XOP);
        Assert.AreSame(idAttribute, admitted.Attribute("opid"));
        Assert.AreEqual(before, parent.ToString(SaveOptions.DisableFormatting));

        void Handle(object? sender, Throw args)
        {
            if (ReferenceEquals(sender, component) && Equals(args.PolicyError, EUDContractPolicy.ImmutableViolation))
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

    private static OnePageMappableImpl Collision(out XElement provisional, out XElement parent)
    {
        var component = NewComponent();
        component.OnePageId = NemesisAdmissionIdentity.Existing;
        provisional = component.XOP;
        provisional.Add(new XAttribute("shared", "source"));
        var canonical = new XElement("tbd", new XAttribute("shared", "destination"))
            .WithBoundOPID(NemesisAdmissionIdentity.Existing);
        parent = new XElement("parent", canonical);
        return component;
    }
#endif

    /// <summary>
    /// Verifies optional, discovered, and PreviewType-supplied peers through real construction.
    /// </summary>
    /// <remarks>
    /// Missing discovery proposals previously asserted before PreviewType could run.
    /// Each isolated scenario scopes its subscription with DisposableHost and verifies
    /// preview delivery, platform construction count, and original peer/binding identity.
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
            IOnePagePortableContext portable = scenario switch
            {
                "PortableOnly" => new Nemesis_PortableOnlyImpl(),
                "Discovered" => new NemesisPlatformLateralImpl(),
                "PreviewSupplied" => new NemesisPreviewSuppliedImpl(),
                _ => throw new AssertFailedException($"Unknown construction scenario: {scenario}"),
            };
            Assert.AreEqual(1, previews, "Every proposal must reach the static preview arbitration point.");
            Assert.AreSame(portable.OnePageId, portable.XOP.ToOPID());

            if (scenario == "PortableOnly")
            {
                Assert.IsNull(initialProposal);
                Assert.IsNull(portable.PlatformContext);
                Assert.AreEqual(platformCount, NemesisPlatformLateral.ConstructionCount);
            }
            else
            {
                if (scenario == "Discovered") Assert.AreSame(typeof(NemesisPlatformLateral), initialProposal);
                else Assert.IsNull(initialProposal, "The injected scenario must start without a discovered platform proposal.");
                var platform = portable.PlatformContext as NemesisPlatformLateral;
                Assert.IsNotNull(platform);
                Assert.AreEqual(platformCount + 1, NemesisPlatformLateral.ConstructionCount);
                Assert.AreSame(portable, platform.PortableContext);
                Assert.AreSame(portable, platform.OriginalTag);
                Assert.AreSame(portable.XOP, platform.OriginalXop);
                Assert.AreSame(portable.XOP, platform.XOP);
                Assert.AreSame(platform.OriginalBinding, portable.XOP.ReverseLookupXBA(portable));
                Assert.AreSame(portable.XOP, platform.OriginalBinding.Parent);
                Assert.AreSame(platform, platform.OriginalBinding.Tag);
                Assert.HasCount(1, portable.XOP.Attributes().OfType<XBoundAttribute>()
                    .Where(attribute => attribute.Tag is IOnePageMappable));
                Assert.AreEqual(scenario == "Discovered" ? 1 : 0, NemesisPlatformLateralImpl.ConstructionCount);
                Assert.AreEqual(scenario == "PreviewSupplied" ? 1 : 0, NemesisPreviewSuppliedImpl.ConstructionCount);
            }
            witness.WriteLine($"{scenario}: completed; previews={previews}; platforms={NemesisPlatformLateral.ConstructionCount - platformCount}");
        }

        void Preview(object? sender, PreviewTypeEventArgs args)
        {
            previews++;
            initialProposal = args.BestUI;
            witness.WriteLine($"{scenario}: preview; initial={initialProposal?.Name ?? "null"}");
            if (scenario == "PreviewSupplied") args.BestUI = typeof(NemesisPlatformLateral);
        }
    }

    private static OnePageMappableImpl NewComponent()
    {
        // An explicit platform-first adapter avoids resolver policy while admission is
        // under test. The standalone constructor's diagnostic is checked independently.
        var platform = new Nemesis_AdmissionPlatform();
        var portable = new Nemesis_AdmissionPortable(platform);
        platform.Attach(portable);
        return portable.MappableContext;
    }

    /// <summary>
    /// Nemesis-generated platform adapter retaining the real admission owner.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    private sealed class Nemesis_AdmissionPlatform : IOnePagePlatformContext
    {
        private IOnePagePortableContext _portable = null!;
        public void Attach(IOnePagePortableContext portable) => _portable = portable;
        public Enum OnePageId { get => _portable.OnePageId; set => _portable.OnePageId = value; }
        public XElement XOP => _portable.XOP;
        public XElement PXOP { get => _portable.PXOP; set => _portable.PXOP = value; }
        public DualKeyLookup? DKL => _portable.DKL;
        public IOnePagePortableContext PortableContext => _portable;
        public IOnePagePlatformContext PlatformContext => this;
        IOnePagePortableContext? IOnePageLateral.PortableContext { get => _portable; set => _portable = value!; }
        IOnePagePlatformContext? IOnePageLateral.PlatformContext
        {
            get => this;
            set { if (!ReferenceEquals(value, this)) throw new InvalidOperationException("The platform fixture represents itself."); }
        }
        void IOnePageLateral.RaisePortablePropertyChanged(PlatformPropertyChangedEventArgs e)
            => ((IOnePageLateral)_portable).RaisePortablePropertyChanged(e);
        public event PropertyChangedEventHandler? PropertyChanged;
    }

    /// <summary>
    /// Supplies the maintained lateral connection while admission tests inspect its mappable owner.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; preserves the existing admission scenarios and expected snapshots.
    /// </remarks>
    private sealed class Nemesis_AdmissionPortable : OnePageLateralImpl, IOnePagePortableContext
    {
        public Nemesis_AdmissionPortable(IOnePagePlatformContext platform) : base(platform) { }
        void IOnePagePortableContext.OnPlatformPropertyChanged(PlatformPropertyChangedEventArgs e)
            => ((IOnePageLateral)this).RaisePortablePropertyChanged(e);
    }
}
