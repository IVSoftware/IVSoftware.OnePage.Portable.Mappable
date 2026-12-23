using IVSoftware.Portable.Disposable;

namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class PortableFrameworkExtensions
{
    /// <summary>
    /// Starts a nonparallel test scope for deterministic GUIDs, timestamps and OnePage IDs.
    /// </summary>
    /// <remarks>
    /// Use using var te = this.OnePageTestableEpoch() in a nonparallel test.
    /// Keep the typed handle so te.ResetEpoch() resets all three sequences.
    /// </remarks>
    public static OnePageTestableEpoch OnePageTestableEpoch(this object? owner) => new(owner);
}

/// <summary>
/// Coordinates OnePage identity allocation with the disposable test epoch.
/// </summary>
public sealed class OnePageTestableEpoch : IDisposable
{
    private enum Scope { Test }

    private sealed class Provider : AuthorityEpochProvider<Scope>
    {
        internal uint Next = Framework.AutoIncrementSeed;

        protected override void OnBeginUsing(BeginUsingEventArgs e)
        {
            base.OnBeginUsing(e);
            _active = this;
        }

        protected override void OnFinalDispose(FinalDisposeEventArgs e)
        {
            _active = null;
            base.OnFinalDispose(e);
        }
    }

    private static Provider? _active;
    private readonly Provider _provider = new();
    private readonly IDisposable _epoch;
    private IDisposable? _authority;

    internal OnePageTestableEpoch(object? owner)
    {
        // The upstream epoch owns the single-active-session guard.
        _epoch = owner.TestableEpoch();
        try
        {
            _authority = _provider.RequestAuthority(Scope.Test);
        }
        catch
        {
            _epoch.Dispose();
            throw;
        }
    }

    internal static uint? NextId() => _active is { } provider ? provider.Next++ : null;

    /// <summary>
    /// Restarts all three sequences while leaving the current model intact.
    /// </summary>
    /// <remarks>
    /// Retire the preceding fixture before reusing IDs in the same model.
    /// </remarks>
    public void ResetEpoch()
    {
        if (_authority is null) throw new ObjectDisposedException(nameof(OnePageTestableEpoch));
        _epoch.ResetEpoch();
        _provider.Next = Framework.AutoIncrementSeed;
    }

    /// <summary>
    /// Resumes the ordinary OnePage sequence where it left off.
    /// </summary>
    public void Dispose()
    {
        if (_authority is not { } authority) return;
        _authority = null;
        try
        {
            authority.Dispose();
        }
        finally
        {
            _epoch.Dispose();
        }
    }
}
