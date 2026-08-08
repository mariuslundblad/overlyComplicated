using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace OverlyComplicated.Web.IntegrationTests;

/// <summary>
/// End-to-end tests that boot the actual Web application in-memory and
/// exercise it exactly as a real HTTP client would: over the wire (albeit
/// a very short one), through JSON, into the sort/search endpoints and back.
/// </summary>
public class SortSearchApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    // The API serializes with ASP.NET Core's "Web" defaults (camelCase).
    // HttpContent.ReadFromJsonAsync uses case-sensitive matching unless told
    // otherwise, so responses must be read back with the same defaults.
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _client;

    public SortSearchApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Root_ReturnsHelloWorld()
    {
        var response = await _client.GetAsync("/");

        response.EnsureSuccessStatusCode();
        Assert.Equal("Hello World!", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Sort_ReturnsAscendingOrder()
    {
        var response = await _client.PostAsJsonAsync("/api/sort", new { items = new[] { 5, 3, 8, 1, 9, 2 } });

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SortResponseDto>(JsonOptions);

        Assert.NotNull(result);
        Assert.Equal(new[] { 1, 2, 3, 5, 8, 9 }, result!.Sorted);
    }

    [Fact]
    public async Task Sort_EmptyArray_ReturnsEmptyArray()
    {
        var response = await _client.PostAsJsonAsync("/api/sort", new { items = Array.Empty<int>() });

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SortResponseDto>(JsonOptions);

        Assert.NotNull(result);
        Assert.Empty(result!.Sorted);
    }

    [Fact]
    public async Task Sort_MissingItems_TreatedAsEmpty()
    {
        var response = await _client.PostAsJsonAsync("/api/sort", new { });

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SortResponseDto>(JsonOptions);

        Assert.NotNull(result);
        Assert.Empty(result!.Sorted);
    }

    [Fact]
    public async Task Sort_LargeRandomPayload_MatchesExpectedOrder()
    {
        var random = new Random(99);
        var items = Enumerable.Range(0, 300).Select(_ => random.Next(-5000, 5000)).ToArray();
        var expected = items.OrderBy(x => x).ToArray();

        var response = await _client.PostAsJsonAsync("/api/sort", new { items });

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SortResponseDto>(JsonOptions);

        Assert.NotNull(result);
        Assert.Equal(expected, result!.Sorted);
    }

    [Theory]
    [InlineData(5, true)]
    [InlineData(1, true)]
    [InlineData(9, true)]
    [InlineData(42, false)]
    [InlineData(0, false)]
    public async Task Search_FindsOrMissesTarget(int target, bool expectedFound)
    {
        var haystack = new[] { 1, 2, 3, 5, 8, 9 };

        var response = await _client.PostAsJsonAsync("/api/search", new { items = haystack, target });

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SearchResponseDto>(JsonOptions);

        Assert.NotNull(result);
        Assert.Equal(expectedFound, result!.Found);

        if (expectedFound)
        {
            Assert.Equal(target, haystack[result.Index]);
        }
        else
        {
            Assert.Equal(-1, result.Index);
        }
    }

    [Fact]
    public async Task Search_EmptyArray_ReturnsNotFound()
    {
        var response = await _client.PostAsJsonAsync("/api/search", new { items = Array.Empty<int>(), target = 7 });

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SearchResponseDto>(JsonOptions);

        Assert.NotNull(result);
        Assert.False(result!.Found);
        Assert.Equal(-1, result.Index);
    }

    [Fact]
    public async Task SortThenSearch_EndToEnd_FindsEveryOriginalElement()
    {
        var unsorted = new[] { 17, 4, 23, 1, 8, 15, 42, 16 };

        var sortResponse = await _client.PostAsJsonAsync("/api/sort", new { items = unsorted });
        sortResponse.EnsureSuccessStatusCode();
        var sorted = (await sortResponse.Content.ReadFromJsonAsync<SortResponseDto>(JsonOptions))!.Sorted;

        foreach (var value in unsorted)
        {
            var searchResponse = await _client.PostAsJsonAsync("/api/search", new { items = sorted, target = value });
            searchResponse.EnsureSuccessStatusCode();
            var result = (await searchResponse.Content.ReadFromJsonAsync<SearchResponseDto>(JsonOptions))!;

            Assert.True(result.Found);
            Assert.Equal(value, sorted[result.Index]);
        }
    }

    private sealed record SortResponseDto(int[] Sorted);

    private sealed record SearchResponseDto(int Index, bool Found);
}
