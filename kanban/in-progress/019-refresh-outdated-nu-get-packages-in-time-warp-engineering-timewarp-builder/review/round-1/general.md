# Round 1 — general
**Date:** 2026-11-29
**Scope reviewed:** `git diff master...HEAD` — `Directory.Packages.props` (6 lines changed) plus the task kitchen record.

## Summary

The change moves six central package pins in `Directory.Packages.props` to exactly the versions
the task lists: Amuru and Amuru.Tools 3.0.0-beta.11, Nuru and Nuru.DevCli 4.0.0-beta.18,
Terminal 2.0.0-beta.3, Build.Tasks 2.0.1-beta.2. Jaribu and SourceGenerators are untouched, and
`source/Directory.Build.props` still has `<Version>2.1.0-beta.1</Version>`. All six packages are
dev-only: the first five are referenced only from `tools/dev-cli/Directory.Build.props` (versions
come from the central file), and Build.Tasks is `PrivateAssets="all"` in the root
`Directory.Build.props`. Risk is low.

The implementer's goal restatement matches the task. The task's "(dev-only:
tools/dev-cli/Directory.Build.props)" notes name where each package is consumed, and the task
says to edit `Directory.Packages.props` only; the restatement reads it the same way. No misread.

The recorded `## Results` covers the change: `./bin/dev build` pass, dev CLI `--help` pass
(compiles against the new Nuru/Amuru/Terminal pins), restore resolutions listed, and
`ganda repo audit` pass with one advisory warning. No tests were added, which fits a pin-only
change. Master is 2 commits ahead of the branch, both kanban-only, so no conflict on the props file.

## Issues

None.
