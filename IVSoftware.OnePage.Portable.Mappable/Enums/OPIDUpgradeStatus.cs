using System;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;

namespace IVSoftware.OnePage.Portable.Mappable.Enums
{
    [Flags]
    [OnePageBooleanFlags(OnePageBooleanPolicy.AnyTrueIsTrue)]
    public enum CanUpgradeOPIDFlag
    {
        [OnePageBoolean(false)]
        MappableNotFound = 1,

        [OnePageBoolean(true)]
        UpgradeAvailable = 2,
    }
}
