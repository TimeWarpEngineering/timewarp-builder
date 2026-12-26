# Boundary `build-config`

- Reviewer: claude-opus-5-6 / f00a0ffa-c1b3-43a6-8f88-c14069ca87b6
- Snapshot: `1a1eaf9f3` (`scope.md`). The source checkout's `HEAD` is now `84774c27f`. The only difference is
  this task's own `task.md`, which the snapshot identity excludes.
- Scope: all 18 files of the boundary, read in full
- Neighbours read: the three `Directory.Build.props` files that import the root one, the analyzer targets
  of SDK 11.0.101, the pinned analyzer packages, the ganda audit checks that own some of these files,
  task 029, and the same settings in sibling repos
- Checks run: small builds of scratch copies of the snapshot under `/tmp`. Each changed one setting,
  and some added a probe file. Nothing was built in the checkout. No test run, pack, or audit was run.
- The same model reviewed `core`, `release`, and `dev-cli`, in other sessions. That is one reviewer's
  view, not independent agreement. The `dev-cli` file was read before this review.

**The combined check.** One scratch copy had these changes together: naming rules on
(RR-build-config-01), both analyzer packages removed (-02), `WarningLevel` removed (-03), the root `NoWarn`
removed (-05), and three lines from -08 removed. The library, all six test files, and the dev CLI built
with no errors. A second copy with deliberate mistakes in a test file and the dev CLI failed on each
of them, so the checks were active.

Findings are in rank order.

## RR-build-config-01

**Violation. The repo's naming rules are switched off.**

- **Location:** `.editorconfig:427` (`dotnet_diagnostic.IDE1006.severity = none`), which cancels the rules at
  `.editorconfig:215-329`.
- **Trigger (produced):** any build. A private field named `_count` compiles without a message.
- **Evidence (measured):** lines 215-329 define ten naming rules, each with severity `warning`. One of
  them is "ALL fields (including private) should be PascalCase - NO UNDERSCORES". A probe class broke six
  of the rules and the snapshot reported none of them as IDE1006. CA1707 caught the underscores in
  public names only. With line 427 set to `warning`, all six were build errors. Deleting the line was not
  enough: the build still reported nothing.
- **Impact:** the naming rules look enforced and are not. Current code follows them: the combined check
  built clean with the rule on.
- **Intent:** the rules and their severities are in the same file. Line 427 came with the first import
  from Nuru (`9e6f6db`) and has no recorded reason. Nuru now sets it to `warning`. Jaribu and Terminal
  still have `none`.
- **Fix:** set line 427 to `warning`.
- **Recurrence:** the rule itself. The audit's `editorconfig` check could also refuse `IDE1006 = none`
  (proposed).

## RR-build-config-02

**Opportunity (deletion). Two analyzer packages duplicate what the SDK already ships.**

- **Location:** `Directory.Build.props:67-68`, `Directory.Packages.props:25-26`, `.editorconfig:431-433`.
- **Trigger (produced):** each package update. On 2026-12-23 the update to `CSharp.CodeStyle` 5.13.0 failed
  with CS9057, because that version needs a newer compiler than SDK 11.0.101 has. Task 028 was parked, and
  task 029 was created to add the version ceiling at `.editorconfig:433`.
- **Evidence:**
  - SDK 11.0.101 contains both analyzer sets: code style 5.12.0 and NetAnalyzers 11.0.101. These are the
    pinned versions. The files are different builds of those versions, and the full rule lists were not
    compared.
  - Each package turns the SDK copy off. With the packages, `EnforceCodeStyleInBuild` and
    `EnableNETAnalyzers` evaluate to `false`, so lines 44-45 of the root props file have no effect today.
  - Without the packages both evaluate to `true`. The same probe file gave the same IDE0008 and CA1707
    errors, and the combined check was clean.
- **Impact:** two pins to maintain, one audit exception, and a way for the build to fail that the SDK copy
  does not have.
- **Fix:** delete both references, both pins, and the `[ganda.audit]` ceiling.
- **Counter-position for the challenger:** a pin keeps the rules fixed when the SDK changes. Without it, the
  SDK version decides the rules, so RR-build-config-04 should be done first or together.
- **Recurrence:** proposed audit check: these two packages are not referenced when the target framework is
  the SDK's own. Eight org repos carry the same CodeStyle ceiling.

## RR-build-config-03

**Opportunity. `WarningLevel` 5 hides every compiler warning added since .NET 5.**

- **Location:** `Directory.Build.props:43`.
- **Trigger (produced):** any build. New C# warnings are grouped by level, and the build asks only for
  level 5.
- **Evidence (measured):** without the line, the SDK sets the level to 11 for `net11.0`. A class named
  `probe` built clean in the snapshot. With the line removed it failed with CS8981, a level 7 warning.
- **Impact:** the props file treats all warnings as errors, but newer ones are never raised. Current code
  has none: the combined check was clean.
- **Fix:** delete the line. The SDK default then follows the target framework.
- **Recurrence:** proposed audit check: no `WarningLevel` in the root props file. Ten other org repos also
  set it to 5.

## RR-build-config-04

**Opportunity (evidence gap). Nothing says which SDK builds this repo.**

- **Location:** repository root (no `global.json`); `Directory.Build.props:21,42,47`;
  `.github/workflows/workflow.yml:74`.
- **Trigger (hypothesis):** a new SDK is released. CI asks for `11.0.x`, the analysis level is `latest-all`,
  and warnings are errors, so new rules can fail a build that has no code change. No such failure was
  found here. The latest CI run used 11.0.101, the same version as this machine.
- **Evidence:** 19 org repos have a `global.json`. Five were read, and four of them (Nuru, Terminal, Ramani,
  Ganda) name an SDK version. The ceiling from task 029 also depends on "the selected SDK", which this
  repo does not record.
- **Sources checked for a rule:** the props files, `workflow.yml`, `ganda repo audit --list-checks`, and
  task 029. None says whether the SDK should float.
- **Fix:** add a `global.json` with an SDK version and roll-forward policy, and have CI read it. If floating
  is the intent, say so in a comment beside line 47.
- **Recurrence:** proposed audit check: `global.json` names an SDK.

## RR-build-config-05

**Opportunity (deletion). The shared warning suppressions suppress nothing.**

- **Location:** `Directory.Build.props:53-59`.
- **Trigger (produced):** none at build time. New code inherits four exemptions that nobody needs.
- **Evidence (measured):**
  - With `CA1014`, `CA1724`, `CA1812` and `IDE0290` removed from line 59, the library, all six test files, and
    the dev CLI built clean.
  - `IDE0290` is also set to `none` at `.editorconfig:424`.
  - `tests/Directory.Build.props:16` has its own `CA1812`.
  - The comment on line 57 explains seven `IL*` ids that are not on line 59. It calls AOT "not yet
    implemented", but the library is marked AOT compatible.
- **Impact:** `CA1812` is the harmful one. It turns off the dead-class check the dev CLI relies on
  (RR-dev-cli-03).
- **Fix:** delete lines 53-59. `ganda repo audit --fix` then lowers
  `.tools/timewarp/ganda/audit/suppression-baseline.json`.
- **For synthesis:** this contains the fix for RR-dev-cli-03. It also settles that finding's open
  question: the dev CLI builds clean with CA1812 on, so its handlers need no new `SuppressMessage`.
- **Recurrence:** the existing `analyzer-suppressions` audit check stops the count from rising again.

## RR-build-config-06

**Opportunity. The `.gitignore` template hides ordinary folder names.**

- **Location:** `.gitignore:21-31,33-35,216`.
- **Trigger (produced):** this review. On 2026-12-23 its output folder `boundaries/release/` was left out of the
  launcher's commit because of line 23, and the reviewer had to rename it (`state.md`, Failures).
- **Evidence:** `git check-ignore` confirms that a `release/` or `log/` folder is ignored anywhere in the tree,
  and so are files inside a `packages/` folder. .NET output here goes to `bin/`, `obj/`, and `artifacts/`,
  which have their own lines (38, 32, 75). No tracked file is affected today.
- **Impact:** a document, source file, or task note in such a folder is silently not committed.
- **Fix:** delete the build-folder lines `debug`, `debugPublic`, `release`, `releases`, `x64`, `x86`, `win32`,
  `arm`, `arm64`, `arm64ec`, `bld`, `out`, `log`, and `logs`, and the `packages` rule. Much of the rest of
  this 451-line Visual Studio template (C++, ASP.NET, TeamCity) also has no use here.
- **Recurrence:** 29 of 33 org repos have line 23, so a shared `.gitignore` baseline in ganda is the better
  place for the fix. `ganda repo review` could also stop when a review file it is about to commit is ignored.

## RR-build-config-07

**Opportunity (deletion). Settings in `.editorconfig` that do nothing, or cancel each other.**

- **Locations and evidence:**
  - Line 157 cancels line 127. The option `csharp_style_prefer_null_check_over_type_check` is set to
    `true:warning`, then repeated as `true` with no severity. **Measured:** `value is object` built clean, and
    failed with IDE0150 once line 157 was removed.
  - Lines 151, 153, and 161 repeat lines 64, 65, and 66 the same way and drop their `suggestion` severity.
    Lines 149-150 and 132/406 are plain repeats.
  - Lines 416-418 configure GlobalUsingsAnalyzer, which this repo does not reference. TW0007 (line 429)
    replaced it.
  - Line 421 configures `TWA002`. The pinned `TimeWarp.SourceGenerators` has no rule with that id.
  - Line 369 sets `RCS1018` to `warning`, but a class with no access modifier built clean.
  - Lines 11-15 mark `_Imports.cs` and `*.csproj` as generated code. No `_Imports.cs` exists.
  - Line 342 points to a document that is not in the repo.
  - Line 409 calls three rules Unity-specific. They are Roslynator's rules for code that uses the
    Roslyn API.
- **Trigger (produced):** any build for line 157. The others only mislead a reader.
- **Fix:** delete lines 157, 151, 153, 161, 149, 406, 414-418, 420-421, 341-342's document reference, and
  11-15. For `RCS1018`, either set the option it needs or delete the line.
- **Recurrence:** proposed audit check: no option appears twice in one `.editorconfig` section.

## RR-build-config-08

**Opportunity (deletion). Leftover build settings and stale comments.**

- **Locations and evidence:**
  - `Directory.Build.props:34-37` removes generated files from compilation. They are written to
    `artifacts/generated/`, outside every project folder, so they are never picked up. A second build
    of the library without these lines, with the generated files present, was clean.
  - `Directory.Build.props:49-50` says `ReportAnalyzer` reports diagnostics. It reports how long each analyzer
    took.
  - `Directory.Build.props:51` repeats line 42. Without it, CA1812 still failed the build as an error.
  - `Directory.Build.props:12-13` silences the preview SDK message. The SDK in use is a released version.
  - `msbuild/repository.props:4,6` define `RepositoryName` and `SolutionFile`, which nothing in this repo or the
    TimeWarp packages it uses reads.
  - `Directory.Packages.props:11` lists four DevCli commands. The package ships more, such as `doctor` and
    `audit`.
  - `BannedSymbols.txt:2` tells the reader to see the `amuru` skill. It is now `tw-amuru`. The audit requires
    this exact text, so the fix belongs in ganda (`audit-check-constants.cs:57`).
- **Impact:** small. No failure today.
- **Fix:** delete the settings and correct the comments.
- **Recurrence:** none worth building.

## Checked, no finding

- **Banned APIs:** `System.Console` and `ProcessStartInfo` fail the build in the library, as intended.
  `Process.Start("ls")` is not caught. Nothing in this repo calls it, so this is recorded and not raised.
- **`msbuild/repository.props` folder names:** `SamplesDirectory`, `BenchmarksDirectory` and similar have no use in
  this repo, but ganda's audit reads them to write runfile `#:project` lines.
- **Package pins:** every `PackageVersion` has a matching `PackageReference`. Whether the dev CLI needs each
  one belongs to `dev-cli`.
- **`.gitignore:443-448`:** line 38 already covers these three `bin/dev` entries, but the audit requires them.
- **`.githooks/`:** ganda owns these files, and `pre-push` is identical in 23 org repos. Commit and push stop
  when ganda is missing; the other hooks warn and continue.
- **`.config/dotnet-tools.json`:** `test.cs --coverage` and CI use the pinned tool.
- **`timewarp-builder.slnx`:** it holds only the library. What that means for `dev build` and `dev format` is in
  RR-dev-cli-06 and RR-dev-cli-07.
- **`.envrc`, `.vscode/tasks.json`, and the line-cap baseline:** they do what they say.

## Leads for other boundaries

These are not findings. The owning reviewer decides.

- `docs`: `AGENTS.md` says fields are PascalCase and that all warnings are errors. The first is not
  enforced until RR-build-config-01 is fixed.
- Synthesis: RR-dev-cli-03 and RR-build-config-05 have one cause.
- Synthesis: RR-build-config-01, -03, -07 and RR-dev-cli-03 share a pattern. A setting that looks
  enforced is switched off somewhere else.

Status: complete
