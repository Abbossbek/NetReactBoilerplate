---
description: Review current changes (staged, unstaged, or vs main)
---

Run a structured code review on the current diff. Delegates to the `code-reviewer` agent.

## Inputs (ask the user if missing)

- **Scope** (default: working tree vs `main`):
  - `staged` — `git diff --cached`
  - `unstaged` — `git diff`
  - `vs-main` — `git diff main...HEAD`
  - `branch` — `git diff main...<current-branch>`
  - `commit` — `git show <sha>`

## Steps

1. Determine the diff:
   ```bash
   git diff <chosen-scope> --stat
   ```

2. Hand the file list and a one-line summary of each file to the `code-reviewer` agent.

3. Collect the review in this format and present it to the user:

   ```
   ## Review: <scope>

   ### Critical (block merge)
   - file:line — description

   ### Major (should fix)
   - file:line — description

   ### Minor (nit)
   - file:line — description

   ### Praise
   - file:line — what was done well
   ```

4. **Do not auto-fix.** Surface the issues and let the user decide.

## Notes

- The reviewer is read-only. Files are never modified by this command.
- If the diff is empty, say so explicitly and exit.
