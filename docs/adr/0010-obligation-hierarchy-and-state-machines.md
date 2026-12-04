# ADR 0010: Obligation hierarchy and installment state machines

- **Status:** Accepted
- **Date:** 2026-12-04
- **Related:** M3-spec, `prompts/M3-obligations-cashflow.md`, ADR 0001, `PROJECT_RULES.md` §4

## Context

M3 models future and past payment commitments (installments, cheques, notes, guarantees, bills, subscriptions). Each type shares ledger scoping and payable vs. receivable direction, but has distinct lifecycle rules. B1 delivers the shared root shape and **installment plans** (OBL-01 payable, OBL-14 receivable).

## Decision

### 1. Single obligation aggregate root per row

- Table **`obligation`**: one aggregate root per commitment instance (`id`, `ledger_id`, `kind`, `direction`, `title`, `memo`, `obligation_account_id`, `currency_code`, audit columns).
- **`kind`** discriminates specialization (`InstallmentPlan` in B1; cheques, bills, etc. in later batches).
- **`direction`**: `Payable` (ledger owes / will pay out) vs. `Receivable` (ledger is owed / will collect). First-class on every obligation; drives forecast sign and posting legs.
- **`obligation_account_id`**: chart account tracking the open balance (liability for payable plans, asset for receivable plans). User-managed accounts; no cross-ledger posting.

### 2. Installment lines as owned entities

- Table **`obligation_installment`**: child rows (`obligation_id`, `sequence_number`, `due_on`, `amount`, `status`, optional `paid_on`, `journal_entry_id`, `ledger_transaction_id`).
- Status state machine per line (not per plan header):

| From | Allowed to |
|------|------------|
| `Scheduled` | `Due`, `Prepaid` |
| `Due` | `Paid`, `Overdue`, `Prepaid` |
| `Overdue` | `Paid` |
| `Paid`, `Prepaid` | _(terminal)_ |

- Domain type **`InstallmentObligationStateMachine`** is the single authority for allowed transitions; aggregates call it and reject illegal moves with `InvalidOperationException`.
- **`MarkDue` / `MarkOverdue`** are non-monetary transitions (scheduler or manual commands in later batches). **`Pay`** is monetary: requires posted journal + ledger transaction facade in the same unit-of-work as the status change (B1 handler).

### 3. Ledger posting on pay only (B1)

- Payable installment payment: reduce liability, decrease liquid asset (same pattern as `CreditLedgerPosting.PostLiabilityPayment`).
- Receivable installment collection: increase liquid asset, reduce receivable asset.
- Principal/interest split and penalties are out of scope; one amount per installment line.

### 4. Extensibility

- New obligation kinds add optional side tables or columns via migrations; do not widen `obligation` with nullable columns for unrelated types without ADR update.
- Cheque/guarantee machines from M3 prompt remain separate enums on their future aggregates; they reuse `direction` where applicable.

## Consequences

- Forecast (OBL-11) can union open installments by `(due_on, direction, amount, status)` without type-specific SQL in B1.
- 100% transition coverage is enforced in `Janus.Domain.UnitTests` for installment statuses.
- Later batches add kinds without rewriting installment persistence.