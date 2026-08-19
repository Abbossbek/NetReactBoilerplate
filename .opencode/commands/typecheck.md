---
description: Type-check .NET and TypeScript
---

Run static type checks across the whole monorepo. This is faster than a full build and catches most errors.

## Steps

1. **.NET** — treat warnings as errors so the command fails on nullable / API contract issues:
   ```bash
   dotnet build NetReactBoilerplate.slnx --no-restore -p:TreatWarningsAsErrors=true
   ```
   `--no-restore` skips the NuGet round-trip if you have just built.

2. **TypeScript** — `tsc --noEmit`:
   ```bash
   pnpm --filter @net-react-boilerplate/web exec tsc --noEmit
   ```

3. **Biome** — run the type-aware lint pass (covers React-specific rules):
   ```bash
   pnpm --filter @net-react-boilerplate/web exec biome check .
   ```

## Report

- Number of files checked.
- Number of errors and warnings.
- Top 5 most common error codes.

If any error is found, do not auto-fix. Report and ask.
