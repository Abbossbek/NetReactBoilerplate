---
description: Format every file in the repo
---

Format the whole repo with the right tool for each language.

## Steps

1. **.NET** — `dotnet format` (uses `.editorconfig` and `Directory.Build.props`):
   ```bash
   dotnet format NetReactBoilerplate.slnx --verify-no-changes
   ```
   The `--verify-no-changes` flag fails the command if anything would change, so you can see what would be reformatted. Re-run without the flag to actually format.

2. **TypeScript / JavaScript** — Biome (single tool, replaces ESLint + Prettier):
   ```bash
   pnpm exec biome format --write .
   pnpm exec biome check --write .
   ```

3. **Markdown / JSON** — Prettier via the project root:
   ```bash
   pnpm exec prettier --write "**/*.{md,json,yml,yaml}"
   ```

4. **Re-verify** — re-run `dotnet format --verify-no-changes` and `pnpm exec biome check` to confirm no diffs remain.

## Notes

- `dotnet format` is non-destructive; it only formats what `dotnet build` can see.
- Biome config lives at `biome.json` in the frontend package.
- If `dotnet format` reports a file it cannot parse, open it and fix the syntax first.
