# Review framework

## Budget (by-diff)

- Lines changed: 187
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Scope

**Date:** 2026-12-09
**Host task:** kanban/in-progress/021-remove-the-twa0023-twa0053-twa0054-opt-out-and-fix-the-repo-under-time-warp-source-generators-1-0-0-beta-21/
**Diff scope:** branch `task/021-remove-the-twa0023-twa0053-twa0054-opt-out-and-fix` vs `master` (product change: `Directory.Packages.props` only; rest is kanban)
**Plan / brief:** take the six patch pins, keep TWA0023/TWA0053/TWA0054 on at default severity under SourceGenerators 1.0.0-beta.22, record the CS1591 choice
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle (Claude Opus 5.5, claude-opus-5-5), 2026-12-09

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading
  the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks
- Exception: one targeted command may check one suspected bug; the finding names it
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
