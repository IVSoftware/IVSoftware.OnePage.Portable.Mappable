using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System;

namespace IVSoftware.OnePage.Portable.Mappable.Events;

/// <summary>
/// Carries the proposed initial OPID through the overridable identity-initialization phase.
/// </summary>
/// <remarks>
/// A derived OnePageLateralImpl can set OnePageId here before calling its base
/// OnIdentityInitializing implementation. The base copies the proposal into the
/// component's OnePageId property; reading that property remains a field read.
///
/// The base then raises IdentityInitializing. Changes to this argument after the
/// base has copied it are not automatically reapplied. The public event is a
/// notification of that base step, not an additional identity-commit operation.
///
/// This phase runs inside the lateral base constructor. It does not establish
/// that the derived constructor body, platform peer, or model admission is complete.
/// </remarks>
public class InitializingIdentityEventArgs : EventArgs
{
    /// <summary>
    /// Starts the identity proposal with the component's current OPID.
    /// </summary>
    public InitializingIdentityEventArgs(Enum onePageId)
    {
        OnePageId = onePageId;
    }

    /// <summary>
    /// Gets or changes the proposal consumed when the base initializing hook is called.
    /// </summary>
    /// <remarks>
    /// Changing this property alone does not bind an XOP, notify the component,
    /// resolve a platform type, or change the component's already-applied identity.
    /// The enum's declaring type is part of its OnePage identity.
    /// </remarks>
    public Enum OnePageId { get; set; }
}
