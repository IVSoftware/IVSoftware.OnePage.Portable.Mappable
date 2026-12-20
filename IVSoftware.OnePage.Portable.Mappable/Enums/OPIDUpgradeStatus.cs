using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using System;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Enums
{
    [NotFlags]
    public enum CanUpgradeOPIDResult
    {
        [OnePageBoolean(false)]
        MappableNotFound,

        [OnePageBoolean(false)]
        ConflictingDeclarations,

        [OnePageBoolean(false)]
        AlreadyCurrent,

        [OnePageBoolean(true)]
        UpgradeAvailable,

        [OnePageBoolean(true)]
        LookupEntryMissing,

        [OnePageBoolean(true)]
        LookupEntryStale,
    }
}
