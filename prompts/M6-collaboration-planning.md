# Prompt M6 — Collaboration and Planning

> Product: **Janus** (working name). Root namespace and solution name: `Janus`.

**Role:** You are a senior .NET backend engineer.

**Before you start:** Read `00-context.md` and `PROJECT_RULES.md`. M0–M5 must be complete.

## Objective
Enable shared ledgers and money between people, and build read-only planning tools on top of the forecast engine.

## In scope
CPT-01 counterparties and loans, CPT-02 shared multi-member ledgers, CPT-03 roles and permissions, CPT-04 shared expense splitting, PRJ-01 projects/trips/events, PLN-01 safe-to-spend, PLN-02 loan simulator, PLN-03 debt payoff strategy, PLN-04 wishlist, PLN-05 irregular-income smoothing, PLN-06 what-if scenarios, BUD-10 budget rebalancing suggestions, BUD-11 age of money, RPT-10 financial health score, RPT-11 automatic weekly/monthly summary.

## Out of scope
Notifications UI, E2EE, file storage.

## Technical requirements
1. Invitations, member lifecycle and a documented **permission matrix** (owner, editor, viewer) enforced centrally; every member action is audited.
2. Counterparties and loan ledger: payable/receivable entries, partial settlements, balances per person and currency.
3. Expense splitting: arbitrary share ratios, settle-up with minimal-transfer simplification.
4. Projects: optional `project_id` on transactions; own budget and optional own currency; rollup reports.
5. **Safe-to-spend:** `(liquid balance - obligations due before next income - remaining mandatory budget) / days until next income`; document assumptions and edge cases.
6. Loan simulator: effective rate, schedule, prepayment impact; verify against closed-form formulas.
7. Debt strategies: snowball and avalanche with projected debt-free date.
8. What-if scenarios run on the forecast engine **without persisting** data.
9. Age of money: FIFO matching of inflows to outflows.
10. Health score: transparent components and weights; return the breakdown, not just the number.
11. Summaries: scheduled job producing structured JSON (the client renders text and charts); idempotent per period.

## Where the code goes (Janus solution)
- **Janus.Domain/Collaboration, Projects, Planning:** Counterparty, loan entries, shares and settlements, Project, and pure planning services (safe-to-spend, payoff strategies, age of money, scoring).
- **Janus.Application:** invitation and permission handlers, planning query handlers that reuse the forecast engine without persisting, summary generation.
- **Janus.Scheduler/Jobs:** weekly/monthly summary job, idempotent per period.
- **Janus.Infrastructure.Persistence.EF:** configurations, migrations, read-side queries.
- **Janus.Api and Contracts:** collaboration, project, planning, score and summary endpoints.
- **Tests:** exhaustive permission matrix, formula worked examples, what-if no-write assertions, settle-up property tests.

## Deliverables
Schema, services, endpoints, formula documentation with worked examples, ADRs (permission model, scoring), tests.

## Acceptance criteria
- Permission matrix verified by exhaustive tests.
- All formulas match the documented examples and reference calculations.
- What-if runs leave the database unchanged (assert row counts and change-log).
- Settle-up never produces more transfers than participants minus one.

**Always:** follow `PROJECT_RULES.md`. The stage is not done until the architecture/dependency tests pass.
