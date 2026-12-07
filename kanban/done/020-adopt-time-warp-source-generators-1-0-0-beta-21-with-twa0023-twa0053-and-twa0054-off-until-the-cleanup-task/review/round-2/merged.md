# Round 2 — merged findings
**Date:** 2026-12-07
**Sources:** general
**Scope:** delta since round 1 (`30d8528..HEAD`: `12cc511`, `5734305`). Product files: `Directory.Packages.props`, `tools/dev-cli/endpoints/workflow-command.release-publish.cs`.

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Resolved prior

### M1 — Severity: bug — Status: fixed
- File: Directory.Packages.props:10
- Description: `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` are pinned at `4.0.0-beta.20`. `tools/dev-cli/endpoints/workflow-command.release-publish.cs` reads `selectOutcome.PackagesArtifactStatus` (lines 79 and 85) and `selectOutcome.RunArtifact` (line 90). `ExpiredNames` is unchanged. `PackagesArtifactOutcome` appears only in that file. The three TWA `none` lines and the SourceGenerators `1.0.0-beta.21` pin are outside this delta and still match the task. Fix-pass Results record self-install with no other compile errors and `./bin/dev build` at 0 warnings, 0 errors. This round did not re-run those gates.
- Suggestion: none remaining
- Source: general
- Disposition notes: fixed, re-verified on the round 2 delta

## Issues

None new.

## Duplicates / conflicts

- One reviewer. M1 is the same id as round 1. Nothing new to collapse.

## Evidence

No screenshots were listed for this review. The task kitchen has no `evidence/` images. None were viewed.
