---
description: Run the full test suite (.NET + Playwright)
---

Run every test in the solution, in the right order.

## Steps

1. **Unit tests** (fast, no DB):
   ```bash
   dotnet test tests/Application.UnitTests
   dotnet test tests/Domain.UnitTests
   ```

2. **Integration tests** (uses Testcontainers, requires Docker):
   ```bash
   dotnet test tests/Infrastructure.IntegrationTests
   ```

3. **Functional tests** (boots the full app):
   ```bash
   dotnet test tests/Application.FunctionalTests
   ```

4. **Acceptance tests** (Playwright; boots the AppHost with Aspire):
   ```bash
   dotnet test tests/Web.AcceptanceTests
   ```

5. **Frontend unit tests** (Vitest):
   ```bash
   pnpm --filter @net-react-boilerplate/web test
   ```

## Options

- `fast` — only step 1 + 5.
- `db` — step 1 + 2 + 3 (skip acceptance).
- `e2e` — only step 4.
- `all` — everything (default).

## Report

After running, summarize:
- Pass / fail counts per project.
- Total elapsed time.
- Any skipped or flaky tests.
- Any tests that left dangling resources (Docker containers, browser processes).

If any test fails, do not attempt to fix it automatically — report the failure and ask before changing code.
