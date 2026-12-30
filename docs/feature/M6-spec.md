# M6 — Collaboration & planning (specification)

> **Status:** In progress — **B3** delivered (M6-T4 / CPT-04).  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M6-collaboration-planning.md`](../../prompts/M6-collaboration-planning.md), [ADR 0017](../adr/0017-ledger-member-permission-matrix.md).

## 1. Purpose

Shared ledgers, interpersonal loan tracking, expense splitting, projects, read-only planning on top of forecasting, budget insights, health score, and scheduled summaries.

| Batch | Tasks | Feature IDs (primary) | Deliverable |
|-------|-------|----------------------|-------------|
| **B1** | M6-T1, M6-T2 | CPT-01, CPT-03 (foundation) | ADR 0017; permission enum + matrix; counterparty + loan entry domain, API, migration |
| **B2** | M6-T3 | CPT-02, CPT-03, IDN-03 | Email invitations, accept flow; `LedgerMembership` + matrix on handlers; UI permission catalog endpoint |
| **B3** | M6-T4 | CPT-04 | Expense shares, rational ratios, net balances, minimal-transfer settle-up plan, settlement recording |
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
- **Application:** `LedgerMembership.RequirePermissionAsync` / `RequireReadAsync` / `RequireWriteAsync`.
- **Tests:** `LedgerPermissionMatrixTests`, `LedgerPermissionCatalogTests`.

## 3. Shared ledger & invitations (B2, CPT-02)

- **`ledger_invitation`** — email invite, accept → `ledger_member`.
- APIs under `/ledgers/{ledgerId}/collaboration/invitations` and `/me/ledger-invitations`.
- **`GET /ledgers/{ledgerId}/collaboration/my-permissions`** — role + granted permissions (IDN-03).

## 4. Counterparties & loan ledger (B1, CPT-01)

- **`ledger_counterparty`**, **`counterparty_loan_entry`**, API under `/ledgers/{ledgerId}/collaboration/counterparties`.
- Authorization: `ViewCounterparties` / `ManageCounterparties`.

## 5. Expense splitting & settle-up (B3, CPT-04)

### 5.1 Expense share

- **`ledger_expense_share`** — title, total `Money`, payer counterparty, expense date, `is_settled`.
- **`expense_share_participant`** — counterparty, rational share (numerator/denominator), stored `owed_amount`.
- Creation allocates total via **`ExpenseShareAllocationCalculator`** (largest-remainder rounding).
- Authorization: `ViewExpenseShares` / `ManageExpenseShares`.

### 5.2 Net balances & settle-up

- **`ExpenseShareNetBalanceCalculator`** — net position per counterparty across **unsettled** shares (positive = others owe them).
- **`MinimalTransferSettleUpCalculator`** — greedy minimal-transfer plan; tests assert transfers ≤ active participants − 1.
- **`GET .../collaboration/expense-shares/settle-up-plan?currencyCode=`** — read-only plan DTOs.

### 5.3 Recorded settlements

- **`ledger_expense_settlement`** — from/to counterparty, amount, `settled_on`, optional memo.
- **`POST .../collaboration/expense-shares/settlements`**; list via `GET .../settlements`.
- **`POST .../expense-shares/{id}/settle`** — marks a share settled (lifecycle).

### 5.4 API base

`/ledgers/{ledgerId}/collaboration/expense-shares`

## 6–10. Later batches (outline)

- **B4:** `project_id` on transactions, project budgets.
- **B5:** Safe-to-spend, simulators, what-if (no persistence).
- **B6–B7:** BUD-10/11, RPT-10/11 jobs and DTOs.
- **B8:** Cross-cutting test gate for permissions and formulas.