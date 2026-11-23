using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.StdImpl;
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

        class OnePageControl
            : Control
            , IOnePageMappable
        {
            public OnePageControl()
            {
                OPImpl = new();
            }

            public Enum OnePageId => ((IOnePageMappable)OPImpl).OnePageId;

            public XElement XOP => ((IOnePageMappable)OPImpl).XOP;

            public XElement PXOP => ((IOnePageMappable)OPImpl).PXOP;

            public DualKeyLookup? DKL => ((IOnePageMappable)OPImpl).DKL;

            OnePageControlImpl OPImpl { get; }


            protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
                OnPropertyChanged(new PlatformPropertyChangedEventArgs(this, propertyName));

            protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
            {
                PropertyChanged?.Invoke(this, e);
            }
            public event PropertyChangedEventHandler? PropertyChanged;
        }

        class OnePageControlImpl : OnePageMappableImpl
        {

        }
    }
}
