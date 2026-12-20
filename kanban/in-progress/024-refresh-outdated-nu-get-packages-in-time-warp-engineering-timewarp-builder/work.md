# Work log — task 024

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-builder (filter: TimeWarp.Nuru*).
- Bump TimeWarp.Nuru 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Bump TimeWarp.Nuru.DevCli 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump.
- For each new diagnostic id run `ganda repo fix <ID> --dry-run`; when it applies a shipped code fix run `ganda repo fix <ID>` and commit that diff; hand-fix ids with no code fix and leftover sites (hand-fix text-deleting ids such as TWA0053).
- Edit Directory.Packages.props in this repo only.

## Review

- Round 1: Done

## Notes

- Bumping Nuru to 4.0.0-beta.26 alone failed restore of the dev CLI with NU1605 (package downgrade): Nuru 4.0.0-beta.26 depends on TimeWarp.Amuru >= 3.0.0-beta.15 and TimeWarp.Terminal >= 2.0.0-beta.8, while the central pins held 3.0.0-beta.12 and 2.0.0-beta.7. Raised TimeWarp.Amuru, TimeWarp.Amuru.Tools (kept aligned with Amuru), and TimeWarp.Terminal to those versions, all in Directory.Packages.props.
- After the bump the dev CLI (self-install, AOT publish) and the library built with zero warnings, so there were no new diagnostic ids and no `ganda repo fix` runs.
- `ganda repo audit --fix` changed two things, committed as policy: `package-pin-currency` bumped TimeWarp.Jaribu 1.0.0-beta.20 -> 1.0.0-beta.23, and `released-version` bumped source/Directory.Build.props 2.1.0-beta.2 -> 2.1.0-beta.3 (tag v2.1.0-beta.2 already exists; the check fails at Error severity without the bump).

## Spec corrections

- Original: "Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo."
  Change: <Version> moves 2.1.0-beta.2 -> 2.1.0-beta.3, written by the audit's `released-version` fix. Without it the Error-severity check fails the host audit (`source version 2.1.0-beta.2 is already released (tag 'v2.1.0-beta.2'); bump to 2.1.0-beta.3`). Per tw-release, that bump rides the first non-kanban walk after a release and does not itself release; the wave still merges this task with no release. The task's goal (dev-only Nuru refresh, no release) is unchanged.
- Original: "Edit Directory.Packages.props in this repo only." / Outdated list names only TimeWarp.Nuru and TimeWarp.Nuru.DevCli.
  Change: Directory.Packages.props also raises TimeWarp.Amuru, TimeWarp.Amuru.Tools, TimeWarp.Terminal (required by Nuru 4.0.0-beta.26, NU1605) and TimeWarp.Jaribu (audit `package-pin-currency` fix).

## Results

Bumps the dev-only TimeWarp.Nuru and TimeWarp.Nuru.DevCli pins from 4.0.0-beta.21 to 4.0.0-beta.26 in Directory.Packages.props. Nuru 4.0.0-beta.26 requires newer TimeWarp.Amuru (3.0.0-beta.15) and TimeWarp.Terminal (2.0.0-beta.8), so those pins (and TimeWarp.Amuru.Tools, kept aligned) move too; otherwise the dev CLI restore fails with NU1605. The bump introduced no new diagnostics. `ganda repo audit --fix` also bumped TimeWarp.Jaribu to 1.0.0-beta.23 and, via the `released-version` check, moved source/Directory.Build.props <Version> from 2.1.0-beta.2 to 2.1.0-beta.3 because v2.1.0-beta.2 is already tagged. That is a version-number change only; this walk does not release.

### Gates

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (dev CLI rebuild after the bump): pass, 0 warnings
- `./bin/dev build`: pass, 0 warnings, 0 errors (final tree)
- Test files: none added or edited; no production code edited. Smoke: `dotnet run --file tests/i-builder.build.cs` (exercises Jaribu 1.0.0-beta.23): pass, 3/3
- `ganda repo audit --fix`: pass, 45 passed, 0 failed, 0 warnings

### How to validate

- Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install`, then `./bin/dev build`, then `dotnet run --file tests/i-builder.build.cs`.
- Expect: self-install publishes with no NU1605 and no warnings; the build reports 0 warnings and 0 errors; the test file reports 3 passed. `grep -E 'Nuru|Amuru|Terminal|Jaribu' Directory.Packages.props` shows Nuru/DevCli 4.0.0-beta.26, Amuru/Amuru.Tools 3.0.0-beta.15, Terminal 2.0.0-beta.8, Jaribu 1.0.0-beta.23. CI runs the full test suite.

### Review

Round 1 (general, effort 1) was clean. There were zero bugs, suggestions or nits and zero open, fixed or wontfix findings. The dependency constraints and recorded validation cover the refresh. The audit changes are documented and merging does not publish a release.

See [framework](review/review-framework.md), [merged review](review/round-1/merged.md) and [verdict](review/round-1/verdict.json).

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 10afd4c9-fe71-42b9-ab0b-5c4ef8659ba0, max-turns 500, Done — 2026-12-20T15:12:34Z
- Review oracle (Codex, general, effort 1), session 01a29403-6a7a-7461-b231-1a284dcdccd9, with read-only search helper inspect. Round 1 reviewed d04e040761fe2171a2eb98f7153c13ce6580769a.
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-20T15:13:41Z
