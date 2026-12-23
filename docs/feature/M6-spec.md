# M6 — Collaboration & planning (specification)

> **Status:** In progress — **B2** delivered (M6-T3).  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M6-collaboration-planning.md`](../../prompts/M6-collaboration-planning.md), [ADR 0017](../adr/0017-ledger-member-permission-matrix.md).

## 1. Purpose

Shared ledgers, interpersonal loan tracking, expense splitting, projects, read-only planning on top of forecasting, budget insights, health score, and scheduled summaries.

| Batch | Tasks | Feature IDs (primary) | Deliverable |
|-------|-------|----------------------|-------------|
| **B1** | M6-T1, M6-T2 | CPT-01, CPT-03 (foundation) | ADR 0017; permission enum + matrix; counterparty + loan entry domain, API, migration |
| **B2** | M6-T3 | CPT-02, CPT-03, IDN-03 | Email invitations, accept flow; `LedgerMembership` + matrix on handlers; UI permission catalog endpoint |
| **B3** | M6-T4 | CPT-04 | Expense shares, settle-up |
| **B4** | M6-T5 | PRJ-01 | Projects / trips |
| **B5** | M6-T6 | PLN-01..06 | Planning read models |
| **B6** | M6-T7 | BUD-10, BUD-11 | Rebalancing suggestions, age of money |
| **B7** | M6-T8 | RPT-10, RPT-11 | Health score, summary jobs |
| **B8** | M6-T9 | — | Exhaustive permission + formula parity tests |

**GitHub epic:** #10 (verify in repo issues).

## 2. Permission matrix (CPT-03 / IDN-03)

- **`LedgerPermission`** — stable capability codes (ADR 0017).
- **`LedgerPermissionMatrix.IsAllowed`** — authoritative role × permission table.
- **`LedgerPermissionCatalog.ForRole`** — effective permission list for UI (`GetMyLedgerPermissionsQuery`).
- **Application:** `LedgerMembership.RequirePermissionAsync` / `RequireReadAsync` / `RequireWriteAsync`; legacy `RequireRoleAsync` maps owner+editor+viewer → read and owner+editor → write.
- **Enforcement (B2):** Ledger settings, members, webhooks, sync, payees, and counterparty handlers use explicit `LedgerPermission` where applicable; remaining ledger mutations use matrix-backed read/write gates.
- **Tests:** `LedgerPermissionMatrixTests`, `LedgerPermissionCatalogTests`.

## 3. Shared ledger & invitations (B2, CPT-02)

### 3.1 Member lifecycle (existing M0 + B2)

- **`ledger_member`** — owner / editor / viewer; add / change role / remove via `/ledgers/{ledgerId}/members` (`ManageMembers`).
- Direct add by `user_id` remains for owners; invitations cover email-based onboarding.

### 3.2 Invitations

- **`ledger_invitation`** — pending invite by normalized email, role (editor or viewer), 7-day TTL, statuses: Pending, Accepted, Revoked, Expired.
- **Owner APIs:** `POST/GET/DELETE /ledgers/{ledgerId}/collaboration/invitations`.
- **Invitee APIs:** `GET /me/ledger-invitations`, `POST /me/ledger-invitations/{id}/accept` (creates `ledger_member` on success; email must match signed-in user).
- Domain: `LedgerInvitation` with Created / Revoked / Accepted / Expired events.

### 3.3 IDN-03 UI support

- **`GET /ledgers/{ledgerId}/collaboration/my-permissions`** — current user role + string list of granted `LedgerPermission` values.

## 4. Counterparties & loan ledger (B1, CPT-01)

- **`ledger_counterparty`**, **`counterparty_loan_entry`**, balance calculator, API under `/ledgers/{ledgerId}/collaboration/counterparties`.
- Authorization: `ViewCounterparties` / `ManageCounterparties`.

## 5–10. Later batches (outline)

- **B3:** Expense share ratios, minimal-transfer settle-up.
- **B4:** `project_id` on transactions, project budgets.
- **B5:** Safe-to-spend, simulators, what-if (no persistence).
- **B6–B7:** BUD-10/11, RPT-10/11 jobs and DTOs.
- **B8:** Cross-cutting test gate for permissions and formulas.