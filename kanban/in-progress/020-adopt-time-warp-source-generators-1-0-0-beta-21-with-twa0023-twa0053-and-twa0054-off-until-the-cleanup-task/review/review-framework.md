# Review framework — task 020

**Date:** 2026-12-07
**Host task:** kanban/in-progress/020-adopt-time-warp-source-generators-1-0-0-beta-21-with-twa0023-twa0053-and-twa0054-off-until-the-cleanup-task/
**Diff scope:** branch `task/020-adopt-time-warp-source-generators-1-0-0-beta-21` vs master (merge-base `21a64dc`). Product diff is `.editorconfig` and `Directory.Packages.props`. Commits: `cb5cfab`, `0f373ba`, `30d8528`.
**Plan / brief:** Adopt TimeWarp.SourceGenerators 1.0.0-beta.21 and switch TWA0023, TWA0053, and TWA0054 off until task 021. Other stale TimeWarp pins may move when they build clean. The checklist requires `package-pin-currency` green.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle grok 4.7, print mode, 2026-12-07 (this launch has no vendor session id). Implementer session `b5e1af82-cf70-4209-bc85-077f4a4c0463`.

## Budget (by-diff)

- Lines changed: 181
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
