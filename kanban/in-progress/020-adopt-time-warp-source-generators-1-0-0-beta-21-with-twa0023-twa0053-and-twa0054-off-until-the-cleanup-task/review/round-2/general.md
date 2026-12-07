# Round 2 — general
**Date:** 2026-12-07
**Scope reviewed:** delta since round 1 (`30d8528..HEAD`: `12cc511`, `5734305`). Product files: `Directory.Packages.props`, `tools/dev-cli/endpoints/workflow-command.release-publish.cs`.

## Summary

The fix pins `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` at `4.0.0-beta.20` and reads `PackagesArtifactStatus`, `ExpiredNames`, and `RunArtifact` on the one `PackagesArtifactOutcome` call site. That matches round 1 M1. The recorded fix-pass self-install and `./bin/dev build` (0 warnings, 0 errors) cover the compile. This delta does not edit `.editorconfig`, the SourceGenerators pin, or any test. No new issues.

## Resolved prior

### M1 — Severity: bug — Status: fixed
- File: Directory.Packages.props:10
- Description: Round 1 left both Nuru pins at `4.0.0-beta.18` and `workflow-command.release-publish.cs` reading `Status` and `Artifact`. The delta sets both pins to `4.0.0-beta.20`. Lines 79, 85, and 90 now read `PackagesArtifactStatus` and `RunArtifact`. `ExpiredNames` was already the name round 1 recorded and is unchanged. A repo search shows `PackagesArtifactOutcome` only in this file. `.editorconfig` still has one `none` line each for TWA0023, TWA0053, and TWA0054, each naming task 021, and this delta does not touch that block. `TimeWarp.SourceGenerators` stays at `1.0.0-beta.21`.
- Record relied on: `## Results` fix-pass gates — `dotnet run --file tools/dev-cli/dev.cs -- self-install` installed and compiled with no other errors; `./bin/dev build` succeeded, 0 warnings, 0 errors. Library tests were not rerun; Results say no test references `WorkflowCommand` or `CiRunPromotion`. This round did not re-run build, test, or audit.
- Status: fixed

## Issues

No new issues.
