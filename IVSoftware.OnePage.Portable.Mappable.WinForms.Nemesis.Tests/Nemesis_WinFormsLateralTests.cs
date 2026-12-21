using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Mappable.Common;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.Portable.Xml.Linq;

[assembly: DoNotParallelize]

namespace IVSoftware.OnePage.Portable.Mappable.WinForms.Nemesis.Tests;

/// <summary>
/// Verifies WinForms peer construction, native notification forwarding and model ownership.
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
    public void BothConstructionPathsRetainOnePairForEachNativeControl()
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
            using var buttonFromPortable = (Nemesis_LateralButton)ConstructPlatformFromPreview(portableButton);
            using var buttonFromNative = new Nemesis_LateralButton();
            var portableEntry = new Nemesis_LateralTextBoxImpl();
            using var entryFromPortable = (Nemesis_LateralTextBox)ConstructPlatformFromPreview(portableEntry);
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
                $"{e.BestDerivedOnePageInterface!.Name} | {e.BestPlatformContext!.Name} | {e.BestPortableContext!.Name}"));
            const string expected = """
                INemesis_LateralButton | Nemesis_LateralButton | Nemesis_LateralButtonImpl
                INemesis_LateralTextBox | Nemesis_LateralTextBox | Nemesis_LateralTextBoxImpl
                """;
            Assert.AreEqual(expected.ReplaceLineEndings("\n"), actual,
                "Only the explicit portable-first requests should invoke discovery.");
        }
        finally
        {
            Framework.PreviewType -= Preview;
        }

        void Preview(object? sender, PreviewTypeEventArgs e) => previews.Add(e);
    }

    [TestMethod]
    public void NativePeerKeepsThePortableNodeAcrossModelAdmission()
    {
        using var native = new Nemesis_LateralTextBox();
        var portable = (Nemesis_TextControlImpl)native.PortableContext!;
        var xop = portable.XOP.WithBoundOPID(portable.OnePageId);
        var boundId = xop.Attribute("opid");
        var model = new XElement("model");

        portable.PXOP = model;

        Assert.AreSame(xop, model.Elements().Single());
        Assert.AreSame(boundId, xop.Attribute("opid"));
        Assert.AreSame(model, native.PXOP);
        Assert.AreEqual(portable.OnePageId, native.XOP.ToOPID());
        AssertPair(portable, native);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void PlatformFirstConstructorWiresNativeAndPortableTextChangesWithoutDiscovery(bool button)
    {
        Assert.AreEqual(ApartmentState.STA, Thread.CurrentThread.GetApartmentState());
        var controlsBefore = button ? Nemesis_LateralButton.ConstructionCount : Nemesis_LateralTextBox.ConstructionCount;
        var peersBefore = button ? Nemesis_LateralButtonImpl.ConstructionCount : Nemesis_LateralTextBoxImpl.ConstructionCount;
        var previews = new List<PreviewTypeEventArgs>();
        Framework.PreviewType += Preview;
        try
        {
            using Control native = button ? new Nemesis_LateralButton() : new Nemesis_LateralTextBox();
            var platform = (IOnePagePlatformContext)native;
            Assert.IsInstanceOfType<Nemesis_TextControlImpl>(platform.PortableContext);
            var portable = (Nemesis_TextControlImpl)platform.PortableContext!;

            AssertTextChangesCrossOnceAndKeepTheirOrigin(portable, native);

            Assert.AreEqual(controlsBefore + 1,
                button ? Nemesis_LateralButton.ConstructionCount : Nemesis_LateralTextBox.ConstructionCount);
            Assert.AreEqual(peersBefore + 1,
                button ? Nemesis_LateralButtonImpl.ConstructionCount : Nemesis_LateralTextBoxImpl.ConstructionCount);
            Assert.IsEmpty(previews, "The platform constructor supplies its existing control directly to the known implementation.");
        }
        finally
        {
            Framework.PreviewType -= Preview;
        }

        void Preview(object? sender, PreviewTypeEventArgs e) => previews.Add(e);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void NativeAndPortableTextChangesCrossOnceAndKeepTheirOrigin(bool button)
    {
        Nemesis_TextControlImpl portable = button ? new Nemesis_LateralButtonImpl() : new Nemesis_LateralTextBoxImpl();
        using var native = ConstructPlatformFromPreview(portable);
        AssertTextChangesCrossOnceAndKeepTheirOrigin(portable, native);
    }

    private static void AssertTextChangesCrossOnceAndKeepTheirOrigin(Nemesis_TextControlImpl portable, Control native)
    {
        var platform = (IOnePagePlatformContext)native;
        AssertPair(portable, platform);
        var portableEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        var nativeEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        portable.PropertyChanged += (sender, e) => { if (e.PropertyName == "Text") portableEvents.Add((sender, e)); };
        platform.PropertyChanged += (sender, e) => { if (e.PropertyName == "Text") nativeEvents.Add((sender, e)); };
        var nativeTextChanges = 0;
        native.TextChanged += (_, _) => nativeTextChanges++;

        // Reaffirmation must not multiply subscriptions.
        ((IOnePagePortableContext)portable).PlatformContext = platform;
        platform.PortableContext = portable;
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
        Assert.AreSame(portableEvents[0].Args, nativeEvents[0].Args);
        Assert.AreSame(portable, portableEvents[1].Sender);
        Assert.AreSame(portable, nativeEvents[1].Sender);
        Assert.IsInstanceOfType<PortablePropertyChangedEventArgs>(portableEvents[1].Args);
        Assert.AreSame(portableEvents[1].Args, nativeEvents[1].Args);

        string actual = string.Join("\n", portableEvents.Select(e => $"portable:{e.Args.GetType().Name}:{e.Args.PropertyName}"))
            + "\n" + string.Join("\n", nativeEvents.Select(e => $"native:{e.Args.GetType().Name}:{e.Args.PropertyName}"));
        const string expected = """
            portable:PlatformPropertyChangedEventArgs:Text
            portable:PortablePropertyChangedEventArgs:Text
            native:PlatformPropertyChangedEventArgs:Text
            native:PortablePropertyChangedEventArgs:Text
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), actual);
    }

    [TestMethod]
    public void PlatformConstructorRejectsAnImplementationAlreadyPairedWithAnotherControl()
    {
        using var native = new Nemesis_LateralTextBox();
        var portable = (Nemesis_TextControlImpl)native.PortableContext!;
        portable.Text = "Before replacement";
        var xop = portable.XOP;

        Assert.ThrowsExactly<EUDContractException>(() => new Nemesis_LateralTextBox(portable));

        AssertPair(portable, native);
        Assert.AreSame(xop, native.XOP);
        Assert.AreEqual("Before replacement", native.Text);
        portable.Text = "Next portable edit";
        Assert.AreEqual("Next portable edit", native.Text);
        native.Text = "Next native edit";
        Assert.AreEqual("Next native edit", portable.Text);
    }

    [TestMethod]
    public void DisposedNativeControlStopsProjectionAndLeavesPortableStateUsable()
    {
        var portable = new Nemesis_LateralTextBoxImpl();
        using var native = (Nemesis_LateralTextBox)ConstructPlatformFromPreview(portable);
        AssertPair(portable, native);
        var nativeEvents = 0;
        native.PropertyChanged += (_, _) => nativeEvents++;
        var xop = portable.XOP;
        native.Dispose();

        portable.Text = "Portable after disposal";

        Assert.IsTrue(native.IsDisposed);
        Assert.IsFalse(native.IsHandleCreated);
        Assert.AreEqual("Portable after disposal", portable.Text);
        Assert.AreEqual(0, nativeEvents);
        Assert.AreSame(xop, portable.XOP);
    }

    [TestMethod]
    public void NativeControlRejectsForeignPortablePeerWithoutChangingEitherPair()
    {
        using var first = new Nemesis_LateralTextBox();
        using var second = new Nemesis_LateralTextBox();
        var firstPortable = (Nemesis_TextControlImpl)first.PortableContext!;
        var secondPortable = (Nemesis_TextControlImpl)second.PortableContext!;
        AssertPair(firstPortable, first);
        AssertPair(secondPortable, second);
        var firstNode = first.XOP;
        var secondNode = second.XOP;
        var events = 0;
        firstPortable.PropertyChanged += (_, _) => events++;
        secondPortable.PropertyChanged += (_, _) => events++;

        Assert.ThrowsExactly<EUDContractException>(() => ((IOnePagePlatformContext)first).PortableContext = secondPortable);

        AssertPair(firstPortable, first);
        AssertPair(secondPortable, second);
        Assert.AreSame(firstNode, first.XOP);
        Assert.AreSame(secondNode, second.XOP);
        Assert.AreEqual(0, events);
    }

    [TestMethod]
    public void NativeBindingContextAndApplicationBindingSurviveLateralTraffic()
    {
        var applicationModel = new Nemesis_ApplicationModel { Label = "Application-owned" };
        using var native = new Nemesis_LateralTextBox();
        var portable = (Nemesis_TextControlImpl)native.PortableContext!;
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

    private static Control ConstructPlatformFromPreview(Nemesis_TextControlImpl portable)
    {
        Assert.IsTrue(portable.Ready.IsCompletedSuccessfully);
        Assert.IsNull(portable.PlatformContext, "Portable construction remains headless.");
        var proposal = PreviewTypeEventArgs.Raise(null, new PreviewTypeEventArgs(portable));
        Assert.IsNotNull(proposal.BestPlatformContext);
        Assert.IsNull(portable.PlatformContext, "Preview arbitration does not construct the native control.");
        var native = Activator.CreateInstance(proposal.BestPlatformContext, new object[] { portable }) as Control;
        Assert.IsNotNull(native);
        return native;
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
        Assert.AreSame(portable, ((IOnePageMappable)platform).PortableContext);
        Assert.AreSame(platform, portable.PlatformContext);
        Assert.AreSame(platform, ((IOnePagePortableContext)portable).PlatformContext);
        Assert.AreSame(platform, ((IOnePageMappable)platform).PlatformContext);
        Assert.AreSame(portable.XOP, ((IOnePageMappable)platform).XOP);
        Assert.AreSame(portable.PXOP, ((IOnePageMappable)platform).PXOP);
        Assert.AreSame(portable.DKL, ((IOnePageMappable)platform).DKL);
        Assert.AreEqual(portable.OnePageId, ((IOnePageMappable)platform).OnePageId);
    }
}
