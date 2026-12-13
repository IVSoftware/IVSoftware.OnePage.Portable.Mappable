using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.WinOS.MSTest.Extensions;
using IVSoftware.WinOS.MSTest.Extensions.STA;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.MSTest
{
    [TestClass, Agent(AgentGuidance.ExplicitlyNotApproved)]
    public sealed class TestClass_STA
    {
        [TestMethod]
        public async Task Test_PlatformForward()
        {
            string actual, expected;
            List<string> builder = new();

            using var sta = new STARunner(isVisible: false);
            await sta.RunAsync(localStaTest);

            // Encapsulate the local testing to be done on the STA thread.
            async Task localStaTest()
            {
                Assert.IsFalse(
                    sta.MainForm.InvokeRequired,
                    $"Expecting confirmation of UI thread context. No marshal is needed.");

                var ctrl = new LocalOPControl();

                #region L o c a l F x
                void localOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
                {
                    builder.Add($"{sender?.GetType().Name } {e.GetType().Name} {e.PropertyName}");
                }
                #endregion L o c a l F x
                using (ctrl.WithOnDispose(
                    onInit: (sender, e) =>
                    {
                        ctrl.PropertyChanged += localOnPropertyChanged;
                    },
                    onDispose: (sender, e) =>
                    {
                        ctrl.PropertyChanged -= localOnPropertyChanged;
                    }))
                {
                    _ = ctrl.Handle;
                    actual = string.Join(Environment.NewLine, builder); builder.Clear();
                    actual.ToClipboard();
                    { }
                    expected = @" 
LocalOPControl PlatformPropertyChangedEventArgs Handle";

                    Assert.AreEqual(
                        expected.NormalizeResult(),
                        actual.NormalizeResult(),
                        "Expecting INPC."
                    );

                    Assert.AreEqual(
                        ctrl.Handle, 
                        ctrl.PortableContext.Handle,
                        "Expecting native handle and portable redirect to match.");
                    { }

                    ctrl.Message = "Hello";

                    actual = string.Join(Environment.NewLine, builder); builder.Clear();
                    actual.ToClipboardExpected();
                    { }
                    expected = @" 
LocalOPControlImpl PortablePropertyChangedEventArgs Message";

                    Assert.AreEqual(
                        expected.NormalizeResult(),
                        actual.NormalizeResult(),
                        "Expecting INPC."
                    );
                }

                await Task.CompletedTask;
            }
        }

        interface ILocalOPControl : IOnePageMappable
        {
            /// <summary>
            /// Property served by platform.
            /// </summary>
            nint Handle { get; }

            /// <summary>
            /// Property served by portable
            /// </summary>
            string Message { get; set; }
        }

        class LocalOPControl
            : Control
            , ILocalOPControl
            , IOnePagePlatformContext
        {
            public LocalOPControl() : this(null) { }

            public LocalOPControl(IOnePagePortableContext? iunk)
            {
                if (iunk is null)
                {
                    PortableContext = new LocalOPControlImpl(this);
                }
                else if (iunk is ILocalOPControl impl)
                {
                    PortableContext = impl;
                }
                else
                {
                    // Handling this Throw would suppress the exception.
                    this.ThrowHard<InvalidCastException>(
                        $"The supplied portable context must implement {nameof(ILocalOPControl)}.");
                    // We warned you.
                    return;
                }

                InitializeComponent();
                PortableContext.PropertyChanged += OnPortablePropertyChanged;
            }

            private void OnPortablePropertyChanged(object? sender, PropertyChangedEventArgs e)
            {
                if (ReferenceEquals(sender, PortableContext))
                    OnPropertyChanged(sender, new PortablePropertyChangedEventArgs(sender, e));
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing && PortableContext is not null)
                    PortableContext.PropertyChanged -= OnPortablePropertyChanged;
                base.Dispose(disposing);
            }

            /// <summary>
            /// Placeholder
            /// </summary>
            private void InitializeComponent()
            {
            }

            protected override void OnHandleCreated(EventArgs e)
            {
                base.OnHandleCreated(e);
                OnPropertyChanged(nameof(Handle));
                PlatformComponentCreated?.Invoke(this, e);
            }

            [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Enum OnePageId
            {
                get => ((IOnePageMappable)PortableContext).OnePageId;
                set => ((IOnePageMappable)PortableContext).OnePageId = value;
            }

            public XElement XOP => ((IOnePageMappable)PortableContext).XOP;

            public IVSoftware.Portable.Xml.Linq.XBoundAttribute XBA => PortableContext.XBA;

            public Type? DerivedOnePageInterface => PortableContext.DerivedOnePageInterface;

            [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public XElement PXOP
            {
                get => ((IOnePageMappable)PortableContext).PXOP;
                set => ((IOnePageMappable)PortableContext).PXOP = value;
            }

            public IOnePageDualKeyLookup? DKL => ((IOnePageMappable)PortableContext).DKL;

            IOnePagePlatformContext? IOnePageMappable.PlatformContext => this;

            public ILocalOPControl PortableContext { get; private set; }

            IOnePagePortableContext? IOnePagePlatformContext.PortableContext
            { 
                get => PortableContext as IOnePagePortableContext;

                [Careful("Explicit call only")]
                set
                {
                    if (value is ILocalOPControl impl)
                    {
                        PortableContext = impl;
                    }
                    else
                    {
                        this.ThrowHard<InvalidCastException>(
                            $"The supplied portable context must implement {nameof(ILocalOPControl)}.");
                    }
                }
            }

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string Message { get => PortableContext.Message; set => PortableContext.Message = value; }

            IOnePagePortableContext IOnePageMappable.PortableContext => PortableContext.PortableContext;

            protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
                OnPropertyChanged(this, new PropertyChangedEventArgs(propertyName));

            protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs eUnk)
            {
                switch (eUnk)
                {
                    case PortablePropertyChangedEventArgs e:
                        PropertyChanged?.Invoke(sender, e);
                        break;
                    case PlatformPropertyChangedEventArgs:
                        break;
                    default:
                        PropertyChanged?.Invoke(sender, new PlatformPropertyChangedEventArgs(this, eUnk));
                        break;
                }
            }

            public event PropertyChangedEventHandler? PropertyChanged;

            public event EventHandler? PlatformComponentCreated;
        }

        class LocalOPControlImpl 
            : OPMappableImpl
            , ILocalOPControl
        {
            public LocalOPControlImpl(IOnePagePlatformContext platformContext)
                : base(platformContext) { }

            public new ILocalOPControl? PlatformContext =>
                (ILocalOPControl?)base.PlatformContext;

            public nint Handle => PlatformContext?.Handle ?? nint.Zero;

            public string Message
            {
                get => _message;
                set
                {
                    if (!Equals(_message, value))
                    {
                        _message = value;
                        OnPropertyChanged();
                    }
                }
            }
            string _message = string.Empty;
        }
    }
}
