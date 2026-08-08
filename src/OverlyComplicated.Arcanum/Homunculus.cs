namespace OverlyComplicated.Arcanum;

/// <summary>
/// A tiny artificial being that knows nothing of the vessel it inhabits,
/// only its own coordinates within it: where it begins, and how far its
/// influence extends. Stands in for the humble array segment.
/// </summary>
public readonly struct Homunculus
{
    public int Offset { get; }
    public int Length { get; }

    public Homunculus(int offset, int length)
    {
        if (offset < 0) throw new ArgumentOutOfRangeException(nameof(offset));
        if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));

        Offset = offset;
        Length = length;
    }

    /// <summary>
    /// The rite of Calcination: splits one homunculus into two lesser
    /// homunculi, together spanning exactly the same territory as before.
    /// </summary>
    public (Homunculus Left, Homunculus Right) Bisect()
    {
        var leftLength = Length / 2;
        var rightLength = Length - leftLength;

        return (
            new Homunculus(Offset, leftLength),
            new Homunculus(Offset + leftLength, rightLength));
    }
}
