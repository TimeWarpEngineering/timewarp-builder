# Proposed architecture

- Written by: claude-opus-5-6 / 291f704a-8b95-4f71-9d28-92e1314a0005
- Snapshot: `1a1eaf9f3`. The observed diagram and the edge numbers are in `architecture.md`.
- **This assumes the package stays.** The owner has not decided that yet (RR-core-03). If it is retired, the library and
  the published edges P1 and P2 go away, and this diagram does not apply.

## Projects and packages (proposed)

```mermaid
flowchart LR
  subgraph repo[timewarp-builder repository]
    lib["TimeWarp.Builder (2 interfaces)"]
    tests["tests/*.cs (2 runfiles)"]
    dev["dev (tools/dev-cli)"]
  end

  tests -->|"E1 #:project in each file"| lib
  tests -->|E2| jaribu[TimeWarp.Jaribu]
  dev -->|E3| nuru[TimeWarp.Nuru]
  dev -->|"E4 source-only, now with the release pipeline"| devcli[TimeWarp.Nuru.DevCli]
  dev -->|E5| amuru[TimeWarp.Amuru]
  dev -->|E6| amurutools[TimeWarp.Amuru.Tools]
  dev -->|E7| terminal[TimeWarp.Terminal]
  lib -.->|E8 build only| buildtasks[TimeWarp.Build.Tasks]
  lib -.->|E9 build only| srcgen[TimeWarp.SourceGenerators]

  nuru -->|P1| pkg["TimeWarp.Builder (published, Release build)"]
  terminal -->|P2| pkg
  jaribu -->|P3| terminal
```

No edge is added or removed. The review found no cycle, forbidden edge or leak to fix. What changes:

| Part | Today | Proposed | Task | Findings |
|------|-------|----------|------|----------|
| Library | Two interfaces and four extension methods | Two interfaces | T2 | RR-core-02 |
| E1 | One `ProjectReference` in `tests/Directory.Build.props:33` | A `#:project` line in each test file, so `dotnet run` notices library changes | T3 | RR-dev-cli-01 |
| E4 | The release pipeline is three local files that call DevCli services | DevCli owns the pipeline and `dev` calls it | T13, T15 | RR-release-03 |
| Published package | Debug build | The Release build that CI tested | T1, T3, T5 | RR-core-01, RR-x-01, RR-release-02 |

If T16 is done, DevCli also supplies the `test` command (RR-dev-cli-04). That adds no edge either.

## CI workflow (proposed)

```mermaid
flowchart LR
  pr[pull request] --> ci
  push["push to master, except kanban-only"] --> ci
  merge["dispatch: merge"] --> ci
  rel[GitHub release] --> release
  bg["dispatch: break-glass or probe"] --> release

  ci["job ci<br/>contents: read"] -->|"master only: Packages artifact, 90 days"| store[(Actions artifacts)]
  store --> release["job release<br/>contents: read, actions: read, id-token: write"]
  release -->|not for a probe| nuget[nuget.org]
```

| Part | Today | Proposed | Task | Findings |
|------|-------|----------|------|----------|
| Jobs | One job with every permission | Two jobs; only `release` can request a publishing key | T4 | RR-release-04 |
| Artifacts | Kept 7 days and pruned to the last two | Kept 90 days, no prune | T4 | RR-release-05 |
| Push filter | 14 paths that trigger a run | Every push except kanban-only ones | T4 | RR-release-06 |
| CI steps | Build `bin/dev`, then run four commands with it | Run the four handlers in process | T5 | RR-release-07 |
| Package check | File names only | Also refuse a Debug build, before upload | T5 | RR-release-02 |

## Checks for these rules

| Rule | Check | Status |
|------|-------|--------|
| The shipped DLL is an optimized Release build | DevCli's `ReadPackedAssemblyBuildInfo`, run after pack | Code exists; calling it here is T5 |
| Building never writes a package without a condition | `ganda repo audit` | Proposed, T18 |
| Runfile tests name their project in the file | `ganda repo audit` | Proposed, T18 |
| A job that runs for pull requests cannot request a publishing key | `ganda repo audit` | Proposed, T18 |

The two evidence gaps in `architecture.md` (may the library take a runtime dependency, and may `dev` depend on packages
that use it) were not raised as findings, so nothing is proposed for them.

Status: complete
