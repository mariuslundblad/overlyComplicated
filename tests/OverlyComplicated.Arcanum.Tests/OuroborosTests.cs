using System;
using OverlyComplicated.Arcanum;
using Xunit;

namespace OverlyComplicated.Arcanum.Tests;

/// <summary>
/// Tests for the fixed-point combinator underpinning the recursion used
/// throughout the library, verified independently of sorting or searching.
/// </summary>
public class OuroborosTests
{
    [Fact]
    public void Fix_ComputesFactorialRecursively()
    {
        var factorial = Ouroboros.Fix<int, int>(self => n => n <= 1 ? 1 : n * self(n - 1));

        Assert.Equal(1, factorial(0));
        Assert.Equal(1, factorial(1));
        Assert.Equal(120, factorial(5));
        Assert.Equal(3628800, factorial(10));
    }

    [Fact]
    public void Fix_ComputesFibonacciRecursively()
    {
        var fibonacci = Ouroboros.Fix<int, int>(self => n => n <= 1 ? n : self(n - 1) + self(n - 2));

        Assert.Equal(0, fibonacci(0));
        Assert.Equal(1, fibonacci(1));
        Assert.Equal(55, fibonacci(10));
    }
}
