namespace OverlyComplicated.Arcanum;

/// <summary>
/// Magnum Opus: the transmutation of a disordered multitude into an
/// ordered one. What alchemists call the Work, mathematicians call a
/// sorting algorithm, and everyone else calls "way too much for this".
/// </summary>
public static class TheGreatWork
{
    /// <summary>
    /// Performs the Work upon <paramref name="materiaPrima"/>, yielding a
    /// new vessel holding the same elements in ascending communion. The
    /// original vessel is left untouched, as befits raw material.
    /// </summary>
    public static T[] Perform<T>(T[] materiaPrima, IEsotericComparator<T>? comparator = null)
    {
        if (materiaPrima is null) throw new ArgumentNullException(nameof(materiaPrima));

        comparator ??= ChronomanticComparatorAdapter<T>.Default;

        var vessel = (T[])materiaPrima.Clone();
        var wholeRealm = new Homunculus(0, vessel.Length);

        var transmute = Ouroboros.Fix<Homunculus, Unit>(self => scope =>
        {
            if (scope.Length <= 1)
            {
                return Unit.Value;
            }

            var (leftHalf, rightHalf) = scope.Bisect();

            self(leftHalf);
            self(rightHalf);

            Coagulate(vessel, leftHalf, rightHalf, comparator);

            return Unit.Value;
        });

        transmute(wholeRealm);

        return vessel;
    }

    /// <summary>
    /// The rite of Coagulation: two homunculi, each already harmonized
    /// within itself, are fused back into a single harmonized whole.
    /// </summary>
    private static void Coagulate<T>(
        T[] vessel,
        Homunculus leftHalf,
        Homunculus rightHalf,
        IEsotericComparator<T> comparator)
    {
        var confluence = new T[leftHalf.Length + rightHalf.Length];

        var leftCursor = leftHalf.Offset;
        var rightCursor = rightHalf.Offset;
        var leftBoundary = leftHalf.Offset + leftHalf.Length;
        var rightBoundary = rightHalf.Offset + rightHalf.Length;
        var writeCursor = 0;

        while (leftCursor < leftBoundary && rightCursor < rightBoundary)
        {
            confluence[writeCursor++] = comparator.Divine(vessel[leftCursor], vessel[rightCursor]) <= 0
                ? vessel[leftCursor++]
                : vessel[rightCursor++];
        }

        while (leftCursor < leftBoundary)
        {
            confluence[writeCursor++] = vessel[leftCursor++];
        }

        while (rightCursor < rightBoundary)
        {
            confluence[writeCursor++] = vessel[rightCursor++];
        }

        Array.Copy(confluence, 0, vessel, leftHalf.Offset, confluence.Length);
    }
}
