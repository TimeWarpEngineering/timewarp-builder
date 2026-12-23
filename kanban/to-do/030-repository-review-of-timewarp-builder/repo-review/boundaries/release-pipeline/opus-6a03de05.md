# Boundary `release`

- Reviewer: claude-opus-5-6 / 6a03de05-80e8-4171-bd01-13cc42b94b76
- Snapshot: `1a1eaf9f3` (`scope.md`)
- Scope: all 6 files of the boundary, read in full
- Neighbours read: `releasing.md`, `pack.cs`, `source/Directory.Build.props`, the
  `TimeWarp.Nuru.DevCli` 4.0.0-beta.28 services the pipeline calls (NuGet cache), the same pipeline
  in sibling repos, tasks 010 (here), nuru 458-005, ganda 277 and amuru 113, and the GitHub run
  history, two run logs and the artifact list
- No build, test, pack, or release was run
- The same model reviewed `core`, in another session. That is one reviewer's view, not independent
  agreement. The `core` file was read before this review.

In the text below, "DevCli" is the `TimeWarp.Nuru.DevCli` package. Findings are in rank order.

## RR-release-01

**Violation. A failed version check is reported as "version already released".**

- **Location:** `tools/dev-cli/endpoints/workflow-command.release.cs:131-135`.
- **Trigger (produced):** any non-zero result from check-version. A nuget.org 429, 5xx or network
  failure is one: the handler exits 1 with outcome `NuGetOrgLookupFailed`
  (DevCli `endpoints/check-version-command.cs:174-181`).
- **Impact:** the abort banner names a cause that did not happen. The remedy for "already released" is
  a version bump. The remedy for a failed lookup is a retry. The handler's own error line above the
  banner is correct, so a careful reader can recover.
- **Evidence:** the pinned package already has the fix. `CheckVersionAbort.FormatAbortReason` maps the
  handler's `LastCheckVersionOutcome` to the real reason, and its Design region describes this exact
  bug (DevCli `services/check-version-outcome.cs`). Nuru, Terminal, Multiavatar, State and
  Architecture call it. This repo does not.
- **Fix:** pass `CheckVersionAbort.FormatAbortReason(checkVersionHandler.LastCheckVersionOutcome,
  checkVersionHandler.GitHubPackageFeedUnreadableException)` to `AbortPipeline`, as Terminal does
  (`workflow.release.cs:121`).
- **Recurrence:** RR-release-03. The fix reached only the copies someone edited.

## RR-release-02

**Opportunity (enforcement). The pipeline never looks inside the package, and the check that would have
caught the Debug builds is already in the pinned DevCli.**

- **Location:** `tools/dev-cli/endpoints/workflow-command.release.cs:214-237` (verify step);
  `tools/dev-cli/endpoints/workflow-command.cs:138-141` (pack, the last step before upload).
- **Trigger (produced):** 2.1.0-beta.1, beta.2 and beta.3 each contain a Debug assembly (RR-core-01).
  The beta.3 release log (run 50846204494) prints "Package set verified." and pushes it.
- **Evidence:**
  - `CiRunPromotion.VerifyPackageSet` compares file names only.
  - DevCli's `NupkgLayoutCheck.ReadPackedAssemblyBuildInfo` reads the packed DLL's configuration and
    optimization flag. Its Design region says it "feeds the gate that refuses to ship a Debug build".
  - Nuru calls it after pack (`workflow-command.verification.cs:73-79`). No other org repo does.
- **Impact:** nothing fails when the package is wrong but correctly named.
- **Fix:** after the pack step, call it on `lib/net11.0/TimeWarp.Builder.dll` and fail unless the
  result is `Release` and optimized. Do it in CI, before upload, so a bad package never becomes a
  release candidate. RR-core-01 has to land first or with it, because the check fails today.
- **Recurrence:** this is the recurrence check for RR-core-01. It belongs in DevCli's shared path
  (RR-release-03), run on every packable project.

## RR-release-03

**Opportunity (deletion). The release pipeline is a hand-kept copy of one that 15 repos carry.**

- **Location:** `tools/dev-cli/endpoints/workflow-command.release.cs`,
  `workflow-command.release-gate.cs`, `workflow-command.release-publish.cs` (574 lines), and the
  release parts of `workflow-command.cs`.
- **Trigger (produced):** a fix or a new gate lands in one copy and has to be carried to the rest by hand.
- **Evidence:**
  - Fifteen org repos have their own orchestration around `CiRunPromotion.OrderCandidateRuns`:
    amuru, builder, contracts, dev-tools, ganda, jaribu, multiavatar, muundo, nuru, pele, ramani,
    Roslynk, state, taratibu, terminal.
  - Task 010 told the implementer to "copy the pattern" from Ramani. Compared with Ramani, the
    release-gate file differs only in names, comments, visibility, and cancellation-token use.
    The release file has the same steps and gates, apart from how it handles an unreadable version.
  - The copies have drifted in ways that matter. Ten of the 15 still have the wrong abort reason
    (RR-release-01), and one has the Debug-build gate (RR-release-02).
  - DevCli already owns the pure decisions (`CiRunPromotion`, `TagAssertion`, `CheckVersionAbort`,
    `PropsVersionReader`) and already ships whole commands, such as `release` and `check-version`, as
    source. What stays in each repo is the git and gh calls, the switches, and the printing.
  - No test covers this repo's copy.
- **What really differs here:** the solution file name in the root check, and that there is one feed.
  DevCli already reads feeds from `dev.jsonc`.
- **Fix:** ship the promotion pipeline in DevCli, with tests there, and delete the three files here.
  That work belongs to timewarp-nuru. This repo's part is the adoption.
- **Recurrence:** one implementation. The `dev-workflow-classifier` audit check is a precedent for
  checking that each repo calls the shared code.
- **Counter-position for the challenger:** DevCli's Purpose region for `ci-run-promotion.cs` says that
  gh and git orchestration "stays in workflow-command.cs" so the file can be tested without gh. That
  explains why the pure code is separate. It does not say why the orchestration is per repo.

## RR-release-04

**Opportunity (enforcement). Every CI run can get a nuget.org publishing key, including pull request runs.**

- **Location:** `.github/workflows/workflow.yml:56-63`. One job serves every event and has
  `id-token: write` and `actions: write`.
- **Trigger:** the permission is present on every pull request and push run (produced). Misuse is
  constructed: it needs hostile code in a build, such as a compromised analyzer, build task or test
  dependency. Those all run in this job.
- **Impact:** the publishing policy matches the repository and `workflow.yml`, with no environment
  (`releasing.md:236-241`, not checked on nuget.org). So any step in any run of this file could
  exchange its token for a push key. The tag, master and confirm gates are in the C# pipeline and do
  not limit the token. Pull requests from forks do not receive this permission from GitHub.
- **Evidence:** Pele and Nuru already split the job. Pele states why: "pull request code runs in this
  job and must not be able to exchange an OIDC token for a NuGet key" (its `workflow.yml:59-61`). No
  source here gives a reason for the single job. Task 003 only says the permission is required.
- **Fix:** two jobs. `ci` has `contents: read`. `release` handles release, break-glass and probe, and is
  the only one with `id-token: write`. A GitHub environment named in the nuget.org policy would close
  the gap at the policy too.
- **Recurrence:** proposed `ganda repo audit` check: a job that runs on `pull_request` must not have
  `id-token: write`.
- **Related:** RR-release-05 removes `actions: write`.

## RR-release-05

**Opportunity (deletion). The artifact prune saves about 20 KB and makes releases fragile.**

- **Location:** `.github/workflows/workflow.yml:134` (`retention-days: 7`), `:136-170` (prune step),
  `:61-63` (`actions: write`, held only for the prune).
- **Trigger (produced):** release more than 7 days after the version's CI run, or after two later
  pushes to master. The package that CI tested is gone and has to be rebuilt.
- **Evidence:**
  - The policy came from an org storage quota that ganda's ~180 MB package filled (ganda 277) and
    amuru's 436 artifacts (amuru 113). This repo's `Packages-65` is 20,099 bytes.
  - The `coverage` artifact is about 381 KB per run, is uploaded on pull requests too, and keeps
    GitHub's default retention with no prune. It uses roughly 19 times the space per run.
  - Run 51219333482 deleted `Packages-61`, which was two days old.
  - Task 010 needed five review rounds, and all five findings were in `releasing.md`. M2, M3 and M4
    were about how it explains expiry and refresh. That text is `releasing.md:71-123`, part of the
    download step, and `:206-227`.
- **Impact:** 35 lines of PowerShell, a write permission on every run, and a recovery procedure, to
  save less space than one coverage upload.
- **Fix:** delete the prune step, set `retention-days: 90`, and reduce the permission to
  `actions: read`. If the quota is still a concern, put the limit on `coverage`.
- **Recurrence:** none needed. The step is gone.

## RR-release-06

**Opportunity (deletion). Two lists disagree on which commits need a CI run.**

- **Location:** `.github/workflows/workflow.yml:14-28` (push `paths`), against `dev release`, which walks
  back only over commits that touch nothing outside `kanban/`
  (DevCli `endpoints/release-command.guards.cs`, `LocateReleaseTargetAsync`).
- **Trigger:** a merge that changes only files on neither list: `documentation/**`, `AGENTS.md`,
  `glossary.md`, `license`, `.config/**`, `.tools/**`, `.githooks/**`, `.gitignore`. No CI runs, the walk
  stops there, and `dev release` refuses until someone dispatches a build by hand.
- **Evidence:** no first-parent commit on master (the last 150 were checked) changed only such files.
  Open task 023 edits only `releasing.md`, so its merge will. The guide documents the refusal and the
  manual dispatch (`releasing.md:22-26, 125-135`), and M1 and M5 of task 010's review were about that text.
- **Impact:** a documentation change blocks the next release until a manual step is done. The filter
  also skips `.config/dotnet-tools.json`, which pins a tool CI uses.
- **Fix:** replace the 14-entry `paths` list with `paths-ignore: ['kanban/**']`. Every commit the walk
  can stop on then has a run. A run takes under two minutes. The audit's `workflow-file` check
  restricts filters on `pull_request`, not on `push`.
- **Recurrence:** the two rules become the same rule. 17 other org repos also use a `paths` filter, so
  an audit check may be worth proposing.

## RR-release-07

**Opportunity (performance, measured). A third of the CI pipeline builds a tool that CI does not need.**

- **Location:** `tools/dev-cli/endpoints/workflow-command.cs:118-141`.
- **Trigger (produced):** every CI run that builds.
- **Evidence:** in run 51219333482 the pipeline step took 99 s. The AOT publish of `bin/dev` took 34 s
  (01:33:14 to 01:33:48), after 32 s to compile and start the same CLI as a runfile. `bin/dev` is then
  used to run `clean`, `build`, `test` and `pack`, all of which are in the CLI already running. The
  library build itself took about 2 s.
- **Impact:** about 34 s per run. The Design region gives the reason as `bin/dev` being absent on a
  fresh checkout (`workflow-command.cs:13-14`). That explains how it is built, not why it is needed.
- **Fix:** call the four handlers in process, as this pipeline already does for check-version and as
  Pele does for its whole pipeline. That deletes `SelfInstallAsync`, `RunDevStepAsync` and `DevBin`.
- **Cost:** CI would no longer prove that the CLI publishes with AOT. That failed once (task 010, missing
  `dev.xml`). If the proof matters, publish only when `tools/dev-cli/**` or a package pin changes.
- **Recurrence:** none needed.

## RR-release-08

**Opportunity, constructed. Break-glass can publish a version that has no tag.**

- **Location:** `tools/dev-cli/endpoints/workflow-command.release.cs:67-69`.
- **Trigger (constructed):** dispatch `mode=release`, `confirm=release` on master while the version is
  untagged. The pipeline prints "not yet tagged" and continues to push. It has not happened: the only
  two dispatches on record are from August 2026, before task 010 added break-glass.
- **Impact:** the package is on nuget.org with no tag and no GitHub Release. `dev release` then refuses
  that version because it is published.
- **Evidence:** a `release` event always has a tag, so this branch is reachable only from break-glass or
  a local run. The Design region says the pin exists for those runs
  (`workflow-command.release-gate.cs:5-8`). Nuru 458-005 lists `NoTag` as an outcome, with no reason
  found for letting it pass. The guide says to use break-glass when the tag already exists.
- **Fix:** make `NoTag` abort and name `dev release` as the remedy.
- **Recurrence:** the refusal itself. It belongs in the shared pipeline (RR-release-03).

## RR-release-09

**Opportunity (drift). Two Design regions describe names that do not exist.**

- **Locations:**
  - `workflow-command.cs:18` says `--ciMode`. The option is `--mode` (line 29).
  - `workflow-command.release-publish.cs:2,5,7` say "CI ciRunSummary", "Packages runArtifact" and "a
    resumed ciRunSummary". An identifier rename replaced the words "run" and "artifact" in prose.
- **Impact:** someone following the first comment passes an option the command does not have.
- **Fix:** write `--mode`, "run" and "artifact".
- **Recurrence:** none worth building. RR-release-03 deletes the second file.

## RR-release-10

**Opportunity (deletion). Repeated conditions, and actions on a deprecated runtime.**

- **Locations:**
  - `workflow.yml:100-105`: the `release` branch and the break-glass branch run the same command. The
    break-glass condition is also written out in the login step (`:83`).
  - `workflow.yml:21` is covered by `source/**` on line 15. `:23` names `nuget.config`, which this repo
    does not have.
  - `workflow-command.release.cs:21-27` repeats `FindRepoRoot` (`workflow-command.cs:146-160`).
  - `workflow.yml:67,72,113,129`: `checkout@v4`, `setup-dotnet@v4` and `upload-artifact@v4` target
    Node 20. Every run logs a deprecation warning, and GitHub already forces them onto Node 24. Nuru is
    on `checkout@v7`.
- **Impact:** small. No failure today.
- **Fix:** the job split in RR-release-04 leaves one release command. RR-release-06 deletes the filter
  lines. Reuse `FindRepoRoot`. Move the actions to their current majors.
- **Recurrence:** `ganda repo audit` checks package pins, not action versions. A check for those is a
  possible addition.

## Checked, no finding

- **Mode detection:** an unknown `--mode` fails. A dispatch without a mode never publishes. Break-glass
  without the confirm word stops before NuGet login.
- **Tag and master gates:** tag assertion, tag pin and ancestor check all refuse on a git error. The
  release checkout has full history and tags.
- **Choice of run:** pull request runs are excluded and the commit must match exactly. An expired or
  missing artifact moves on to the next candidate run.
- **Stale files:** the download folder is cleared first, so a leftover package cannot be pushed.
- **Partial or repeated push:** `--skip-duplicate` makes a repeat safe. With one package, a partial
  publish cannot happen.
- **Unhandled exceptions:** git, gh list and download failures throw outside the one `try` block. The
  abort banner is not printed. Nothing has been pushed at that point.
- **Key handling:** the key is short-lived and masked in the log. It is passed as a process argument.
- **`dev.jsonc`:** both extra build paths are packed files, so the additions are correct.
- **State machine:** the six steps are linear with early exits. A Ramani machine would add nothing here.

## Leads for other boundaries

These are not findings. The owning reviewer decides.

- `docs`: `releasing.md:71-76` says `dev release` does not check that the artifact is downloadable, and
  lines 78-123 build a manual check on that. DevCli beta.28 does check
  (`DescribeUnreleasableRun`, called from `LocateReleaseTargetAsync`). The guide is out of date
  whatever happens to RR-release-05.
- `dev-cli`: `pack.cs:27-33` has its own version of the repository root check.
- `dev-cli`: if RR-release-07 is accepted, check that each handler reports failure through
  `Environment.ExitCode` or an exception.
- `build-config`: `.gitignore:23` (`[Rr]elease/`) ignores a folder of that name anywhere in the
  repository, not only build output. It hid this file while it was in `boundaries/release/`, so the file is
  in `boundaries/release-pipeline/`. The boundary slug and the finding IDs are still `release`.

Status: complete
