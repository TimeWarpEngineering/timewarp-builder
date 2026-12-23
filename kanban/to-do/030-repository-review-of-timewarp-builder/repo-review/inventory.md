# Inventory

Snapshot `1a1eaf9f3` (`scope.md`, Snapshot identity). Paths are relative to the source checkout.
This file records facts. It raises no findings; boundary reviewers decide what the facts mean.

## Revision check

- The source checkout is on `master` at `84774c27f`, two commits past the reviewed revision. Both
  commits touch only this host task's folder, which the identity excludes.
- `git status --porcelain` is empty. No uncommitted or untracked files are in the snapshot.
- Outside `kanban/` the snapshot tracks 58 files. `kanban/` tracks 134 more.

## Projects and packages

| Unit | Kind | Path | Ships |
|------|------|------|-------|
| `TimeWarp.Builder` | class library, `net11.0` | `source/timewarp-builder/timewarp-builder.csproj` | Yes. The only packable project. Version `2.1.0-beta.4` (`source/Directory.Build.props:8`) |
| 6 Jaribu test runfiles | file-based apps | `tests/*.cs`, configured by `tests/Directory.Build.props` | No |
| `dev` | Nuru runfile, published AOT to `bin/dev` | `tools/dev-cli/dev.cs`, configured by `tools/dev-cli/Directory.Build.props` | No |

- Solution `timewarp-builder.slnx` holds the library project and lists `tools/dev-cli/dev.cs` as a
  solution `File`, not a `Project`. The tests are not in it.
- Packages are managed centrally in `Directory.Packages.props`. No runfile has a `#:project`,
  `#:package`, or `#:property` line; references come from the folder `Directory.Build.props` files.
- There is no `InternalsVisibleTo`, `nuget.config`, `samples/`, `benchmarks/`, or non-.NET
  manifest. `.config/dotnet-tools.json` pins one tool, `dotnet-coverage` 18.12.0.
- The org's published `TimeWarp.Builder` versions in the local NuGet cache are 1.0.0 and
  2.1.0-beta.1 to beta.3. The cached nuspecs declare no dependencies.

## Ownership

| Responsibility | Owner | Source |
|----------------|-------|--------|
| Contract for a builder that returns its product | `IBuilder<out TBuilt>` | `source/timewarp-builder/i-builder.cs` Purpose, Design |
| Contract for a builder that returns to its parent | `INestedBuilder<out TParent>` | `source/timewarp-builder/i-nested-builder.cs` Purpose, Design |
| `Also`, `Apply`, `Let`, `Run` on every type | `ScopeExtensions` | `source/timewarp-builder/scope-extensions.cs` Purpose, Design |
| Version, package metadata, pack on build | `source/Directory.Build.props` | the file |
| Framework, analyzers, warnings as errors | root `Directory.Build.props` | the file |
| Repository paths | `msbuild/repository.props` | the file. `ArtifactsDirectory`, `PackagesDirectory` and `RepositoryRoot` have readers here; the other names had none in the `*.props`, `*.csproj`, `*.targets` and `*.cs` files searched |
| `build`, `test`, `pack`, `format`, `verify-samples`, `workflow` | this repo | `tools/dev-cli/endpoints/*.cs` |
| `audit`, `benchmark list`, `benchmark run`, `check-version`, `clean`, `doctor`, `release`, `self-install` | `TimeWarp.Nuru.DevCli` 4.0.0-beta.28 (source-only package) | its `build/*.props` compiles 61 files from `content/any/endpoints` and `content/any/services` |
| CI mode, tag assertion, run ordering, package-set check, pull request classification | `TimeWarp.Nuru.DevCli` services | called from `workflow-command*.cs` |
| CI triggers, OIDC login, artifact upload and prune | `.github/workflows/workflow.yml` | the file |
| Git hooks | `ganda`, through shims in `.githooks/` | the files |

## Public surface

- **Library:** 3 public types, 6 public members, in namespace `TimeWarp.Builder`:
  - `IBuilder<out TBuilt>.Build()`
  - `INestedBuilder<out TParent>.Done()`, with `TParent : class`
  - `ScopeExtensions.Also<T>`, `Apply<T>`, `Let<T, TResult>`, `Run<T>`, all with unconstrained `T`
- **Package contents beyond the assembly:** `readme.md` and `assets/logo.png`. No XML
  documentation file (`timewarp-builder.csproj:17`).
- **CLI:** the `dev` commands listed above. `workflow` takes `--mode` and `--api-key`.
- **Workflow dispatch inputs:** `mode` (`merge`, `release`, `probe`) and `confirm`.
- **Templates and HTTP endpoints:** none.

## Consumers

From the `source/` trees of the consumers' origin-home checkouts on this machine, read 2026-12-23.
Each pins `TimeWarp.Builder` 2.1.0-beta.3.

| Repository | Projects that reference it | Use |
|------------|----------------------------|-----|
| timewarp-nuru | `timewarp-nuru` | 2 `IBuilder` and 4 `INestedBuilder` implementations |
| timewarp-terminal | `timewarp-terminal` (and a using in `timewarp-terminal-layout`) | 4 `IBuilder` implementations |
| timewarp-ramani | `timewarp-ramani`, `-classes`, `-interactions`, `-packages`, `-usecases` | 6 `IBuilder` and 4 `INestedBuilder` implementations |

Consumer use of `ScopeExtensions` was not established. A text search for `.Apply(` and `.Also(`
matches unrelated methods, so the `core` reviewer needs a search tied to the type.

## Generators, analyzers, and emitted code

- Analyzers on every project (`Directory.Build.props:63-81`): three Roslynator packages,
  NetAnalyzers, CSharp.CodeStyle, BannedApiAnalyzers, and `TimeWarp.SourceGenerators`
  1.0.0-beta.23. `TimeWarp.Build.Tasks` stamps assembly metadata.
- `dev` also runs the Nuru generator (`InterceptorsNamespaces`, `tools/dev-cli/Directory.Build.props:32`).
- `EmitCompilerGeneratedFiles` writes to `artifacts/generated/`. The source checkout has no
  `artifacts/` folder and this review runs no build, so **no emitted code was read**. What the
  generators emit for this repo is unverified.
- This repository contains no generator, analyzer, or template of its own.

## Tests

| Runfile | Covers | Tests |
|---------|--------|-------|
| `tests/i-builder.build.cs` | `IBuilder.Build`, covariance | 3 |
| `tests/i-nested-builder.done.cs` | `INestedBuilder.Done`, covariance, use with scope extensions | 4 |
| `tests/scope-extensions.also.cs` | `Also` | 4 |
| `tests/scope-extensions.apply.cs` | `Apply` | 3 |
| `tests/scope-extensions.let.cs` | `Let` | 4 |
| `tests/scope-extensions.run.cs` | `Run` | 3 |

- 21 tests cover all six public members. Task 029's `## Results` records all of them passing on
  2026-12-23. This review did not run them.
- No test covers `tools/dev-cli/`, including the release pipeline, or `workflow.yml`.

Status: complete
