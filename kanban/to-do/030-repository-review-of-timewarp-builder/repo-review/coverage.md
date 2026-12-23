# Coverage

One row per area. Boundary reviewers add their rows; areas already ruled out are listed here.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| `kanban/` (134 files) | none | skipped | Task history, used as intent evidence through `ganda why`; not product code |
| Generator output (`artifacts/generated/`) | none | skipped | Not present in the checkout; producing it needs a build, which the write contract forbids |
| `TimeWarp.Nuru.DevCli` content (61 files compiled into `dev`) | none | skipped | Owned by timewarp-nuru; reviewers may read what `release` and `dev-cli` call |
