# Round 1 — general
**Date:** 2026-12-07
**Scope reviewed:** branch `task/020-adopt-time-warp-source-generators-1-0-0-beta-21` vs master (merge-base `21a64dc`). Product files: `.editorconfig`, `Directory.Packages.props`, and the dev-cli call site those pins compile.

## Summary

The SourceGenerators pin is `1.0.0-beta.21`, the newest version on nuget.org, and the three `.editorconfig` lines match the block the task specifies, one `none` line per rule, each naming task 021. No source file was edited for those rules. The recorded `./bin/dev build` (0 warnings, 0 errors) and the six `dotnet run --file` test runs cover that part of the diff. `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` stay at `4.0.0-beta.18` while nuget.org's newest is `4.0.0-beta.20`, published before the pin commit, so the checklist's `package-pin-currency` item stays red.

## Issues

### Issue 1 — Severity: bug
- File: Directory.Packages.props:10
- Description: `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` are pinned at `4.0.0-beta.18`. The nuget.org index for both ends at `4.0.0-beta.20`, published 2026-12-05 (`timewarp.nuru` 2026-12-05T03:08:57Z, `timewarp.nuru.devcli` 2026-12-05T03:09:16Z). Both references sit under `tools/dev-cli`, so `package-pin-currency` treats them as dev-only. A dev-only pin fails when a newer release was already published before the last meaningful commit. That commit is `0f373ba` (2026-12-07T08:31:42+07:00), and it edits `Directory.Packages.props`. `.editorconfig` has no `package-pin-currency.hold`. The task checklist still requires that check green. The recorded compile break is real: tag `v4.0.0-beta.20` defines `PackagesArtifactOutcome` as `(PackagesArtifactStatus PackagesArtifactStatus, RunArtifact? RunArtifact, IReadOnlyList<string> ExpiredNames)`. `tools/dev-cli/endpoints/workflow-command.release-publish.cs` still reads `selectOutcome.Status` (lines 79 and 85) and `selectOutcome.Artifact` (line 90). The beta.19 tree at `ac361628` still uses `Status` and `Artifact`, and it is also behind `4.0.0-beta.20`, so a pin of beta.19 leaves the same check red. The other TimeWarp pins in this file match the newest nuget.org versions: SourceGenerators `1.0.0-beta.21`, Amuru and Amuru.Tools `3.0.0-beta.12`, Terminal `2.0.0-beta.6`, Build.Tasks `2.0.1-beta.2`, Jaribu `1.0.0-beta.20`. Targeted command: `curl` of `https://api.nuget.org/v3-flatcontainer/timewarp.nuru/index.json`, the matching DevCli index, and the registration documents for those six versions. Reason: Results leave these two pins behind a release that predates the pin commit, and the checklist requires `package-pin-currency` green.
- Suggestion: Pin `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` at `4.0.0-beta.20`. In `workflow-command.release-publish.cs`, read `PackagesArtifactStatus` and `RunArtifact`. Rebuild the dev CLI and update any further local call site the beta.20 content rename reports. Record that build in `## Results`. Leave the three TWA `none` lines as the task wrote them.
- Status: open
