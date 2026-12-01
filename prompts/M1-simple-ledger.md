# Prompt M1 — Simple Ledger (Excel Replacement)

> Product: **Janus** (working name). Root namespace and solution name: `Janus`.

**Role:** You are a senior .NET backend engineer.

**Before you start:** Read `00-context.md` and `PROJECT_RULES.md`. M0 must be complete (ledger core, accounts, journal engine).

## Objective
Deliver the first usable product slice: users can record income/expenses/transfers across multiple accounts, categorize them, import their existing Excel/CSV data, view basic reports, and export everything.

## In scope
LED-01 accounts (bank, foreign-currency, wallet, cash), LED-02 income/expense, LED-03 transfers (with cross-currency rate), LED-04 hierarchical categories, LED-05 tags, LED-06 split transactions, ING-01 Excel/CSV import, RPT-01 spending by category/month, RPT-02 income vs expense, RPT-08 Excel/PDF export, PLT-04 full data export and encrypted backup, PLT-10 API-level fa/en support (error codes, resource strings, Jalali date formatting), plus API support for CLT-01/CLT-02.

## Out of scope
Budgets, obligations, assets, rules engine, SMS parsing, file storage (import files are processed as a stream and never stored).

## Technical requirements
1. User-facing transactions are a **facade over journal entries**; never bypass the double-entry engine.
2. Account types map to chart-of-accounts types; foreign-currency accounts keep native currency and optional base-currency value.
3. Categories: adjacency list with recursive CTE queries (MySQL 8); prevent cycles; reparenting keeps history.
4. Splits: one transaction, N category lines that sum to the total.
5. Import pipeline: upload/stream, parse, column-mapping profile (saved per user), dry-run preview with error report, commit in batches, **idempotent** via row hash. Support Persian digits, Jalali dates and rial/toman units.
6. Reports: SQL aggregates with proper indexes; Jalali month grouping; currency conversion via historical rates.
7. Export: CSV and Excel (open-source library), PDF for reports.

## Where the code goes (Janus solution)
- **Janus.Domain/Ledger:** Account types, Category (hierarchy, cycle prevention), Tag, split rules.
- **Janus.Application/Ledger and Ingestion:** transaction facade handlers over journal entries; import pipeline (parse, mapping profile, dry-run, commit, row-hash idempotency); report query handlers and export.
- **Janus.Application.Contracts:** DTOs for accounts, transactions, categories, imports, reports.
- **Janus.Api:** controllers for accounts, transactions, categories, tags, imports, reports, exports.
- **Janus.Infrastructure.Persistence.EF:** configurations, migrations, repositories, read-side SQL (recursive CTEs, aggregates) behind query ports (needs PROJECT_RULES P1 resolved).
- **Janus.Infrastructure:** Excel/CSV/PDF libraries behind ports.
- **Janus.Scheduler:** encrypted-backup job (PLT-04).
- **Tests:** golden datasets in Application.UnitTests and Api.IntegrationTests; MySQL integration tests for reports.

## Deliverables
Migrations, endpoints with OpenAPI, import mapping profiles, report endpoints, sample datasets (Jalali and mixed-currency), integration tests (Testcontainers MySQL), updated docs.

## Acceptance criteria
- Account balances always equal the sum of their journal lines.
- Re-importing the same file creates zero duplicates.
- A 50,000-row import finishes within a documented time budget (report your measured result).
- Reports match golden datasets, including Jalali month boundaries and multi-currency cases.
- Full export can recreate the ledger (round-trip test).

**Always:** follow `PROJECT_RULES.md`. The stage is not done until the architecture/dependency tests pass.
