# overlyComplicated
The goal is to create the most over-engineered solution, and maybe on the way create some library or convenience function that has the gift of life.

## Structure

- `Web/` — minimal API exposing `POST /api/sort` and `POST /api/search`.
- `src/OverlyComplicated.Arcanum/` — a sorting algorithm and a search algorithm, dressed up as an alchemical grimoire until they're nearly impossible to recognize as merge sort and binary search. Start reading at `Grimoire.cs`; everything else is the "over-engineered" part.
- `tests/OverlyComplicated.Arcanum.Tests/` — unit tests against the library directly.
- `tests/OverlyComplicated.Web.IntegrationTests/` — integration tests that boot the Web app in-memory and hit its HTTP endpoints.

## Running tests

```
dotnet test
```
