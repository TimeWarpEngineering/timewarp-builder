# Remove the TWA0023, TWA0053, TWA0054 opt-out and fix the repo under TimeWarp.SourceGenerators 1.0.0-beta.21

## Description

Task 020 takes `TimeWarp.SourceGenerators` 1.0.0-beta.21 and switches TWA0023, TWA0053 and
TWA0054 off in `.editorconfig` so the repo can merge and release. This task removes those three
lines and fixes what the rules then report.

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

One known conflict to settle here, seen in timewarp-mediator: a shipped project that keeps
CS1591 on needs an XML doc comment on every public member, and TWA0053 reports those comments.
timewarp-architecture and timewarp-terminal silence CS1591 on every project, so XML docs are
not required there. Follow that unless this repo has a reason to keep them, and say which way
it went in `## Results`.

The same cleanup in timewarp-nuru is task 610.

### Package updates (same task)

Take the six patch updates `ganda nuget outdated` reported on 2026-12-09. Do this first, so the
rule cleanup runs against the analyzers the repo will ship with.

| Package | From | To |
|---------|------|----|
| TimeWarp.SourceGenerators | 1.0.0-beta.21 | 1.0.0-beta.22 |
| TimeWarp.Build.Tasks | 2.0.1-beta.2 | 2.0.1-beta.3 |
| TimeWarp.Nuru | 4.0.0-beta.20 | 4.0.0-beta.21 |
| TimeWarp.Nuru.DevCli | 4.0.0-beta.20 | 4.0.0-beta.21 |
| TimeWarp.Terminal | 2.0.0-beta.6 | 2.0.0-beta.7 |
| Microsoft.CodeAnalysis.NetAnalyzers | 11.0.100 | 11.0.101 |

All six are dev-only (`PrivateAssets=all` in `Directory.Build.props`, or `tools/dev-cli`).
TimeWarp.SourceGenerators moves to beta.22, so the three rules are fixed under beta.22, not
beta.21. Fix what any rule new in beta.22 reports as well, and list it in `## Results`.

## Goal (implementer restatement)

Task 020 already deleted the three `.editorconfig` lines that turned TWA0023, TWA0053, and
TWA0054 off, and it cleaned the findings those rules reported under SourceGenerators
1.0.0-beta.21. This task still has to move the repo onto the six newer packages named in the
description, then prove the build stays clean with those three rules at their default
severity under SourceGenerators 1.0.0-beta.22. Anything beta.22 reports that beta.21 did not
gets fixed in the same pass and named in Results.

The shipped library keeps the choice task 020 made: no XML documentation file, so CS1591
does not apply and TWA0053 does not have to accept `///` comments. Public names in
`TimeWarp.Builder` stay as they are unless a rule forces a rename, and any such rename is
listed.

Done when the three opt-out lines are still absent, the six pins match the table,
`ganda nuget outdated` no longer lists them, and `./bin/dev build` succeeds with the three
rules on. The host audit step owns `ganda repo audit`.

## Depends on

- 020

## Checklist

- [x] The three `dotnet_diagnostic.TWA00xx.severity = none` lines that name this task are gone from `.editorconfig`
- [x] The build is clean under TWA0023, TWA0053 and TWA0054 at their default severity
- [x] The CS1591 choice for shipped projects is made and recorded in `## Results`
- [x] No public API name changes in a shipped package, or each one is listed in `## Results`
- [x] The six package updates in the table are applied and `ganda nuget outdated` reports none of them
- [ ] `ganda repo audit` passes

## Results

Moves the six dev-only pins onto the versions that were outdated on 2026-12-09:
TimeWarp.SourceGenerators 1.0.0-beta.22, TimeWarp.Build.Tasks 2.0.1-beta.3, TimeWarp.Nuru
and TimeWarp.Nuru.DevCli 4.0.0-beta.21, TimeWarp.Terminal 2.0.0-beta.7, and
Microsoft.CodeAnalysis.NetAnalyzers 11.0.101. Task 020 already removed the TWA0023, TWA0053,
and TWA0054 opt-outs and fixed those findings, so this change does not edit product source.
`.editorconfig` has no severity line for any of the three. SourceGenerators 1.0.0-beta.22
is a dependency refresh and adds no analyzer rule; the build and the test runfiles reported
no new diagnostic, including TWA0055, which has been on since beta.19 and finds nothing here
because the repo has no `override` methods.

The shipped library keeps `GenerateDocumentationFile` false
(`source/timewarp-builder/timewarp-builder.csproj`). That is the same outcome as silencing
CS1591 in timewarp-architecture and timewarp-terminal: public members do not need XML docs,
so TWA0053 never sees a `///` comment. A CS1591 `NoWarn` on that project would be a new
suppression, so the documentation file stays off instead. The root
`GenerateDocumentationFile` setting stays true; only the packable library overrides it.
Tests and the dev CLI already list CS1591 in `NoWarn`. They are not the shipped package.
No public API name in `TimeWarp.Builder` changed.

### How to validate

Smoke: `./bin/dev build`, then `dotnet run --file tests/scope-extensions.let.cs`.
Expect: the build succeeds with 0 warnings and the test file passes 4/4.
`rg 'TWA0023|TWA0053|TWA0054' .editorconfig` prints nothing.
`Directory.Packages.props` shows the six versions in the task table.
`source/timewarp-builder/timewarp-builder.csproj` sets `GenerateDocumentationFile` to false.

- `./bin/dev build`: succeeded, 0 warnings, 0 errors
- `dotnet run --file tests/i-builder.build.cs`: 3/3 passed (this dev CLI's `test` command takes no file argument, so each runfile ran alone)
- `dotnet run --file tests/i-nested-builder.done.cs`: 4/4 passed
- `dotnet run --file tests/scope-extensions.also.cs`: 4/4 passed
- `dotnet run --file tests/scope-extensions.apply.cs`: 3/3 passed
- `dotnet run --file tests/scope-extensions.let.cs`: 4/4 passed
- `dotnet run --file tests/scope-extensions.run.cs`: 3/3 passed
- `./bin/dev deps check`: not run, because this dev CLI has no `deps` command
- `dotnet run --file tools/dev-cli/dev.cs -- --help`: exit 0 (the Nuru, Nuru.DevCli, and Terminal pins compile the dev CLI)
- `ganda nuget outdated`: all 15 pins up to date; none of the six remain outdated
- `ganda repo audit`: left to the host audit step

### Review

- Rounds: 1, effort 1, roster `general`
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix)
- Disposition: `clean`
- Files: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`

## Learnings

- The description says this task removes the three `.editorconfig` opt-out lines, but task 020
  (master commit `ee2e2c7`) had already removed them and fixed the findings before this task
  started. The implementer restatement says so correctly; this is not a misread. The
  description was written before 020 landed, so it was out of date.

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven
- Spec edit: f95d0ec1-6fb6-4cac-9584-da7719ce2bad (2026-12-09), package updates rolled in, Steven "roll in the updates into same task"
- Implementation: task-work implementer (2026-12-09), six pins and a clean build under SourceGenerators beta.22
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25913-b8dc-7592-92f9-5a8449c47de4, max-turns 500, Done — 2026-12-09T04:39:32Z
- Review oracle: Claude Opus 5.5 (claude-opus-5-5), effort 1, general reviewer, 1 round, disposition clean — 2026-12-09
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 3741909e-076a-4dac-a644-bd84165499d6, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-09T04:40:27Z

## Review

- Round 1: Done
