using System.ComponentModel;
using IVSoftware.OnePage.Portable.Mappable.Common;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;

namespace IVSoftware.OnePage.Portable.Mappable.Policies;

/// <summary>
/// Declares the end-user developer contract violations enforced by OnePage.
/// </summary>
[Policy(typeof(EUDContractException))]
public enum EUDContractPolicy
{
    [Description("The framework is required to provide an instance of this component on demand.")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    OnDemandFailure,

    [Description("Illegal attempt to modify an immutable property after initialization.")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    ImmutableViolation,

    [Description("The OnePageId is missing or uninitialized")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    IdError,
}
