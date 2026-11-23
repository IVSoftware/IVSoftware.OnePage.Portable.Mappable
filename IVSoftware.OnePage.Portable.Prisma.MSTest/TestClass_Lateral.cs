using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.StdImpl;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.WinOS.MSTest.Extensions;
using IVSoftware.WinOS.MSTest.Extensions.STA;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.MSTest
{
    [TestClass]
    public sealed class TestClass_Lateral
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
                    { } // <- FIRST TIME ONLY: Adjust the message.
                    actual.ToClipboardAssert("Expecting INPC.");
                    { }
                    expected = @" 
";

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
            public LocalOPControl()
            {
                PortableContext = new LocalOPControlImpl(this);
            }
            protected override void OnHandleCreated(EventArgs e)
            {
                base.OnHandleCreated(e);
                OnPropertyChanged(nameof(Handle));
            }

            public Enum OnePageId => ((IOnePageMappable)PortableContext).OnePageId;

            public XElement XOP => ((IOnePageMappable)PortableContext).XOP;

            public XElement PXOP => ((IOnePageMappable)PortableContext).PXOP;

            public DualKeyLookup? DKL => ((IOnePageMappable)PortableContext).DKL;

            IOnePagePlatformContext? IOnePageMappable.PlatformContext => this;

            public ILocalOPControl PortableContext { get; }

            IOnePagePortableContext? IOnePageLateral.PortableContext 
            { 
                get => (IOnePagePortableContext)PortableContext;

                [Careful("Explicit call only")]
                set => ((IOnePageLateral)PortableContext).PortableContext = value; 
            }

            IOnePagePlatformContext? IOnePageLateral.PlatformContext
            { 
                get => this;

                [Careful("Explicit call only")]
                set => ((IOnePageLateral)PortableContext).PlatformContext = value;
            }

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public string Message { get => PortableContext.Message; set => PortableContext.Message = value; }

            IOnePagePortableContext IOnePageMappable.PortableContext => PortableContext.PortableContext;

            IOnePagePortableContext IOnePagePlatformContext.PortableContext => (IOnePagePortableContext)PortableContext;

            protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
                OnPropertyChanged(this, new PlatformPropertyChangedEventArgs(this, propertyName));

            protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs eUnk)
            {
                switch (eUnk)
                {
                    case PortablePropertyChangedEventArgs:
                        break;
                    case PlatformPropertyChangedEventArgs e:
                        PropertyChanged?.Invoke(sender, e);
                        break;
                    default:
                        PropertyChanged?.Invoke(sender, new PlatformPropertyChangedEventArgs(this, eUnk));
                        break;
                }
            }

            [Careful("Explicit call only.")]
            void IOnePagePlatformContext.OnPortablePropertyChanged(object? sender, PortablePropertyChangedEventArgs e)
            {
                OnPropertyChanged(sender, e);
            }

            public event PropertyChangedEventHandler? PropertyChanged;
        }

        class LocalOPControlImpl 
            : OnePageMappableImpl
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
