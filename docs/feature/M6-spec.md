# M6 — Collaboration & planning (specification)

> **Status:** In progress — **B1** foundation.  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M6-collaboration-planning.md`](../../prompts/M6-collaboration-planning.md), [ADR 0017](../adr/0017-ledger-member-permission-matrix.md).

## 1. Purpose

Shared ledgers, interpersonal loan tracking, expense splitting, projects, read-only planning on top of forecasting, budget insights, health score, and scheduled summaries.

| Batch | Tasks | Feature IDs (primary) | Deliverable |
|-------|-------|----------------------|-------------|
| **B1** | M6-T1, M6-T2 | CPT-01, CPT-03 (foundation) | ADR 0017; this spec; permission enum + matrix; counterparty + loan entry domain |
| **B2** | M6-T3 | CPT-02, CPT-03, IDN-03 | Invitations, shared ledger lifecycle; central permission enforcement |
| **B3** | M6-T4 | CPT-04 | Expense shares, settle-up |
| **B4** | M6-T5 | PRJ-01 | Projects / trips |
| **B5** | M6-T6 | PLN-01..06 | Planning read models |
| **B6** | M6-T7 | BUD-10, BUD-11 | Rebalancing suggestions, age of money |
| **B7** | M6-T8 | RPT-10, RPT-11 | Health score, summary jobs |
| **B8** | M6-T9 | — | Exhaustive permission + formula parity tests |

**GitHub epic:** #10 (verify in repo issues).

## 2. Permission matrix (B1, CPT-03 foundation)

- **`LedgerPermission`** — stable capability codes for authorization checks.
- **`LedgerPermissionMatrix.IsAllowed`** — role × permission table in [ADR 0017](../adr/0017-ledger-member-permission-matrix.md).
- **Tests:** `LedgerPermissionMatrixTests` exhaustively assert the ADR table.
- **Deferred (B2+):** wire Application handlers, API exposure of effective permissions for UI, invitation flows.

## 3. Counterparties & loan ledger (B1, CPT-01)

### 3.1 Counterparty aggregate

- **`ledger_counterparty`** (future persistence): ledger-scoped person/organization for interpersonal loans (distinct from obligation `counterparty_name` text).
- Fields: `display_name`; soft delete; domain events Created / Edited / Deleted.
- Repository port: `ILedgerCounterpartyRepository`.

### 3.2 Loan entries

- **`counterparty_loan_entry`** (future persistence): append-style rows per counterparty.
- **`CounterpartyLoanEntryKind`:** `OpenReceivable`, `SettleReceivable`, `OpenPayable`, `SettlePayable`.
- **`Money`** amount (positive), `occurred_on` business date, optional `memo`, optional link to `ledger_transaction_id` (journal bridge in a later batch).
- Repository port: `ICounterpartyLoanEntryRepository`.

### 3.3 Balances

- **`CounterpartyLoanBalanceCalculator`** (pure domain): per currency,
  - **Receivable** = Σ(`OpenReceivable`) − Σ(`SettleReceivable`)
  - **Payable** = Σ(`OpenPayable`) − Σ(`SettlePayable`)
- Partial settlements supported via multiple settle rows; negative net documented as over-settlement.
- Tests: `CounterpartyLoanBalanceCalculatorTests` with worked examples.

### 3.4 Deferred (post-B1)

- EF configurations, migrations, Application commands, API, posting to main ledger, expense split (CPT-04).

## 4–11. Later batches (outline)

- **B2:** Invitations, member lifecycle, audit hooks.
- **B3:** Expense share ratios, minimal-transfer settle-up.
- **B4:** `project_id` on transactions, project budgets.
- **B5:** Safe-to-spend, simulators, what-if (no persistence).
- **B6–B7:** BUD-10/11, RPT-10/11 jobs and DTOs.
- **B8:** Cross-cutting test gate for permissions and formulas.