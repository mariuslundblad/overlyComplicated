using System;
using System.Collections.Generic;
using OverlyComplicated.Arcanum;
using Xunit;

namespace OverlyComplicated.Arcanum.Tests;

public class OracleSearchTests
{
    [Fact]
    public void Consult_NullArray_Throws()
    {
        int[]? realm = null;
        Assert.Throws<ArgumentNullException>(() => TheOracleOfDelphi.Consult(realm!, 5));
    }

    [Fact]
    public void Search_NullSequence_Throws()
    {
        IReadOnlyList<int>? realm = null;
        Assert.Throws<ArgumentNullException>(() => Grimoire.Search(realm!, 5));
    }

    [Fact]
    public void Search_EmptyArray_ReturnsNotFound()
    {
        var index = Grimoire.Search(Array.Empty<int>(), 5);

        Assert.Equal(-1, index);
    }

    [Fact]
    public void Search_SingleElement_Found()
    {
        var index = Grimoire.Search(new[] { 7 }, 7);

        Assert.Equal(0, index);
    }

    [Fact]
    public void Search_SingleElement_NotFound()
    {
        var index = Grimoire.Search(new[] { 7 }, 3);

        Assert.Equal(-1, index);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(3, 1)]
    [InlineData(5, 2)]
    [InlineData(7, 3)]
    [InlineData(9, 4)]
    public void Search_FindsEveryElement_InSortedArray(int target, int expectedIndex)
    {
        var sortedRealm = new[] { 1, 3, 5, 7, 9 };

        var index = Grimoire.Search(sortedRealm, target);

        Assert.Equal(expectedIndex, index);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(10)]
    [InlineData(-5)]
    public void Search_MissingValues_ReturnNegativeOne(int target)
    {
        var sortedRealm = new[] { 1, 3, 5, 7, 9 };

        var index = Grimoire.Search(sortedRealm, target);

        Assert.Equal(-1, index);
    }

    [Fact]
    public void Search_ValueBelowRange_ReturnsNotFound()
    {
        var sortedRealm = new[] { 10, 20, 30 };

        Assert.Equal(-1, Grimoire.Search(sortedRealm, 1));
    }

    [Fact]
    public void Search_ValueAboveRange_ReturnsNotFound()
    {
        var sortedRealm = new[] { 10, 20, 30 };

        Assert.Equal(-1, Grimoire.Search(sortedRealm, 100));
    }

    [Fact]
    public void Search_WithDuplicates_ReturnsAValidMatchingIndex()
    {
        var sortedRealm = new[] { 1, 2, 2, 2, 3, 4 };

        var index = Grimoire.Search(sortedRealm, 2);

        Assert.InRange(index, 1, 3);
        Assert.Equal(2, sortedRealm[index]);
    }

    [Fact]
    public void Search_WithCustomDescendingComparer_FindsElement()
    {
        var descending = Comparer<int>.Create((a, b) => b.CompareTo(a));
        var sortedDescending = new[] { 9, 7, 5, 3, 1 };

        var index = Grimoire.Search(sortedDescending, 5, descending);

        Assert.Equal(2, index);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(100)]
    [InlineData(500)]
    public void Search_RandomSortedArrays_FindsEveryElementAndRejectsAbsentOnes(int size)
    {
        var random = new Random(2024 + size);
        var sortedRealm = new int[size];
        var current = 0;

        for (var i = 0; i < size; i++)
        {
            current += random.Next(1, 5);
            sortedRealm[i] = current;
        }

        foreach (var value in sortedRealm)
        {
            var index = Grimoire.Search(sortedRealm, value);

            Assert.InRange(index, 0, size - 1);
            Assert.Equal(value, sortedRealm[index]);
        }

        var missing = sortedRealm[^1] + 1000;
        Assert.Equal(-1, Grimoire.Search(sortedRealm, missing));
    }

    [Fact]
    public void SortThenSearch_FindsEveryOriginalElement()
    {
        var unsorted = new[] { 17, 4, 23, 1, 8, 15, 42, 16, 4 };

        var sorted = Grimoire.Sort(unsorted);

        foreach (var value in unsorted)
        {
            var index = Grimoire.Search(sorted, value);
            Assert.InRange(index, 0, sorted.Length - 1);
            Assert.Equal(value, sorted[index]);
        }
    }
}
