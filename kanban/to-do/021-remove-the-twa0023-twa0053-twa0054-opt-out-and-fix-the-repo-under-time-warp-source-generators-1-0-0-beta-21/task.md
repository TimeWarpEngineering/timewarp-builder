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

## Depends on

- 020

## Checklist

- [ ] The three `dotnet_diagnostic.TWA00xx.severity = none` lines that name this task are gone from `.editorconfig`
- [ ] The build is clean under TWA0023, TWA0053 and TWA0054 at their default severity
- [ ] The CS1591 choice for shipped projects is made and recorded in `## Results`
- [ ] No public API name changes in a shipped package, or each one is listed in `## Results`
- [ ] The six package updates in the table are applied and `ganda nuget outdated` reports none of them
- [ ] `ganda repo audit` passes

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven
- Spec edit: f95d0ec1-6fb6-4cac-9584-da7719ce2bad (2026-12-09), package updates rolled in, Steven "roll in the updates into same task"
