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
