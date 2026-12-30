# M6 — Collaboration & planning (specification)

> **Status:** **Complete** after **B5** (M6-T9 tests) merges — implementation batches B1–B5 delivered (#10).  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M6-collaboration-planning.md`](../../prompts/M6-collaboration-planning.md), [ADR 0017](../adr/0017-ledger-member-permission-matrix.md).

## 1. Purpose

Shared ledgers, interpersonal loan tracking, expense splitting, projects, read-only planning on top of forecasting, budget insights, health score, and scheduled summaries.

| Batch | Tasks | Feature IDs (primary) | Deliverable |
|-------|-------|----------------------|-------------|
| **B1** | M6-T1, M6-T2 | CPT-01, CPT-03 (foundation) | ADR 0017; permission enum + matrix; counterparty + loan entry domain, API, migration |
| **B2** | M6-T3 | CPT-02, CPT-03, IDN-03 | Email invitations, accept flow; `LedgerMembership` + matrix on handlers; UI permission catalog endpoint |
| **B3** | M6-T4 | CPT-04 | Expense shares, rational ratios, net balances, minimal-transfer settle-up plan, settlement recording |
| **B4** | M6-T5, T6, T7, T8 | PRJ-01, PLN-01..06, BUD-10/11, RPT-10/11 | Projects, planning read APIs, budget insights, health score + summary job |
| **B5** | M6-T9 | — | Exhaustive permission + formula parity tests |

**GitHub epic:** #10 (verify in repo issues).

## 2. Permission matrix (CPT-03 / IDN-03)

- **`LedgerPermission`** — stable capability codes (ADR 0017).
- **`LedgerPermissionMatrix.IsAllowed`** — authoritative role × permission table.
- **`LedgerPermissionCatalog.ForRole`** — effective permission list for UI (`GetMyLedgerPermissionsQuery`).
- **Application:** `LedgerMembership.RequirePermissionAsync` / `RequireReadAsync` / `RequireWriteAsync`.
- **Tests:** `LedgerPermissionMatrixTests`, `LedgerPermissionCatalogParityTests`, `M6UseCasePermissionCatalog` + `M6CollaborationPlanningAuthorizationTests`, formula worked examples in `M6FormulaWorkedExamplesTests`.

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

## 6. Projects (B4, PRJ-01)

- **`ledger_project`**, optional **`project_id`** on `ledger_transaction`.
- APIs under `/ledgers/{ledgerId}/projects` (CRUD, rollup, assign transaction).

## 7. Planning read models (B4, PLN-01..06)

- Domain calculators: safe-to-spend, loan amortization, debt payoff, irregular income smoothing, what-if (no persistence except wishlist).
- **`planning_wishlist_item`** for PLN-04.
- APIs under `/ledgers/{ledgerId}/planning/...`.

## 8. Budget insights (B4, BUD-10, BUD-11)

- Rebalancing suggestions from period allocations vs activity; age-of-money FIFO.
- `/ledgers/{ledgerId}/budgeting/insights/...`.

## 9. Health score & summaries (B4, RPT-10, RPT-11)

- Weighted **`FinancialHealthScoreCalculator`** breakdown via API.
- **`ledger_financial_summary`** + scheduler job `FinancialSummaryGenerationJob`.

## 10. Later batch

- **B5 (M6-T9):** Cross-cutting permission and formula parity tests.