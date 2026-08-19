---
description: Add a new domain entity to the model
---

Add a new aggregate root or child entity to the domain model.

## Inputs (ask the user if missing)

- **Name**: PascalCase singular.
- **Kind**: `aggregate` (inherits `BaseAuditableEntity`) or `entity` (inherits `BaseEntity`) or `value-object` (inherits `ValueObject`).
- **Fields**: list of (name, type, required, max length, description).
- **Auditable**: yes (default) or no.

## Steps

1. Create `src/Domain/Entities/<Name>.cs` (or `ValueObjects/<Name>.cs`).
   - Inherit the right base class.
   - Add a private parameterless constructor for EF Core.
   - Add a public constructor with required fields and `Guard.Against` (Ardalis.GuardClauses).
   - Override `GetEqualityComponents` for value objects.

2. If the entity has invariants, add behaviour methods (e.g. `MarkComplete()`), not public setters.

3. If the entity produces events, define them in `src/Domain/Events/<Name><Action>Event.cs` and call `AddDomainEvent(...)` from the behaviour.

4. Add a configuration in `src/Infrastructure/Data/Configurations/<Name>Configuration.cs` with explicit table, columns, indexes, FKs.

5. Register the `DbSet` in `Application/Common/Interfaces/IApplicationDbContext.cs` and `Infrastructure/Data/ApplicationDbContext.cs`.

6. Run `dotnet build`. If everything compiles, suggest running `/db-migrate` next.

Report what you created and the next steps.
