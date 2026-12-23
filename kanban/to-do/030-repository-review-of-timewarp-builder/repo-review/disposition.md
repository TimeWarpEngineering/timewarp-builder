# Disposition

- Written by: claude-opus-5-6 / 17cae143-adc1-413b-b628-4978d5c6afd5. This session wrote every row below.
- **Independence:** this session raised none of these findings and did not challenge them. It runs the same model
  that raised all 42 (claude-opus-5-6), so it is not a third opinion. The challenge came from a different model
  (grok-4.7).
- Snapshot: `1a1eaf9f3` (`scope.md`). Nothing outside `kanban/` has changed in the source checkout since.
- Challenge: `challenge/round-1/grok-01a2a2e5.md` upheld all 42 and raised no miss, so there was no round 2.
- Checks run here: most of the cited source was read again, along with the ganda and DevCli code that the fixes depend
  on. Two searches were repeated across the org checkouts on this machine, and two public links were requested. Nothing
  was built or tested.

## Result

| Verdict | Count | Findings |
|---------|-------|----------|
| Accept | 33 | all others |
| Revise | 8 | RR-core-08, RR-release-07, RR-dev-cli-02, RR-dev-cli-04, RR-dev-cli-07, RR-dev-cli-08, RR-dev-cli-09, RR-build-config-08 |
| Escalate | 1 | RR-core-03 (`human`) |
| Reject | 0 | |

No verdict disputes that a finding is real. The eight revisions change a fix or a detail. Five of them choose a
different fix from the challenger's (RR-dev-cli-02, -04, -07, -08 and -09), and each quotes the challenger. Revised text
is under **Revised findings**, and that text is what recommendations use. The new fixes were not challenged.

The merged rows RR-build-config-05 and RR-docs-04 have no verdict of their own. They follow RR-dev-cli-03 and
RR-core-06.

## Verdicts: `core`

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-core-01 | Accept | `source/Directory.Build.props:20` packs on every build, and the tests build Debug between `build` and `pack` (`workflow-command.cs:128-138`). Synthesis reproduced it and the challenge read Debug in all three betas. Delete the line; the challenge agrees that is smaller than limiting it to Release. |
| RR-core-02 | Accept | The lambda-call search was repeated here and found no caller outside this repo, ganda's own copy, and jenzi's copies of these files. Seven projects reference the package, not six (challenge). Delete the methods, their tests, and the readme section. |
| RR-core-03 | Escalate | Reason: `human`. The fact is settled and the remedy is not: keep the package or retire it. See **Escalated**. |
| RR-core-04 | Accept | `Run` takes `Action<T>` (`scope-extensions.cs:40`), so a returned task is dropped. RR-core-02 closes it, so it needs no task of its own. |
| RR-core-05 | Accept | `Apply` changes a copy of a struct (`scope-extensions.cs:27-32`). Constructed: nobody calls it. RR-core-02 closes it, so it needs no task of its own. |
| RR-core-06 | Accept | As restated in `synthesis.md`. Nuru's `Map` overloads take a pattern or a function, never a handler as well (`nuru-app-builder.routes.cs:57,63`; `endpoint-builder.cs:96,99`). Use the tested `RobotBuilder` example. RR-core-02 removes the other two. |
| RR-core-07 | Accept | Nothing in the repo sets `ContinuousIntegrationBuild`, and the Source Link block is at `source/Directory.Build.props:23-28`. Small. Do it with RR-core-01. |
| RR-core-08 | Revise | The repeated settings are real. The evidence for one was wrong and `AGENTS.md` needs an edit too. |

## Verdicts: `release`

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-release-01 | Accept | `workflow-command.release.cs:131-135` gives one fixed reason for every failure. The pinned DevCli has `CheckVersionAbort.FormatAbortReason`, and this repo does not call it. Fix it here now; do not wait for RR-release-03. |
| RR-release-02 | Accept | Step 5 compares file names only (`workflow-command.release.cs:214-237`). `ReadPackedAssemblyBuildInfo` is in the pinned DevCli, and only Nuru calls it. Land it with or after RR-core-01, because it fails until then. |
| RR-release-03 | Accept | The search was repeated: the same 15 repos call `OrderCandidateRuns`, plus timewarp-architecture's template. The shared pipeline has to be built in timewarp-nuru first. This repo's part is adopting it and deleting its three files. |
| RR-release-04 | Accept | One job serves pull requests and holds `id-token: write` (`workflow.yml:56-63`). Split the job. The nuget.org policy itself is still unverified, and the split is right whatever it says. |
| RR-release-05 | Accept | The prune (`workflow.yml:136-170`) and 7-day retention (`:134`) can remove a package before it is released, to save about 20 KB. Delete the prune, keep packages for 90 days, and use `actions: read`. |
| RR-release-06 | Accept | The `paths` list (`workflow.yml:14-28`) and `dev release` use different rules. Use `paths-ignore: ['kanban/**']`. ganda's `workflow-file` check allows a filter on `push` (`workflow-file-check.cs`). |
| RR-release-07 | Revise | The wasted build is measured. The finding left open whether CI should still prove the AOT publish; the revision decides that. |
| RR-release-08 | Accept | `NoTag` prints a line and continues (`workflow-command.release.cs:67-69`). Constructed, so it blocks nothing. The local fix is to abort there and name `dev release`. |
| RR-release-09 | Accept | `workflow-command.cs:18` says `--ciMode`; the option is `--mode` (`:29`). Correct the words in both files. |
| RR-release-10 | Accept | The two release branches run the same command (`workflow.yml:100-105`), and lines 21 and 23 of the filter do nothing. RR-release-04 and RR-release-06 remove most of it. What remains is moving the actions to current versions. |

## Verdicts: `dev-cli`

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-dev-cli-01 | Accept | The library reference is only in `tests/Directory.Build.props:33`, which `dotnet run` does not check for changes. The false pass was measured on one test file. Put a `#:project` line in each test file, which also fixes running a file directly. |
| RR-dev-cli-02 | Revise | The bug is real. The smallest fix is to delete the option, and it does not need to wait for RR-dev-cli-04. |
| RR-dev-cli-03 | Accept | As restated in `synthesis.md`. The root `NoWarn` (`Directory.Build.props:59`) includes `CA1812`, and `tools/dev-cli/Directory.Build.props:25` inherits it while line 10 says the rule is on. Delete root lines 53-59. |
| RR-dev-cli-04 | Revise | The duplication is real, but DevCli's runner cannot replace this command yet without losing something. Trim the local command first. |
| RR-dev-cli-05 | Accept | No handler passes its token, and `CA2016` is suppressed (`tools/dev-cli/Directory.Build.props:20,25`). RR-dev-cli-06 and RR-dev-cli-09 delete two of the five files, so do those first. Nobody has built the CLI with `CA2016` on, so other reports may appear. |
| RR-dev-cli-06 | Accept | `timewarp-builder.slnx` has one project, and nothing calls `dev format`. Delete the command. The solution also lists `dev.cs` as a file; whether `dotnet format` reads it was not checked, and it does not change the verdict. |
| RR-dev-cli-07 | Revise | `dev build` does miss a broken CLI, but `ganda repo attest` now catches it. A line in `AGENTS.md` is enough. |
| RR-dev-cli-08 | Revise | Only the comment is wrong. Task 013 shows the target is still needed, so keep it. |
| RR-dev-cli-09 | Revise | The command can be deleted here now. The audit has a setting for this. |
| RR-dev-cli-10 | Accept | Small leftovers, all confirmed by the challenge. Do it after RR-dev-cli-06 and RR-dev-cli-09, which delete one of the copied root checks and one more file to edit. |

## Verdicts: `build-config`

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-build-config-01 | Accept | `.editorconfig:427` turns off IDE1006, which is what the rules at `:215-329` report through. Set it to `warning`. Deleting the line was measured and is not enough. |
| RR-build-config-02 | Accept | The packages hold the same analyzer versions as SDK 11.0.101 and turn the SDK's copies off. Delete both, their pins, and the ceiling at `.editorconfig:432-433`. The full rule lists were never compared, so the task should expect a few differences. Needs RR-build-config-04. |
| RR-build-config-03 | Accept | `Directory.Build.props:43` holds the level at 5, and the SDK default for `net11.0` is 11. Delete the line. The combined scratch build was clean without it. |
| RR-build-config-04 | Accept | No source says whether the SDK may float. RR-build-config-02 needs an answer, so add a `global.json`. Nuru, Terminal and Ramani use `11.0.100` with `latestFeature`; ganda pins an exact version. Have CI read the file. |
| RR-build-config-06 | Accept | `.gitignore:23` hid this review's own `boundaries/release/` folder (`state.md`, Failures). Delete the ordinary folder names here. A shared baseline for the other repos belongs in ganda. |
| RR-build-config-07 | Accept | Line 157 repeats line 127 without its severity, and the other lines do nothing. For `RCS1018` (`:369`), delete the line, which keeps today's behavior. The repo was not built without line 157, so check for IDE0150 errors. |
| RR-build-config-08 | Revise | The leftovers are real. The stale DevCli list is in three places, not one. |

## Verdicts: `docs` and cross-boundary

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-docs-01 | Accept | The solution has no test project, so `dotnet test` (`AGENTS.md:8`) runs nothing and exits 0. Replace the block with the `dev` commands. |
| RR-docs-02 | Accept | The guide tells people to do by hand what guard 8 now does, and leaves out the attestation guard. Do it with open task 023, after RR-release-05. |
| RR-docs-03 | Accept | Requested again on 2026-12-23: the current URL returns 404 and `https://timewarp.software/packages/timewarp.builder/` returns 200. Use the second in `source/Directory.Build.props:14`. |
| RR-docs-05 | Accept | `readme.md:6,126` use a relative link that has no base on nuget.org. Use the full GitHub URL. Delete the list of users, because it goes stale with each new one. |
| RR-docs-06 | Accept | Neither report describes the repo today, and one is the only line-cap exemption. Delete the three files and the baseline entry. |
| RR-x-01 | Accept | `test.cs:121,127` pass no configuration, so the tests run on a Debug build. Pass Release. It adds to RR-core-01 and does not replace it. |
| RR-x-02 | Accept | The root setting (`Directory.Build.props:24-25`) exists for IDE0005, which has no severity anywhere, and two of the three projects turn it off again. Delete all three settings. |

## Revised findings

### RR-core-08

The four repeated settings stand, with these corrections:

- `source/Directory.Build.props:19` repeats the root's `PackageOutputPath` (`Directory.Build.props:10`), as the
  boundary file says. The challenge calls it a repeat of `ImplicitUsings`, which is a slip. That is what makes
  `global-usings.cs:5` and the two test usings redundant.
- `IsAotCompatible` turns both analyzers on, but by two routes. The AOT one reads it directly. The trim one reads
  `IsTrimmable`, which `Microsoft.NET.Publish.targets:24` sets from it (challenge).

**Fix:** delete the lines and `global-usings.cs`, and edit `AGENTS.md:23`, which names that file.

### RR-release-07

**Fix:** call the `clean`, `build`, `test` and `pack` handlers in process, and read `Environment.ExitCode` after each
one. Delete `SelfInstallAsync`, `RunDevStepAsync` and `DevBin`. Do not add a conditional AOT publish to CI.

**Why no publish in CI:** CI uses `bin/dev` only to run these four steps. The publish is already proved locally. Before
`ganda repo attest` signs a tree, it rebuilds `bin/dev` if the CLI's inputs have changed, and refuses to sign when that
fails (timewarp-ganda `dev-binary-attest-gate.cs:5-14,43-62`, `dev-cli-currency.cs:8-12`). That build is `self-install`, or a
cached binary built earlier from the same inputs. `dev release` requires the signature. The cost is that a change pushed
without attestation gets no publish check in CI.

### RR-dev-cli-02

**Fix:** delete the `--filter` option from `test.cs` (lines 10, 18-19, 110-113 and 131-134, and the parameter). Nothing
in this repo calls it, and there are only two tags. RR-core-02 then leaves one.

The boundary file made RR-dev-cli-04 the first choice. The challenge says "the smallest fix that keeps the option is to
run only files that declare that `[TestTag]`". That works, but adds code for an option nobody uses. It also says that
deleting the option removes the bug.

### RR-dev-cli-04

**Opportunity. `test.cs` is larger than this repo needs.** Moving to DevCli's `test` command should wait. The challenge
disagrees: "Adopting the shared command and deleting `test.cs` is the deletion."

- **Why wait:** DevCli's `JaribuDevTestRunner` passes no configuration (`jaribu-dev-test-runner.cs:76-79`), so adopting it
  now would undo RR-x-01. It would also need a new suite file and a separate coverage runner. RR-core-02 leaves two
  test files, so there is little time to save.
- **Fix now:** delete `--filter` (RR-dev-cli-02).
- **Fix with RR-core-02:** delete `--coverage` too. The library would then be two interfaces, which contain no code to
  cover. That also removes `RunWithCoverageAsync`, the argument at `workflow-command.cs:133`, the upload step at
  `workflow.yml:110-117`, and the `dotnet-coverage` pin in `.config/dotnet-tools.json`. The audit's
  `ci-code-coverage` check then needs `ci-code-coverage.severity = off` in `.editorconfig` with a reason and a task id.
  timewarp-build-tasks already does this.
- **Later, in timewarp-nuru:** let the shared runner take a configuration. Adopt it here after that.
- **Not challenged:** the coverage part is new in this file.

### RR-dev-cli-07

**Opportunity. `dev build` passes when the dev CLI does not compile, and nothing in the repo says so.**

- **What changed:** the title says no local command except `self-install` compiles the CLI. `ganda repo attest` does too,
  when the CLI's inputs have changed, and it refuses to sign if that build fails (sources under RR-release-07). So a broken CLI
  is normally caught before a pull request, not only in review or CI.
- **Still true:** `build.cs:35` builds only the library. In tasks 013 and 027 `dev build` stayed clean while the CLI was
  broken. A reviewer caught the first. The implementer caught the second by running `self-install`.
- **Fix:** no code change. When RR-docs-01 rewrites the commands in `AGENTS.md`, add: after changing `tools/dev-cli/` or a
  package pin, run `dotnet run --file tools/dev-cli/dev.cs -- self-install`.
- **Dissent:** the challenge says "Building `dev.cs` from `dev build` is the direct fix." It is, but every build would then
  compile the CLI to catch something that attest already catches.

### RR-dev-cli-08

**Opportunity (drift). The comment on the analyzer exemption gives a reason that is no longer true.**

- `tools/dev-cli/Directory.Build.props:54-56` says two upstream files exceed 500 lines. The longest file in beta.28 is 498.
- **The target is still needed.** The repo's `.editorconfig` does not reach package files. Task 013's Results say the
  target let the repo drop `RCS1194`, `CA5399` and several `IDE*` ids from `NoWarn`. Deleting it would bring those back,
  for all of this CLI's own code too. The next DevCli update could also pass 500 lines again.
- **Fix:** remove the 500-line sentence and keep the target. The challenge would delete it "only if that build is clean or
  needs a few `NoWarn` ids". Task 013 already shows that some ids would return, so no trial build is needed.
- **Recurrence:** DevCli could ship the exemption with the files it applies to.

### RR-dev-cli-09

**Fix:** delete `verify-samples.cs` and the name at `dev.cs:9`, and add
`dev-cli-capabilities.require-verify-samples = false` to `[ganda.audit]` in `.editorconfig`, with a reason and a task id.

The boundary file says the fix is outside this repo. That is not so: the check reads this key and skips the command
(`dev-cli-capabilities-check.cs:4-9,101-127`). The challenge named the setting, but still said "Deleting the file here fails
the audit." With the setting it does not. No org repo uses it yet, so the task
should run `ganda repo audit` to confirm. Requiring the command only when `samples/` exists is still the better fix for
the other repos, and belongs in ganda.

### RR-build-config-08

As the boundary file says, with one addition. The outdated list of DevCli commands is in three places:
`Directory.Packages.props:11`, `tools/dev-cli/dev.cs:6-7` and `tools/dev-cli/Directory.Build.props:46`. The package compiles
every file in its `endpoints` folder, which now also has `audit`, `doctor` and the benchmark commands.

**Fix:** make each comment say that the package supplies the shared commands, without listing them. The
`BannedSymbols.txt:2` text belongs in ganda, because the audit requires it.

## Escalated

### RR-core-03

- **Reason:** `human`. This is a product question for the owner. More reading of the code will not settle it.
- **Question:** should `TimeWarp.Builder` stay as a shared package?
- **Facts, not disputed:** 12 classes implement `IBuilder<T>` and 8 implement `INestedBuilder<T>`, across Nuru, Terminal
  and Ramani. No org code outside this repo's tests uses either one as a type. With RR-core-02 done, the package
  holds two interfaces with one member each.
- **Keep it:** record in the Design region of `i-builder.cs` what the shared interface gives beyond the method names. The
  rest of the accepted work is then worth doing.
- **Retire it:** drop the interfaces from the 20 classes and the reference from seven projects, then archive the repo.
  Most of the accepted work is then not worth doing.
- **Recommendation:** retire it, unless there is a planned use that needs the types. Backlog task 005 (`IBuildAsync`)
  is not one: its notes say no consumer needed it.
- **Needed either way:** RR-core-01, because three repos use the package today.
- **Does not block:** recommendations can be written for everything else. A task that is only worth doing if the
  package stays should say so under Depends on.

Status: complete
