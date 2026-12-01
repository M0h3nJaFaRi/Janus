# Prompt M2 — Budgeting

> Product: **Janus** (working name). Root namespace and solution name: `Janus`.

**Role:** You are a senior .NET backend engineer.

**Before you start:** Read `00-context.md` and `PROJECT_RULES.md`. M0 and M1 must be complete.

## Objective
Add budgeting on top of the ledger: periodic budgets, envelopes, goals, sinking funds, recurring transactions, credit-card handling and period locking.

## In scope
BUD-01 monthly category budget, BUD-02 envelope budgeting, BUD-03 cap-warning data (alerts themselves are client-side), BUD-04 savings goals, BUD-05 emergency fund, BUD-06 round-up savings, BUD-07 budget copy and rollover, BUD-08 sinking funds for non-monthly expenses, BUD-09 goal templates with priority-based allocation, LED-10 recurring/scheduled transactions, LED-12 credit card and BNPL handling, PLT-03 month lock, RPT-03 period comparison.

## Out of scope
Budget rebalancing suggestions and age of money (M6), obligations (M3), notifications infrastructure (M3).

## Technical requirements
1. **Budget periods follow Jalali months** by default; the period definition must be configurable per ledger. Add golden tests around month ends (Esfand, 31-day months).
2. Budgeting is an allocation layer over ledger categories; it must never mutate journal data.
3. Recurring engine: RRULE-like definitions; a scheduler materializes occurrences **idempotently** (safe under retries, restarts and clock drift); user can skip/edit a single occurrence.
4. Goal allocation algorithm: deterministic, priority-based, documented with worked examples.
5. Credit cards/BNPL as liability accounts: purchases increase the liability; a payment-reserve envelope sets money aside automatically; fees/interest go to a dedicated category.
6. Rollover rules explicit per category (carry positive, carry negative, reset).
7. Month lock: once locked, journal postings dated inside the period are rejected except through an audited "unlock" action.
8. Expose progress percentages and thresholds so the client can raise cap alerts locally.

## Where the code goes (Janus solution)
- **Janus.Domain/Budgeting and Ledger:** BudgetPeriod, Allocation, Envelope, Goal, GoalTemplate, SinkingFund, RecurringRule, MonthLock, and the pure allocation/rollover domain services.
- **Janus.Application/Budgeting:** handlers, progress queries (the client raises cap alerts), recurring-occurrence materialization command.
- **Janus.Scheduler/Jobs:** recurring generation job and round-up processing; each calls an Application handler, is idempotent, and runs under a distributed lock.
- **Janus.Api and Contracts:** budget, goal, recurring and month-lock endpoints.
- **Janus.Infrastructure.Persistence.EF:** configurations, migrations, read-side queries for period comparison.
- **Janus.Infrastructure:** Redis lock for jobs.
- **Tests:** deterministic allocation tests in Domain.UnitTests; Jalali boundary and lock-enforcement tests; job idempotency in Scheduler.IntegrationTests.

## Deliverables
Schema, services, endpoints, scheduler jobs, integration tests, OpenAPI updates, ADR for allocation and rollover semantics.

## Acceptance criteria
- Allocation results are deterministic and match documented examples.
- Recurring generation produces no duplicates under repeated job runs.
- Lock enforcement is covered by tests, including concurrent postings.
- Jalali boundary tests pass.

**Always:** follow `PROJECT_RULES.md`. The stage is not done until the architecture/dependency tests pass.
