# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 429ade65223e5f89ac8c804ebc8ff1d0427cd6fb..797276b607f83a9ca6a46663479f535491dc2856
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/028-refresh-outdated-nu-get-packages-in-time-warp-engineering-timewarp-builder/work.md:48

Opportunity. The recorded gates do not cover the test-framework and dev CLI bumps. Results says "No targeted tests applied because no production code or test files changed", but this change moves TimeWarp.Jaribu from beta.23 to beta.25, and tests/Directory.Build.props references it for all six test runfiles. The runfiles also inherit the bumped Roslynator 5.1.0 analyzers with warnings as errors. Trigger (produced): `./bin/dev build` builds only source/timewarp-builder/timewarp-builder.csproj (tools/dev-cli/endpoints/build.cs), and timewarp-builder.slnx does not list the tests, so no recorded gate compiles or runs a Jaribu consumer. The record also does not say that the dev CLI was rebuilt with Nuru and DevCli beta.28, Amuru and Amuru.Tools beta.17, and Terminal beta.10. The bin/dev timestamp suggests it was, but that is not a recorded result. Impact: an incompatibility in six of the nine bumped packages would first show up in CI. Fix: rebuild the dev CLI with `dotnet run --file tools/dev-cli/dev.cs -- self-install`, run `./bin/dev test`, record both results under Gate results, add them to How to validate, and replace the "No targeted tests applied" line. Fix any failure they show. Targeted command run for this finding: `dotnet run tests/scope-extensions.run.cs`, because I suspected the new Jaribu or Roslynator versions might break the test runfiles. It compiled and passed 3 of 3, so no breakage is known; the other five runfiles were not run. Recurrence: CI runs `dev test` on every pull request; a package-refresh task spec that asks for `dev test` when Jaribu moves would catch it earlier.

## Reviewer summary

The package change itself is correct, but one finding is open: the recorded gates do not cover six of the nine bumped packages.

I reviewed task 028 at 797276b. The only product difference from current origin/master is nine version pins in Directory.Packages.props, and each matches the version the task lists. CodeStyle stays at 5.12.0 and 5.13.0 is deferred, as the resume note asks. The .editorconfig block is identical to the one task 029 put on master. A trial merge with origin/master has no conflicts, and the library version is unchanged. The implementer restatement matches the task, so there is no misread.

M1: work.md says no targeted tests applied. However, TimeWarp.Jaribu is the test framework, and `./bin/dev build` compiles only source/timewarp-builder. No recorded gate therefore exercises the Jaribu bump, or explicitly shows the dev CLI was rebuilt on the new Nuru, Amuru and Terminal packages.

I ran one targeted command, `dotnet run tests/scope-extensions.run.cs`, because I suspected the bumped Jaribu and Roslynator packages might break the test runfiles. It compiled and passed 3 of 3 tests, so I found no breakage. The other five runfiles were not run. I did not run a full build, the full test suite or an audit.

Next step: a small fix pass that runs the dev CLI self-install and `./bin/dev test`, then records both results in work.md. No product change is expected unless one of them fails.

## Reviewer detail

fix pass needed for open findings M1
