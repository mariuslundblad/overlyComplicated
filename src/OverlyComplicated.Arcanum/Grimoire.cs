namespace OverlyComplicated.Arcanum;

/// <summary>
/// The book any apprentice is actually handed: two spells, plainly named,
/// that quietly summon the entire apparatus behind them. Everything else
/// in this library exists so that these two methods could be this short.
/// </summary>
public static class Grimoire
{
    /// <summary>Sorts <paramref name="incantation"/> into ascending order.</summary>
    public static T[] Sort<T>(IEnumerable<T> incantation, IComparer<T>? comparer = null)
    {
        if (incantation is null) throw new ArgumentNullException(nameof(incantation));

        var materiaPrima = incantation as T[] ?? incantation.ToArray();
        var esotericComparator = ToEsotericComparator(comparer);

        return TheGreatWork.Perform(materiaPrima, esotericComparator);
    }

    /// <summary>
    /// Searches for <paramref name="querent"/> within <paramref name="sortedRealm"/>,
    /// which must already be sorted (per the same ordering as <paramref name="comparer"/>,
    /// or the default ordering if none is given). Returns its index, or -1 if absent.
    /// </summary>
    public static int Search<T>(IReadOnlyList<T> sortedRealm, T querent, IComparer<T>? comparer = null)
    {
        if (sortedRealm is null) throw new ArgumentNullException(nameof(sortedRealm));

        var realm = sortedRealm as T[] ?? sortedRealm.ToArray();
        var esotericComparator = ToEsotericComparator(comparer);

        return TheOracleOfDelphi.Consult(realm, querent, esotericComparator);
    }

    private static IEsotericComparator<T> ToEsotericComparator<T>(IComparer<T>? comparer) =>
        comparer is null
            ? ChronomanticComparatorAdapter<T>.Default
            : new ChronomanticComparatorAdapter<T>(comparer);
}
