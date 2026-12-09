# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch `task/021-…` vs `master`; product change is `Directory.Packages.props` (6 lines); plus the `## Results` / `### How to validate` record in `task.md`.

## Summary

The change bumps the six dev-only pins to exactly the versions in the task table
(SourceGenerators 1.0.0-beta.22, Build.Tasks 2.0.1-beta.3, Nuru and Nuru.DevCli
4.0.0-beta.21, Terminal 2.0.0-beta.7, NetAnalyzers 11.0.101). No product source changed.
Low risk: all six are analyzers, build tasks, or dev-CLI dependencies, not shipped runtime
dependencies of `TimeWarp.Builder`.

## Checks performed

- `git diff master...HEAD -- Directory.Packages.props`: six version lines, each matches the
  task table; no other pin touched.
- `.editorconfig` on the branch has no TWA0023, TWA0053 or TWA0054 severity line
  (`rg -n 'TWA00' .editorconfig` shows only TWA002). The restatement's claim that task 020
  already removed them is confirmed by master commit `ee2e2c7`
  ("fix(audit): drop the TWA0023, TWA0053, TWA0054 opt-out and fix the findings").
- CS1591 choice: `source/timewarp-builder/timewarp-builder.csproj:17` sets
  `GenerateDocumentationFile` false; root `Directory.Build.props:25` keeps true; tests and
  dev CLI already list CS1591 in `NoWarn`. Matches what Results records and follows the
  timewarp-architecture / timewarp-terminal precedent the task named, without a new
  suppression.
- No public API rename: no file under `source/` changed on this branch.
- Results record covers the change: `./bin/dev build` 0 warnings / 0 errors, each of the six
  test runfiles passing, dev CLI `--help` compiling against the new Nuru/Terminal pins, and
  `ganda nuget outdated` showing none of the six outdated. `ganda repo audit` is left to the
  host audit node, which is the correct owner.

## Issues

None.
