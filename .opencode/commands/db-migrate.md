---
description: Create or apply an EF Core migration
---

Create, apply, or roll back an EF Core migration for the PostgreSQL database.

## Inputs (ask the user if missing)

- **Action**: `add` (default), `apply`, `rollback`, `list`, `script`.
- **Name** (only for `add`): PascalCase, short description (e.g. `AddOrderCustomer`).
- **Target migration** (only for `rollback` / `script`): migration name or `0` for empty.

## Commands

### add
```bash
dotnet ef migrations add <Name> \
  --project src/Infrastructure \
  --startup-project src/Web \
  --output-dir Data/Migrations
```

### apply
```bash
dotnet ef database update \
  --project src/Infrastructure \
  --startup-project src/Web
```

### rollback
```bash
dotnet ef database update <Target> \
  --project src/Infrastructure \
  --startup-project src/Web
```

### list
```bash
dotnet ef migrations list \
  --project src/Infrastructure \
  --startup-project src/Web
```

### script
```bash
dotnet ef migrations script <From> <To> \
  --project src/Infrastructure \
  --startup-project src/Web \
  --output artifacts/migrations.sql
```

## Post-conditions

- For `add`: open the generated `Up()` and `Down()` and verify symmetry.
- For `apply`: confirm the schema with `\d <table>` in psql, or via pgAdmin.
- Never edit a migration that has been committed. Add a new one instead.

Hand off to the `db-migrator` agent for non-trivial migrations.
