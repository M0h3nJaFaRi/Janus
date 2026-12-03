# ADR 0009: Budget allocation layer and category rollover

- **Status:** Accepted
- **Date:** 2026-12-03
- **Related:** M2-spec, `prompts/M2-budgeting.md`, ADR 0001, `PROJECT_RULES.md` §4

## Context

M2 adds a budgeting layer on top of ledger categories. Users plan monthly amounts per category, track progress against spending, and carry unspent or overspent balances according to explicit rules. Budgeting must never post or mutate journal data.

Default budget periods follow **Jalali civil months**, configurable per ledger. Period boundaries are stored as inclusive Gregorian `DATE` values derived in Domain so reporting and month-lock (PLT-03, later batch) share one source of truth.

## Decision

### 1. Allocation as a read-only overlay

- **BudgetPeriod** identifies a ledger-scoped planning window (`start_on`, `end_on`, optional Jalali year/month for display).
- **BudgetCategoryAllocation** holds planned amount (decimal + `currency_code`, ledger functional currency in B1), per-category **rollover policy**, and **rollover carry** applied at period open (from the prior period close algorithm).
- Actual spending is computed at read time from posted `ledger_transaction` / category splits (later batches). Allocations store plan + carry only.

### 2. Jalali period boundaries

- Domain service `JalaliBudgetPeriodBoundaries` resolves inclusive `[start_on, end_on]` using `PersianCalendar` (same primitives as `JalaliCalendarConversion`).
- Golden tests cover month length (31-day months 1–6, 30-day 7–11, Esfand 29/30) and round-trip containment.
- **BudgetLedgerSettings** (one row per ledger) records `BudgetPeriodCalendarKind` (default Jalali). Other kinds are reserved; only Jalali is implemented in B1.

### 3. Rollover policies (per category allocation)

| Policy | Symbol | Carry into next period |
|--------|--------|-------------------------|
| Reset | `Reset` | `0` (ignore prior remaining) |
| Carry positive | `CarryPositive` | `max(0, remaining)` |
| Carry negative | `CarryNegative` | `min(0, remaining)` |
| Carry both | `CarryBoth` | `remaining` as-is |

Where **remaining** at period close = `(planned_amount + rollover_carry_in + adjustments) − activity`, with activity from ledger reads (B2+). Domain pure function `BudgetRolloverCalculator` applies the policy to a signed remaining balance.

### 4. Determinism and money

- All planned and carry amounts use `decimal` and ledger functional currency (ADR 0001).
- Rollover and goal allocation (BUD-09, later batch) must be deterministic for the same inputs; no random tie-breaks.

### 5. Period lifecycle (B1 scope)

- B1: create/list/query periods and upsert category allocations with default rollover policy **CarryPositive**.
- Copy/rollover automation on period open (BUD-07) and month lock (PLT-03) are specified here but implemented in later M2 batches.

## Worked example (rollover only)

Category groceries, prior period remaining **+50,000** IRR (underspent):

| Policy | `rollover_carry` into next period |
|--------|-----------------------------------|
| Reset | 0 |
| CarryPositive | 50,000 |
| CarryNegative | 0 |
| CarryBoth | 50,000 |

Prior remaining **−20,000** IRR (overspent):

| Policy | Carry |
|--------|-------|
| Reset | 0 |
| CarryPositive | 0 |
| CarryNegative | −20,000 |
| CarryBoth | −20,000 |

Next period effective plan ceiling for cap warnings (client-side) = `planned_amount + rollover_carry` until activity is applied.

## Worked examples (goal pool, BUD-09)

Pool **1,000,000** IRR; goals sorted by `priority`, then `sort_order`, then `goal_id`:

| Goal | Priority | Remaining | Assigned |
|------|----------|-----------|----------|
| A | 1 | 600,000 | 600,000 |
| B | 2 | 500,000 | 400,000 |
| C | 3 | 100,000 | 0 |

Unassigned pool = 0. Golden tests in `BudgetGoalPriorityAllocatorTests` lock this behavior.

## Consequences

- New tables `budget_ledger_settings`, `budget_period`, `budget_category_allocation`; migrations additive.
- Reporting (RPT-03) can key off `budget_period` without re-deriving Jalali boundaries.
- Journal immutability unchanged; budget tables are soft-deleted like other ledger-scoped aggregates.