# Bump version to 2.1.0-beta.2 for release

## Goal (implementer restatement)

`2.1.0-beta.1` is already tagged and published, so a release from master refuses that version. Tasks 020 and 021 changed the shipped library (docs cleanup, documentation-file generation off, dev-only package pins) without a public API change. Those changes need a new prerelease number before they can ship.

The product change is one line: `<Version>` in `source/Directory.Build.props` becomes `2.1.0-beta.2`. No other file that the pack reads may still require `2.1.0-beta.1`. Older kanban notes that describe the beta.1 release stay as history. `./bin/dev build` must succeed with zero warnings and pack `TimeWarp.Builder.2.1.0-beta.2`. This task does not run `dev release`. The launching session cuts the release from master after CI is green. The bump commit is the last commit on this branch, so the tip the host attests is the tree the release job will ship.

## Description

`v2.1.0-beta.1` is tagged and on nuget.org, so `dev release` refuses on master. Change
`<Version>` in `source/Directory.Build.props` from `2.1.0-beta.1` to `2.1.0-beta.2`. That is
the whole change.

Since `v2.1.0-beta.1` the shipped library changed in tasks 020 and 021: comment and XML doc
cleanup in `source/timewarp-builder/`, `GenerateDocumentationFile` off on the packable project,
and dev-only package pins. No public API changed.

Make no hand commit on the branch after the bump commit: an unattested branch tip fails the
release job's attestation gate (see the `tw-release` skill). The release itself (`dev release`
from master after CI is green) is cut by the launching session, not by this task.

## Checklist

- [x] `source/Directory.Build.props` has `<Version>2.1.0-beta.2</Version>`
- [x] No other version string in the repo still pins `2.1.0-beta.1` where it must match
- [x] `./bin/dev build` succeeds with 0 warnings
- [ ] `ganda repo audit` passes (host audit step after this commit; not run here)

## Session

- Created: f95d0ec1-6fb6-4cac-9584-da7719ce2bad (2026-12-09), Steven "release it"
- Implementation: 01a25922-637f-7172-aba1-6b47297091fa (2026-12-09)
- Implement oracle: implemented by implementer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25922-637f-7172-aba1-6b47297091fa, max-turns 500, Done — 2026-12-09T04:52:49Z
- Review oracle: claude (anthropic, claude-opus-5-5), body tw-implementation-review, effort 1, roster general, max-turns 80, round 1, disposition clean — 2026-12-09
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 220965f7-f9c9-419b-bb72-43672d2befcc, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-09T04:53:32Z

## Results

`<Version>` in `source/Directory.Build.props` is `2.1.0-beta.2`. That file is the only `<Version>` element in the repo. Remaining `2.1.0-beta.1` text is historical kanban for the release already on nuget.org, plus this task's description of why the number moved. `./bin/dev build` succeeded with 0 warnings and 0 errors and packed `artifacts/packages/TimeWarp.Builder.2.1.0-beta.2.nupkg`. No test file names the package version, and no package reference changed, so this pass did not run `./bin/dev test` or `./bin/dev deps check`. The host audit step attests this tip. This commit is the bump commit.

### How to validate

Smoke: on this branch, read `<Version>` in `source/Directory.Build.props` and run `./bin/dev build`.

Expect: the element is `2.1.0-beta.2`, the build exits 0 with 0 warnings, and the pack path is `artifacts/packages/TimeWarp.Builder.2.1.0-beta.2.nupkg`. A search of `*.props` and `*.csproj` for `<Version>` shows that one element.

Gates:

- `./bin/dev build`: pass, 0 warnings, 0 errors, packed `TimeWarp.Builder.2.1.0-beta.2.nupkg`
- No test file added or edited. No test covers the package version. CI runs the suite on the pull request.
- `./bin/dev deps check`: not run; no package reference changed.

### Review disposition

- Rounds: 1, effort 1, roster `general` (claude-opus-5-5)
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix)
- Disposition: **clean**. No findings were raised. The goal restatement matches the task, so no misread was recorded.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`

## Review

- Round 1: Done
