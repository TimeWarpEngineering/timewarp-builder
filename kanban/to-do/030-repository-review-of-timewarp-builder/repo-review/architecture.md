# Architecture: observed and intended

Snapshot `1a1eaf9f3`. The observed diagram uses only references found in manifests. The proposed
diagram, if any, belongs to `proposed-architecture.md` in a later phase.

## Observed

```mermaid
flowchart LR
  subgraph repo[timewarp-builder repository]
    lib["TimeWarp.Builder (library)"]
    tests["tests/*.cs (6 runfiles)"]
    dev["dev (tools/dev-cli)"]
  end

  tests -->|E1 project| lib
  tests -->|E2| jaribu[TimeWarp.Jaribu]
  dev -->|E3| nuru[TimeWarp.Nuru]
  dev -->|E4 source-only| devcli[TimeWarp.Nuru.DevCli]
  dev -->|E5| amuru[TimeWarp.Amuru]
  dev -->|E6| amurutools[TimeWarp.Amuru.Tools]
  dev -->|E7| terminal[TimeWarp.Terminal]
  lib -.->|E8 build only| buildtasks[TimeWarp.Build.Tasks]
  lib -.->|E9 build only| srcgen[TimeWarp.SourceGenerators]

  nuru -->|P1| pkg["TimeWarp.Builder 2.1.0-beta.3 (published)"]
  terminal -->|P2| pkg
  jaribu -->|P3| terminal
```

| Edge | Reference | Source |
|------|-----------|--------|
| E1 | `ProjectReference` to `timewarp-builder.csproj` | `tests/Directory.Build.props:33` |
| E2 | `PackageReference TimeWarp.Jaribu` | `tests/Directory.Build.props:31` |
| E3 | `PackageReference TimeWarp.Nuru` | `tools/dev-cli/Directory.Build.props:47` |
| E4 | `PackageReference TimeWarp.Nuru.DevCli` | `tools/dev-cli/Directory.Build.props:48` |
| E5 | `PackageReference TimeWarp.Amuru` | `tools/dev-cli/Directory.Build.props:49` |
| E6 | `PackageReference TimeWarp.Amuru.Tools` | `tools/dev-cli/Directory.Build.props:50` |
| E7 | `PackageReference TimeWarp.Terminal` | `tools/dev-cli/Directory.Build.props:51` |
| E8 | `PackageReference TimeWarp.Build.Tasks`, `PrivateAssets="all"` | `Directory.Build.props:79` |
| E9 | `PackageReference TimeWarp.SourceGenerators`, `PrivateAssets="all"` | `Directory.Build.props:80` |
| P1 | nuspec dependency | `timewarp.nuru.nuspec` 4.0.0-beta.28, NuGet cache |
| P2 | nuspec dependency | `timewarp.terminal.nuspec` 2.0.0-beta.10, NuGet cache |
| P3 | nuspec dependency | `timewarp.jaribu.nuspec` 1.0.0-beta.25, NuGet cache |

E8 and E9 come from the root props file, so they apply to the tests and `dev` too. The diagram
draws them once. P1 to P3 are published edges outside this repository, included because they lead
back to the package this repository ships. Third-party analyzers and Shouldly are left off:
neither appears in a public signature.

### Cycles, forbidden edges, and leaks

- **Cycles:** none among projects or packages. `TimeWarp.Builder` has no runtime dependency, so no
  path leaves it. `dev` and the tests do reach the *published* `TimeWarp.Builder` through P1 to
  P3. That is a bootstrap loop between repositories: the release tool for a new version runs on an
  older one. The library's dependency graph is not part of it.
- **Version overlap in tests:** the tests reference the local project (E1) and also reach the
  2.1.0-beta.3 package through E2, P3 and P2. NuGet prefers the project reference. This rests on
  NuGet's documented behaviour; no restore output was read.
- **Transitive leaks:** none. The public signatures use only `Action<T>`, `Func<T, TResult>` and
  type parameters.
- **Forbidden edges:** none observed against the intent sources below.

## Intended constraints

| Rule | Intent source | Machine check |
|------|---------------|---------------|
| `IBuilder` and `INestedBuilder` stay minimal and independent of each other | Design, `source/timewarp-builder/i-builder.cs:6-8` | None. Proposed: a public API snapshot test, only if a reviewer finds the risk real |
| `TBuilt` and `TParent` are covariant | Design, `i-builder.cs:6`, `i-nested-builder.cs:8` | Existing: the covariance tests do not compile without `out` |
| Scope extensions attach to every type | Design, `scope-extensions.cs:10-11` | Partial: value-type tests cover `Also` and `Let`, so a `class` constraint on those two fails to compile |
| Delegates are null-guarded; the receiver is not | Design, `scope-extensions.cs:12-13` | Existing for the delegate half: four `Null*_Should_ThrowArgumentNullException` tests. None for the receiver half |
| The library is AOT and trim compatible | `IsAotCompatible` and the analyzers, `timewarp-builder.csproj:10-12` | Existing: analyzer warnings fail the build |
| No `System.Console` or `ProcessStartInfo` | `BannedSymbols.txt:1-2` | Existing: BannedApiAnalyzers with warnings as errors |
| Release promotes the CI artifact and never rebuilds | Design, `workflow-command.cs:15-17`, `workflow-command.release.cs:5-7` | At run time only: locate-run and verify steps. No test |
| Release pushes only to nuget.org | Design, `workflow-command.release.cs:7` | None beyond the single constant, `workflow-command.cs:27` |
| A released commit is on master and matches its tag | Design, `workflow-command.release-gate.cs:5-8` | At run time: tag-pin and ancestor checks. No test |
| Pull request classification comes from the shared classifier | Design, `workflow-command.cs:6-10` | Existing: `ganda repo audit` check `dev-workflow-classifier` |
| `CSharp.CodeStyle` stays at or below the SDK's Roslyn version | `.editorconfig:431-433`, task 029 | Existing: `package-pin-currency` with the `sdk-roslyn` ceiling |

### Evidence gaps

1. **May `TimeWarp.Builder` take a runtime dependency?** It has none today, and Nuru, Terminal and
   Ramani all sit above it, so a dependency on any of them would create a cycle. No Design region,
   test, or audit check states the rule. Checked: the library's regions, `timewarp-builder.csproj`,
   `ganda why` on the library files, and `ganda repo audit --list-checks`. It would live in a Design
   region or a `PackageConformance.Check` test.
2. **May `dev` use packages that depend on `TimeWarp.Builder`?** The bootstrap loop above is
   observed but not discussed in `dev.cs` Design or `tools/dev-cli/Directory.Build.props`. It would
   live in `dev.cs` Design.

A gap is not a Violation. The reviewer who owns the boundary decides whether to report it.

## Documentation compared with the code

Read last, as outputs. These are leads for the `docs` and `build-config` reviewers, who re-check
them and assign any finding ids.

- `readme.md:111-114` lists Nuru and Terminal as users and leaves out Ramani, which has five
  projects that reference the package.
- `documentation/developer/guides/releasing.md:39` says the props version is 2.0.0. It is
  2.1.0-beta.4. Open task 023 covers the guide's version-bump step.
- `AGENTS.md:8` gives `dotnet test` for all tests, "if any test projects exist". None do: the tests
  are Jaribu runfiles, and `readme.md:118` gives `dev test`.
- `Directory.Build.props:57` explains suppressing seven `IL*` warnings. The `NoWarn` on line 59
  contains none of them.
- `readme.md`, the `Design` regions, and the signatures agree on what the six public members do.

Status: complete
