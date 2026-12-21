using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using System;
using System.Reflection;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Enums
{
    [NotFlags, AgentSkill("Stating this explicitly can catch misuse of HasFlags().")]
    public enum CanUpgradeOPIDResult
    {
        /// <summary>
        /// The node has no mappables and no OPID. This is a routine condition.
        /// </summary>
        [OnePageBoolean(false)]
        MappableNotFound,

        /// <summary>
        /// The node has one or more mappables but no OPID can be resolved.
        /// </summary>
        [OnePageBoolean(false)]
        MappableMissingOPID,

        /// <summary>
        /// Multiple distinct non-auto OPIDs prevent unambiguous resolution.
        /// </summary>
        [OnePageBoolean(false)]
        ConflictingDeclarations,

        /// <summary>
        /// The node already has the best available OPID and any supplied lookup is current.
        /// </summary>
        [OnePageBoolean(false)]
        AlreadyCurrent,

        /// <summary>
        /// A better OPID is available for assignment to the node.
        /// </summary>
        [OnePageBoolean(true)]
        UpgradeAvailable,

        /// <summary>
        /// The node has the correct OPID but is absent from the supplied lookup.
        /// </summary>
        [OnePageBoolean(true)]
        LookupEntryMissing,

        /// <summary>
        /// The node has the correct OPID but the supplied lookup associates it with a different OPID.
        /// </summary>
        [OnePageBoolean(true)]
        LookupEntryStale,
    }

    public enum UpgradeContextResult
    {
        MappableContextNotFound,

        PlatformContextNotFound,

        UpgradedToPlatformContext,

        PlatformContextAlreadyFound,
    }
}
