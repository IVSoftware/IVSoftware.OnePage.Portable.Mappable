using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Interface.Mappable.Policies;
using IVSoftware.OnePage.Portable.Mappable.Collections;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using IVSoftware.Portable;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using StdOnePageXAttributeName = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageXAttributeName;
using StdOnePageXElementName = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageXElementName;
using XBoundExtensions = IVSoftware.Portable.Xml.Linq.XBoundObject.Extensions;

namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class PortableFrameworkExtensions
{
    /// <summary>
    /// Merges lookup entries through the destination's existing replacement policy.
    /// </summary>
    public static void MergeInto(this DualKeyLookup srce, DualKeyLookup dest)
        => MergeLookup(srce, dest);

    /// <summary>
    /// Adopts the canonical destination while preserving OnePage identity and live bindings.
    /// </summary>
    /// <remarks>
    /// - Adopts the source name if the destination name is a placeholder.
    /// - Non-auto OPIDs prevail; unequal non-auto OPIDs trigger a policy violation.
    /// - Unique attributes and all child nodes move with their original bound objects.
    /// - Attribute collisions reject in DEBUG; in release, the destination is authoritative.
    /// - Namespaces are unsupported by design; OnePage names are unqualified.
    /// - Returns the destination on success, or the source when a rejection is handled.
    /// - Checks known conflicts before transfer; event-subscriber failures are not rolled back.
    /// </remarks>
    public static XElement MergeTo(this XElement? srce, XElement dest)
    {
        if (dest is null) throw new ArgumentNullException(nameof(dest));
        if (srce is null || ReferenceEquals(srce, dest)) return dest;

        // Moving the source's children into its own descendant would form a cycle.
        if (dest.Ancestors().Any(_ => ReferenceEquals(_, srce)))
        {
            srce.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
            return srce;
        }

        var attributes = srce.Attributes().ToArray();
        var nodes = srce.Nodes().ToArray();
        var sourceId = srce.ToOPID(out var sourceIdAttribute);
        var destinationId = dest.ToOPID();
        if (sourceId is not null && destinationId is not null &&
            !sourceId.IsAuto() && !destinationId.IsAuto() &&
            !Equals(sourceId, destinationId))
        {
            srce.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
            return srce;
        }

        // A declared ID wins over an auto ID. When both are auto, the destination wins.
        var adoptSourceId = sourceId is not null &&
            (destinationId is null || (destinationId.IsAuto() && !sourceId.IsAuto()));
        var offlineAttribute = srce.Attribute(nameof(StdOnePageXAttributeName.opdkl));
        var offlineLookup = (offlineAttribute as XBoundAttribute)?.Tag as OfflineDualKeyLookup;
        var receivingLookup = offlineLookup is null
            ? null
            : dest.AncestorOfType<DualKeyLookup>(includeSelf: true);

        // Preflight every ordinary collision before renaming or moving anything.
        foreach (var attribute in attributes)
        {
            if (attribute.Name.LocalName == nameof(StdOnePageXAttributeName.opid) ||
                attribute.Name.LocalName == nameof(StdOnePageXAttributeName.opdkl))
            {
                continue;
            }
#if DEBUG
            if (dest.Attribute(attribute.Name) is not null)
            {
                // Such collisions ARE NOT expected! Release retains the destination value.
                srce.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                return srce;
            }
#endif
        }

        if (offlineLookup is not null)
        {
            // The old offline dictionary is only a bridge until the XOP joins its owner.
            // A name collision without a usable lookup cannot accept that bridge.
            if (receivingLookup is null && dest.Attribute(offlineAttribute!.Name) is not null)
            {
                srce.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                return srce;
            }
            if (receivingLookup is null && offlineLookup[srce] is { } rootId)
            {
                // Only the private bridge needs rebasing before transfer. Honor its veto.
                offlineLookup[rootId] = dest;
                if (!ReferenceEquals(offlineLookup[rootId], dest)) return srce;
            }
        }

        if (dest.Name.LocalName == nameof(StdOnePageXElementName.tbd))
        {
            dest.Name = srce.Name;
        }
        if (adoptSourceId)
        {
            dest.Attribute(nameof(StdOnePageXAttributeName.opid))?.Remove();
            sourceIdAttribute!.Remove();
            dest.Add(sourceIdAttribute);
        }

        foreach (var attribute in attributes)
        {
            switch (attribute.Name.LocalName)
            {
                case nameof(StdOnePageXAttributeName.opid):
                    continue;
                case nameof(StdOnePageXAttributeName.opdkl):
                    if (offlineLookup is not null && receivingLookup is null)
                    {
                        attribute.Remove();
                        dest.Add(attribute);
                    }
                    continue;
            }
            if (dest.Attribute(attribute.Name) is null)
            {
                // Add clones still-parented attributes as plain XAttribute, losing Tag.
                attribute.Remove();
                dest.Add(attribute);
            }
        }

        // Reparent the actual nodes, preserving descendant bindings and subscriptions.
        foreach (var node in nodes)
        {
            node.Remove();
            dest.Add(node);
        }

        if (offlineLookup is not null && receivingLookup is not null)
        {
            // The owner sees the completed candidate, including its original bound tags.
            // A per-entry veto keeps the owner's selected mapping; it does not reject XML adoption.
            MergeLookup(offlineLookup, receivingLookup, srce, dest);
            offlineAttribute!.Remove();
        }

        // The source node is now defunct. The destination is canonical going forward.
        if (srce.Parent is not null) srce.Remove();
        return dest;
    }

    private static void MergeLookup(
        DualKeyLookup srce,
        DualKeyLookup dest,
        XElement? retired = null,
        XElement? canonical = null)
    {
        // Snapshot first: source and destination can be the same offline dictionary.
        var entries = srce.EnumKeys
            .Select(key => new KeyValuePair<Enum, XElement>(key, srce[key]))
            .ToArray();
        foreach (var entry in entries)
        {
            var value = retired is not null && ReferenceEquals(entry.Value, retired)
                ? canonical!
                : entry.Value;
            if (ReferenceEquals(dest[entry.Key], value)) continue;

            // Retain source precedence, subject to the lookup owner's existing veto.
            dest[entry.Key] = value;
        }
    }

    [Agent(AgentGuidance.ExplicitlyNotApproved)]
    public static CanUpgradeOPIDResult CanUpgradeOPID(this XElement xop, out Enum? bestOpid, IOnePageDualKeyLookup? dkl)
    {
        var currentOPID = bestOpid = xop.ToOPID();
        if (currentOPID is null)
        {   /* G T K */
        }

        var mappables = xop
            .Attributes()
            .OfType<XBoundAttribute>()
            .Select(attribute => attribute.Tag)
            .OfType<IOnePageMappable>()
            .ToList();

        var candidates = mappables
            .Select(opm => opm.OnePageId)
            .OfType<Enum>()
            .ToList();

        if (currentOPID is not null)
        {
            candidates.Insert(0, currentOPID);
        }

        if (candidates.Count == 0)
        {
            bestOpid = null;
            return mappables.Count == 0
                ? CanUpgradeOPIDResult.MappableNotFound
                : CanUpgradeOPIDResult.MappableMissingOPID;
        }

        var declared = candidates
            .Where(opid => !opid.IsAuto())
            .Distinct()
            .Take(2)
            .ToArray();

        if (declared.Length > 1)
        {
            xop.ThrowSoft<InvalidOperationException>(
                "Multiple distinct non-auto OnePage IDs.");
            bestOpid = null;
            return CanUpgradeOPIDResult.ConflictingDeclarations;
        }

        bestOpid = declared.FirstOrDefault()
            ?? currentOPID
            ?? candidates.First();

        if (!Equals(currentOPID, bestOpid))
        {
            return CanUpgradeOPIDResult.UpgradeAvailable;
        }

        if (dkl is not null)
        {
            if (!dkl.TryGetValue(xop, out var opid))
            {
                return IgnoresDualKeyLookup(bestOpid)
                    ? CanUpgradeOPIDResult.AlreadyCurrent
                    : CanUpgradeOPIDResult.LookupEntryMissing;
            }

            if (!Equals(opid, bestOpid))
            {
                return CanUpgradeOPIDResult.LookupEntryStale;
            }
        }

        return CanUpgradeOPIDResult.AlreadyCurrent;
    }


    internal static bool IgnoresDualKeyLookup(Enum opid)
        => opid.GetType().IsDefined(typeof(DualKeyLookupIgnoreAttribute), inherit: false);

    [Agent(AgentGuidance.ExplicitlyNotApproved)]
    public static void ExecuteUpgradeOPID(this XElement xop, Enum opidBest, IOnePageDualKeyLookup? dkl)
    {
        if (opidBest is null)
        {
#if DEBUG
            dkl?.ThrowHard<NotSupportedException>("An OPID upgrade requires a winning identity.");
#endif
            return;
        }

        bool declared = !opidBest.IsAuto();
        if (xop.ToOPID() is null || declared)
        {
            // An automatic ID can initialize a node. Only a declaration can replace it.
            xop
                .WithBoundOPID(opidBest)
                .SortAttributes<StdOnePageXAttributeName>();
        }

        if (declared && Equals(xop.ToOPID(), opidBest))
        {
            // A setter can reorder attributes and raise notifications. Snapshot the
            // participants, then check each live identity before assigning it.
            var participants = xop.Attributes()
                .OfType<XBoundAttribute>()
                .Select(attribute => attribute.Tag)
                .OfType<IOnePageMappable>()
                .ToArray();

            foreach (var participant in participants)
            {
                if (participant.OnePageId.IsAuto())
                {
                    participant.OnePageId = opidBest;
                }
            }
        }

        if (dkl is not null)
        {
            // An ignored winner still owns the XOP. The lookup skips ignored writes,
            // so explicitly withdraw the provisional mapping for this node after distribution.
            if (IgnoresDualKeyLookup(opidBest))
            {
                if (Equals(xop.ToOPID(), opidBest) &&
                    dkl.TryGetValue(xop, out var previous) && previous.IsAuto())
                {
                    dkl.Remove(xop);
                }
                return;
            }

            // Replace through the existing key so the lookup can retire the old pair.
            if (dkl.TryGetValue(xop, out _) && !dkl.TryGetValue(opidBest, out _))
            {
                dkl[xop] = opidBest;
            }
            else
            {
                dkl[opidBest] = xop;
            }
        }
    }

    public static void SortAttributes<T>(this XElement @this, bool suspendChanges = true) where T : Enum
    {
        if (suspendChanges)
        {
            using (Framework.ModelChangeAuthorityHost.RequestAuthority(ModelChangeAuthority.SortAttributes))
            {
                if ((Framework.ModelChangeAuthorityHost.Authority == ModelChangeAuthority.SortAttributes))
                {
                    XBoundExtensions.SortAttributes<T>(@this);
                }
                else
                {   /* G T K */
                }
            }
        }
        else
        {
            XBoundExtensions.SortAttributes<T>(@this);
        }
    }

    public static XElement WithSortAttributes<T>(this XElement @this, bool suspendChanges = true) where T : Enum
    {
        @this.SortAttributes<T>();
        return @this;
    }

    public static void StartOrRestartDLKAuditWDT(this DualKeyLookup? _)
    {
        if (_ is DualKeyLookup)
        {
            WDTDKLAudit.StartOrRestart();
        }
    }


    private static WatchdogTimer WDTDKLAudit
    {
        get
        {
            if (_wdtDKLAudit is null)
            {
                _wdtDKLAudit = new WatchdogTimer();

                // VAR LIST OF KVP
                _wdtDKLAudit.RanToCompletion += (sender, e) =>
                {
                    foreach (var xdeck in Framework.Model.Descendants(nameof(StdOnePageXElementName.deck)))
                    {
                        typeof(Framework).ThrowSoft<NotImplementedException>("Audit is pending.");
                    }
                    // FOR EACH DECK IN MODEL
                    //   FOR EACH XOP.Has<ENUM>() or otherwise detects OPID ADD to LIST of KVP
                    // Run reconciler with the DLK collection
                    // Add or remove 
                };
            }
            return _wdtDKLAudit;
        }
    }
    private static WatchdogTimer? _wdtDKLAudit = null;
}
