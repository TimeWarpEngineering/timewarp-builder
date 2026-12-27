## Session

- Implementation by Codex on 2026-12-28 for wave 20261227T201055Z-924303.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-27T20:32:36Z

## Goal (implementer restatement)

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-builder.
Filter: TimeWarp.*
Outdated:
- TimeWarp.Amuru 3.0.0-beta.17 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Amuru.Tools 3.0.0-beta.17 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Nuru 4.0.0-beta.28 -> 4.0.0-beta.31 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Nuru.DevCli 4.0.0-beta.28 -> 4.0.0-beta.31 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Terminal 2.0.0-beta.10 -> 2.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Build.Tasks 2.0.1-beta.4 -> 2.0.1-beta.5 (dev-only: PrivateAssets=all on Directory.Build.props)
- TimeWarp.Jaribu 1.0.0-beta.25 -> 1.0.0-beta.27 (dev-only: tests/Directory.Build.props)
- TimeWarp.SourceGenerators 1.0.0-beta.23 -> 1.0.0-beta.24 (dev-only: PrivateAssets=all on Directory.Build.props)
Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
Edit Directory.Packages.props in this repo only.

## Results

Updated eight development-only TimeWarp dependencies in Directory.Packages.props. Adapted six dev CLI calls to Amuru's typed verbosity, runfile target and numeric workflow run ID. The library version remains 2.1.0-beta.4.

### How to validate

- Smoke with `dotnet run --file tools/dev-cli/dev.cs -- self-install`. Expect a successful CLI publish. The first attempt exposed CS1503 and CS1061. Both `ganda repo fix CS1503 --dry-run` and `ganda repo fix CS1061 --dry-run` proposed zero edits. Self-install passed after the manual API changes.
- `./bin/dev build` passed after the bump and again with the rebuilt CLI. Expect a Release build with zero warnings and zero errors.
- `dotnet run --file tests/i-builder.build.cs` passed all three cases. Expect three passes with Jaribu beta.27. The test command has no files parameter and no tests reference the changed CLI handlers. CI runs the full suite.
- `ganda repo audit --fix` passed 46 checks with no failures. Warnings cover the package project URL (HTTP 404), pull request OIDC scope and one unmatched path.
