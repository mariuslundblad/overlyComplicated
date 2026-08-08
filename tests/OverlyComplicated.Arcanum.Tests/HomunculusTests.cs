using OverlyComplicated.Arcanum;
using Xunit;

namespace OverlyComplicated.Arcanum.Tests;

public class HomunculusTests
{
    [Theory]
    [InlineData(0, 0, 0, 0, 0, 0)]
    [InlineData(0, 1, 0, 0, 0, 1)]
    [InlineData(0, 4, 0, 2, 2, 2)]
    [InlineData(3, 5, 3, 2, 5, 3)]
    [InlineData(10, 7, 10, 3, 13, 4)]
    public void Bisect_SplitsSegmentIntoTwoAdjacentHalves(
        int offset, int length,
        int expectedLeftOffset, int expectedLeftLength,
        int expectedRightOffset, int expectedRightLength)
    {
        var homunculus = new Homunculus(offset, length);

        var (left, right) = homunculus.Bisect();

        Assert.Equal(expectedLeftOffset, left.Offset);
        Assert.Equal(expectedLeftLength, left.Length);
        Assert.Equal(expectedRightOffset, right.Offset);
        Assert.Equal(expectedRightLength, right.Length);

        // The two halves must together cover exactly the original segment.
        Assert.Equal(length, left.Length + right.Length);
        Assert.Equal(offset, left.Offset);
        Assert.Equal(left.Offset + left.Length, right.Offset);
    }
}
