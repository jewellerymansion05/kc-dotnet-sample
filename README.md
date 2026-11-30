# Todo API (sample)

A very small ASP.NET Core Web API on **.NET 6**, used to test the KC Modernize pipeline end to end in a few minutes.

- `src/TodoApi`: the API (in-memory to-do list, no database).
- `tests/TodoApi.Tests`: xUnit tests.

It is intentionally a bit out of date, so there is something to modernize:
- .NET 6 is out of support (upgrade target: .NET 8).
- `Newtonsoft.Json` 12.0.1 has a known vulnerability (fixed in 13.0.1).

```bash
dotnet test
dotnet run --project src/TodoApi   # GET /health, GET /api/todos
```
