---
description: Scaffold a new vertical-slice feature end-to-end
---

Scaffold a new feature that cuts through Domain -> Application -> Infrastructure -> Web -> React.

## Inputs (ask the user if missing)

- **Name**: singular noun, PascalCase (e.g. `Order`, `Invoice`, `Customer`).
- **Aggregate root fields**: list of (name, type, required, max length).
- **Behaviours**: at least one create + one query. Optional: update, delete, state transitions.

## Steps

1. **Domain** (`src/Domain`)
   - Create `<Name>.cs` (aggregate) and `<Name>CreatedEvent.cs` (and any state-change events).
   - Inherit `BaseAuditableEntity` for the aggregate; `BaseEvent` for events.
   - Add an `ICreate<Entity>Command` style interface in code if behaviours are non-trivial.

2. **Application** (`src/Application/<Name>s/`)
   - `Commands/Create<Name>/Create<Name>Command.cs` + `Create<Name>CommandValidator.cs` + `Create<Name>CommandHandler.cs`.
   - `Queries/Get<Name>s/Get<Name>sQuery.cs` + handler + DTO + paginated list mapping.
   - If the feature has its own controller group, add it under `src/Web/Endpoints/<Name>s.cs` implementing `IEndpointGroup`.
   - Wire it into `Web/Program.cs` by adding `app.MapEndpoints(typeof(Endpoints.<Name>s).Assembly);` is not required — `MapEndpoints(typeof(Program).Assembly)` already covers it.

3. **Infrastructure** (`src/Infrastructure/Data/Configurations/`)
   - `<Name>Configuration.cs` with explicit table, columns, indexes, FKs.

4. **Web** (`src/Web/Endpoints/`)
   - `<Name>s.cs` minimal API group: `MapPost`, `MapGet`, `MapPut`, `MapDelete`.
   - Add `[EndpointSummary]`, `[EndpointDescription]`, and 200/400/404 response types.

5. **Tests**
   - `tests/Application.UnitTests/<Name>s/` — validator + handler unit tests.
   - `tests/Application.FunctionalTests/<Name>s/` — full pipeline test via `TestApp`.

6. **Frontend** (`src/Web/ClientApp/src/features/<nameLower>/`)
   - `api.ts` (TanStack Query hooks), `components/`, `types.ts` (regenerated from NSwag).
   - Add the route in `AppRoutes.jsx` and a navigation entry in `NavMenu.jsx`.

7. **Verification** — run, in order:
   - `dotnet build`
   - `dotnet test tests/Application.UnitTests`
   - `dotnet test tests/Application.FunctionalTests`
   - `pnpm --filter @net-react-boilerplate/web build`

Report the file list, command outputs, and any open questions.
