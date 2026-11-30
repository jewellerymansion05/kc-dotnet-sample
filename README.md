# Todo API (sample)

A very small ASP.NET Core Web API on **.NET 8**, used to test the KC Modernize pipeline end to end in a few minutes.

- `src/TodoApi`: the API (in-memory to-do list, no database).
- `tests/TodoApi.Tests`: xUnit tests.

The solution targets .NET 8 and uses the compatible package set.

```bash
dotnet test
dotnet run --project src/TodoApi   # GET /health, GET /api/todos
```
