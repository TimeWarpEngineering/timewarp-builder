# Work: 025 Move TimeWarp tool config and Ganda audit baselines to .tools/timewarp

## Goal (implementer restatement)

- Move this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/`, following the TimeWarp tooling path migration specification, revision 2 (timewarp-flow blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`).
- Follow its Procedure in the claimed worktree: save `tools-timewarp-path-migration.sh` (blob `0e503cd4`) outside the checkout, run pre-checks P1 to P9, `ttp plan`, `ttp apply`, `ttp refs` and `ttp triggers` with only the edits its Allowed updates table permits, one commit, then post-checks Q1 to Q9 on it. Record Q10 (host) and Q11 (after merge) by kind.
- Move only the six mapped files, with unchanged bytes and mode. Change no key, value, or baseline entry.
- Leave Git hooks, `core.hooksPath`, every other `.timewarp/` file, the flat pilot paths, and every path ADR-0015 keeps where they are.
- On a `divergent`, `unreadable`, or `flat-pilot` row, a stopping `paths-ignore` filter, a failed pre-check, or a stopping match under Allowed updates, change nothing and end Blocked, naming each path.
- When every row is `missing` or `migrated`, record `No product change: already current under repo change spec tools-timewarp-paths`.
- No package bump and no release.
- Under `## Results`, write a `### Migration evidence` section: the plan lines, then one line per check id with its kind and its result.
- Done when `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc`, `.timewarp/suppression-baseline.json`, `.timewarp/line-cap-baseline.json`, `.timewarp/source-comments-baseline.json`, `.timewarp/region-annotations-baseline.json` are all missing on the merged default branch.
- Recheck first: test those conditions in the claimed worktree before changing anything.

## Review

- Round 1: Done

## Notes

- Recheck first: `.timewarp/dev.jsonc`, `.timewarp/suppression-baseline.json` and `.timewarp/line-cap-baseline.json` were tracked, so the done conditions did not hold and the move went ahead.
- The goal-restatement commit came before `ttp apply` because `ttp apply` refuses a dirty tree; the migration itself is one commit (`1e643d3`) with only the three renames and the two allowed prose edits.
- The `.timewarp/` directory now holds no tracked file. `.gitignore` keeps `/.timewarp/signals/` (out of scope, unchanged). Git hooks (`.githooks/`, `core.hooksPath=.githooks`) are unchanged.
- `ganda repo audit --fix` left no tracked change; its only P6 warning (`vscode-window-icon`) is fixed in the gitignored `.vscode/settings.json`.

## Results

Round 1 review disposition is clean. The three moves preserve blobs and modes. The two reference edits match revision 2. For Q6, the detailed line-cap probe requires failure above the inherited count. The recorded failure at 750 lines against 747 satisfies that check. The suppression probe also named its canonical baseline. Q10 and Q11 remain with the host and Flow 273.

Moved this repository's TimeWarp DevCli config and Ganda audit baselines from `.timewarp/` to their vendor-qualified `.tools/timewarp/` paths, following the tools-timewarp-paths migration spec revision 2. `.timewarp/dev.jsonc` is now `.tools/timewarp/dev-cli/dev.jsonc`, and `.timewarp/suppression-baseline.json` and `.timewarp/line-cap-baseline.json` are now under `.tools/timewarp/ganda/audit/`. All three are 100% renames with unchanged bytes and mode, and no key, value or baseline entry changed. The two prose references to the old `dev.jsonc` path (`documentation/developer/guides/releasing.md` and a Design comment in `tools/dev-cli/endpoints/workflow-command.cs`) now name the canonical path. No package bump and no release.

### How to validate

Smoke:
- `git diff -M --summary origin/master...HEAD` shows three `rename ... (100%)` lines and no other change outside `kanban/`, `releasing.md` and `workflow-command.cs`.
- `git ls-files .timewarp` prints nothing.
- `ganda repo audit --verbose` passes, with `analyzer-suppressions` at 53 suppressions and `source-file-line-cap` PASS.

Expect:
- A pull request that changes only `readme.md` still classifies as `Full build` (read from `.tools/timewarp/dev-cli/dev.jsonc` `buildPaths`), and a `kanban/`-only pull request still skips.
- An analyzer suppression added to a `.cs` file fails `analyzer-suppressions` and names `.tools/timewarp/ganda/audit/suppression-baseline.json`.
- The pull request's CI runs its build jobs (`workflow.yml` `pull_request` has no path filter).

Gates (tree `1e643d3`):
- `./bin/dev build`: exit 0, Build succeeded.
- Test files: none added or edited; no test file covers `WorkflowCommand` (grep of `tests/` and `tools/`), and the only production edit is a comment. CI runs the full suite.
- `ganda repo audit --fix`: exit 0, 45 passed, 0 failed, 0 warnings; no tracked change (rerun on the final tree with this work.md, same result).

### Migration evidence

Spec: tools-timewarp-paths revision 2, sha256 1f9d7f453f3db99d3a0913feef6f1dd1ca35f7bbe73192802b8f5ae5082f5161
Procedure: `tools-timewarp-path-migration.sh` blob 0e503cd45e4fc1e161820052f57c73676cb2a9af, saved to `/tmp/ttp-timewarp-builder.sh`
Plan:
```text
plan .timewarp/dev.jsonc -> .tools/timewarp/dev-cli/dev.jsonc: legacy-only => move
plan .timewarp/ganda.jsonc -> .tools/timewarp/ganda/ganda.jsonc: missing => none
plan .timewarp/suppression-baseline.json -> .tools/timewarp/ganda/audit/suppression-baseline.json: legacy-only => move
plan .timewarp/line-cap-baseline.json -> .tools/timewarp/ganda/audit/line-cap-baseline.json: legacy-only => move
plan .timewarp/source-comments-baseline.json -> .tools/timewarp/ganda/audit/source-comments-baseline.json: missing => none
plan .timewarp/region-annotations-baseline.json -> .tools/timewarp/ganda/audit/region-annotations-baseline.json: missing => none
```
Apply: `result: moved 3, removed 0 identical legacy copies` (exit 0). Apply-only probe commit `9972e16e1575` (dangling, not on the branch). Migration commit `1e643d3`.
Checks:
- P1 ran: ganda 1.0.0-beta.40+22ec1a3cceac32d267826486346bf9ffc28bad68; `merge-base --is-ancestor 23859d8d 22ec1a3c` exit 0
- P2 ran: `Directory.Packages.props:12` pins `TimeWarp.Nuru.DevCli` 4.0.0-beta.26
- P3 ran: origin/HEAD 628ad466 tracks `.timewarp/dev.jsonc` 100644 67ac626d, `.timewarp/line-cap-baseline.json` 100644 06e7a6f1, `.timewarp/suppression-baseline.json` 100644 5f76d3af; nothing under `.tools`
- P4 n/a: no `ganda.jsonc` is tracked in either namespace
- P5 ran: `ttp classify` at base 48c677c (pre-migration HEAD) from `.` and `source`: readme.md-only pull_request `Build path changed: readme.md` => build; kanban-only pull_request => skip; kanban-only push => build; no conflict warning, no `could not be read`
- P6 ran: `ganda repo audit --verbose` passes (43 passed, 1 warning `vscode-window-icon`); analyzer-suppressions 53, none above the baseline; source-file-line-cap PASS; source-comments SKIP (off, no include); region-annotations PASS
- P7 ran: `ttp refs` => `documentation/developer/guides/releasing.md:14` and `tools/dev-cli/endpoints/workflow-command.cs:9`, both naming `.timewarp/dev.jsonc`; no `.tools/` match
- P8 ran: `ttp triggers` exit 0; `workflow.yml` pull_request runs for every legacy path (no-filter); `workflow.yml` push skips every legacy path (paths filter has no `.timewarp/` entry), so no `=> needs .tools/**` line
- P9 source review: `releasing.md:14` Markdown prose (replace); `workflow-command.cs:9` `#region Design` comment, not code (replace); no workflow filter to widen; no `paths-ignore`; `dev.jsonc` entries name neither namespace; no `ganda.jsonc`, so no `worktree.onCreate`
- Q1 ran: `ttp check` => `check: pass` (three canonical files keep mode 100644 and their origin/HEAD blobs)
- Q2 ran: `git diff -M --stat HEAD~1 HEAD` => three renames at 100% (`--summary`), `releasing.md` 1 line, `workflow-command.cs` 1 line; `origin/HEAD...HEAD` adds only this task's `kanban/` files
- Q3 n/a: no `ganda.jsonc`
- Q4 ran: same probes as P5 at base `1e643d3`, from `.` and `source`: readme.md-only pull_request => build, kanban-only pull_request => skip, kanban-only push => build; equal to P5, no conflict warning
- Q5 ran: Q4 ran in a linked scratch worktree (`git worktree add --detach`), from the root and `source`, same results; Q3 in a clean clone n/a (no `ganda.jsonc`)
- Q6 ran: `ganda repo audit --verbose` passes (44 passed, 1 warning; `dev-audit` ran instead of skipping because the change now touches a build path); analyzer-suppressions 53, source-file-line-cap PASS, source-comments SKIP, region-annotations PASS, equal to P6. Probe `#pragma warning disable CA1822` in `source/timewarp-builder/global-usings.cs`: analyzer-suppressions FAIL, names `.tools/timewarp/ganda/audit/suppression-baseline.json`. Probe 3 lines appended to `.agent/workspace/2026-02-06-t00-00-00-ubuntu-custom-tools-discovery-guide.md`: source-file-line-cap FAIL `750 lines, baseline 747` (the message names the count, not the file). Both reverted, `git status` clean
- Q7 ran: base->apply-only commit as pull_request `Build path changed: .timewarp/dev.jsonc` => build; as push => build; migration->probe changing only `.tools/timewarp/ganda/audit/line-cap-baseline.json` as pull_request `Build path changed: .tools/timewarp/ganda/audit/line-cap-baseline.json` => build
- Q8 ran: `ttp triggers` exit 0; `workflow.yml` pull_request runs for every canonical path (no-filter); push legacy and canonical both skip, equal to P8
- Q9 n/a: no `ganda.jsonc`, no `worktree.onCreate`
- Q10 host: see the walk's audit and attest step and the pull request checks
- Q11 after merge: Flow 273 (the merge commit also changes `tools/dev-cli/endpoints/workflow-command.cs`, which the push filter `tools/**` matches)

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 5e87ec8e-e22c-4a90-b22e-a1d8f045708c, max-turns 500, Done — 2026-12-21T08:47:24Z
- Round 1 general review by Codex with read-only search assistance, effort 1, uncapped. Reviewed `36aa5e299291192f539d0ea044951e4630f32c44` against the task, restatement, pinned specification and recorded gates.
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-21T08:48:41Z
