---
description: Add a new minimal API endpoint group
---

Add a new endpoint group to `src/Web/Endpoints/`.

## Inputs (ask the user if missing)

- **Group name**: PascalCase plural noun (e.g. `Orders`, `Invoices`).
- **Operations**: list of (verb, path, command/query type, response type).
- **Authorization**: open, authenticated, role-required (which role).

## Steps

1. Create `src/Web/Endpoints/<Name>s.cs` implementing `IEndpointGroup`:
   ```csharp
   public class <Name>s : IEndpointGroup
   {
       public static void Map(RouteGroupBuilder groupBuilder)
       {
           // groupBuilder.MapPost(...);
       }
   }
   ```

2. For each operation, pick the right helper:
   - `groupBuilder.MapPost("/<name>s", ...).WithName("Create<Name>")`
   - `groupBuilder.MapGet("/<name>s/{id:int}", ...).WithName("Get<Name>")`
   - Use `TypedResults.Ok(...)`, `TypedResults.NotFound()`, `TypedResults.ValidationProblem(...)`.
   - Add `[EndpointSummary]`, `[EndpointDescription]`, and `.Produces<...>(StatusCodes...)`.

3. If the operation needs authorization:
   - `groupBuilder.MapPost(...).RequireAuthorization();`
   - For role-based: `.RequireAuthorization(p => p.RequireRole("Administrator"));`

4. Add the request/response DTOs in `src/Application/<Name>s/Contracts/` (not in `Web`).

5. Run `dotnet build` and report.

If a feature scaffold is needed, suggest `/new-feature` instead.
