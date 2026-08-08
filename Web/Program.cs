using OverlyComplicated.Arcanum;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost("/api/sort", (SortRequest request) =>
{
    var sorted = Grimoire.Sort(request.Items ?? Array.Empty<int>());
    return Results.Ok(new SortResponse(sorted));
});

app.MapPost("/api/search", (SearchRequest request) =>
{
    var items = request.Items ?? Array.Empty<int>();
    var index = Grimoire.Search(items, request.Target);
    return Results.Ok(new SearchResponse(index, index >= 0));
});

app.Run();

/// <summary>A request to have the Great Work performed upon <see cref="Items"/>.</summary>
public sealed record SortRequest(int[]? Items);

/// <summary>The fruits of the Great Work.</summary>
public sealed record SortResponse(int[] Sorted);

/// <summary>
/// A request to consult the Oracle. <see cref="Items"/> must already be
/// sorted in ascending order, or the Oracle's answer is not to be trusted.
/// </summary>
public sealed record SearchRequest(int[]? Items, int Target);

/// <summary>The Oracle's answer.</summary>
public sealed record SearchResponse(int Index, bool Found);

// Exposed so WebApplicationFactory<Program> can bootstrap this app in integration tests.
public partial class Program
{
}
