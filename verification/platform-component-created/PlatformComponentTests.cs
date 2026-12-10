using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable;
using System.ComponentModel;

[assembly: DoNotParallelize]

namespace PlatformComponent.Checks;

/// <summary>
/// Exercises portable lifecycle delivery through real WinForms handle creation and recreation.
/// </summary>
[STATestClass]
public sealed class PlatformComponentTests
{
    /// <summary>
    /// Peer attachment precedes native readiness, and the override receives the originating control.
    /// </summary>
    [TestMethod]
    public void AttachmentDoesNotReportNativeCreation()
    {
        using var control = new LifecycleControl();
        var peer = new ObservingPeer(control);
        ((IOnePagePlatformContext)control).PortableContext = peer;

        Assert.AreEqual(0, peer.CreatedCount);
        Assert.IsFalse(control.IsHandleCreated);

        control.CreateNativeComponent();

        Assert.AreEqual(1, peer.CreatedCount);
        Assert.AreSame(control, peer.LastSender);
        Assert.IsTrue(peer.NativeWasReady);
        Assert.AreEqual(Environment.CurrentManagedThreadId, peer.CallbackThread);
    }

    /// <summary>
    /// A retained portable owner receives a fresh notification when the native handle is recreated.
    /// </summary>
    [TestMethod]
    public void HandleRecreationReportsAnotherLifetime()
    {
        using var control = new LifecycleControl();
        var peer = new ObservingPeer(control);
        ((IOnePagePlatformContext)control).PortableContext = peer;

        control.CreateNativeComponent();
        control.RecreateNativeComponent();

        Assert.AreEqual(2, peer.CreatedCount);
        Assert.IsTrue(peer.NativeWasReady);
    }

    /// <summary>
    /// Reassigning the same platform peer preserves a single lifecycle subscription.
    /// </summary>
    [TestMethod]
    public void RepeatedAttachmentDoesNotDuplicateDelivery()
    {
        using var control = new LifecycleControl();
        var peer = new ObservingPeer(control);
        ((IOnePagePortableContext)peer).PlatformContext = control;
        ((IOnePagePortableContext)peer).PlatformContext = control;

        control.CreateNativeComponent();

        Assert.AreEqual(1, peer.CreatedCount);
    }

    /// <summary>
    /// Replacing the platform peer disconnects the former source before observing its replacement.
    /// </summary>
    [TestMethod]
    public void DetachedPeerNoLongerDeliversCreation()
    {
        using var first = new LifecycleControl();
        using var second = new LifecycleControl();
        var peer = new ObservingPeer(first);
        first.CreateNativeComponent();

        ((IOnePagePortableContext)peer).PlatformContext = null;
        first.RecreateNativeComponent();
        Assert.AreEqual(1, peer.CreatedCount);

        ((IOnePagePortableContext)peer).PlatformContext = second;
        second.CreateNativeComponent();

        Assert.AreEqual(2, peer.CreatedCount);
        Assert.AreSame(second, peer.LastSender);
    }

    private sealed class ObservingPeer : OPMappableImpl
    {
        public ObservingPeer(IOnePagePlatformContext platform) : base(platform) { }

        public int CreatedCount { get; private set; }
        public object? LastSender { get; private set; }
        public bool NativeWasReady { get; private set; }
        public int CallbackThread { get; private set; }

        protected override void OnPlatformComponentCreated(object? sender, EventArgs e)
        {
            base.OnPlatformComponentCreated(sender, e);
            CreatedCount++;
            LastSender = sender;
            NativeWasReady = sender is Control { IsHandleCreated: true };
            CallbackThread = Environment.CurrentManagedThreadId;
        }
    }

    private sealed class LifecycleControl : Control, IOnePagePlatformContext
    {
        IOnePagePortableContext IOnePagePlatformContext.PortableContext { get; set; } = null!;
        public InheritedNativeBinding[] InheritedNativeBindings => [];
        public event EventHandler? PlatformComponentCreated;
        public event PropertyChangedEventHandler? PropertyChanged;

        public void CreateNativeComponent() => _ = Handle;
        public void RecreateNativeComponent() => RecreateHandle();

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            PlatformComponentCreated?.Invoke(this, e);
        }
    }
}
