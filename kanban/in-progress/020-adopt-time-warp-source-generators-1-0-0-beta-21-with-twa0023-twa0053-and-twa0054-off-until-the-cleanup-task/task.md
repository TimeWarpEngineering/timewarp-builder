# Adopt TimeWarp.SourceGenerators 1.0.0-beta.21 with TWA0023, TWA0053 and TWA0054 off until the cleanup task

## Description

This repo pins `TimeWarp.SourceGenerators` 1.0.0-beta.17. 1.0.0-beta.21 is on nuget.org, so
`ganda repo audit` fails `package-pin-currency` on every branch and nothing here can merge
through a wave.

1.0.0-beta.21 turns three rules on by default that beta.17 left off:

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

Where it bit: release-pending wave `20261206T211935Z-5dd746` parked timewarp-mediator 048 at
audit on 2026-12-06. The bump failed the build at about 140 places, and that park blocked
contracts, state, nuru and architecture.

Decision (Steven, 2026-12-07): "follow the nuru route with dedicated cleanup task for all repos
in the wave". The nuru route is in timewarp-nuru `.editorconfig`: take the bump, switch the
three rules off, name the task that removes the lines.

Do this:

1. Bump `TimeWarp.SourceGenerators` to 1.0.0-beta.21, or the latest on nuget.org if newer.
2. In `.editorconfig`, add this block. Task 021 is the cleanup task in this repo.

```
# TimeWarp.SourceGenerators 1.0.0-beta.21 turned TWA0023, TWA0053 and TWA0054 on by default
# (beta.17 left them off). Off here until task 021 fixes the repo and removes these three lines.
dotnet_diagnostic.TWA0023.severity = none # task 021 removes: type-stem identifiers
dotnet_diagnostic.TWA0053.severity = none # task 021 removes: comments outside context regions
dotnet_diagnostic.TWA0054.severity = none # task 021 removes: dated text in regions
```

3. If `.editorconfig` already sets one of these severities, keep one line per rule in the block
   above and delete the older line.
4. Do not fix the findings here. That is task 021.

The `.editorconfig` change is the approved exception for this task. It is not an audit
downgrade to argue about.

## Goal (implementer restatement)

Move the central pin of `TimeWarp.SourceGenerators` from 1.0.0-beta.17 to 1.0.0-beta.21 (the
latest on nuget.org) so `package-pin-currency` stops failing. beta.21 turns on TWA0023, TWA0053
and TWA0054; switch those three off in `.editorconfig` with the given comment block, each line
naming cleanup task 021, and fix none of their findings here.

Acceptance:

- `Directory.Packages.props` pins `TimeWarp.SourceGenerators` at 1.0.0-beta.21.
- `.editorconfig` has exactly one `none` line per rule (TWA0023, TWA0053, TWA0054), each naming task 021.
- `./bin/dev build` passes and the existing tests pass with no source edits for these rules.
- Other stale TimeWarp pins are bumped too when they build clean.

Audit fix pass (host audit, `analyzer-suppressions`): the three `none` lines are suppressions
above `.timewarp/suppression-baseline.json`, and the host audit fails them. This pass must not
add any other suppression (pragma, SuppressMessage, NoWarn, WarningsNotAsErrors, editorconfig
downgrade). So it removes the three lines and fixes what TWA0023, TWA0053 and TWA0054 report in
the library, the six test runfiles and the dev CLI. The build, the dev CLI compile and all six
test files must pass at the rules' default severity.

## Checklist

- [x] `TimeWarp.SourceGenerators` is pinned at 1.0.0-beta.21 or later
- [x] `.editorconfig` has the three `none` lines, each naming task 021
- [x] `./bin/dev build` and the tests pass with no source changes for these three rules
- [ ] `ganda repo audit` passes, with `package-pin-currency` green
- [x] Audit fix pass: the three `none` lines are gone and the repo builds clean under TWA0023, TWA0053 and TWA0054

## Results

Bumps `TimeWarp.SourceGenerators` from 1.0.0-beta.17 to 1.0.0-beta.21 (the latest on nuget.org)
and turns off TWA0023, TWA0053 and TWA0054 in `.editorconfig`. Each of those lines names cleanup
task 021, which fixes the findings and removes them. The repo had no earlier severity line for
any of the three rules. The same change bumps the other stale pins that build clean:
`TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` 3.0.0-beta.11 → 3.0.0-beta.12, `TimeWarp.Terminal`
2.0.0-beta.3 → 2.0.0-beta.6, and `TimeWarp.Jaribu` 1.0.0-beta.18 → 1.0.0-beta.20.
The fix pass for review round 1 (M1) also bumps `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli`
4.0.0-beta.18 → 4.0.0-beta.20, so every TimeWarp pin matches the newest nuget.org release. Nuru
beta.20 renames the `PackagesArtifactOutcome` members `Status` → `PackagesArtifactStatus` and
`Artifact` → `RunArtifact`, so `tools/dev-cli/endpoints/workflow-command.release-publish.cs`
now reads the new names. The compile reported no other call sites.

The host audit then failed `analyzer-suppressions`: the three `none` lines in `.editorconfig`
were suppressions above the baseline. The audit fix pass removes them and fixes the findings, so
this change also does what task 021 planned. TWA0053 counts XML doc comments, and its
`allowed_prefixes` key only covers `//` comments, so the library's public `///` docs could not
stay. A NoWarn for CS1591 would be a new suppression, so the library project sets
`GenerateDocumentationFile` to false instead (CS1591 then does not apply, and no XML doc file
ships in the package). The doc text that said something the code does not (the covariance
examples, what each scope function does, which delegates throw) moved into each file's Design
region. Comment banners and `///` summaries in the dev CLI and inline test comments were deleted
or moved into Design regions. TWA0023 renamed locals, a private field (`Ct` →
`CancellationToken`) and private record properties (`Status` → `TagPinStatus`,
`AncestorCheckStatus`, `LocateRunStatus`, `DownloadArtifactStatus`; `Run` → `CiRunSummary`) in
the dev CLI, plus locals in three test files. No public API name changed in the shipped
`TimeWarp.Builder` package. TWA0054 reported nothing.

### Gates

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (package pins changed): installed
- `./bin/dev build`: succeeded, 0 warnings, 0 errors
- This dev CLI's `test` takes no file argument, so each runfile ran alone with `dotnet run --file`, one after another. No test file was edited. All six ran because the analyzer and Jaribu bumps reach every file:
  - `tests/i-builder.build.cs`: 3/3 passed
  - `tests/i-nested-builder.done.cs`: 4/4 passed
  - `tests/scope-extensions.also.cs`: 4/4 passed
  - `tests/scope-extensions.apply.cs`: 3/3 passed
  - `tests/scope-extensions.let.cs`: 4/4 passed
  - `tests/scope-extensions.run.cs`: 3/3 passed
- Fix pass (review round 1, M1):
  - `dotnet run --file tools/dev-cli/dev.cs -- self-install` (Nuru 4.0.0-beta.20, dev CLI source edited): installed, compiled with no other errors
  - `./bin/dev build`: succeeded, 0 warnings, 0 errors
  - No test file covers the dev CLI (`WorkflowCommand`, `CiRunPromotion` appear in no test), and the library tests do not reference Nuru, so no test file was rerun
- Audit fix pass (`analyzer-suppressions`):
  - `dotnet run --file tools/dev-cli/dev.cs -- self-install` (dev CLI source edited): installed, no TWA0023/TWA0053/TWA0054 errors
  - `./bin/dev build`: succeeded, 0 warnings, 0 errors
  - Each runfile ran alone with `dotnet run --file`, one after another (three of them with `--no-cache` so the `.editorconfig` change was compiled in):
    - `tests/i-builder.build.cs`: 3/3 passed
    - `tests/i-nested-builder.done.cs`: 4/4 passed
    - `tests/scope-extensions.also.cs`: 4/4 passed
    - `tests/scope-extensions.apply.cs`: 3/3 passed
    - `tests/scope-extensions.let.cs`: 4/4 passed
    - `tests/scope-extensions.run.cs`: 3/3 passed
- `./bin/dev deps check`: not run, because this dev CLI has no `deps` command
- `ganda repo audit`: left to the host audit step

### How to validate

Smoke: `./bin/dev build`, then `dotnet run --file tests/scope-extensions.let.cs`.
Expect: the build succeeds with 0 warnings and the test file passes 4/4.
`grep TWA00 .editorconfig` shows no TWA0023, TWA0053 or TWA0054 line.
`grep -rn '///' source/` prints nothing, and `source/timewarp-builder/timewarp-builder.csproj` sets `GenerateDocumentationFile` to false.
`grep SourceGenerators Directory.Packages.props` shows `1.0.0-beta.21`.
`grep Nuru Directory.Packages.props` shows `4.0.0-beta.20` for both Nuru pins, and `./bin/dev --help` runs.

### Review disposition

- Rounds: 2. Roster: general. Effort: 1.
- Final counts (round 2 ledger): bug 0 open, 1 fixed, 0 wontfix; suggestion 0; nit 0.
- Disposition: clean. No wontfix. No escalation.
- Paths: `review/review-framework.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`.

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven after the release-pending wave parked
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b5e1af82-cf70-4209-bc85-077f4a4c0463, max-turns 500, Done — 2026-12-07T01:32:07Z
- Review round 1: general (grok 4.7, print mode), effort 1, 2026-12-07. Open finding M1. Fix pass requested. Artifacts: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session 96806b67-4904-4f6b-921e-308176f9862b, max-turns 80, artifacts general.md, merged.md — 2026-12-07T01:38:57Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 0629ced6-058a-46da-a56d-f188ef6a9d0d, max-turns 500, Done — 2026-12-07T01:40:22Z
- Review round 2: general (grok 4.7, print mode), effort 1, 2026-12-07. M1 re-verified fixed. No new findings. Disposition clean. Artifacts: `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`.

## Learnings

Misread: the goal restatement says the SourceGenerators bump is what makes `package-pin-currency` stop failing, and its acceptance line bumps other stale pins only when they build with no source edits. The task checklist still requires `ganda repo audit` to pass with `package-pin-currency` green. The Notes line allows an extra pin bump when that pin builds clean. It does not drop the checklist item for a dev-only pin whose newest release needs a local property rename. The implementation followed the restatement and left `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` at `4.0.0-beta.18`. See review round 1, M1.

## Review

- Round 1: Blocked — open M1
- Fix pass 2: M1 fixed — Nuru and Nuru.DevCli at 4.0.0-beta.20, dev CLI reads the renamed members
- Round 2: Done
- Audit fix pass (`analyzer-suppressions`): the three `none` lines removed and the findings fixed. Task 021's work is done here; close 021 or narrow it to what is left.

## Notes

Other stale pins the audit names can be bumped in the same change when they build clean.
