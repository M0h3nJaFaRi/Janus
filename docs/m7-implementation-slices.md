# M7 Advanced — implementation slices (batch pairs)

Reference: [`prompts/M7-advanced.md`](../prompts/M7-advanced.md), [`docs/product/janus-m0-m7-task-backlog.md`](product/janus-m0-m7-task-backlog.md).

**Rule:** each **batch** = one PR to `development`; up to four backlog tasks per batch (Janus product roadmap v2).

| Batch | Tasks | Deliverable |
|-------|--------|-------------|
| **B1** | M7-T1 + M7-T2 + M7-T3 + M7-T4 | Track **7A** investment analytics: XIRR + benchmarks, allocation/rebalancing, portfolio income, seeded retirement Monte Carlo ([ADR 0018](adr/0018-investment-analytics-xirr-and-monte-carlo.md)) |
| **B2** | M7-T5 + M7-T6 + M7-T7 | Track **7B** flexibility: typed custom fields ([ADR 0019](adr/0019-ledger-custom-field-typed-eav.md)), safe report builder ([ADR 0020](adr/0020-safe-custom-report-builder.md)), contextual education API (PLT-08) — **done** |
| **B3** | M7-T8 | Track **7C** design-only: E2EE / OCR / documents vault (ADR, no code) |

Suggested branch: `feature/11-m7-b{N}-<short-description>` (epic M7 — GitHub **#11**).

**GitHub milestone:** M7 — Advanced (or equivalent on Janus Roadmap project v2).