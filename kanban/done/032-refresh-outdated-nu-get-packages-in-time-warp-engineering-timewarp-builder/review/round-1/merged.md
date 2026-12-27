# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: b76512f456073861e5ef8c099a5ca58e93a825ff..7a8fc0830294406697d6fe3283f67007a06bc1f7
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: tools/dev-cli/global-usings.cs:7

Opportunity. `global using System.Globalization;` is now unused. Trigger (produced): this change removed the only CultureInfo use in tools/dev-cli (workflow-command.release-publish.cs:101), and the DevCli package sources fully qualify their own uses. Impact: one dead line, with no build or runtime effect. Fix: delete the line. Recurrence: an unused-using diagnostic (IDE0005) enforced in the build. Wontfix rationale: harmless leftover that should not hold a dependency wave; delete it on the next dev CLI edit.

## Reviewer summary

The review found nothing blocking: 0 bugs, 0 suggestions, and 1 nit that I accepted as wontfix.

**Task match:** All eight TimeWarp pins in Directory.Packages.props match the versions the task lists. The library <Version> is unchanged. The implementer's goal restatement matches the task, so there is no misread to record. Files beyond Directory.Packages.props changed for two reasons. Six dev CLI call sites no longer compiled against Amuru beta.19. BannedSymbols.txt has a one-word skill-name fix that looks like the audit --fix baseline; the implementer's Results did not mention it, so I noted it there.

**Behavior check:** I decompiled Amuru.Tools beta.17 and beta.19 and compared the builders this CLI uses.
- The edited calls still produce `--file`, lowercase `--verbosity` values and the numeric run id.
- `DotNet.Tool().Run` now adds a `--` separator, which CI's `dev test --coverage` step goes through. I ran one targeted command to check that form: `dotnet tool run dotnet-coverage -- collect ... -- dotnet --version`. It exited 0 and wrote its output file.
- NuGet push now passes the API key through the `NUGET_API_KEY` environment variable instead of `--api-key`. The NuGet libraries in SDK 11.0.101 contain that variable name, and the workflow uses 11.0.x. I did not run a push.

**Gates:** I did not run the build, tests or audit. The implementer recorded a clean build, a working self-install, one test file passing (3 cases) and an audit with no failures. The full test suite and the coverage run were not run locally, so they depend on CI. No PR was open when I checked.

**Follow-up:** The next real release from this repo will be the first to use the new API-key path. Delete the leftover global using the next time the dev CLI is edited.

I added the review disposition to work.md and wrote review/disposition.md. Both are unstaged for the host.
