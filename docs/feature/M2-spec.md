# M2 — Budgeting & planning (specification)

> **Status:** In progress (batch **B6**: M2-T7/T8 RPT-03 period comparison + concurrent posting under month lock; **B5** merged).  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M2-budgeting.md`](../../prompts/M2-budgeting.md), [ADR 0009](../adr/0009-budget-allocation-and-rollover.md).

## 1. Purpose

M2 adds periodic budgets, envelopes, goals, recurring materialization, credit-card semantics, month lock, and period comparison on top of M1 ledger data.

| Batch | Tasks | Feature IDs (primary) | Deliverable |
|-------|-------|----------------------|-------------|
| **B1** (this PR) | M2-T1, M2-T2 | BUD-01 (foundation), BUD-07 (rollover rules doc) | ADR 0009; Jalali `BudgetPeriod`; base allocation model + API slice |
| **B2** (this PR) | M2-T3 (part 1) | BUD-02, BUD-01, BUD-03 (data) | Envelope CRUD + period funding; category progress query |
| **B3** (this PR) | M2-T3 (part 2) | BUD-04..09 | Goals, emergency fund, round-up, sinking, templates, priority allocation |
| **B4** (merged) | M2-T4 | LED-10 | Recurring + scheduler job |
| **B5** (merged) | M2-T5, M2-T6 | LED-12, PLT-03 | Credit/BNPL, month lock |
| **B6** (this PR) | M2-T7, M2-T8 | RPT-03 | Period comparison; concurrent posting tests |

**GitHub milestone:** M4 — Budgeting & Planning. **Epic:** Part of #6.

## 2. Period model (B1)

### Calendar

- Default **Jalali civil month** per ledger (`BudgetLedgerSettings.CalendarKind = Jalali`).
- Each `BudgetPeriod` stores:
  - `jalali_year`, `jalali_month` (when kind is Jalali),
  - inclusive `start_on`, `end_on` as `DATE` (Gregorian), computed by `JalaliBudgetPeriodBoundaries`.
- Unique per ledger: `(ledger_id, calendar_kind, jalali_year, jalali_month)` for Jalali periods.

### Boundaries (summary)

| Jalali month | Typical length |
|--------------|----------------|
| 1–6 (Farvardin–Shahrivar) | 31 days |
| 7–11 (Mehr–Bahman) | 30 days |
| 12 (Esfand) | 29 or 30 (leap year) |

Golden tests in `JalaliBudgetPeriodBoundariesTests` lock boundary dates including Esfand leap/normal years.

## 3. Rollover rules (summary)

See ADR 0009. Per **category allocation**, `BudgetRolloverPolicy` controls how signed **remaining** at period end becomes `rollover_carry` on the next period. Default on create: **CarryPositive**.

Budgeting does not write journal entries; activity remains on `ledger_transaction` / category splits.

## 4. Scope in this PR (B1)

### In scope

- ADR 0009 allocation + rollover semantics.
- Domain: `BudgetLedgerSettings`, `BudgetPeriod`, `BudgetCategoryAllocation`, `JalaliBudgetPeriodBoundaries`, `BudgetRolloverCalculator`.
- EF configurations + migration `M2_BudgetPeriodFoundation`.
- Application.Contracts + handlers + `/api/v1/ledgers/{ledgerId}/budget/...` endpoints:
  - GET/PATCH ledger budget settings (calendar kind),
  - POST/GET budget periods (create by Jalali year/month, list),
  - GET period by id,
  - PUT category allocation for a period (planned amount + rollover policy).

### B3 scope (goals, sinking, round-up)

- Domain: `BudgetSavingsGoal`, `BudgetGoalTemplate`, `BudgetGoalPeriodContribution`, `BudgetRoundUpRule`, `BudgetGoalPriorityAllocator`, `SinkingFundContributionCalculator`, `BudgetRoundUpCalculator`, `BudgetPeriodRolloverCopy`.
- EF: `budget_savings_goal`, `budget_goal_template`, `budget_goal_period_contribution`, `budget_round_up_rule`; emergency fund columns on `budget_ledger_settings`; migration `M2_GoalsSinkingRoundUp`.
- APIs under `/api/v1/ledgers/{ledgerId}/budget/...`: goals CRUD, goal templates, round-up rule, emergency fund, simulate/apply goal pool allocation, copy period with category rollover (BUD-07).

### B4 scope (recurring transactions)

- Domain: `LedgerRecurringRule`, `LedgerRecurringOccurrence`, `RecurringScheduleEnumerator`, deterministic occurrence ids.
- EF: `ledger_recurring_rule`, `ledger_recurring_occurrence`; migration `M2_RecurringScheduler`.
- APIs under `/api/v1/ledgers/{ledgerId}/recurring/...`: rules CRUD, pause/resume/end, occurrence list/skip/edit.
- Scheduler: `RecurringMaterializationJob` with Redis distributed lock; `MaterializeDueRecurringTransactionsCommand`.

### B5 scope (credit/BNPL + month lock)

- Domain: `LiabilityAccountKind`, `LedgerLiabilityProfile`, `CreditLedgerPosting`, `CreditPaymentReserveAllocator`, `BudgetMonthLock`, `BudgetMonthUnlockAudit`, `MonthLockPostingPolicy`.
- EF: `ledger_liability_profile`, `budget_month_lock`, `budget_month_unlock_audit`; `account.liability_kind`; migration `M2_CreditBnplMonthLock`.
- APIs: `/api/v1/ledgers/{ledgerId}/credit/...` (profiles, purchases, fees, payments); `/api/v1/ledgers/{ledgerId}/budget/periods/{periodId}/lock|unlock`.
- Month lock enforced on income/expense/transfer, import commit, recurring materialization, and credit posting handlers.

### B6 scope (period comparison + concurrency)

- RPT-03: `GET /api/v1/ledgers/{ledgerId}/reports/period-comparison?periodIds=...` compares income, expense, net, and effective planned budget across 2–24 budget periods; first period id is the baseline; deltas returned for other periods.
- Read model: `IBudgetPeriodComparisonReadModel` (EF) aggregates category allocations per period.
- M2-T8: MySQL integration tests for concurrent month-lock posting checks, parallel unlocked postings, and concurrent lock transitions (single locked row).

### B2 scope (envelope + progress)

- Domain: `BudgetEnvelope`, `BudgetEnvelopeFunding`, `BudgetCategoryProgressCalculator`.
- EF: `budget_envelope`, `budget_envelope_funding`; migration `M2_EnvelopeCategoryProgress`.
- APIs under `/api/v1/ledgers/{ledgerId}/budget/...`:
  - Envelope CRUD + list
  - PUT envelope funding per period
  - GET period progress (category + envelope rows, cap warning threshold percents for client BUD-03)
- Activity from posted expense category splits only (no journal mutation).

## 5. API sketch (B1)

| Method | Route | Use case |
|--------|-------|----------|
| GET | `.../budget/settings` | Read calendar kind |
| PATCH | `.../budget/settings` | Update calendar kind (Jalali only supported) |
| GET | `.../budget/periods` | List periods |
| POST | `.../budget/periods` | Create Jalali month period (idempotent) |
| GET | `.../budget/periods/{periodId}` | Period + allocations |
| PUT | `.../budget/periods/{periodId}/categories/{categoryId}` | Upsert allocation |

All mutating calls require `Idempotency-Key`.