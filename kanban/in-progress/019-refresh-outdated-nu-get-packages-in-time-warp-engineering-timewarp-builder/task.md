# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-builder

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-builder.
Filter: TimeWarp.*
Outdated:
  TimeWarp.Amuru 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Nuru 4.0.0-beta.17 -> 4.0.0-beta.18 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Nuru.DevCli 4.0.0-beta.17 -> 4.0.0-beta.18 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Terminal 2.0.0-beta.2 -> 2.0.0-beta.3 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Build.Tasks 2.0.1-beta.1 -> 2.0.1-beta.2 (dev-only: PrivateAssets=all on Directory.Build.props)
Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
Edit Directory.Packages.props in this repo only.

## Goal (implementer restatement)

Move the six outdated TimeWarp pins in the root `Directory.Packages.props` onto the versions
the wave listed. All six are dev-only: Amuru, Amuru.Tools, Nuru, Nuru.DevCli, and Terminal
feed `tools/dev-cli`, and Build.Tasks is a PrivateAssets build task. The published library
version stays `2.1.0-beta.1` because this wave merges the task and does not release the repo.

Acceptance criteria:
- `Directory.Packages.props` pins TimeWarp.Amuru and TimeWarp.Amuru.Tools at 3.0.0-beta.11,
  TimeWarp.Nuru and TimeWarp.Nuru.DevCli at 4.0.0-beta.18, TimeWarp.Terminal at 2.0.0-beta.3,
  and TimeWarp.Build.Tasks at 2.0.1-beta.2.
- No other package pin changes, and `<Version>` in `source/Directory.Build.props` stays
  `2.1.0-beta.1`.
- `./bin/dev build` succeeds against those pins, and `ganda repo audit` passes.

## Session

- Minted by ganda task wave run 20261128T223459Z-6b848e
- Implementer: bumped the six outdated TimeWarp pins in `Directory.Packages.props`. No source change was required; the dev CLI compiles against the new pins and `<Version>` stays `2.1.0-beta.1`.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-28T23:08:22Z
- Review oracle: general reviewer (Claude Opus 5.5, effort 1, turn cap 80), session not exposed, round 1 disposition clean — 2026-11-29
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 81cbc0bc-2a98-4f98-8b1d-5cef54bbaff4, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-11-28T23:09:25Z

## Results

- `Directory.Packages.props`: TimeWarp.Amuru and TimeWarp.Amuru.Tools 3.0.0-beta.10 → 3.0.0-beta.11, TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.17 → 4.0.0-beta.18, TimeWarp.Terminal 2.0.0-beta.2 → 2.0.0-beta.3, TimeWarp.Build.Tasks 2.0.1-beta.1 → 2.0.1-beta.2. No other pin changed. `source/Directory.Build.props` `<Version>` stays `2.1.0-beta.1`.
- The library restore resolves `TimeWarp.Build.Tasks/2.0.1-beta.2`. The dev CLI runfile restore resolves Amuru and Amuru.Tools 3.0.0-beta.11, Nuru and Nuru.DevCli 4.0.0-beta.18, and Terminal 2.0.0-beta.3.

### Gates

- `./bin/dev build`: PASS, 0 warnings, 0 errors. Packed `TimeWarp.Builder.2.1.0-beta.1.nupkg`.
- Test files: none added or edited. The change is central package pins only; no production source and no Jaribu runfile changed. CI runs the full suite.
- `dotnet run --file tools/dev-cli/dev.cs -- --help`: PASS. The dev CLI compiles against the new pins and lists its commands.
- `ganda repo audit`: PASS, 42 passed, 0 failed, 1 warning. Advisory `vscode-window-icon` (`.vscode/settings.json` window-icon configuration), non-blocking.

### Review

- Rounds: 1. Roster: general (effort 1, review oracle Claude Opus 5.5).
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**. No findings; the goal restatement matches the task (no misread).
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

### How to validate

Smoke: `./bin/dev build && dotnet run --file tools/dev-cli/dev.cs -- --help && ganda repo audit`
Expect: build succeeds with 0 errors and still packs `TimeWarp.Builder.2.1.0-beta.1`; `--help` lists `build`, `test`, `workflow`, and `audit`; audit reports 0 failed; `Directory.Packages.props` shows Amuru 3.0.0-beta.11, Nuru 4.0.0-beta.18, Terminal 2.0.0-beta.3, and Build.Tasks 2.0.1-beta.2.

## Review

- Round 1: Done
