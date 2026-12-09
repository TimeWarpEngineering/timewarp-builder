# Bump version to 2.1.0-beta.2 for release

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

- [ ] `source/Directory.Build.props` has `<Version>2.1.0-beta.2</Version>`
- [ ] No other version string in the repo still pins `2.1.0-beta.1` where it must match
- [ ] `./bin/dev build` succeeds with 0 warnings
- [ ] `ganda repo audit` passes

## Session

- Created: f95d0ec1-6fb6-4cac-9584-da7719ce2bad (2026-12-09), Steven "release it"
