# ADR 0017: Ledger member permission matrix (CPT-03)

- **Status:** Accepted
- **Date:** 2026-12-23
- **Related:** CPT-03, IDN-03, M6 B1

## Context

Ledger membership already uses `LedgerMemberRole` (owner, editor, viewer). Authorization today is ad hoc per handler (`LedgerMembership.RequireRoleAsync`). M6 needs a **single documented matrix** enforced centrally, with exhaustive tests and a path to map every use case to a `LedgerPermission`.

## Decision

1. **Capability enum:** `LedgerPermission` in `Janus.Domain` lists stable capability codes (read/write ledger data, collaboration modules, planning, webhooks, etc.).
2. **Matrix:** `LedgerPermissionMatrix.IsAllowed(LedgerMemberRole, LedgerPermission)` is the authoritative rule set in Domain (no I/O).
3. **Roles** (unchanged semantics):
   - **Owner** — full control including ledger settings, members, and webhook subscription administration.
   - **Editor** — all data reads and mutations except ownership shell and member admin.
   - **Viewer** — read-only across ledger data, collaboration read surfaces, planning read models, and published reports/summaries.

### Capability table

| `LedgerPermission` | Owner | Editor | Viewer |
|----------------------|:-----:|:------:|:------:|
| `ReadLedgerData` | ✓ | ✓ | ✓ |
| `WriteLedgerData` | ✓ | ✓ | |
| `ManageLedgerSettings` | ✓ | | |
| `ManageMembers` | ✓ | | |
| `ManageWebhookSubscriptions` | ✓ | | |
| `ViewWebhookDiagnostics` | ✓ | ✓ | |
| `PushSyncChanges` | ✓ | ✓ | |
| `ViewCounterparties` | ✓ | ✓ | ✓ |
| `ManageCounterparties` | ✓ | ✓ | |
| `ViewExpenseShares` | ✓ | ✓ | ✓ |
| `ManageExpenseShares` | ✓ | ✓ | |
| `ViewProjects` | ✓ | ✓ | ✓ |
| `ManageProjects` | ✓ | ✓ | |
| `ExecutePlanningReadModels` | ✓ | ✓ | ✓ |
| `ViewHealthScoreAndSummaries` | ✓ | ✓ | ✓ |

4. **Application layer (later batches):** handlers call `LedgerPermissionMatrix` (or a thin `LedgerAuthorization` port) instead of scattering role arrays; M6-T3 maps existing endpoints and adds denial codes.
5. **Audit:** member admin and destructive owner actions remain audited via existing change log; matrix checks are necessary but not sufficient for CPT-03 UI.

## Consequences

- New features must add a `LedgerPermission` (with ADR table row) before shipping endpoints.
- Owner is implemented as “allow all defined permissions” in code to avoid drift.
- Viewer cannot mutate or administer integrations; editors cannot change membership or ledger shell settings.
- Unit tests in `LedgerPermissionMatrixTests` must cover every enum member × role.