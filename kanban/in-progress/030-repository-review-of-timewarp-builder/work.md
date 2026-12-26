## Notes

- Repository review state: `repo-review/state.md`
- Repository review tasks (proposal) and the open owner question: `repo-review/recommendations.md`

## Session

- Repository review, inventory: claude-opus-5-6 / 0f769ae0-05fc-45d3-b770-097eff471df4 (2026-12-23)
- Repository review, boundary `core`: claude-opus-5-6 / 234d4b99-2874-4ff2-affb-6314eb72aced (2026-12-23)
- Repository review, boundary `release`: claude-opus-5-6 / 6a03de05-80e8-4171-bd01-13cc42b94b76 (2026-12-23)
- Repository review, boundary `dev-cli`: claude-opus-5-6 / 9f690214-1ec0-49b9-8a62-16466efa1cc0 (2026-12-23)
- Repository review, boundary `build-config`: claude-opus-5-6 / f00a0ffa-c1b3-43a6-8f88-c14069ca87b6 (2026-12-23)
- Repository review, boundary `docs`: claude-opus-5-6 / 5a730531-0af0-4a77-bc6c-eee170cc7e80 (2026-12-23)
- Repository review, synthesis: claude-opus-5-6 / 2f4efcc4-d65a-44a4-a79c-4d371c2e5296 (2026-12-23)
- Repository review, challenge round 1: grok-4.7 / 01a2a2e5-3412-7a82-a49c-96302d7e0e90 (2026-12-23)
- Repository review, disposition: claude-opus-5-6 / 17cae143-adc1-413b-b628-4978d5c6afd5 (2026-12-23)
- Repository review, recommendations: claude-opus-5-6 / 291f704a-8b95-4f71-9d28-92e1314a0005 (2026-12-23)

## Owner questions

### Owner question

**Should `TimeWarp.Builder` stay as a shared package?** (RR-core-03; the facts are in `disposition.md`, Escalated.)
Disposition recommends retiring it, unless a planned use needs the interfaces as types. The table writes "Keep" under
Depends on for every task that is only worth doing if the package stays.

| Answer | What to do |
|--------|------------|
| Keep | All 18 tasks. Record the reason in the Design region of `i-builder.cs`; that edit fits in T2. |
| Retire | T1, T13, T14, T17 and T18. Drop the other 13, open task 023 and backlog task 005. The retirement itself needs its own tasks in Nuru, Terminal, Ramani and here, which this file does not list. |
| Not decided yet | T1, T13, T14, T17 and T18 can start now. |

**T1 should not wait.** The three published 2.1.0 betas contain Debug builds. The fix reaches users only when a new version
is released, and releasing is a separate request.

Recommendations: T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18

Answer: No. `TimeWarp.Builder` is retired. Nuru, Ramani and Terminal drop it, and then this repository is archived. (suggested answer, taken on Steven's request of 2026-12-26)

## Blocked

waiting on Steven: decisions recorded, ready to close
