---
description: Run the Playwright end-to-end suite
---

Run the Playwright suite in `tests/Web.AcceptanceTests/`.

## Steps

1. **Install browsers** (one-time):
   ```bash
   pnpm exec playwright install --with-deps
   ```

2. **Build the App Host** (the acceptance test boots it):
   ```bash
   dotnet build tests/Web.AcceptanceTests
   ```

3. **Run**:
   ```bash
   dotnet test tests/Web.AcceptanceTests --logger "console;verbosity=normal"
   ```
   Each test:
   - Boots an isolated Aspire App Host instance (`TestAppHost`).
   - Starts a fresh PostgreSQL via Testcontainers.
   - Opens a Chromium browser through Playwright.
   - Exercises one feature through the UI and asserts the outcome.

4. **Reports** — Playwright traces land in `tests/Web.AcceptanceTests/bin/Debug/net10.0/playwright-traces/`. Open the most recent `.zip` with:
   ```bash
   pnpm exec playwright show-trace <path>
   ```

5. **Headed mode** (for local debugging) — set the env var:
   ```bash
   $env:HEADED = "1"
   dotnet test tests/Web.AcceptanceTests
   ```

## Notes

- The test suite is feature-driven (SpecFlow/Reqnroll). Add a `.feature` file and its step definitions to extend.
- Do not commit traces. They are gitignored.
