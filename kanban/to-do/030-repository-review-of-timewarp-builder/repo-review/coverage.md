# Coverage

One row per area. Boundary reviewers add their rows; areas already ruled out are listed here.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| `kanban/` (134 files) | none | skipped | Task history, used as intent evidence through `ganda why`; not product code |
| Generator output (`artifacts/generated/`) | none | skipped | Not present in the checkout; producing it needs a build, which the write contract forbids |
| `TimeWarp.Nuru.DevCli` content (61 files compiled into `dev`) | none | skipped | Owned by timewarp-nuru; reviewers may read what `release` and `dev-cli` call |
| `source/**` (6 files) | core | examined | Read in full |
| `tests/**` (7 files) | core | examined | Read in full; not run, because the write contract forbids test runs |
| Published packages 1.0.0, 2.1.0-beta.1 to beta.3 (NuGet cache) | core | examined | Nuspec, contents, and compiler options in the embedded PDB; IL not decompiled |
| Consumers' use of the package (timewarp-nuru, timewarp-terminal, timewarp-ramani) | core | examined | Text search for the interfaces and the four extension names; not a semantic search |
| `tools/dev-cli/endpoints/workflow-command*.cs`, `.github/workflows/workflow.yml`, `.tools/timewarp/dev-cli/dev.jsonc` (6 files) | release | examined | Read in full; the pipeline was not run |
| `TimeWarp.Nuru.DevCli` 4.0.0-beta.28 services the release pipeline calls | release | sampled | Read the version check, run promotion, mode detection, tag assertion, props reader, release guards and package layout check, and most of the pull request classifier; feed lookup and attestation not read |
| CI run history, artifact list, and logs of runs 50846204494 and 51219333482 | release | sampled | Two logs read; the rest only listed |
| Sibling repos' release pipelines | release | sampled | Text search across the org checkouts on this machine; Ramani's release and release-gate files compared line by line |
| nuget.org trusted-publishing policy | release | unverified | Known only from `releasing.md`; the setting is on nuget.org |
