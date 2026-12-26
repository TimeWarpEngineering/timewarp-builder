# Synthesis

- Written by: claude-opus-5-6 / 2f4efcc4-d65a-44a4-a79c-4d371c2e5296
- Snapshot: `1a1eaf9f3` (`scope.md`). Nothing outside this task's folder has changed since.
- Inputs: the five boundary files, `inventory.md`, `architecture.md`, and the source where findings overlap
- Checks run: small builds and two single-file test runs of scratch copies under `/tmp`, since deleted. Nothing
  was built in the checkout.
- **Independence:** one model wrote all five boundary files and this one, in separate sessions. Where they agree,
  that is one reviewer's view. The challenge should go to a different model.

## Result

The boundary reviewers raised 42 findings. Two were duplicates, and two new ones span boundaries, so 42 are open:
8 Violations and 34 Opportunities.

- **The most serious defect** is that every published 2.1.0 beta contains a Debug build (RR-core-01). This
  session reproduced it and confirmed that the one-line fix works.
- **The largest question** is whether the package should exist (RR-core-03). No org code uses its two interfaces
  as types, and none calls its four extension methods (RR-core-02). Only the owner can answer this. It decides how
  much of the other work is worth doing.
- **The most common cause** is configuration that looks active and is not. Six findings have this pattern.

## Merged findings

| Merged | Into | Why |
|--------|------|-----|
| RR-build-config-05 | RR-dev-cli-03 | Same line, `Directory.Build.props:59`. The root `CA1812` suppression is what turns off the CLI's dead-class check. |
| RR-docs-04 | RR-core-06 | Same defect and same prevention: examples written against Nuru's API that nothing compiles. |

**RR-dev-cli-03 now reads:** the root `NoWarn` turns off a check that the dev CLI's props file says is on, and none
of its four ids is needed. Fix: delete `Directory.Build.props:53-59`. RR-dev-cli-03 left open whether the CLI's own
handlers would then need a `SuppressMessage`. They do not: the `build-config` reviewer built the library, the six
test files, and the CLI clean without the line.

**RR-core-06 now reads:** three examples call Nuru in ways that do not work.

- The nested-builder example, in `i-nested-builder.cs:10-11` and `readme.md:46-50`. `Map` ignores the function it
  is given.
- The two `app.Map("status", handler)` examples, at `readme.md:69-71` and `89-90`. Every `Map` overload that takes
  a pattern takes only the pattern. This was read again in Nuru's current source.

Fix: replace the nested example with the tested `RobotBuilder` from `tests/i-nested-builder.done.cs`. The other two
go with RR-core-02, or use this repo's tests if the methods stay. The `Run` example stays with RR-core-04.

## New findings

### RR-x-01

**Opportunity. CI tests a different build from the one it is meant to ship.**

- **Location:** `tools/dev-cli/endpoints/test.cs:121,127`; `tools/dev-cli/endpoints/workflow-command.cs:128-138`.
- **Trigger (produced):** every CI run. `build` and `pack` use Release. `test` passes no configuration, so the test
  files and the library they reference are built in Debug.
- **Evidence (measured):** one test file, run in two fresh scratch copies. The default run created only the
  library's `bin/Debug`. With `-c Release` it created only `bin/Release`. All 3 tests passed in both.
- **Impact:** today the published package is the tested build only because of RR-core-01. Once that is fixed, no
  test runs against the assembly that ships. The release error text says "Only tested CI artifacts are published"
  (`workflow-command.release.cs:169`), and the guide says the published bytes were tested (`releasing.md:185`).
  The risk is small for a library this simple.
- **Fix:** pass Release in both calls in `test.cs`. Pele, Ramani, Taratibu and Jaribu already test in Release.
- **Recurrence:** if RR-dev-cli-04 is accepted, the shared runner has to take a configuration. DevCli's
  `JaribuDevTestRunner` passes none today.
- **Not a replacement for RR-core-01.** It would stop the overwrite in CI, but a test file run directly would still
  write a Debug package.

### RR-x-02

**Opportunity (deletion). A setting exists only to enable the unused-using rule, and that rule is off everywhere.**

- **Location:** `Directory.Build.props:24-25`; its two overrides at
  `source/timewarp-builder/timewarp-builder.csproj:14-17` and `tools/dev-cli/Directory.Build.props:34-37`.
- **Trigger (produced):** any build. An unused `using` is never reported as IDE0005.
- **Evidence (measured in scratch copies, with TW0007 silenced so it could not hide the result):**
  - The root sets `GenerateDocumentationFile` because IDE0005 needs it. The library and the CLI set it back to
    `false`, so it reaches only the tests.
  - An unused `using` built clean in the library, in the library with the setting on, and in a test file.
  - `.editorconfig` gives IDE0005 no severity. Only a severity and the setting together made the rule fire.
  - Removing the two analyzer packages (RR-build-config-02) does not turn the rule on.
- **Impact:** small. Three settings and their comments describe a check that does not happen, and the tests write an
  XML file nobody reads.
- **Fix:** delete all three. The SDK default is `false`. One test file built clean without the root setting. `CS1591`
  in the `NoWarn` lists of the tests and the CLI is then probably unneeded too, which was not tested. The
  alternative is to give IDE0005 a severity and turn the setting on everywhere. That gains little here, because
  TW0007 already rejects a `using` outside `global-usings.cs`.
- **Recurrence:** none worth building. ganda's audit source does not mention the setting. Six other org repos set it
  in their root props file.

## Open questions settled

These correct or complete the boundary files, which are frozen.

| Finding | Question | Answer |
|---------|----------|--------|
| RR-core-01 | Step 3 was inferred: does `dev pack` really skip writing the package? | Yes. After a Release build and a Debug build, the Release pack logged `Skipping target "GenerateNuspec"`, and the packed DLL was identical to the Debug one. |
| RR-core-01 | Does deleting line 20 fix it? | Yes. The same steps then wrote the package during pack, with the Release DLL. |
| RR-core-01 | How common is it? | Seven org repos set the property unconditionally in a shared props file: Amuru, Build.Tasks, Builder, Flexbox, Jaribu, SourceGenerators, State. Five limit it to Release: Heroicons, Multiavatar, Muundo, Nuru, Terminal. The other six affected repos' packages were not checked, except Amuru's (see RR-core-01). |
| RR-core-02 | What else mentions the methods? | Also `timewarp-builder.csproj:6-7` (description and tags), `readme.md:8`, and `AGENTS.md:25`. |
| RR-core-08 | Does the audit require `global-usings.cs`? | Not the `global-usings-analyzer` check. It reads the package pin, the package reference, and the filename setting, not the file. `AGENTS.md:23` names the file and would need an edit. |
| RR-release-10, RR-dev-cli-10 | Both list the repeated repository-root check | RR-dev-cli-10 owns it, for all six copies. |

No two reviewers disagreed about what the code does.

## Root causes

### 1. Nothing checks the package that ships

RR-core-01, RR-release-02, RR-x-01, RR-core-07, RR-docs-03.

The release compares file names only. It cannot see a Debug build, and no step tests the shipped build. The dead
project link got through because the audit accepts any value that is not empty. RR-release-02 is the lasting check for
RR-core-01, and DevCli already has the code for it.

### 2. Configuration that looks active and is not

RR-build-config-01, RR-dev-cli-03, RR-build-config-03, RR-x-02, RR-build-config-07 (line 157), RR-dev-cli-02.

In each case one line enables something, or offers it, and another line or default cancels it. Several arrived with
settings copied from Nuru. The code already follows the build rules: the combined check in the `build-config` file
turned three of them on at once with no errors. RR-x-02 was not part of that check.

### 3. Local copies of code that DevCli owns or could own

RR-release-03, RR-release-01, RR-release-08, RR-release-09, RR-dev-cli-04, RR-dev-cli-02, RR-dev-cli-08,
RR-dev-cli-09.

The wrong abort message and the failing tag filter exist because a fix made elsewhere did not reach this copy.
RR-release-01 and RR-dev-cli-02 have small local fixes that do not need to wait for the shared version.

### 4. A public API with no users

RR-core-03, RR-core-02, RR-core-04, RR-core-05.

Accepting RR-core-02 closes RR-core-04 and RR-core-05, and removes the readme examples in RR-core-04 and two of the
three in RR-core-06.

### 5. A CI workflow sized for larger repos

RR-release-04, RR-release-05, RR-release-06, RR-release-07, RR-release-10.

One job, one permission set, an artifact quota policy, and a second build of the CLI, for a package of about 20 KB.

### 6. Documents that restate what code already decides

RR-docs-02, RR-docs-01, RR-core-06, RR-docs-05, RR-docs-06.

### On their own

- Local feedback that misleads: RR-dev-cli-01 and RR-dev-cli-07.
- SDK and analyzer versions: RR-build-config-02 and RR-build-config-04.
- Smaller items: RR-dev-cli-05, RR-dev-cli-06, RR-dev-cli-10, RR-core-08, RR-build-config-06, RR-build-config-08.

## Ranking

Violations come first, then Opportunities by the risk or code they remove. The two constructed findings are last,
whatever their kind.

| Rank | Finding | Kind | In one line |
|------|---------|------|-------------|
| 1 | RR-core-01 | Violation | Published betas are Debug builds |
| 2 | RR-dev-cli-01 | Violation | `dev test` can pass against an old build of the library |
| 3 | RR-release-01 | Violation | A failed version lookup is reported as "already released" |
| 4 | RR-build-config-01 | Violation | Naming rules are switched off |
| 5 | RR-dev-cli-03 | Violation | The dead-class check is switched off |
| 6 | RR-docs-03 | Violation | The package's project link returns 404 |
| 7 | RR-dev-cli-02 | Violation | `dev test --filter` fails for every tag |
| 8 | RR-core-03 | Opportunity | Decide whether to keep the package |
| 9 | RR-release-02 | Opportunity | Refuse to ship a Debug build |
| 10 | RR-release-04 | Opportunity | Pull request runs can request a publishing key |
| 11 | RR-release-03 | Opportunity | Move the release pipeline to DevCli (574 lines here) |
| 12 | RR-core-02 | Opportunity | Delete the unused scope extensions |
| 13 | RR-dev-cli-04 | Opportunity | Use DevCli's `test` command (139 lines) |
| 14 | RR-release-05 | Opportunity | Delete the artifact prune |
| 15 | RR-release-06 | Opportunity | Use one rule for which commits get a CI run |
| 16 | RR-x-01 | Opportunity | Test the build that ships |
| 17 | RR-build-config-02 | Opportunity | Delete two analyzer packages the SDK already supplies |
| 18 | RR-build-config-04 | Opportunity | Record which SDK builds the repo |
| 19 | RR-build-config-03 | Opportunity | Let newer compiler warnings through |
| 20 | RR-docs-01 | Opportunity | `AGENTS.md` gives a test command that runs nothing |
| 21 | RR-docs-02 | Opportunity | Cut the outdated half of the release guide |
| 22 | RR-core-06 | Opportunity | Replace the three broken Nuru examples |
| 23 | RR-release-07 | Opportunity | Stop building `bin/dev` in CI (about 34 s a run) |
| 24 | RR-dev-cli-07 | Opportunity | Compile the CLI locally after it changes |
| 25 | RR-dev-cli-05 | Opportunity | Pass the cancellation token on |
| 26 | RR-build-config-06 | Opportunity | `.gitignore` hides ordinary folder names |
| 27 | RR-dev-cli-06 | Opportunity | Delete `dev format` |
| 28 | RR-docs-06 | Opportunity | Delete two old agent reports |
| 29 | RR-dev-cli-09 | Opportunity | `verify-samples` has nothing to verify |
| 30 | RR-dev-cli-08 | Opportunity | The analyzer exemption has lost its main reason |
| 31 | RR-x-02 | Opportunity | Delete the documentation-file setting |
| 32 | RR-core-04 | Opportunity | `Run` drops an async result |
| 33 | RR-core-07 | Opportunity | Set `ContinuousIntegrationBuild` in CI |
| 34 | RR-build-config-07 | Opportunity | `.editorconfig` lines that do nothing |
| 35 | RR-docs-05 | Opportunity | Two dead readme links on nuget.org |
| 36 | RR-release-10 | Opportunity | Workflow leftovers and old action versions |
| 37 | RR-build-config-08 | Opportunity | Leftover build settings |
| 38 | RR-dev-cli-10 | Opportunity | CLI leftovers |
| 39 | RR-core-08 | Opportunity | Settings that repeat a default |
| 40 | RR-release-09 | Opportunity | Two comments name things that do not exist |
| 41 | RR-release-08 | Opportunity, constructed | Break-glass can publish without a tag |
| 42 | RR-core-05 | Violation, constructed | `Apply` loses changes to a struct |

## Dependencies between fixes

- **RR-core-03 comes first as a decision, but should not delay the package fixes.** Consumers use the package today, so
  RR-core-01 is needed either way. If the package is retired, most of the other work is not worth doing.
- **RR-core-01 before or with RR-release-02.** The new check fails until the package is right.
- **RR-build-config-04 before or with RR-build-config-02.** Without the packages, the SDK version decides the rules.
- **RR-release-06 before or with RR-build-config-04.** The push filter does not list `global.json`. A merge that
  changes only that file would change the build and get no CI run on master.
- **RR-dev-cli-01 before RR-dev-cli-04.** The shared runner has the same caching problem.
- **RR-core-02 before RR-dev-cli-04, RR-core-06 and RR-docs-05.** It removes four of the six test files and most of the
  readme text.
- **RR-release-05 before RR-docs-02**, together with open task 023. All three change what the guide has to say.
- **RR-release-03 depends on work in timewarp-nuru.** RR-release-01, RR-release-02 and RR-release-08 can be fixed here
  first, but their code would later be deleted.
- **RR-release-07 changes how failures are seen.** Handlers called in process report failure through
  `Environment.ExitCode`, so it has to be read after each step.

## For the challenger

The points most likely to be wrong, or to have a simpler answer:

1. **RR-core-02 and RR-core-03** rest on text searches of one machine's checkouts. A semantic search could find a use.
2. **RR-core-01:** is deleting the property better than limiting it to Release, as five sibling repos do?
3. **RR-release-03:** does DevCli have a reason to keep the orchestration in each repo?
4. **RR-release-04:** the nuget.org policy was not checked.
5. **RR-build-config-02:** the SDK and package rule lists were compared by version and a few probes only.
6. **RR-dev-cli-01:** the caching behaviour was tested on one test file and one small project.
7. **RR-x-01:** is a Release test run worth it here, or should the wording of the two claims change instead?
8. **Both merges:** say so if either one hides a separate defect.

Status: complete
