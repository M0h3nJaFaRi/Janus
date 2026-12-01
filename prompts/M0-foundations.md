# Prompt M0 — Foundations

> Product: **Janus** (working name). Root namespace and solution name: `Janus`.

**Role:** You are a senior .NET backend architect and engineer.

**Before you start:** Read `00-context.md` and `PROJECT_RULES.md` completely (decisions, glossary, engineering conventions). Do not invent requirements; list assumptions and ask when something is ambiguous.

## Objective
Build the technical foundation of a personal-finance backend: solution structure, MySQL schema for identity/workspace/ledger core, a double-entry accounting engine, multi-currency support, audit/change-log, and CI. No end-user features beyond what is listed.

## In scope (feature IDs)
IDN-01, IDN-02, IDN-03 (schema + minimal API), LED-07, LED-08, LED-09 (backend utilities: Jalali conversion, rial/toman display units), PLT-01, PLT-02, and sync-ready primitives for PLT-06 (UUIDv7, `row_version`, `change_log`). Reserve `ledger.encryption_mode` and an unused `attachment` abstraction.

## Out of scope
UI, budgets, obligations, assets, reports, file storage, E2EE, notifications.

## Technical requirements
1. The solution skeleton **already exists** (see `PROJECT_RULES.md` section 3). Extend it; do not restructure or change project references without an ADR. EF Core code-first, MySQL 8, utf8mb4. Decide the EF provider (Pomelo vs Oracle) in an ADR.
2. Core tables: `user`, `ledger`, `ledger_member(role)`, `currency(decimal_places)`, `exchange_rate(base, quote, rate, effective_at, source)`, `account(type: asset|liability|equity|income|expense)`, `journal_entry`, `journal_line`, `audit_log`, `change_log`.
3. Every business table has `ledger_id`, `created_at`, `updated_at`, `created_by`, `row_version`, `deleted_at`. Add global query filters for tenant isolation and soft delete.
4. Double-entry invariants: lines of one entry balance to zero; posted entries are immutable; corrections use reversal entries. MySQL has no cross-row CHECK, so enforce in the domain layer inside one transaction and add an integrity-verification query/job.
5. Multi-currency booking: document how cross-currency transfers are posted (e.g., clearing account with rate and base amount per line) before coding.
6. Money as `DECIMAL(28,8)`, never floating point. Dates: UTC `DATETIME(6)` plus civil `occurred_on DATE`.
7. Every write produces an `audit_log` row and a monotonically increasing per-ledger `change_log` entry.
8. REST + OpenAPI skeleton, `Idempotency-Key` support, stable error codes, resource-file localization (fa/en).

## Where the code goes (Janus solution)
- **Janus.Domain:** Ledger, LedgerMember, Account, JournalEntry/JournalLine, Currency, ExchangeRate, `Money` and rate value objects, invariants, domain events.
- **Janus.Application (+ Contracts):** minimal identity/workspace use cases, ports (`IClock`, `ICurrentUser`, id generator), DTOs and error codes.
- **Janus.Api:** health/version endpoints, ledger and member endpoints, ProblemDetails, idempotency handling.
- **Janus.Infrastructure.Persistence.EF:** DbContext, configurations, migrations, interceptors (audit, change_log, soft delete, row_version), global query filters.
- **Janus.Infrastructure:** clock, UUIDv7 generator, Redis idempotency store.
- **Janus.Scheduler:** skeleton host plus the nightly ledger-integrity verification job.
- **Janus.Root:** DI registration for Api and Scheduler.
- **Tests:** Domain.UnitTests (invariants, property-based), Application.UnitTests, Api.IntegrationTests, plus the proposed persistence integration and architecture test projects (P3, P5).
- **Structure review:** resolve PROJECT_RULES section 16 (P1 to P7) with the owner before writing code that depends on them.

## Deliverables
- Migrations, seed data, `docker-compose` with MySQL and Redis, CI pipeline (build, tests, architecture tests).
- ADRs: money representation, ID strategy, multi-currency posting, audit/change-log, MySQL constraint strategy, EF provider, job scheduler choice (for `Janus.Scheduler`), where read-side query ports live (PROJECT_RULES P1), and a resolution of proposals P1 to P7 (adopt, modify or reject each).
- Domain model with unit tests for all invariants; property-based tests for balance.
- Health and version endpoints.

## Acceptance criteria
- Property-based tests prove every posted entry balances.
- Cross-tenant access is impossible (tests with two ledgers).
- Soft-deleted rows never leak through queries.
- 100% of mutating operations create audit and change-log rows.
- Migrations apply from scratch and are reversible in dev.
- Short README explaining how to run, test and add a module.

**Always:** follow `PROJECT_RULES.md`. The stage is not done until the architecture/dependency tests pass.
