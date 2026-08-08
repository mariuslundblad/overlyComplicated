using System;
using System.Collections.Generic;
using System.Linq;
using OverlyComplicated.Arcanum;
using Xunit;

namespace OverlyComplicated.Arcanum.Tests;

public class GrimoireSortTests
{
    [Fact]
    public void Sort_NullSequence_Throws()
    {
        IEnumerable<int>? incantation = null;
        Assert.Throws<ArgumentNullException>(() => Grimoire.Sort(incantation!));
    }

    [Fact]
    public void Perform_NullArray_Throws()
    {
        int[]? materiaPrima = null;
        Assert.Throws<ArgumentNullException>(() => TheGreatWork.Perform(materiaPrima!));
    }

    [Fact]
    public void Sort_EmptyArray_ReturnsEmptyArray()
    {
        var result = Grimoire.Sort(Array.Empty<int>());

        Assert.Empty(result);
    }

    [Fact]
    public void Sort_SingleElement_ReturnsSameElement()
    {
        var result = Grimoire.Sort(new[] { 42 });

        Assert.Equal(new[] { 42 }, result);
    }

    [Fact]
    public void Sort_AlreadySorted_RemainsSorted()
    {
        var result = Grimoire.Sort(new[] { 1, 2, 3, 4, 5 });

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, result);
    }

    [Fact]
    public void Sort_ReverseSorted_BecomesAscending()
    {
        var result = Grimoire.Sort(new[] { 5, 4, 3, 2, 1 });

        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, result);
    }

    [Fact]
    public void Sort_WithDuplicates_PreservesAllOccurrences()
    {
        var result = Grimoire.Sort(new[] { 3, 1, 2, 3, 1, 2, 3 });

        Assert.Equal(new[] { 1, 1, 2, 2, 3, 3, 3 }, result);
    }

    [Fact]
    public void Sort_NegativeAndPositiveNumbers_SortsCorrectly()
    {
        var result = Grimoire.Sort(new[] { -5, 3, -1, 0, 7, -8, 2 });

        Assert.Equal(new[] { -8, -5, -1, 0, 2, 3, 7 }, result);
    }

    [Fact]
    public void Sort_Strings_SortsLexicographically()
    {
        var result = Grimoire.Sort(new[] { "banana", "apple", "cherry", "date" });

        Assert.Equal(new[] { "apple", "banana", "cherry", "date" }, result);
    }

    [Fact]
    public void Sort_WithCustomDescendingComparer_SortsDescending()
    {
        var descending = Comparer<int>.Create((a, b) => b.CompareTo(a));

        var result = Grimoire.Sort(new[] { 3, 1, 4, 1, 5, 9, 2, 6 }, descending);

        Assert.Equal(new[] { 9, 6, 5, 4, 3, 2, 1, 1 }, result);
    }

    [Fact]
    public void Sort_DoesNotMutateOriginalArray()
    {
        var original = new[] { 5, 3, 1, 4, 2 };
        var snapshot = (int[])original.Clone();

        _ = Grimoire.Sort(original);

        Assert.Equal(snapshot, original);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(7)]
    [InlineData(50)]
    [InlineData(257)]
    public void Sort_RandomArrays_MatchesFrameworkSort(int size)
    {
        var random = new Random(1337 + size);
        var input = Enumerable.Range(0, size).Select(_ => random.Next(-1000, 1000)).ToArray();
        var expected = input.OrderBy(x => x).ToArray();

        var actual = Grimoire.Sort(input);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Sort_AcceptsNonArrayEnumerable()
    {
        IEnumerable<int> incantation = Enumerable.Range(0, 20).Reverse();

        var result = Grimoire.Sort(incantation);

        Assert.Equal(Enumerable.Range(0, 20), result);
    }
}
