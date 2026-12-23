# Cap compiler-hosted analyzer pins to selected SDK Roslyn

## Description

Configure an SDK-aware upper limit for compiler-hosted Roslyn analyzer pins in timewarp-builder.
The parked task 028 attempted `Microsoft.CodeAnalysis.CSharp.CodeStyle` 5.13.0, which requires
Roslyn 5.13.0.0 and fails under the selected .NET SDK 11.0.101 / Roslyn 5.12.0.0 with CS9057.
Keep the existing 5.12.0 CodeStyle pin eligible and defer incompatible 5.13.0 until the selected
SDK ships a compatible compiler. The only proven incompatible pin is
`Microsoft.CodeAnalysis.CSharp.CodeStyle`: the parked task's CS9057 diagnostics name its 5.13
assemblies. `Microsoft.CodeAnalysis.BannedApiAnalyzers` is currently 5.6.0, already up to date,
and was not implicated in the failure; do not add a ceiling for it. Keep
`Microsoft.CodeAnalysis.NetAnalyzers` on its separate 11.x version line and leave Roslynator
packages outside this SDK-specific rule.

Preserve every existing `.editorconfig` setting. Use exact IDs in `[ganda.audit]`:

```ini
package-pin-currency.ceiling = Microsoft.CodeAnalysis.CSharp.CodeStyle=sdk-roslyn
```

Put a one-line `#` comment directly above the ceiling that gives the reason and names task 029.
The audit-exception policy requires a reason and a task id on every `[ganda.audit]` exception.

Do not change package versions or resume task 028 in this task. Do not launch a wave or publish a
release.

## Checklist

- [x] Confirm the selected SDK/Roslyn and package IDs; explain why the exact ceiling matches CodeStyle but excludes BannedApiAnalyzers, NetAnalyzers, and Roslynator.
- [x] Add the exact SDK-aware ceilings without changing any other `.editorconfig` setting.
- [x] Add the one-line reason comment naming task 029 directly above the `[ganda.audit]` ceiling.
- [x] Verify audit, package update eligibility/deferred versions, and a one-repo wave dry-run against the changed configuration; use an isolated checkout if Ganda resolves a task worktree back to origin-home.
- [x] Build and run applicable tests under SDK 11.0.101; record that CS9057 is absent and preserve audit --fix changes.
- [x] Commit and publish this task only; leave package pins, task 028, releases, and broader waves untouched.

## Session

- Created: 01a29936-4993-7e21-b429-261f61f634d1 (2026-12-23)

## Notes

Task 028 is parked after its attempted CodeStyle 5.13.0 update failed with two CS9057 errors.
This task creates the compatibility ceiling separately so task 028 can later be revised and
resumed against the current master without a release-only version bump.

## Resume note

2026-12-23

```text
Resume after the operator-approved spec correction: the only configured ceiling is Microsoft.CodeAnalysis.CSharp.CodeStyle=sdk-roslyn; BannedApiAnalyzers 5.6.0 is latest and unimplicated. The reason comment names task 029. Continue validation/review through merge; keep task 028 parked and do not release.
```
