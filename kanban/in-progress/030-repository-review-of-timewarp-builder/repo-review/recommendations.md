# Recommendations

- Written by: claude-opus-5-6 / 291f704a-8b95-4f71-9d28-92e1314a0005
- Snapshot: `1a1eaf9f3` (`scope.md`)
- Built from the 33 Accept and 8 Revise rows in `disposition.md`, using its revised text. Fix details that are not
  repeated here are in the boundary file that `findings.md` links for each ID.
- **This is a proposal.** Nothing is filed. T numbers are only labels.

## Decide first

**Should `TimeWarp.Builder` stay as a shared package?** (RR-core-03; the facts are in `disposition.md`, Escalated.)
Disposition recommends retiring it, unless a planned use needs the interfaces as types. The table writes "Keep" under
Depends on for every task that is only worth doing if the package stays.

| Answer | What to do |
|--------|------------|
| Keep | All 18 tasks. Record the reason in the Design region of `i-builder.cs`; that edit fits in T2. |
| Retire | T1, T13, T14, T17 and T18. Drop the other 13, open task 023 and backlog task 005. The retirement itself needs its own tasks in Nuru, Terminal, Ramani and here, which this file does not list. |
| Not decided yet | T1, T13, T14, T17 and T18 can start now. |

**T1 should not wait.** The three published 2.1.0 betas contain Debug builds. The fix reaches users only when a new version
is released, and releasing is a separate request.

## Candidate tasks

Listed so that every task comes after the ones it depends on.

| # | Task | Repo | Depends on | Findings |
|---|------|------|------------|----------|
| T1 | Ship a Release build, with correct package metadata | builder | none | RR-core-01, RR-core-07, RR-docs-03 |
| T2 | Delete the scope extensions and correct the readme | builder | Keep | RR-core-02, RR-core-04, RR-core-05, RR-core-06, RR-docs-05 |
| T3 | Make `dev test` test the current code, in Release | builder | Keep, T2 | RR-dev-cli-01, RR-dev-cli-02, RR-dev-cli-04, RR-x-01 |
| T4 | Split the CI workflow by permission and simplify it | builder | Keep | RR-release-04, RR-release-05, RR-release-06, RR-release-10 |
| T5 | Run the CI steps in process and refuse a Debug package | builder | Keep, T1, T3 | RR-release-02, RR-release-07 |
| T6 | Fix the release command's wrong message, missing refusal and comments | builder | Keep | RR-release-01, RR-release-08, RR-release-09 |
| T7 | Pin the SDK and delete the two duplicate analyzer packages | builder | Keep, T4 | RR-build-config-02, RR-build-config-04 |
| T8 | Turn on the checks the config claims, and delete the settings that do nothing | builder | Keep | RR-build-config-01, RR-build-config-03, RR-build-config-07, RR-dev-cli-03, RR-x-02 |
| T9 | Trim the dev CLI and pass cancellation on | builder | Keep, T3, T5, T6 | RR-dev-cli-05, RR-dev-cli-06, RR-dev-cli-08, RR-dev-cli-09, RR-dev-cli-10 |
| T10 | Delete repeated settings, unused files and broad ignore rules | builder | Keep | RR-core-08, RR-build-config-06, RR-build-config-08, RR-docs-06 |
| T11 | Give `AGENTS.md` commands that work | builder | Keep | RR-docs-01, RR-dev-cli-07 |
| T12 | Cut the outdated part of the release guide (widen open task 023) | builder | Keep, T4 | RR-docs-02 |
| T13 | Ship the release pipeline in DevCli | nuru | none | RR-release-03 |
| T14 | Fix configuration and caching in DevCli's test runner | nuru | none | RR-dev-cli-01, RR-dev-cli-04 |
| T15 | Adopt the shared release pipeline and delete the local copy | builder | Keep, T5, T6, T13 | RR-release-03 |
| T16 | Adopt the shared `test` command and delete `test.cs` | builder | Keep, T3, T14 | RR-dev-cli-04 |
| T17 | Correct three audit rules that cause bad results here | ganda | none | RR-docs-03, RR-dev-cli-09, RR-build-config-08 |
| T18 | Add audit checks for defects that several repos share | ganda | none | RR-core-01, RR-dev-cli-01, RR-release-04, RR-build-config-03, RR-build-config-06 |

**Fixes nobody challenged.** The challenger upheld every finding, but disposition then changed some fixes. Those new
fixes are in T3 (coverage and `--filter`), T5 (no publish in CI), T9 (RR-dev-cli-08, -09), T10 (`AGENTS.md`, and the
three comments) and T11 (RR-dev-cli-07). Check them with a little more care.

## Task details

### T1. Ship a Release build, with correct package metadata

All in `source/Directory.Build.props`:

- Delete `GeneratePackageOnBuild` (line 20). `dev pack` already packs.
- Set `PackageProjectUrl` (line 14) to `https://timewarp.software/packages/timewarp.builder/`.
- Set `ContinuousIntegrationBuild` for Release builds in CI, as timewarp-terminal does in its
  `source/Directory.Build.props:22-23`.

**Done when:** after build, test and pack run in that order, the DLL inside the package is a Release build.

### T2. Delete the scope extensions and correct the readme

- Delete `scope-extensions.cs`, its four test files, and the composing test at `tests/i-nested-builder.done.cs:59-72`.
- Remove the mentions in `timewarp-builder.csproj:6-7`, `readme.md` and `AGENTS.md:25`.
- In `i-nested-builder.cs:10-11` and `readme.md`, replace the Nuru example with the tested `RobotBuilder`.
- In `readme.md`, link the license by its full GitHub URL and delete the list of packages that use this one.

This removes public API that stable 1.1.0 shipped. The next version is already a new major one (2.1.0-beta.4).

### T3. Make `dev test` test the current code, in Release

- Move the library reference from `tests/Directory.Build.props:33` to a `#:project` line in each test file. Only two are
  left after T2.
- Pass Release when running tests.
- Delete `--filter` and `--coverage` from `test.cs`. With coverage go the argument at `workflow-command.cs:133`, the
  upload step at `workflow.yml:110-117`, and `.config/dotnet-tools.json`, whose only entry is `dotnet-coverage`.
- Set `ci-code-coverage.severity = off` in `.editorconfig`, with a reason and the task id.

**Why it needs T2:** without the scope extensions the library has no code to cover, so coverage can go.
**Done when:** after a passing run, breaking the library makes the next `dev test` fail.

### T4. Split the CI workflow by permission and simplify it

- Two jobs. `ci` has `contents: read`. `release` handles releases, break-glass and the probe, and is the only one with
  `id-token: write`. It also needs `contents: read` and `actions: read`.
- Delete the artifact prune and keep packages for 90 days.
- Replace the push `paths` list with `paths-ignore: ['kanban/**']`.
- Move the actions to their current major versions.

**Check on nuget.org:** the trusted-publishing policy was never read. If it names a GitHub environment, the release job
must use it. Run the probe after the merge.

### T5. Run the CI steps in process and refuse a Debug package

- Call the `clean`, `build`, `test` and `pack` handlers directly, and read `Environment.ExitCode` after each. Delete
  `SelfInstallAsync`, `RunDevStepAsync` and `DevBin`.
- After pack, call DevCli's `ReadPackedAssemblyBuildInfo` and fail unless the DLL is an optimized Release build.

**Why it needs T1 and T3:** the package check fails until T1 lands, and T3 removes the coverage argument from the same steps.
**Done when:** a failing test still fails the CI run, and a
Debug package does too.

### T6. Fix the release command

- Use `CheckVersionAbort.FormatAbortReason` at `workflow-command.release.cs:131-135`.
- Abort on `NoTag` (`:67-69`) and name `dev release` as the remedy.
- Correct the comments in `workflow-command.cs:18` and `workflow-command.release-publish.cs:2,5,7`.

T15 later deletes most of this code. The fix is a few lines, so it should not wait for that.

### T7. Pin the SDK and delete the two duplicate analyzer packages

- Add a `global.json` with `11.0.100` and `latestFeature`, as Nuru, Terminal and Ramani have. Have CI read it with
  `global-json-file`, as Terminal does.
- Delete `Microsoft.CodeAnalysis.NetAnalyzers` and `Microsoft.CodeAnalysis.CSharp.CodeStyle`: the references, the pins, and
  the ceiling with its comment at `.editorconfig:432-433`.

**Why it needs T4:** today's push filter does not list `global.json`, so changing only that file would get no CI run on
master. The full rule lists were never compared, so expect a few rule differences.

### T8. Turn on the checks the config claims, and delete the settings that do nothing

- Set IDE1006 to `warning` (`.editorconfig:427`).
- Delete `WarningLevel` (`Directory.Build.props:43`) and the shared `NoWarn` block (`:53-59`).
- Delete the three `GenerateDocumentationFile` settings.
- Delete the repeated and unused `.editorconfig` lines listed under RR-build-config-07, including `RCS1018`.
- Let `ganda repo audit --fix` lower the suppression baseline.

**Risk is low:** a scratch build with the first two changes was clean. Removing `.editorconfig:157` was not built across the
repo and may report IDE0150.

### T9. Trim the dev CLI and pass cancellation on

- Delete `format.cs` and `verify-samples.cs`, and their names at `dev.cs:9`.
- Set `dev-cli-capabilities.require-verify-samples = false` under `[ganda.audit]`, with a reason and the task id. No org
  repo uses this setting yet, so confirm it with an audit run.
- Pass the cancellation token to each remaining `RunAsync`, and stop suppressing `CA2016`. The CLI has not been built with
  that rule on, so it may report more.
- Use one repository-root helper in every command, including the workflow files.
- Delete the empty `endpoints/.editorconfig`, the extra interceptor namespace, and the six repeated usings.
- Remove the 500-line reason from the comment at `tools/dev-cli/Directory.Build.props:54-56`. Keep the target.

It comes after T3, T5 and T6 because it edits the same files.

### T10. Delete repeated settings, unused files and broad ignore rules

- Delete the settings listed under RR-core-08 and RR-build-config-08, and `source/timewarp-builder/global-usings.cs`.
  Update `AGENTS.md:23`, which names that file.
- In the three comments that list DevCli's commands, say that the package supplies them and drop the list.
- Delete the `.gitignore` rules for ordinary folder names (`release`, `log`, `packages` and the others listed under
  RR-build-config-06).
- Delete the two `.agent/workspace` reports, `documentation/.gitkeep`, and the line-cap baseline entry.

### T11. Give `AGENTS.md` commands that work

- Replace the `dotnet` block with `dev build`, `dev test` and `dev pack`, plus the self-install command for a fresh clone.
- Add: after changing `tools/dev-cli/` or a package pin, run
  `dotnet run --file tools/dev-cli/dev.cs -- self-install`.

### T12. Cut the outdated part of the release guide

Add this to open task 023, which already edits the same guide, instead of filing a second task.

- Delete `releasing.md:71-123` and `137-139`. Keep one paragraph on what to do when guard 8 refuses.
- Add guard 9 (attestation). Remove the version sentence, and use `v{Version}` on line 200.

**Why it needs T4:** the guide should describe artifact retention after the prune is gone.

### T13. Ship the release pipeline in DevCli

In timewarp-nuru. Fifteen org repos carry a copy of this pipeline. The shared one, with tests there, should include the correct
abort reasons (RR-release-01), the refusal when there is no tag (RR-release-08), and the Debug-package check
(RR-release-02).

### T14. Fix configuration and caching in DevCli's test runner

In timewarp-nuru. `JaribuDevTestRunner` passes no configuration, so it cannot test a Release build. It also does not pass
`--no-cache`, so it can reuse an old library build when the reference comes from a `Directory.Build.props`. That second
problem was measured here but not in repos that use the shared runner, so test it there first.

### T15. Adopt the shared release pipeline

Delete the three `workflow-command.release*.cs` files (574 lines) and call DevCli's version.

### T16. Adopt the shared `test` command

Delete `test.cs` and add the suite runfile DevCli expects. This is the least valuable task on the list: only two test files
remain after T2. Skip it if the result is not smaller than the trimmed `test.cs`.

### T17. Correct three audit rules

In timewarp-ganda:

- `nuget-package-urls` writes a `/projects/{repo}/` address without checking that the page exists. Write the
  `/packages/` form.
- Require `verify-samples` only when a repo has a `samples/` folder. The setting in T9 can then be removed.
- The required `BannedSymbols.txt` text names the `amuru` skill. It is now `tw-amuru`.

### T18. Add audit checks for defects that several repos share

In timewarp-ganda. Split it when filing if one check is contentious.

| Check | Evidence that it is shared |
|-------|----------------------------|
| No unconditional `GeneratePackageOnBuild` | 7 org repos set it that way |
| No `ProjectReference` in a `Directory.Build.props` that applies to runfiles | 5 org repos have one in `tests/`; the false pass was measured only here |
| No `id-token: write` on a job that runs for pull requests | 24 org workflow files contain both; whether it is the same job was not checked |
| No `WarningLevel` in the root props file | 11 org repos set it |
| A shared `.gitignore` baseline without ordinary folder names | 29 of 33 org repos have the `[Rr]elease/` rule |

Fix this repo first (T1, T3, T4, T8 and T10), or a new check will fail its audit. If the package is retired, only T1 applies.

## Order of work

1. **Now:** T1.
2. **After a Keep decision:** T2, T4, T6, T8, T10 and T11 in any order.
3. **Then:** T3, T7 and T12.
4. **Then:** T5, followed by T9.
5. **When the Nuru work has shipped:** T15 and T16.

T13, T14, T17 and T18 are in other repos and can run at any time, apart from the T18 note above.

**Tasks that edit the same files.** Run these one after another to avoid merge conflicts:

- `.editorconfig`: T3, T7, T8, T9
- `Directory.Build.props`: T7, T8, T10
- `Directory.Packages.props`: T7, T10
- `workflow.yml`: T3, T4, T7
- `workflow-command.cs`: T3, T5, T6, T9
- `AGENTS.md`: T2, T10, T11
- `source/Directory.Build.props`: T1, T10
- `timewarp-builder.csproj`: T2, T8, T10
- `tests/Directory.Build.props`: T3, T10
- `dev.cs` and `tools/dev-cli/Directory.Build.props`: T8 (the second only), T9, T10

## Prevention ideas not proposed as tasks

The boundary files suggest more audit checks: `IDE1006 = none`, options repeated in `.editorconfig`, a missing `global.json`,
`ContinuousIntegrationBuild`, relative links in a packed readme, `dotnet test` in `AGENTS.md`, action versions, and the two
analyzer packages. They are left out because each guards a small or rare defect. They stay on record in the boundary files.

Status: complete
