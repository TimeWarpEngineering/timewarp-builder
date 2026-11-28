# Review framework

## Budget (by-diff)

- Lines changed: 65
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Scope

**Date:** 2026-11-29
**Host task:** kanban/in-progress/019-refresh-outdated-nu-get-packages-in-time-warp-engineering-timewarp-builder/
**Diff scope:** branch `task/019-refresh-outdated-nu-get-packages-in-time-warp` vs `master` (merge base); product change is `Directory.Packages.props` only (commit 1595e4d)
**Plan / brief:** bump six dev-only TimeWarp pins to the wave-listed versions; leave `<Version>` alone
**Effort:** 1 (general only)
**Reviewer roster:** general (review oracle, Claude Opus 5.5)
**Session IDs:** review oracle session not exposed to the oracle

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Re-verify claims by reading the diff and the kitchen `## Results` / `### How to validate`
- No full build, test run, audit, or hooks; those belong to the implementer record, host audit node, and CI
- Prior rounds are immutable; new work goes in `round-(N+1)/`
