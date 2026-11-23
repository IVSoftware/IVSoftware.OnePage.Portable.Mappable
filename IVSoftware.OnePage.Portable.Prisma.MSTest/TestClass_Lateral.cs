using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.StdImpl;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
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
            using var sta = new STARunner(isVisible: false);
            await sta.RunAsync(localStaTest);

            // Encapsulate the local testing to be done on the STA thread.
            async Task localStaTest()
            {
                Assert.IsFalse(
                    sta.MainForm.InvokeRequired,
                    $"Expecting confirmation of UI thread context. No marshal is needed.");

                var ctrl = new OnePageControl();

                #region L o c a l F x
                void localOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
                {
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
                    // Scope
                }


                await Task.CompletedTask;
            }
        }

        interface IOnePageControl : IOnePageMappable
        {
            nint Handle { get; }
        }

        class OnePageControl
            : Control
            , IOnePageControl
            , IOnePagePlatformContext
        {
            public OnePageControl()
            {
                PortableContext = new(this);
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

            IOnePagePortableContext IOnePageMappable.PortableContext => PortableContext;

            IOnePagePortableContext? IOnePagePlatformContext.PortableContext => PortableContext;

            IOnePagePlatformContext? IOnePageMappable.PlatformContext => this;

            OnePageControlImpl PortableContext { get; }

            IOnePagePortableContext? IOnePageLateral.PortableContext 
            { 
                get => PortableContext;

                [Careful("Explicit call only")]
                set => ((IOnePageLateral)PortableContext).PortableContext = value; 
            }

            IOnePagePlatformContext? IOnePageLateral.PlatformContext
            { 
                get => this;

                [Careful("Explicit call only")]
                set => ((IOnePageLateral)PortableContext).PlatformContext = value;
            }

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
            public event PropertyChangedEventHandler? PropertyChanged;
        }

        class OnePageControlImpl : OnePageMappableImpl
        {
            public OnePageControlImpl(IOnePagePlatformContext platformContext)
            {
            }

            nint Handle => PlatformContext?.Handle ?? nint.Zero;

            public new IOnePageControl? PlatformContext
            {
                get => (IOnePageControl?)base.PlatformContext;
                private set
                {
                    if (!ReferenceEquals(base.PlatformContext, value))
                    {
                        throw new NotImplementedException("ToDo");
                        OnPropertyChanged();
                    }
                }
            }
        }
    }
}
