namespace OverlyComplicated.Arcanum;

/// <summary>
/// An entity capable of divining which of two elements of the realm
/// precedes the other in the Great Chain of Being.
/// </summary>
public interface IEsotericComparator<T>
{
    /// <summary>
    /// Pronounces judgement: negative if <paramref name="left"/> precedes
    /// <paramref name="right"/>, positive if it follows, zero if the two
    /// are indistinguishable to the oracle.
    /// </summary>
    int Divine(T left, T right);
}
