# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: b76512f456073861e5ef8c099a5ca58e93a825ff..7a8fc0830294406697d6fe3283f67007a06bc1f7
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: tools/dev-cli/global-usings.cs:7

Opportunity. `global using System.Globalization;` is now unused. Trigger (produced): this change removed the only CultureInfo use in tools/dev-cli (workflow-command.release-publish.cs:101), and the DevCli package sources fully qualify their own uses. Impact: one dead line, with no build or runtime effect. Fix: delete the line. Recurrence: an unused-using diagnostic (IDE0005) enforced in the build. Wontfix rationale: harmless leftover that should not hold a dependency wave; delete it on the next dev CLI edit.

## Reviewer notes

Reviewed the full branch diff against origin/master, the task, the goal restatement, and the recorded Results and How to validate. The eight pins match the task, the library version is untouched, and the restatement matches the task. Decompiled Amuru.Tools beta.17 and beta.19 to compare the builders the dev CLI calls. RunTarget.File emits --file, Verbosity emits the same lowercase values, and Download(long) formats the run id with the invariant culture. WithEnvironmentVariable is still called for the Jaribu filter and compiles against the new base builder. Two behavior changes sit outside the diff. The tool run builder now inserts a -- separator before the tool's arguments; one targeted command, `dotnet tool run dotnet-coverage -- collect ... -- dotnet --version`, exited 0, run because CI's test step uses that path. NuGet push now passes the API key as NUGET_API_KEY; that name is present in the NuGet assemblies of SDK 11.0.101 and CI installs 11.0.x, but no push was run. The recorded gates cover the change, with the full test suite and coverage run left to CI. One nit, M1, is accepted as wontfix. No open findings.
