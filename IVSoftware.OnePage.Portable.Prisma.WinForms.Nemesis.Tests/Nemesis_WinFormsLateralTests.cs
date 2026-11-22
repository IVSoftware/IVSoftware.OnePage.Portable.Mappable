using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Common;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.StdImpl;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

[assembly: DoNotParallelize]

namespace IVSoftware.OnePage.Portable.Prisma.WinForms.Nemesis.Tests;

/// <summary>
/// Verifies actual WinForms lateral construction, native events, model ownership and subscription retirement.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the protected handwritten suite.
/// - STA tests create real HWNDs and dispose their controls without showing application windows.
/// - These checks establish native adapter behavior, not MAUI compatibility or physical input delivery.
/// </remarks>
[STATestClass]
public sealed class Nemesis_WinFormsLateralTests
{
    [TestMethod]
    public void ResolverConstructsExactlyOnePairFromEitherSideForBothNativeControls()
    {
        Assert.AreEqual(ApartmentState.STA, Thread.CurrentThread.GetApartmentState());
        var buttonsBefore = Nemesis_LateralButton.ConstructionCount;
        var buttonPeersBefore = Nemesis_LateralButtonImpl.ConstructionCount;
        var entriesBefore = Nemesis_LateralTextBox.ConstructionCount;
        var entryPeersBefore = Nemesis_LateralTextBoxImpl.ConstructionCount;
        var previews = new List<PreviewTypeEventArgs>();
        Framework.PreviewType += Preview;
        try
        {
            var portableButton = new Nemesis_LateralButtonImpl();
            using var buttonFromPortable = (Nemesis_LateralButton)portableButton.PlatformContext!;
            using var buttonFromNative = new Nemesis_LateralButton();
            var portableEntry = new Nemesis_LateralTextBoxImpl();
            using var entryFromPortable = (Nemesis_LateralTextBox)portableEntry.PlatformContext!;
            using var entryFromNative = new Nemesis_LateralTextBox();
            AssertPair(portableButton, buttonFromPortable);
            AssertPair((Nemesis_TextControlImpl)buttonFromNative.PortableContext!, buttonFromNative);
            AssertPair(portableEntry, entryFromPortable);
            AssertPair((Nemesis_TextControlImpl)entryFromNative.PortableContext!, entryFromNative);

            Assert.AreEqual(buttonsBefore + 2, Nemesis_LateralButton.ConstructionCount);
            Assert.AreEqual(buttonPeersBefore + 2, Nemesis_LateralButtonImpl.ConstructionCount);
            Assert.AreEqual(entriesBefore + 2, Nemesis_LateralTextBox.ConstructionCount);
            Assert.AreEqual(entryPeersBefore + 2, Nemesis_LateralTextBoxImpl.ConstructionCount);
            Assert.AreNotSame(portableButton.XOP, buttonFromNative.XOP);
            Assert.AreNotSame(portableEntry.XOP, entryFromNative.XOP);

            string actual = string.Join("\n", previews.Select(e =>
                $"{e.OnePageDerivedType!.Name} | {e.BestUI!.Name} | {e.BestImpl!.Name}"));
            const string expected = """
                INemesis_LateralButton | Nemesis_LateralButton | Nemesis_LateralButtonImpl
                INemesis_LateralButton | Nemesis_LateralButton | Nemesis_LateralButtonImpl
                INemesis_LateralTextBox | Nemesis_LateralTextBox | Nemesis_LateralTextBoxImpl
                INemesis_LateralTextBox | Nemesis_LateralTextBox | Nemesis_LateralTextBoxImpl
                """;
            Assert.AreEqual(expected.ReplaceLineEndings("\n"), actual);
        }
        finally
        {
            Framework.PreviewType -= Preview;
        }

        void Preview(object? sender, PreviewTypeEventArgs e) => previews.Add(e);
    }

    [TestMethod]
    public void ExistingPeerAttributeAndCanonicalNodeSurviveNativeAttachmentAndAdmission()
    {
        var owner = new OnePageMappableImpl();
        var portable = new Nemesis_LateralTextBoxImpl(owner);
        var provisional = portable.XOP;
        provisional.SetBoundAttributeValue(portable, "peer");
        var peerAttribute = (XBoundAttribute)provisional.Attribute("peer")!;
        var canonical = new XElement("opm").WithBoundOPID(Nemesis_BenchId.Entry);
        var canonicalId = canonical.Attribute("opid");
        var model = new XElement("model", canonical);
        using var native = new Nemesis_LateralTextBox(portable);
        Assert.AreSame(peerAttribute, portable.XOP.ReverseLookupXBA(portable));
        Assert.AreSame(native, peerAttribute.Tag);

        native.PXOP = model;
        ((IOnePageLateral)native).PortableContext = portable;
        ((IOnePageLateral)portable).PlatformContext = native;

        AssertPair(portable, native);
        Assert.AreSame(owner, portable.MappableContext);
        Assert.AreSame(canonical, portable.XOP);
        Assert.AreSame(canonicalId, canonical.Attribute("opid"));
        Assert.AreSame(peerAttribute, canonical.Attribute("peer"));
        Assert.AreSame(native, peerAttribute.Tag);
        Assert.AreEqual("<opm opid=\"[Nemesis_BenchId.Entry]\" />", provisional.ToString(SaveOptions.DisableFormatting));
        string actual = model.ToString(SaveOptions.DisableFormatting);
        // Retagging preserves the attribute's original printed witness as well as its object identity.
        const string expected = "<model><opm opid=\"[Nemesis_BenchId.Entry]\" peer=\"[Nemesis_LateralTextBoxImpl]\" /></model>";
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void NativeAndPortableTextChangesCrossOnceAndKeepTheirOrigin(bool button)
    {
        Nemesis_TextControlImpl portable = button ? new Nemesis_LateralButtonImpl() : new Nemesis_LateralTextBoxImpl();
        using var native = (Control)portable.PlatformContext!;
        var platform = (IOnePagePlatformContext)native;
        AssertPair(portable, platform);
        var portableEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        var nativeEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        portable.PropertyChanged += (sender, e) => { if (e.PropertyName == "Text") portableEvents.Add((sender, e)); };
        platform.PropertyChanged += (sender, e) => { if (e.PropertyName == "Text") nativeEvents.Add((sender, e)); };
        var nativeTextChanges = 0;
        native.TextChanged += (_, _) => nativeTextChanges++;

        // Reaffirmation must not multiply subscriptions.
        ((IOnePageLateral)portable).PlatformContext = platform;
        ((IOnePageLateral)platform).PortableContext = portable;
        if (native is TextBox textBox)
            textBox.SelectedText = "Native edit";
        else
            native.Text = "Native edit";
        Assert.AreEqual("Native edit", portable.Text);
        portable.Text = "Portable edit";
        Assert.AreEqual("Portable edit", native.Text);
        portable.Text = "Portable edit";
        native.Text = "Portable edit";

        Assert.AreEqual(2, nativeTextChanges, "Each actual edit must raise the real native TextChanged once.");
        Assert.HasCount(2, portableEvents);
        Assert.HasCount(2, nativeEvents);
        Assert.AreSame(native, portableEvents[0].Sender);
        Assert.AreSame(native, nativeEvents[0].Sender);
        Assert.IsInstanceOfType<PlatformPropertyChangedEventArgs>(portableEvents[0].Args);
        Assert.AreEqual(typeof(PropertyChangedEventArgs), nativeEvents[0].Args.GetType());
        Assert.AreSame(portable, portableEvents[1].Sender);
        Assert.AreSame(portable, nativeEvents[1].Sender);
        Assert.IsInstanceOfType<PortablePropertyChangedEventArgs>(portableEvents[1].Args);
        Assert.AreSame(portable, ((PortablePropertyChangedEventArgs)portableEvents[1].Args).Sender);
        Assert.AreSame(portableEvents[1].Args, nativeEvents[1].Args);

        string actual = string.Join("\n", portableEvents.Select(e => $"portable:{e.Args.GetType().Name}:{e.Args.PropertyName}"))
            + "\n" + string.Join("\n", nativeEvents.Select(e => $"native:{e.Args.GetType().Name}:{e.Args.PropertyName}"));
        const string expected = """
            portable:PlatformPropertyChangedEventArgs:Text
            portable:PortablePropertyChangedEventArgs:Text
            native:PropertyChangedEventArgs:Text
            native:PortablePropertyChangedEventArgs:Text
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), actual);
    }

    [TestMethod]
    public void ReplacementRetainsBindingAndRetiresOldControlInBothDirections()
    {
        var portable = new Nemesis_LateralTextBoxImpl();
        using var retired = (Nemesis_LateralTextBox)portable.PlatformContext!;
        AssertPair(portable, retired);
        portable.Text = "Before replacement";
        var binding = portable.XOP.ReverseLookupXBA(portable);
        var xop = portable.XOP;
        var before = xop.ToString(SaveOptions.DisableFormatting);
        var portableConstructions = Nemesis_LateralTextBoxImpl.ConstructionCount;
        var retiredEvents = new List<string?>();
        retired.PropertyChanged += (_, e) => retiredEvents.Add(e.PropertyName);

        using var replacement = new Nemesis_LateralTextBox(portable);
        AssertPair(portable, replacement);
        Assert.AreEqual("Before replacement", replacement.Text);
        Assert.AreSame(xop, replacement.XOP);
        Assert.AreSame(binding, xop.ReverseLookupXBA(portable));
        Assert.AreSame(replacement, binding!.Tag);
        Assert.AreEqual(before, xop.ToString(SaveOptions.DisableFormatting));
        Assert.AreEqual(portableConstructions, Nemesis_LateralTextBoxImpl.ConstructionCount);
        Assert.HasCount(0, retiredEvents, "The retired adapter must not relay the owner's replacement notification.");

        var observed = new List<string?>();
        portable.PropertyChanged += (_, e) => observed.Add(e.PropertyName);
        retired.Text = "Retired native edit";
        Assert.AreEqual("Before replacement", portable.Text);
        Assert.HasCount(0, observed);
        portable.Text = "Current portable edit";
        Assert.AreEqual("Current portable edit", replacement.Text);
        Assert.AreEqual("Retired native edit", retired.Text);
        replacement.SelectAll();
        replacement.SelectedText = "Current native edit";
        Assert.AreEqual("Current native edit", portable.Text);
        CollectionAssert.AreEqual(new[] { "Text" }, retiredEvents);
        CollectionAssert.AreEqual(new[] { "Text", "Text" }, observed);
    }

    [TestMethod]
    public void DisposingNativeControlRetiresProjectionAndLeavesPortableStateUsable()
    {
        var portable = new Nemesis_LateralTextBoxImpl();
        using var native = (Nemesis_LateralTextBox)portable.PlatformContext!;
        AssertPair(portable, native);
        var nativeEvents = 0;
        native.PropertyChanged += (_, _) => nativeEvents++;
        var binding = portable.XOP.ReverseLookupXBA(portable);
        native.Dispose();

        portable.Text = "Portable after disposal";

        Assert.IsTrue(native.IsDisposed);
        Assert.IsFalse(native.IsHandleCreated);
        Assert.AreEqual("Portable after disposal", portable.Text);
        Assert.AreEqual(0, nativeEvents);
        Assert.AreSame(binding, portable.XOP.ReverseLookupXBA(portable));
        Assert.AreSame(native, binding!.Tag, "Disposal does not claim an unsupported null detach operation.");
    }

    [TestMethod]
    public void ForeignPeerAssignmentsRejectWithoutChangingEitherNativePair()
    {
        using var first = new Nemesis_LateralTextBox();
        using var second = new Nemesis_LateralTextBox();
        var firstPortable = (Nemesis_TextControlImpl)first.PortableContext!;
        var secondPortable = (Nemesis_TextControlImpl)second.PortableContext!;
        AssertPair(firstPortable, first);
        AssertPair(secondPortable, second);
        var firstBinding = first.XOP.ReverseLookupXBA(firstPortable);
        var secondBinding = second.XOP.ReverseLookupXBA(secondPortable);
        var before = first.XOP.ToString() + second.XOP.ToString();
        var events = 0;
        firstPortable.PropertyChanged += (_, _) => events++;
        secondPortable.PropertyChanged += (_, _) => events++;

        Assert.ThrowsExactly<EUDContractException>(() => ((IOnePageLateral)firstPortable).PlatformContext = second);
        Assert.ThrowsExactly<EUDContractException>(() => ((IOnePageLateral)first).PortableContext = secondPortable);

        AssertPair(firstPortable, first);
        AssertPair(secondPortable, second);
        Assert.AreSame(firstBinding, first.XOP.ReverseLookupXBA(firstPortable));
        Assert.AreSame(secondBinding, second.XOP.ReverseLookupXBA(secondPortable));
        Assert.AreSame(first, firstBinding!.Tag);
        Assert.AreSame(second, secondBinding!.Tag);
        Assert.AreEqual(before, first.XOP.ToString() + second.XOP.ToString());
        Assert.AreEqual(0, events);
    }

    [TestMethod]
    public void NativeBindingContextAndApplicationBindingSurviveLateralTraffic()
    {
        var applicationModel = new Nemesis_ApplicationModel { Label = "Application-owned" };
        var portable = new Nemesis_LateralTextBoxImpl(new OnePageMappableImpl());
        using var native = new Nemesis_LateralTextBox(portable);
        var appContext = new BindingContext();
        native.BindingContext = appContext;
        AssertPair(portable, native);
        var appBinding = native.DataBindings.Add(nameof(Control.AccessibleDescription), applicationModel,
            nameof(applicationModel.Label), false, DataSourceUpdateMode.Never);
        Assert.IsTrue(appBinding.IsBinding, "The native control must be created before attaching this standalone application binding.");
        appBinding.ReadValue();

        portable.Text = "Portable projection";
        native.SelectAll();
        native.SelectedText = "Native revision";

        Assert.AreSame(appContext, native.BindingContext);
        Assert.AreSame(appBinding, native.DataBindings[nameof(Control.AccessibleDescription)]);
        Assert.AreSame(applicationModel, appBinding.DataSource);
        Assert.AreEqual("Application-owned", native.AccessibleDescription);
        Assert.AreEqual("Native revision", portable.Text);
    }

    [TestMethod]
    public void RealButtonPerformClickReachesItsExistingPortableBehaviorOnce()
    {
        using var native = new Nemesis_LateralButton();
        var portable = (Nemesis_LateralButtonImpl)native.PortableContext!;
        AssertPair(portable, native);
        var clickCount = 0;
        var changes = new List<PropertyChangedEventArgs>();
        native.Click += (_, _) => clickCount++;
        portable.PropertyChanged += (_, e) => changes.Add(e);

        native.PerformClick();
        Assert.AreEqual(1, clickCount);
        Assert.AreEqual(1, portable.ActivationCount);
        Assert.HasCount(1, changes);
        Assert.AreEqual(nameof(portable.ActivationCount), changes[0].PropertyName);
        Assert.IsInstanceOfType<PortablePropertyChangedEventArgs>(changes[0]);
        native.Enabled = false;
        native.PerformClick();
        Assert.AreEqual(1, clickCount);
        Assert.AreEqual(1, portable.ActivationCount);
        Assert.HasCount(1, changes);
    }

    private static void AssertPair(Nemesis_TextControlImpl portable, IOnePagePlatformContext platform)
    {
        var native = (Control)platform;
        native.CreateControl();
        Assert.IsTrue(native.Created);
        Assert.AreNotEqual(IntPtr.Zero, native.Handle);
        Assert.IsTrue(native.IsHandleCreated);
        Assert.AreSame(portable, portable.PortableContext);
        Assert.AreSame(portable, platform.PortableContext);
        Assert.AreSame(platform, portable.PlatformContext);
        Assert.AreSame(platform, platform.PlatformContext);
        Assert.AreSame(portable.MappableContext.XOP, platform.XOP);
        Assert.AreSame(portable.XOP, platform.XOP);
        Assert.AreSame(portable.DKL, platform.DKL);
        Assert.AreEqual(portable.OnePageId, platform.OnePageId);
        Assert.AreEqual(portable.OnePageId, platform.XOP.ToOPID());
        var binding = portable.XOP.ReverseLookupXBA(portable);
        Assert.IsNotNull(binding);
        Assert.AreSame(platform, binding.Tag);
        Assert.AreSame(binding, platform.XOP.ReverseLookupXBA(platform));
        Assert.AreEqual(1, portable.XOP.Attributes().OfType<XBoundAttribute>().Count(a => a.Tag is IOnePageMappable));
    }
}
