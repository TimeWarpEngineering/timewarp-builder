# Work — task 027

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-builder (filter TimeWarp*).
- TimeWarp.Terminal 2.0.0-beta.8 -> 2.0.0-beta.9 (dev-only: tools/dev-cli/Directory.Build.props).
- TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only: PrivateAssets=all on Directory.Build.props).
- TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only: PrivateAssets=all on Directory.Build.props).
- Every outdated pin is dev-only. Bump them.
- Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`; apply shipped code fixes with `ganda repo fix <ID>` and commit; hand-fix only ids with no code fix and leftover sites; hand-fix ids whose fix deletes text (TWA0053).
- Edit Directory.Packages.props in this repo only.

## Notes

- `./bin/dev build` builds only `source/` and stayed clean after the bump. Rebuilding the dev CLI (`self-install`) and the test runfiles surfaced the tightened **TWA0023** (identifier must end with its type stem) from TimeWarp.SourceGenerators 1.0.0-beta.23: 4 sites in `tools/dev-cli/` and 8 in `tests/i-nested-builder.done.cs`.
- `ganda repo fix TWA0023 --dry-run`: "no code fix in the project's analyzer packages; 11 remain". Every site was hand-fixed by renaming the lambda parameter to its type stem (`nuruTelemetryOptions`, `serviceCollection`, `packableProject`, `expiredArtifactEncounter`, `nestedArmBuilder`, `robotBuilder`, `builtRobot`, `arm`). No behavior change.
- `<Version>` in `source/Directory.Build.props` is unchanged.

## Results

Bump the dev-only TimeWarp packages in `Directory.Packages.props`: TimeWarp.Terminal 2.0.0-beta.8 → 2.0.0-beta.9, TimeWarp.Build.Tasks 2.0.1-beta.3 → 2.0.1-beta.4, TimeWarp.SourceGenerators 1.0.0-beta.22 → 1.0.0-beta.23. SourceGenerators beta.23 now reports TWA0023 (identifier must end with its type stem) on lambda parameters. It ships no code fix for TWA0023, so the 12 sites in the dev CLI (`tools/dev-cli/dev.cs`, `tools/dev-cli/endpoints/workflow-command.release.cs`) and in `tests/i-nested-builder.done.cs` were renamed by hand. Only names change; behavior is the same. The package version is unchanged (no release).

### How to validate

- Smoke: `./bin/dev build` → Expect: Build succeeded, 0 warnings, 0 errors.
- Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install` → Expect: the dev CLI compiles with no TWA0023 errors and installs to `bin/`.
- Smoke: `dotnet run --file tests/i-nested-builder.done.cs` → Expect: 4/4 pass.

Gates run:

- `./bin/dev build` — passed, 0 warnings, 0 errors.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` — passed (verifies the dev CLI compiles against TimeWarp.Terminal beta.9 and SourceGenerators beta.23).
- `dotnet run --file tests/i-nested-builder.done.cs` — 4 passed, 0 failed.
- Other test runfiles (`tests/i-builder.build.cs`, `tests/scope-extensions.{also,apply,let,run}.cs`) not edited; `dotnet build` on each was clean under the new analyzer. CI runs the full suite.
- `ganda repo audit --fix` — see below.
