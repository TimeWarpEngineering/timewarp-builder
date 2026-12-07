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

## Checklist

- [x] `TimeWarp.SourceGenerators` is pinned at 1.0.0-beta.21 or later
- [x] `.editorconfig` has the three `none` lines, each naming task 021
- [x] `./bin/dev build` and the tests pass with no source changes for these three rules
- [ ] `ganda repo audit` passes, with `package-pin-currency` green

## Results

Bumps `TimeWarp.SourceGenerators` from 1.0.0-beta.17 to 1.0.0-beta.21 (the latest on nuget.org)
and turns off TWA0023, TWA0053 and TWA0054 in `.editorconfig`. Each of those lines names cleanup
task 021, which fixes the findings and removes them. The repo had no earlier severity line for
any of the three rules. The same change bumps the other stale pins that build clean:
`TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` 3.0.0-beta.11 → 3.0.0-beta.12, `TimeWarp.Terminal`
2.0.0-beta.3 → 2.0.0-beta.6, and `TimeWarp.Jaribu` 1.0.0-beta.18 → 1.0.0-beta.20.
`TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` stay at 4.0.0-beta.18. At 4.0.0-beta.20 the dev CLI
fails to compile: `tools/dev-cli/endpoints/workflow-command.release-publish.cs` uses
`PackagesArtifactOutcome.Status` and `.Artifact`, and beta.20 no longer has them. That bump needs
its own change. No source file changes for the three rules.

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
- `./bin/dev deps check`: not run, because this dev CLI has no `deps` command
- `ganda repo audit`: left to the host audit step

### How to validate

Smoke: `./bin/dev build`, then `dotnet run --file tests/scope-extensions.let.cs`.
Expect: the build succeeds with 0 warnings and the test file passes 4/4.
`grep TWA00 .editorconfig` shows the three `none` lines, each naming task 021.
`grep SourceGenerators Directory.Packages.props` shows `1.0.0-beta.21`.

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven after the release-pending wave parked
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b5e1af82-cf70-4209-bc85-077f4a4c0463, max-turns 500, Done — 2026-12-07T01:32:07Z

## Notes

Other stale pins the audit names can be bumped in the same change when they build clean.
