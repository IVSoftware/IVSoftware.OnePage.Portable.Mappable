using System.ComponentModel;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;

namespace IVSoftware.OnePage.Portable.Common;

/// <summary>
/// Reports violations of low-level identity, model, and lateral contracts through Common.
/// </summary>
[Policy(typeof(InvalidOperationException))]
public enum OnePagePolicy
{
    [Description("A declared OnePage identity and its admitted parent must remain immutable.")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    IdentityMustRemainImmutable,

    [Description("A OnePage identity must carry a bound enum value.")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    IdentityMustBeBound,

    [Description("A discovered platform type must be concrete, implement the platform contract, and accept its portable peer.")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    PlatformTypeMustBeConstructible,

    [Description("OnePage model bindings must be available and preserve their canonical owners.")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    ModelBindingsMustBeAvailable,

    [Description("A complete enum configuration may be installed once without replacing the canonical root.")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    ConfigurationMustBeCompleteAndUnique,

    [Description("A lateral must expose the portable peer to which it is attached.")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    LateralsMustShareIdentity,

    [Description("An acquired OnePage lookup scope must remain the component's scope during parent admission.")]
    [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
    LookupScopeMustRemainImmutable,
}
