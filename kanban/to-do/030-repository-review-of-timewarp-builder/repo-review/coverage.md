# Coverage

One row per area. Boundary reviewers add their rows; areas already ruled out are listed here.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| `kanban/` (134 files) | none | skipped | Task history, used as intent evidence through `ganda why`; not product code |
| Generator output (`artifacts/generated/`) | none | skipped | Not present in the checkout; producing it needs a build, which the write contract forbids |
| `TimeWarp.Nuru.DevCli` content (61 files compiled into `dev`) | none | skipped | Owned by timewarp-nuru; reviewers may read what `release` and `dev-cli` call |
| `source/**` (6 files) | core | examined | Read in full |
| `tests/**` (7 files) | core | examined | Read in full; not run, because the write contract forbids test runs |
| Published packages 1.0.0, 2.1.0-beta.1 to beta.3 (NuGet cache) | core | examined | Nuspec, contents, and compiler options in the embedded PDB; IL not decompiled |
| Consumers' use of the package (timewarp-nuru, timewarp-terminal, timewarp-ramani) | core | examined | Text search for the interfaces and the four extension names; not a semantic search |
| `tools/dev-cli/endpoints/workflow-command*.cs`, `.github/workflows/workflow.yml`, `.tools/timewarp/dev-cli/dev.jsonc` (6 files) | release | examined | Read in full; the pipeline was not run |
| `TimeWarp.Nuru.DevCli` 4.0.0-beta.28 services the release pipeline calls | release | sampled | Read the version check, run promotion, mode detection, tag assertion, props reader, release guards and package layout check, and most of the pull request classifier; feed lookup and attestation not read |
| CI run history, artifact list, and logs of runs 50846204494 and 51219333482 | release | sampled | Two logs read; the rest only listed |
| Sibling repos' release pipelines | release | sampled | Text search across the org checkouts on this machine; Ramani's release and release-gate files compared line by line |
| nuget.org trusted-publishing policy | release | unverified | Known only from `releasing.md`; the setting is on nuget.org |
| `tools/dev-cli/**` except `workflow-command*.cs` (9 files) | dev-cli | examined | Read in full; the dev CLI was not built or run |
| `dotnet run` caching and Jaribu tag filter | dev-cli | sampled | One test file run in a scratch copy of the snapshot, plus small scratch projects |
| `TimeWarp.Nuru.DevCli` test, clean and self-install commands; Amuru and Nuru code the commands call | dev-cli | sampled | Read for the pinned versions, except Amuru's `format` and `run` builders, read at beta.18; `doctor`, `audit` and `benchmark` not read |
| Sibling repos' `tools/dev-cli/` | dev-cli | sampled | File lists and text search; three props files read |
| Build and repo config: root props files, `msbuild/`, `.slnx`, `.editorconfig`, `BannedSymbols.txt`, `.config/`, `.gitignore`, `.envrc`, `.githooks/`, `.vscode/`, `.tools/timewarp/ganda/` (18 files) | build-config | examined | Read in full; settings tested with small builds of scratch copies, not in the checkout |
| Analyzer rules in SDK 11.0.101 and the pinned analyzer packages | build-config | sampled | Versions and a few probe rules compared; full rule lists not compared |
| ganda audit checks and sibling repos' copies of these files | build-config | sampled | Text search; five `global.json` files read |
| `ganda hook` commands that `.githooks/` calls | build-config | skipped | Owned by timewarp-ganda |
| `readme.md`, `AGENTS.md`, `glossary.md`, `license`, `documentation/**`, `skills/**`, `.agent/**`, `assets/logo.png` (10 files) | docs | examined | Read in full, except the last few lines of the Ubuntu guide, and compared with the code; readme examples were not compiled |
| `assets/*.svg` (2 files) | docs | sampled | Checked for use only |
| `dev release` in `TimeWarp.Nuru.DevCli` 4.0.0-beta.28 | docs | examined | Guards and target search read and compared with the release guide; not run |
| Public pages the docs and package metadata link to | docs | sampled | Project site, package page and nuget.org page fetched; not every link followed |
| Debug and Release packing order, test configuration, and the IDE0005 rule | synthesis | sampled | Small builds and two single-file test runs in scratch copies; the full pipeline was not run |
