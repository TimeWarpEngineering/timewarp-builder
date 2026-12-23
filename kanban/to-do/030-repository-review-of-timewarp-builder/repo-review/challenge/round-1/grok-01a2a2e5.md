# Challenge round 1

- Challenger: grok-4.7 / 01a2a2e5-3412-7a82-a49c-96302d7e0e90
- Snapshot: `1a1eaf9f3` (`scope.md`)
- Scope: every `open` row in `findings.md` (42). Merged rows `RR-build-config-05` and `RR-docs-04` are judged only as part of their survivors.
- Independence: `different model` on every finding. All were raised or revised by claude-opus-5-6. This session raised none of them.
- Read first: `synthesis.md`. Claims were checked against the source checkout and the cited neighbours, not taken from the boundary text.
- Checked, and not re-run: no build, test, pack, or audit in the checkout. CI logs were not re-read. Measurements the boundary files report stay their measurements; the code path was read again.
- Also read: Nuru `Map` and `DispatchMap`, DevCli 4.0.0-beta.28 (`CheckVersionAbort`, `NupkgLayoutCheck`, `CiRunPromotion`, release guards, content props), SDK 11.0.101 pack and analyzer targets, the cached `TimeWarp.Builder` 1.0.0 and 2.1.0-beta.1 through beta.3 assemblies, and the two project URLs.

No miss in the examined areas. Nothing for round 2.

## Merges

Both merges hold.

- `RR-build-config-05` into `RR-dev-cli-03`. Root `Directory.Build.props:59` puts `CA1812` into `$(NoWarn)`. The CLI props file appends to that value and its comment says the rule stays on. One cause.
- `RR-docs-04` into `RR-core-06`. The two-argument `Map` examples and the nested `Map` example are the same class of defect: readme and Design text that current Nuru does not compile. The prevention is one: stop hand-writing Nuru calls.

## RR-core-01

**Uphold.** Independence: different model.

`source/Directory.Build.props:20` sets `GeneratePackageOnBuild` with no condition. `dev build` and `dev pack` default to Release (`build.cs:11`, `pack.cs:11`). `dev test` passes no configuration (`test.cs:115-136`), so the test runfiles build the project reference in `tests/Directory.Build.props:33` as Debug. The package path is `artifacts/packages/`, not per configuration. CI order is build, test, pack (`workflow-command.cs:128-138`). SDK 11.0.101 `NuGet.Build.Tasks.Pack.targets:218-221` gives `GenerateNuspec` inputs and outputs, so a newer nupkg is left in place when the Release DLL is older.

Assembly configuration in the cached packages, read from the metadata string (length-prefixed, beside the author string): 1.0.0 is `Release`; 2.1.0-beta.1, beta.2, and beta.3 are `Debug`. The portable PDB text (`debug-plus`) was not decompressed.

Deleting the property is the smaller fix. `dev pack` already packs. Conditioning it on Release, as five sibling repos do, would still write a package on every Release build, including `dev build`, and is not needed here.

## RR-core-02

**Uphold.** Independence: different model.

`Also`, `Apply`, `Let`, and `Run` are unconstrained extensions (`scope-extensions.cs:20-44`). On master, `global using TimeWarp.Builder` is in Nuru, five Ramani projects, Terminal, and `timewarp-terminal-layout`. Package references to `TimeWarp.Builder` on master are seven projects (Nuru, five Ramani, Terminal), one more than the "six" in the boundary text. A search of those masters for `.Also(`, `.Apply(`, `.Let(`, and `.Run(` with a lambda found no call. Ramani's own `Also` and `Apply` take a name or a stereotype, not an `Action<T>`. Ganda's copy is a different type. No semantic index was used. External nuget.org callers stay unknown, and the global preference sizes this to the org. Deletion closes `RR-core-04` and `RR-core-05`.

## RR-core-03

**Uphold.** Independence: different model.

Implementations match the count: 12 `IBuilder<T>` and 8 `INestedBuilder<T>` across Nuru, Terminal, and Ramani, all as base lists. A search for a use that is not a base list, a comment, `typeof(IBuilder<>)`, or `GetInterfaces()` found only this repo's covariance tests (`tests/i-builder.build.cs`, `tests/i-nested-builder.done.cs`). Architecture's fixture looks up an interface whose name starts with `IBuilder` (`domain-model-generator-test-fixture.cs:190`). Ganda's `IBuilder` is its own type. No Design region, analyzer, or audit check says what the shared interface buys over the method names. Keeping it means writing that reason; retiring it is the other real choice. `RR-core-01` does not wait on that choice.

## RR-core-04

**Uphold.** Independence: different model.

`Run` takes `Action<T>` (`scope-extensions.cs:40`). A lambda that calls a task-returning method binds and drops the task. An `async` lambda bound to `Action<T>` is `async void`. The readme example (`readme.md:106`) calls Nuru `RunAsync`, whose body throws "RunAsync was not intercepted" (`nuru-app.cs:209-213`). No org caller, so this matters only if the methods stay. The overload in the finding is the right local fix, and it does not make that Nuru example work. Prefer the deletion in `RR-core-02`.

## RR-core-05

**Uphold.** Independence: different model.

`Apply` passes `obj` into the delegate and returns the same value (`scope-extensions.cs:27-32`). For a struct that is a copy, so a mutation inside the delegate is dropped. Design says `T` is unconstrained and that `Apply` configures the receiver (`scope-extensions.cs:6-11`). The `Apply` tests use a class (`tests/scope-extensions.apply.cs:19-27`). No org call. Constructed, as marked. `where T : class` is the right constraint if the method stays. Deletion is smaller.

## RR-core-06

**Uphold.** Independence: different model.

`NuruAppBuilder.Map(Func<...>)` discards the delegate (`nuru-app-builder.routes.cs:63-68`). `DispatchMap` throws "Map() requires a pattern string" when the argument is not a string (`dsl-interpreter.route-dispatch.cs:100-105`). The pattern overloads on `NuruAppBuilder`, `EndpointBuilder`, and `GroupBuilder` take only the pattern. There is no `Map(string, handler)`. The nested example (`i-nested-builder.cs:10-11`, `readme.md:46-50`) and the two `app.Map("status", handler)` examples (`readme.md:69-71, 89-90`) do not compile against current Nuru. Nuru's own Open Question calls the lambda overload dead (`nested-compiled-route-builder.cs:14-18`). The merge with `RR-docs-04` does not hide a second defect. Replacing the nested example with the tested `RobotBuilder` is the right local fix. The other two examples go with `RR-core-02`.

## RR-core-07

**Uphold.** Independence: different model.

Nothing in this repo sets `ContinuousIntegrationBuild`. The Source Link properties are on (`source/Directory.Build.props:23-28`) without the path map the SDK applies when the property is true. The beta.3 PDB path claim was not re-read. The impact stays small. Add it with the `RR-core-01` edit.

## RR-core-08

**Uphold.** Independence: different model.

The four repeats are real. `global using System` duplicates an implicit using. The two test usings at `tests/Directory.Build.props:21,23` do too (`System.Runtime.CompilerServices` on line 22 does not, and the finding does not claim it does). `source/Directory.Build.props:19` repeats the root `ImplicitUsings`. `IsAotCompatible` does turn both analyzers on, but not only at `Microsoft.NET.Sdk.Analyzers.targets:80-96`: `EnableAotAnalyzer` reads `IsAotCompatible` there (line 95); `EnableTrimAnalyzer` reads `IsTrimmable` (line 88), and `Microsoft.NET.Publish.targets:24` sets `IsTrimmable` from `IsAotCompatible` before the analyzer targets are imported (`Microsoft.NET.Sdk.targets:1396` then `:1407`). Deleting both explicit lines still leaves the analyzers on. Synthesis already settled that the audit does not require `global-usings.cs` to exist.

## RR-release-01

**Uphold.** Independence: different model.

Any non-zero `Environment.ExitCode` after check-version aborts with the fixed string "version already released" (`workflow-command.release.cs:131-135`). DevCli's handler sets `LastCheckVersionOutcome` to `NuGetOrgLookupFailed` and exits 1 on `HttpRequestException` (`check-version-command.cs:174-180`). `CheckVersionAbort.FormatAbortReason` maps that outcome to "nuget.org lookup failed — retry..." (`check-version-outcome.cs:30-38`). This copy does not call it. The handler's own error line is still printed first, so a careful reader can recover. The one-line call is the fix, and it does not have to wait for `RR-release-03`.

## RR-release-02

**Uphold.** Independence: different model.

`CiRunPromotion.VerifyPackageSet` compares file names only (`ci-run-promotion.cs:177-198`). This pipeline calls that and then prints "Package set verified." (`workflow-command.release.cs:214-237`). `NupkgLayoutCheck.ReadPackedAssemblyBuildInfo` reads configuration and the optimization flag, and its Design says it feeds the gate that refuses a Debug build (`nupkg-layout-check.cs:25-28, 89`). Nothing here calls it. The betas are Debug (`RR-core-01`), so a name-only check passes them. Call it on `lib/net11.0/TimeWarp.Builder.dll` after pack, in CI, and land it with or after `RR-core-01`.

## RR-release-03

**Uphold.** Independence: different model.

The three files are a hand-kept orchestration around types DevCli already owns (`CiRunPromotion`, `TagAssertion`, `CheckVersionAbort`, `PropsVersionReader`). `ci-run-promotion.cs:6-7` says gh and git stay out of that file so it can be tested without gh. That justifies the split inside DevCli. It does not justify fifteen copies of the switches and the printing. The fifteen-repo count was not recounted here. What differs in this copy is the solution file name and a single nuget.org feed, and DevCli already reads feeds from `dev.jsonc`. Shipping one pipeline in DevCli, then deleting these files, is the deletion. The local fixes in `RR-release-01`, `RR-release-02`, and `RR-release-08` can land first and will be deleted with the copy.

## RR-release-04

**Uphold.** Independence: different model.

One job handles pull request, push, release, and dispatch (`workflow.yml:56-63`) and has `id-token: write`. The NuGet login step is conditional (`workflow.yml:82-88`), so a pull request does not run that step. The permission is still on the job, so any step in that run can request the token. Fork pull requests do not receive it. Whether nuget.org will exchange the token with no environment was not checked; the finding already says the policy text is from `releasing.md` only. The job split is the right fix. `RR-release-05` is what removes `actions: write`.

## RR-release-05

**Uphold.** Independence: different model.

`retention-days: 7` and the keep-last-two prune are in `workflow.yml:134` and `:136-170`, and `actions: write` is held for the prune (`:61-63`). The package is one small nupkg. The 20,099-byte and coverage-size figures were not re-measured. The prune can delete the artifact `dev release` later downloads. Deleting the step, keeping artifacts for 90 days, and dropping the permission to `actions: read` removes the recovery procedure. Put a quota limit on `coverage` only if storage is still the problem.

## RR-release-06

**Uphold.** Independence: different model.

The push `paths` list (`workflow.yml:14-28`) omits `documentation/**`, `AGENTS.md`, `glossary.md`, `license`, `.config/**`, `.tools/**`, `.githooks/**`, and `.gitignore`. `dev release` stops its walk at the first commit that touches anything outside `kanban/` (`release-command.guards.cs` Design, `LocateReleaseTargetAsync`). A documentation-only merge therefore has no CI run and blocks the next release until a manual dispatch. The last-150-commits check was not repeated. `paths-ignore: ['kanban/**']` makes the two rules one rule. Do this with or before `RR-build-config-04`, because a `global.json`-only change would otherwise skip CI too.

## RR-release-07

**Uphold.** Independence: different model.

Every building CI run publishes `bin/dev` and then calls `clean`, `build`, `test`, and `pack` through that binary (`workflow-command.cs:118-141`). Those handlers are already in the process that `dotnet run --file tools/dev-cli/dev.cs -- workflow` started. The 34-second figure is the reviewer's reading of run 51219333482 and was not re-read. Calling the handlers in process is the deletion. The caller must read `Environment.ExitCode` after each step, because Amuru does not throw on a non-zero exit. CI would stop proving the AOT publish; that proof can stay as a conditional publish when `tools/dev-cli/**` or a pin changes.

## RR-release-08

**Uphold.** Independence: different model.

`TagPinStatus.NoTag` prints "not yet tagged" and continues (`workflow-command.release.cs:67-69`). A `release` event always has a tag, so this path is break-glass or a local run. The finding's record that it has not been used is not re-checked. Constructed, as marked. Aborting on `NoTag` and naming `dev release` is the fix, and it belongs in the shared pipeline if `RR-release-03` lands.

## RR-release-09

**Uphold.** Independence: different model.

`workflow-command.cs:18` says `--ciMode`. The option is `--mode` (`:29`). `workflow-command.release-publish.cs:2,5,7` say "ciRunSummary" and "runArtifact", which are the renamed identifiers left in the prose. Someone following the first comment passes an option the command does not have. Write the real names. `RR-release-03` deletes the second file.

## RR-release-10

**Uphold.** Independence: different model.

`workflow.yml:21` (`source/Directory.Build.props`) is covered by `source/**` on line 15. Line 23 names `nuget.config`, and this repo has no such file. The release and break-glass branches run the same command (`:100-105`), and the break-glass condition is repeated at the login step (`:83`). `FindRepoRoot` in `workflow-command.release.cs:21-27` repeats `workflow-command.cs:146-160`. `checkout@v4`, `setup-dotnet@v4`, and `upload-artifact@v4` are the pinned majors (`:67,72,113,129`). The "already forced onto Node 24" claim was not re-checked. No failure today. `RR-release-04` and `RR-release-06` remove most of the workflow lines. Reuse one root helper (`RR-dev-cli-10` owns that repetition). Move the actions to their current majors.

## RR-dev-cli-01

**Uphold.** Independence: different model.

`test.cs` runs each file with `dotnet run` and never passes `--no-cache` (`test.cs:115-136`). The library reference lives only in `tests/Directory.Build.props:33`, not in a `#:project` line. The scratch-copy measurement (a broken library still reported 4 of 4, and `--no-cache` then failed) was not repeated. The code path matches that result: `dotnet run --file` fingerprints the runfile, and a `ProjectReference` injected from `Directory.Build.props` is not one of its inputs. CI starts clean, so it is not affected. Putting `#:project` in each test file fixes `dev test`, coverage, and a direct `dotnet run`. `WithNoCache()` leaves the direct run wrong. The same `Directory.Build.props` pattern in other repos was not re-tested.

## RR-dev-cli-02

**Uphold.** Independence: different model.

The loop runs every `tests/**/*.cs` file and sets `JARIBU_FILTER_TAG` on each (`test.cs:77-98, 110-113, 131-134`). Two files are tagged `Interfaces` and four are tagged `ScopeExtensions`. Jaribu fails a run whose tag selects nothing (`test-runner.summary.cs:274`). `--filter Interfaces` therefore fails the four scope files, and `--filter ScopeExtensions` fails the two interface files, even when every selected test passes. The one-file measurement was not repeated. The smallest fix that keeps the option is to run only files that declare that `[TestTag]`. Deleting the option also removes the bug. The suite runfile in `RR-dev-cli-04` fixes it too, and is not required for this bug.

## RR-dev-cli-03

**Uphold.** Independence: different model.

The CLI comment says "CA1812 stays on" (`tools/dev-cli/Directory.Build.props:10-12`). Line 25 starts from `$(NoWarn)`, and the root list already contains `CA1812` (`Directory.Build.props:59`). A build of the CLI therefore suppresses the rule the comment says is on. Tests suppress it again on their own (`tests/Directory.Build.props:16`). The library has no internal types. The combined scratch build that stayed clean with the rule on is the build-config reviewer's measurement and was not repeated. Delete the root `NoWarn` block (`RR-build-config-05`). The merge does not hide a second defect.

## RR-dev-cli-04

**Uphold.** Independence: different model.

`test.cs` is a private loop over six runfiles. DevCli ships an opt-in `test` command that expects one suite runfile. The six files already have the `#if !JARIBU_MULTI` switch, and this repo has no suite file, so the switch does nothing. The 28-second CI figure was not re-read. Adopting the shared command and deleting `test.cs` is the deletion. It depends on `RR-dev-cli-01`: the suite file needs the `#:project` line, because the shared runner has the same cache behaviour. `--coverage` stays local. If `RR-core-02` is accepted, four of the six files go away and the time saved shrinks. The "one suite is faster" sentence stays a hypothesis.

## RR-dev-cli-05

**Uphold.** Independence: different model.

`RunAsync()` is called with no token at `build.cs:46`, `format.cs:52`, `pack.cs:50`, `test.cs:65,122,136`, and `verify-samples.cs:53`, while each handler has a `CancellationToken`. `CA2016` is in the CLI `NoWarn` (`tools/dev-cli/Directory.Build.props:20,25`) with "will address where needed". The test loop does not look at the token, so a cancelled file is counted failed and the next file starts (`test.cs:86-91`). The claim that a SIGTERM sent only to `dev` leaves the `dotnet` child running was not re-tested. Pass `ct` through and remove `CA2016` from `NoWarn`.

## RR-dev-cli-06

**Uphold.** Independence: different model.

`format.cs` runs `dotnet format` on `timewarp-builder.slnx`. That solution's only project is the library (four `.cs` files). The six test files are runfiles. Ten of the eleven dev CLI files are compiled by `tools/dev-cli/Directory.Build.props`, not as a project. `dev.cs` is a solution file; whether `dotnet format` touches it was not checked. `--verbose` is declared (`format.cs:13-14`) and never read. Nothing in CI, the hooks, or the docs calls the command. `EnforceCodeStyleInBuild` plus warnings-as-errors already fails `dev build` on style warnings in the library. Delete the command. `dotnet format timewarp-builder.slnx` remains for the fixing half.

## RR-dev-cli-07

**Uphold.** Independence: different model.

`dev build` compiles only `source/timewarp-builder/timewarp-builder.csproj` (`build.cs:35-46`). An edit under `tools/dev-cli/` that breaks the CLI still leaves `dev build` and `dev test` green, because they run the existing `bin/dev`. CI compiles the CLI first, because workflow starts with `dotnet run --file tools/dev-cli/dev.cs`. Task 013 was not re-read. Building `dev.cs` from `dev build` is the direct fix. Building only when the CLI or a pin changed avoids the cost and is more code. If `RR-release-07` is accepted, CI still compiles the CLI as a runfile.

## RR-dev-cli-08

**Uphold.** Independence: different model.

The comment says two upstream files exceed 500 lines (`tools/dev-cli/Directory.Build.props:54-57`). In DevCli 4.0.0-beta.28 the longest content file is `pull-request-build-classifier.cs` at 498 lines. The other reason is still true: the repo `.editorconfig` does not apply to files compiled from `$(NuGetPackageRoot)`, which is why the target exists. Deleting the target is a hypothesis until `dev.cs` is built without it. Correct the 500-line sentence now. Delete the target only if that build is clean or needs a few `NoWarn` ids. The file is two lines under the limit, so the reason can return on the next pin.

## RR-dev-cli-09

**Uphold.** Independence: different model.

There is no `samples/` directory. The command prints "No samples directory found. Skipping sample verification." (`verify-samples.cs:25-29`). CI does not call it. Ganda's `DevCliCapabilitiesCheck` lists `verify-samples` as required unless `[ganda.audit]` sets the key false (`dev-cli-capabilities-check.cs:24-32`). Deleting the file here fails the audit. The change belongs in ganda: require the command only when `samples/` exists, or ship the command from DevCli. Then delete it here.

## RR-dev-cli-10

**Uphold.** Independence: different model.

`tools/dev-cli/endpoints/.editorconfig` is empty. `InterceptorsNamespaces` at `tools/dev-cli/Directory.Build.props:32` repeats `TimeWarp.Nuru.props` in the pinned Nuru package, which already appends `TimeWarp.Nuru.Generated`. `global-usings.cs:5,6,8,9,11,12` repeat implicit usings. `System.Globalization` and `System.Text.Json` (lines 7 and 10) do not, and the finding does not claim they do. The root check is copied in `build.cs`, `format.cs`, `pack.cs`, and `test.cs`, each typed `string?` after a throw that has already ruled null out. `RR-dev-cli-10` owns that repetition, including the two workflow copies. Delete the first three leftovers. One helper that returns `string` replaces the copies.

## RR-build-config-01

**Uphold.** Independence: different model.

Ten naming rules at `.editorconfig:215-329` are severity `warning`, including "ALL fields (including private) should be PascalCase". Line 427 sets `dotnet_diagnostic.IDE1006.severity` to `none`, which is the diagnostic those rules report. A private field named `_count` therefore builds clean. The probe that stayed silent until line 427 was `warning`, and stayed silent when the line was deleted, is the reviewer's measurement. Current code follows the rules. Set line 427 to `warning`.

## RR-build-config-02

**Uphold.** Independence: different model.

The pins are `Microsoft.CodeAnalysis.NetAnalyzers` 11.0.101 and `Microsoft.CodeAnalysis.CSharp.CodeStyle` 5.12.0 (`Directory.Packages.props:25-26`), the same versions SDK 11.0.101 carries. Referencing the packages is what turns the SDK copies off, so `EnableNETAnalyzers` and `EnforceCodeStyleInBuild` (`Directory.Build.props:44-45`) have no effect while the packages are referenced. The full rule lists were not compared, here or in the boundary review. The probe that produced the same IDE0008 and CA1707 errors without the packages is the reviewer's measurement. The CodeStyle 5.13.0 / CS9057 failure is why `.editorconfig:431-433` exists. Delete the two references, the two pins, and the ceiling, together with `RR-build-config-04`. A floating SDK without a recorded version would move the rules.

## RR-build-config-03

**Uphold.** Independence: different model.

`Directory.Build.props:43` sets `WarningLevel` to 5 while `TreatWarningsAsErrors` is true. For `net11.0` the SDK default level is higher, so warnings added after the level-5 wave are never raised and never fail the build. The CS8981 probe is the reviewer's measurement and was not repeated. The combined scratch build was clean with the line removed, so current code has none of those warnings. Delete the line.

## RR-build-config-04

**Uphold.** Independence: different model.

There is no `global.json`. CI asks for `11.0.x` (`workflow.yml:74`). `AnalysisLevel` is `latest-all` and warnings are errors (`Directory.Build.props:42,47`), so a newer SDK in that band can fail a build that did not change code. No such failure was found. Nothing in the props, the workflow, the audit check list, or task 029 says whether the SDK should float. Record a version and a roll-forward in `global.json` and have CI read it, or say in a comment beside line 47 that floating is the intent. Do this with `RR-build-config-02` and with `RR-release-06`.

## RR-build-config-06

**Uphold.** Independence: different model.

`.gitignore:23` is `[Rr]elease/`, and the same block ignores `log`, `logs`, `packages`, and several architecture names anywhere in the tree (`:21-31`). This review's `boundaries/release/` was left out of the launcher's commit for that reason (`state.md`, Failures). Output here is `bin/`, `obj/`, and `artifacts/`, which have their own lines. Delete the build-folder lines that name ordinary directories. A shared baseline in ganda is the place that fixes the other repos. The rest of the Visual Studio template is unused here, and deleting it can be the same change.

## RR-build-config-07

**Uphold.** Independence: different model.

Line 127 sets `csharp_style_prefer_null_check_over_type_check` to `true:warning`. Line 157 sets the same option to `true` and drops the severity. Lines 64-66 set three options to `true:suggestion`. Lines 151, 153, and 161 repeat them as `true` and drop the severity. The IDE0150 measurement (clean until line 157 was removed) was not repeated. The mechanism is the later assignment in the same section. `TWA002` at line 421 is not an id in the pinned analyzer: the DLL contains `TWA0023`, and a search for a terminated `TWA002` string found none. `RCS1018` is `warning` at line 369, and `dotnet_style_require_accessibility_modifiers` is `silent` at line 61, so the diagnostic has nothing to report. The GlobalUsingsAnalyzer lines and the missing document reference do not configure a rule this repo runs. Delete the cancelling and dead lines. For `RCS1018`, set the option or delete the line.

## RR-build-config-08

**Uphold.** Independence: different model.

The generated-file `Compile Remove` (`Directory.Build.props:34-37`) targets `artifacts/generated/`, which is outside the project folders. `ReportAnalyzer` reports analyzer time, not diagnostics (`:49-50`). Line 51 repeats `TreatWarningsAsErrors` from line 42. The preview-SDK suppression (`:12-13`) applies to a released SDK. `RepositoryName` and `SolutionFile` (`msbuild/repository.props:4,6`) have no reader in this repo. `BannedSymbols.txt:2` says "the amuru skill"; the skill is `tw-amuru`, and the audit requires that sentence, so the text change belongs in ganda.

The DevCli comment is staler than "the package ships more". `TimeWarp.Nuru.DevCli.props` compiles `content/any/endpoints/*.cs`. In beta.28 that directory also contains `doctor-command.cs`, `audit-command.cs`, and three benchmark commands, so this repo's `dev` compiles them. `Directory.Packages.props:11` and `dev.cs:6-8` still name only clean, check-version, release, and self-install. Correct those comments. Narrowing the wildcard is a separate choice and was not tested.

## RR-docs-01

**Uphold.** Independence: different model.

`AGENTS.md:5-8` tells an agent to run `dotnet test`. `timewarp-builder.slnx` has one project, the library, and the tests are Jaribu runfiles. `dotnet test` on that solution restores the library and runs nothing. The parenthetical "if any test projects exist" does not say that none exist. `dotnet build` on the same solution does not build the tests or the dev CLI, and a Debug build also writes the Debug package in `RR-core-01`. The scratch-copy exit code was not repeated. Replace the block with `dev build`, `dev test`, and `dev pack`, and name `dotnet run --file tools/dev-cli/dev.cs -- self-install` for a fresh clone.

## RR-docs-02

**Uphold.** Independence: different model.

`releasing.md:39-40` says the version is 2.0.0 and the release is still to be cut. `source/Directory.Build.props:8` is `2.1.0-beta.4`. Lines 71-76 say guard 8 does not check that the artifact can be downloaded, and lines 78-123 give a manual check. DevCli beta.28 `DescribeUnreleasableRun` skips a run with no live `Packages-*` (`ci-run-promotion.cs:160-174`), and `CheckTargetAttestedAsync` is a further guard (`release-command.cs:323`, `release-command.guards.cs:19-21`) that the guide's list of eight does not mention. Line 17 says every pull request runs the full pipeline. `workflow-command.cs:109-114` returns without building when the classifier says so. Delete the manual artifact procedure and the repeated condition at lines 137-139. Add the attestation guard. Drop the version sentence. Do this with open task 023, and with `RR-release-05` if that is accepted. A short guide that points at `dev release --dry-run` has less to go stale.

## RR-docs-03

**Uphold.** Independence: different model.

`PackageProjectUrl` is `https://timewarp.software/projects/timewarp-builder/` (`source/Directory.Build.props:14`). Fetched on 2026-12-23, that URL returns the site's "Page not found" page. `https://timewarp.software/packages/timewarp.builder/` returns the package page and names 2.1.0-beta.3. Point `PackageProjectUrl` at the package page. Publishing a project page is the other fix, and it is work in another repo. The audit check that writes `/projects/{repo}/` without requesting the page is the recurrence, and it is a proposed change to ganda.

## RR-docs-05

**Uphold.** Independence: different model.

`readme.md:6` and `:126` link to the relative path `license`. The packed readme is the nuget.org page, and a relative link there has no base. The empty-address measurement on nuget.org was not repeated. The package page fetched from timewarp.software still shows those relative links in the packed readme. Ramani references the package from five projects and is not in the "Used by" list (`readme.md:111-114`). Use the absolute license URL. Add Ramani, or delete the list.

## RR-docs-06

**Uphold.** Independence: different model.

The Ubuntu tools guide is unrelated to this repository and is the line-cap baseline's only entry. The February 2026 release-readiness review still describes 1.0.0-beta.1 (no tests, wrong repository name). `documentation/.gitkeep` keeps a folder that now contains `releasing.md`. An agent that searches the repo can still read "zero tests". Delete the three files and the baseline entry. Task 001 and git history keep the review.

## RR-x-01

**Uphold.** Independence: different model.

`test.cs` does not pass a configuration, on the plain path or the coverage path (`:121` is `dotnet run` with no `-c`, `:127-136` the same). `build` and `pack` default to Release. After `RR-core-01`, CI would test a Debug build and publish a Release build. The scratch-copy configuration check is the synthesis measurement and was not repeated. The release text says "Only tested CI artifacts are published" (`workflow-command.release.cs:169`). Changing that sentence would record the gap. Passing Release in both test calls closes it. The risk is small for this library, and the fix is still the right one. It does not replace `RR-core-01`: a test file run directly would still write a Debug package while `GeneratePackageOnBuild` is unconditional.

## RR-x-02

**Uphold.** Independence: different model.

The root sets `GenerateDocumentationFile` so IDE0005 can run (`Directory.Build.props:24-25`). The library and the CLI set it back to `false` (`timewarp-builder.csproj:17`, `tools/dev-cli/Directory.Build.props:37`). `.editorconfig` gives IDE0005 no severity. An unused `using` is therefore not reported. The scratch builds are the synthesis measurement. TW0007 already rejects a `using` outside `global-usings.cs`. Delete the three settings. Turning IDE0005 on would add a second check for a case TW0007 already covers.

Status: complete
