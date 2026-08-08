namespace OverlyComplicated.Arcanum;

/// <summary>
/// The states through which a consultation with the Oracle may pass.
/// The Oracle does not loop; it transitions.
/// </summary>
internal enum ArcaneState
{
    /// <summary>The question is posed anew, against whatever remains of the search space.</summary>
    Invocation,

    /// <summary>The remaining space is cleaved in two at its heart.</summary>
    Bisection,

    /// <summary>The truth lies further up the realm than the heart.</summary>
    Ascension,

    /// <summary>The truth lies further down the realm than the heart.</summary>
    Descension,

    /// <summary>The heart itself was the truth.</summary>
    Revelation,

    /// <summary>There is nowhere left to look; the question has no answer.</summary>
    Abyss,
}

/// <summary>
/// A most indirect way of asking "is this value in this sorted array, and
/// if so, where". The Oracle requires the realm to already be ordered
/// before it will deign to answer.
/// </summary>
public static class TheOracleOfDelphi
{
    /// <summary>
    /// Consults the Oracle regarding <paramref name="querent"/>'s place
    /// within <paramref name="sortedRealm"/>. Returns the index at which
    /// the querent was found, or -1 if the Oracle found only silence.
    /// </summary>
    public static int Consult<T>(T[] sortedRealm, T querent, IEsotericComparator<T>? comparator = null)
    {
        if (sortedRealm is null) throw new ArgumentNullException(nameof(sortedRealm));

        comparator ??= ChronomanticComparatorAdapter<T>.Default;

        var malkuth = 0;
        var keter = sortedRealm.Length - 1;
        var tiferet = -1;
        var state = ArcaneState.Invocation;

        while (state is not (ArcaneState.Revelation or ArcaneState.Abyss))
        {
            switch (state)
            {
                case ArcaneState.Invocation:
                    state = malkuth > keter ? ArcaneState.Abyss : ArcaneState.Bisection;
                    break;

                case ArcaneState.Bisection:
                    tiferet = malkuth + (keter - malkuth) / 2;
                    var verdict = comparator.Divine(sortedRealm[tiferet], querent);
                    state = verdict switch
                    {
                        0 => ArcaneState.Revelation,
                        < 0 => ArcaneState.Ascension,
                        _ => ArcaneState.Descension,
                    };
                    break;

                case ArcaneState.Ascension:
                    malkuth = tiferet + 1;
                    state = ArcaneState.Invocation;
                    break;

                case ArcaneState.Descension:
                    keter = tiferet - 1;
                    state = ArcaneState.Invocation;
                    break;

                default:
                    throw new InvalidOperationException($"The Oracle has entered an unrecognised state: {state}");
            }
        }

        return state == ArcaneState.Revelation ? tiferet : -1;
    }
}
