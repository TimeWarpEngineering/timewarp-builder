# Repository review scope

- Trigger: ganda repo review (comprehensive), 2026-12-23
- Repository: TimeWarpEngineering/timewarp-builder
- Source checkout: /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-builder/master (branch master)
- Host task: 030 (kanban/to-do/030-repository-review-of-timewarp-builder)

## Snapshot identity

- Reviewed revision: 1a1eaf9f3316350f7c03536de25045cdba3a35ca
- Local change identity: e69de29bb2d1d6434b8b29ae775ad8c2e48c5391
- Excluded host folder: kanban/to-do/030-repository-review-of-timewarp-builder
- Host checkout (not the reviewed snapshot): /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-builder/task-030-repository-review-of-timewarp-builder at 84774c27f416a9dbd9f90eb704383c6e0a436c35

Identity and changed paths are the Flow 253 identity and per-path commands, run in the source
checkout with `<sha>` = the reviewed revision and `<host>` = the excluded host folder.

## Changed paths

- none

## Boundaries

In risk order. Each is one boundary-review unit. Together they cover all 58 tracked files outside
`kanban/`, each in exactly one boundary.

| Order | Slug | Files | Paths | Why this order |
|-------|------|-------|-------|----------------|
| 1 | `core` | 13 | `source/**`, `tests/**` | The shipped public API, its package metadata, and its tests |
| 2 | `release` | 6 | `tools/dev-cli/endpoints/workflow-command*.cs`, `.github/workflows/workflow.yml`, `.tools/timewarp/dev-cli/dev.jsonc` | Publishes to nuget.org, has the most failure paths, and has no tests |
| 3 | `dev-cli` | 9 | the rest of `tools/dev-cli/**` | Local and CI build, test, pack, and format commands |
| 4 | `build-config` | 18 | `Directory.Build.props`, `Directory.Packages.props`, `msbuild/**`, `timewarp-builder.slnx`, `.editorconfig`, `BannedSymbols.txt`, `.config/**`, `.gitignore`, `.envrc`, `.githooks/**`, `.vscode/**`, `.tools/timewarp/ganda/**` | Enforcement that applies to every project |
| 5 | `docs` | 12 | `readme.md`, `AGENTS.md`, `glossary.md`, `license`, `documentation/**`, `skills/**`, `assets/**`, `.agent/**` | Derived output, checked for drift after the code |

Neighbours each reviewer may read:

- `core`: consumers' use of the package in timewarp-nuru, timewarp-terminal, and timewarp-ramani.
- `release`: `releasing.md`, `tools/dev-cli/endpoints/pack.cs`, `source/Directory.Build.props`, and the
  `TimeWarp.Nuru.DevCli` 4.0.0-beta.28 services it calls (NuGet cache).
- `dev-cli`: `workflow-command.cs`, which calls its commands, and the DevCli package's `test` route.
- `build-config`: every `Directory.Build.props` that imports the root one.
- `docs`: any file a document describes.

Out of scope: `kanban/` (task history, evidence of intent only) and the source of sibling packages.
Generated output is not in the checkout and cannot be produced without a build (`coverage.md`).

## Budgets

Limits are the ones the launcher seeded in `state.md`; the inventory leaves them unchanged.

| Budget | Limit | Planned |
|--------|-------|---------|
| Boundary reviews | 6 | 5, leaving one for a second reviewer |
| Files per boundary reviewer | 40 | 18 at most, before neighbours |
| Challenge rounds | 2 | up to 2 |
| Debate iterations each | 3 | none planned |
| Launcher units per run | 24 | about 11: inventory, 5 boundaries, synthesis, 1 or 2 challenge rounds, disposition, recommendations |

Status: complete
