namespace OverlyComplicated.Arcanum;

/// <summary>
/// Binds a mundane <see cref="IComparer{T}"/> into service as an
/// <see cref="IEsotericComparator{T}"/>, so that ordinary comparison logic
/// may participate in the Work without ever suspecting it.
/// </summary>
public sealed class ChronomanticComparatorAdapter<T> : IEsotericComparator<T>
{
    private readonly IComparer<T> _innerSanctum;

    public ChronomanticComparatorAdapter(IComparer<T>? comparer = null)
    {
        _innerSanctum = comparer ?? Comparer<T>.Default;
    }

    public int Divine(T left, T right) => _innerSanctum.Compare(left, right);

    /// <summary>
    /// The adapter summoned when no other has been provided, deferring to
    /// whatever notion of "default" order the type itself professes.
    /// </summary>
    public static ChronomanticComparatorAdapter<T> Default { get; } = new();
}
