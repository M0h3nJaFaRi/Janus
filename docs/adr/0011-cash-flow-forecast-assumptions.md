# ADR 0011: Cash-flow forecast assumptions (OBL-11)

- **Status:** Accepted
- **Date:** 2026-12-04
- **Related:** M3-spec, ADR 0010, `prompts/M3-obligations-cashflow.md`

## Context

The cash-flow forecast is Janus’s core differentiator. The engine ships in M3-B7 (OBL-11); B1 must document inputs and assumptions so installments, cheques, and recurring ledger data compose consistently.

## Decision

### 1. Forecast horizon and granularity

- Default horizon: **365 civil days** from the as-of date (configurable per query later).
- Output buckets: **daily** balances for the first 90 days, then **weekly** aggregates unless the client requests daily for the full horizon.
- As-of uses **`IClock`** UTC; business dates for obligations use `DATE` (`due_on`, `occurred_on`).

### 2. Opening position

- Start from **posted liquid asset balances** (accounts with `LiquidKind` set) in ledger functional currency.
- Non-liquid assets and liabilities affect forecast only when a scheduled cash movement exists (obligation line or recurring rule).

### 3. Certainty labels

| Source | Label | Rule |
|--------|-------|------|
| Posted ledger transactions | _(excluded from future)_ | History only |
| Obligation installment `Scheduled` / `Due` / `Overdue` | **Certain** | Amount and `due_on` from row |
| Obligation `Prepaid` / `Paid` | _(excluded)_ | Already realized |
| Recurring rule occurrences `Pending` | **Probable** | Template amount unless overridden |
| Recurring `Posted` / `Skipped` | _(excluded)_ | |
| Budget envelopes | **Optional overlay** | Off by default in B1; when enabled, uses planned outflows only (no ledger post) |

### 4. Sign convention

- **Payable** installments decrease projected liquid balance on `due_on`.
- **Receivable** installments increase projected liquid balance on `due_on`.
- Multi-currency: convert using latest **stored** functional rate at forecast time (ADR 0003/0008); live FX feeds are out of scope.

### 5. Derived metrics

- **Lowest balance** and date within horizon on the consolidated liquid series.
- **Shortfall window**: contiguous dates where projected balance &lt; 0 (functional currency).
- Items carry `source_id`, `source_kind`, `direction`, and `certainty` for UI drill-down.

### 6. Implementation phasing

- B1: document assumptions; installment rows persist fields required for forecast ingestion.
- B7: pure domain `CashFlowForecastEngine` + read ports + golden tests; no forecast API in B1.

## Consequences

- Installment state machine terminals (`Paid`, `Prepaid`) cleanly drop out of future cash projection.
- Ra's-giri (OBL-12) uses obligation amounts separately; forecast does not duplicate ra's-giri math.