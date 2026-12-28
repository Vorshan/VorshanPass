---
name: project-changelog
description: Generate a release changelog from recent git commits since the previous
  release, grouping them into Features and Fixes with concise one-line descriptions.
  Use when asked to write notes, release logs, or summarize what changed between releases
  of a git repository.
---

# Changelog

Generate a release changelog from the last N commits since the previous release.

## Instructions

1. Use `git log --oneline` to list the last N commits (N = number of commits since last release)
2. For each commit, read the diff with `git show --stat <hash>`
3. Write concise descriptions in **English only** (even if commits are in another language)
4. Group commits into **Features** and **Fixes** categories

## Output Format

Use this exact format:

```md
### Features

- <short_hash> — <one-line description of what changed>
- <short_hash> — <another change>

### Fixes

- <short_hash> — <one-line description of what was fixed>
- <short_hash> — <another fix>
```

## Rules

- Always use short hashes (7 chars, matching `git log --oneline` output)
- A dash followed by a space precedes each hash: `- abc1234 — description`
- One-line description only, max ~120 characters
- Use present tense for the action (e.g., "Add...", "Fix...", "Refactor...")
- Keep it factual — no fluff, no marketing language
- Documentation-only commits go under Features
- Refactors that do not change behavior also go under Features
- Never wrap the short hash in backticks or quotes — output it raw (e.g., `03d75c3 Enhance modals`, NOT `` `03d75c3` Enhance modals``)

## Done when

The changelog lists every selected commit, groups them correctly under Features/Fixes, and matches the exact output format above.
