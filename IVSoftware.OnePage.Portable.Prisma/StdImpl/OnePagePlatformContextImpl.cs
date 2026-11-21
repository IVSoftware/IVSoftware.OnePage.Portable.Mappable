using IVSoftware.OnePage.Portable.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.StdImpl
{
    public class OnePagePlatformContextImpl : OnePageLateralImpl, IOnePagePlatformContext
    {

        void IOnePagePlatformContext.RaisePortablePropertyChanged(PlatformPropertyChangedEventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
