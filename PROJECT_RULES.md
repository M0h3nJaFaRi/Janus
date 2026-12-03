# Janus — Project Rules

> Audience: every engineer and AI assistant working on Janus (place this file at the repository root, e.g. as `PROJECT_RULES.md` / `AGENTS.md`). Read together with `00-context.md`. If a stage prompt conflicts with this file, **this file wins**; if something is ambiguous, ask instead of guessing.

## 1. Product snapshot
Janus is a personal finance backend for Iranian users: double-entry ledger, obligations (cheques, installments, notes, guarantees), budgets, assets, forecasting. Stack: **.NET (latest LTS), MySQL 8, Redis**. Processing is hybrid (server + client). No file storage yet; E2EE postponed.

## 2. Non-negotiable rules
1. Money is never `float`/`double`; use `decimal` and a `Money` value object with currency.
2. Posted journal entries are immutable; corrections are reversal entries. Every entry balances.
3. Every business row belongs to a ledger (`ledger_id`); no query may cross ledgers.
4. Never read `DateTime.Now/UtcNow` directly; use `IClock`.
5. Never edit a migration that has been applied anywhere; add a new one.
6. No secrets, tokens or financial data in logs, code or tests.
7. Domain code has no dependency on EF, Redis, ASP.NET or any I/O.
8. Do not add/remove project references or restructure the solution without an ADR.

## 3. Solution structure and dependency rules
Projects: `Janus.Api`, `Janus.Scheduler`, `Janus.Root`, `Janus.Application`, `Janus.Application.Contracts`, `Janus.Domain`, `Janus.Framework`, `Janus.Infrastructure`, `Janus.Infrastructure.Persistence.EF`, `Janus.Infrastructure.Acl`, plus shared `Common.*` libraries (Domain, Application, Framework, Presentation, Infrastructure, Infrastructure.Persistence, Infrastructure.Persistence.EF).

| Project | Responsibility | May reference |
|---|---|---|
| Janus.Domain | Entities, aggregates, value objects, domain services, domain events, invariants | Common.Domain |
| Janus.Application | Use cases (commands/queries/handlers), validators, ports (interfaces), orchestration | Domain, Application.Contracts, Common.Application |
| Janus.Application.Contracts | Request/response DTOs, error codes, shared enums for the API surface | Common.Application |
| Janus.Framework | Janus-specific cross-cutting helpers (not business logic) | Common.Framework (+ Common.Presentation, see P2) |
| Janus.Infrastructure | Technical services: Redis, clock, id generator, cache, idempotency store | Common.Application, Framework |
| Janus.Infrastructure.Persistence.EF | DbContext, configurations, migrations, repositories, interceptors, read-side SQL | Domain, Common.*, Framework, Infrastructure |
| Janus.Infrastructure.Acl | Anti-corruption adapters for external providers (SMS, push, rates) | Application, Common.*, Framework |
| Janus.Root | Composition root: DI registration for all hosts | everything above |
| Janus.Api | HTTP host: controllers, middleware, OpenAPI | Application.Contracts, Root |
| Janus.Scheduler | Background host: jobs, outbox dispatch | Root |

**Forbidden:** Domain -> anything but Common.Domain; Application -> Infrastructure.*; Api/Scheduler containing business logic; Infrastructure -> Api/Scheduler; any cycle.
Because .NET project references are transitive, dependency rules are enforced by **architecture tests** (see section 12), not by trust.

### Where code goes
| Thing | Location |
|---|---|
| Aggregates, value objects, domain services, state machines, domain events | Janus.Domain/<Module>/ |
| Commands, queries, handlers, validators, ports | Janus.Application/<Module>/ |
| DTOs, error codes | Janus.Application.Contracts/<Module>/ |
| Controllers | Janus.Api/Controllers/<Module>/ |
| EF configurations, migrations, repositories, read-side queries | Janus.Infrastructure.Persistence.EF/ |
| Redis, clock, id generator, idempotency store | Janus.Infrastructure/ |
| SMS/push/rate-source adapters | Janus.Infrastructure.Acl/ |
| Jobs (thin; they call Application handlers) | Janus.Scheduler/Jobs/ |
| DI wiring | Janus.Root/ |

Modules (Identity, Ledger, Budgeting, Obligations, Assets, Projects, Collaboration, Ingestion, Reporting, Planning, Platform) are **folders and namespaces inside the layer projects** (e.g. `Janus.Domain.Obligations`). Modules talk to each other through Application ports or domain events, never through each other's internals.

## 4. Domain rules
- Rich aggregates; invariants enforced in factory methods and aggregate behavior, not in handlers.
- Aggregates and entities follow the **Domain models** conventions in section 13 (private ctor + `Create`, XML docs, no property defaults).
- State machines (cheque, installment, guarantee) are explicit, with illegal transitions rejected.
- Pure domain services (allocation, FIFO, forecast math, ra's-giri) take data in and return results; no I/O.
- Budget periods follow the Jalali calendar by default; Jalali logic lives in Domain (period boundaries) and is covered by golden tests. Formatting for display belongs to the presentation layer.
- Domain events are raised by aggregates and dispatched after commit (outbox).

## 5. Application rules
- One handler per use case; handlers are thin orchestrators over domain objects.
- Authorization is checked in the application layer (ledger membership and role), not only in controllers.
- Expected failures return `Result` types with stable error codes; exceptions are for bugs.
- Transaction boundary = one handler. Mutating commands accept an **idempotency key**.
- Ports (interfaces) are defined in Application (or Domain for aggregate repositories) and implemented in Infrastructure.

## 6. API rules
- Controllers are thin: bind, call handler, map result. No domain entities in responses.
- Versioned routes (`/api/v1/...`), OpenAPI generated and kept accurate.
- Errors use RFC 7807 ProblemDetails with a stable machine-readable `code`.
- Pagination, filtering and sorting are consistent across list endpoints.
- `Idempotency-Key` supported on POST/PUT/PATCH/DELETE; `Accept-Language` fa/en.
- Dates in UTC ISO-8601; Jalali conversion is a presentation concern (dedicated endpoints/helpers).

## 7. Persistence rules (MySQL 8)
- Code-first migrations, small and additive, backward compatible. **MySQL DDL is non-transactional**: write migrations so a failed run can be re-applied safely.
- **EF configurations:** every `IEntityTypeConfiguration<T>` must follow [`docs/ef-configuration-conventions.md`](./docs/ef-configuration-conventions.md) (snake_case, `pk_` / `fk_` / `ux_` / `ix_` names, `binary(16)` UUIDs, `datetime(6)` UTC, unsigned enums, string caps, explicit `DeleteBehavior`, indexes only with a use case).
- Naming: `snake_case` tables/columns. IDs: UUIDv7 as `BINARY(16)`. Money/quantities: `DECIMAL(28,8)` with a currency column. Timestamps: UTC `DATETIME(6)`; business date in `occurred_on DATE`. Charset `utf8mb4`.
- Every business table: `ledger_id`, `created_at`, `updated_at`, `created_by`, `row_version`, `deleted_at`. Global query filters for tenant and soft delete.
- Optimistic concurrency via `row_version`.
- The double-entry "sum is zero" invariant cannot be a DB constraint (no cross-row CHECK): enforce in the domain inside one transaction and keep the integrity-verification job and tests.
- Raw SQL only inside Persistence.EF read-side classes; always parameterized.
- Every write produces `audit_log` and a per-ledger monotonic `change_log` entry (EF interceptors).
- Indexes are justified by a query; report queries get explicit indexes and are tested on realistic data.

## 8. Scheduler rules
- Jobs contain no business logic; they invoke Application handlers.
- Jobs are idempotent and safe to retry; only one instance may run a given job (Redis or DB lock).
- Internal time is UTC; user-facing schedules use Asia/Tehran (verify tzdata).
- Outbox dispatch (notifications, webhooks) is retried with backoff and keyed by delivery ID.

## 9. Redis rules
- Allowed: cache, idempotency keys, distributed locks, rate limiting.
- **Never the source of truth.** The system must degrade safely if Redis is unavailable.
- Keys use the `janus:` prefix and always have a TTL.

## 10. Integrations (ACL)
- Every external provider sits behind an Application port; vendor types never leak inward.
- Timeouts, retries with backoff, circuit breaker, and structured logging without sensitive payloads.

## 11. Security and privacy
- Financial data is sensitive: never log amounts with identities, tokens or full payloads; redact by default.
- Tenant isolation tests are mandatory for every new module.
- Encryption in transit and at rest; encrypted backups. E2EE is a future option (`ledger.encryption_mode` reserved).
- Least-privilege roles (owner/editor/viewer) checked on every command and query.

## 12. Testing rules
| Project | Purpose |
|---|---|
| Janus.Domain.UnitTests | Invariants, state machines, pure domain services, property-based tests |
| Janus.Application.UnitTests | Handlers with fakes, validation, authorization |
| Janus.Framework/Infrastructure.UnitTests | Helpers and technical services |
| Janus.Api.UnitTests / Janus.Scheduler.UnitTests | Host-level units |
| Janus.Api.IntegrationTests / Janus.Scheduler.IntegrationTests | End-to-end with Testcontainers (MySQL, Redis) |
| Persistence integration tests (proposed P5) | Migrations, filters, interceptors, read-side SQL against real MySQL |
| Architecture tests (proposed P3) | Dependency and module-boundary rules |

- No test may depend on wall-clock time or machine time zone.
- Golden datasets for reports, forecasts, FIFO and Jalali boundaries; ledger balance property tests.
- A task is not done until tests pass and the architecture tests pass.

## 13. Code style
- C# with nullable enabled, warnings as errors, analyzers on, file-scoped namespaces.
- `async` end to end with `CancellationToken`; no `.Result`/`.Wait()`.
- No static mutable state; dependency injection only.
- Meaningful names; public APIs documented; no commented-out code.

### Enumerations
1. **Underlying type:** member count ≤255 → `: byte`; ≤65535 → `: ushort`; otherwise `: uint`.
2. **Type documentation:** English `///` summary on the enum type.
3. **Member documentation:** English `///` summary on each enum member.
4. **Localization:** `[Description("فارسی")]` on each member (`System.ComponentModel`) for UI and API display; use sensible Persian labels for Janus domain values.

### Domain models (Janus.Domain)
1. **Documentation:** English `///` on every aggregate, entity, and value object type; English `///` on every public property and public method.
2. **Construction:** Private constructors only; expose a public static `Create(...)` factory. External layers must not call constructors directly.
3. **Defaults:** No property field initializers (`= ...`) for business defaults — use `Create` parameters and validation instead.
4. **Persistence:** EF Core may use the parameterless private constructor for materialization only; do not add public constructors for EF. Prefer keeping creation logic in `Create` and documented interceptors/repositories for persistence edge cases.

### Domain events
1. **Placement:** Each aggregate root and each domain entity has an `Events/` folder sibling to the type (e.g. `Ledgers/Events/LedgerCreatedEvent.cs`, `Ledgers/Entities/Events/LedgerMemberCreatedEvent.cs`).
2. **Triple:** `{Name}Created`, `{Name}Edited`, `{Name}Deleted` records implementing `IDomainEvent` (prefer `Common.Domain.Events.DomainEvent` with an explicit UTC timestamp).
3. **Payload:** Aggregate events carry aggregate root id + `OccurredAtUtc`. Entity events carry parent aggregate (ledger) id + entity id + `OccurredAtUtc`.
4. **Raising:** `Create` raises Created; add minimal edit/delete methods that raise Edited/Deleted (soft delete uses `MarkAsRemoved` where applicable). Aggregate roots use `RaiseDomainEvent`; entities use `EntityDomainEventSupport` until Common gains entity event dispatch.
5. **Exceptions:** Append-only or non-entity types (e.g. sync cursor rows) document why events are not raised in M0; still add event types when promoted to `Entity`/`AggregateRoot`.

## 14. Workflow and definition of done
- Small PRs; conventional commit messages; one concern per PR.
- ADR in `docs/adr/` for any irreversible or structural decision (money model, IDs, multi-currency posting, sync policy, search engine, scheduler choice, reference changes).
- Definition of done: code + tests + OpenAPI + docs updated + migration reviewed + no new architecture violations.

## 15. Rules for AI assistants
1. Read `00-context.md`, this file, and the relevant `prompts/Mx-*.md` before coding.
2. Do not invent requirements; list assumptions and ask when unclear.
3. Never change project references, delete migrations or alter existing public contracts without an ADR.
4. Prefer extending existing patterns over introducing new ones.
5. Report what you changed, what you tested, and what remains.

## 16. Structure review: proposed changes (pending owner approval)
These come from reviewing the current dependency graph. Implement only after the owner marks them approved here.
- **P1:** `Persistence.EF` does not reference `Janus.Application`, while `Acl` does. Decide where read-side/query ports live; recommended: Persistence.EF references Application to implement query ports for reports and forecasts.
- **P2:** `Janus.Framework -> Common.Presentation` pulls the web stack into Infrastructure, Persistence and the Scheduler; `Common.Presentation -> Common.Infrastructure` inverts the usual direction. Recommended: keep Framework free of presentation concerns.
- **P3:** Add an architecture-test project (NetArchTest or ArchUnitNET) to enforce section 3.
- **P4:** Keep single Domain/Application assemblies but enforce module folders/namespaces and boundaries; split into assemblies only if build time or team boundaries demand it.
- **P5:** Add persistence integration tests (Testcontainers MySQL); rename `Janus.Commen.UnitTests` to `Janus.Common.UnitTests`.
- **P6:** Decide the scheduler engine (Quartz.NET or Hangfire), the distributed-lock mechanism, and where the outbox dispatcher runs.
- **P7:** Decide how `Common.*` is shared across products (project references, NuGet feed or submodule) and how it is versioned.

Status: P1 [x] P2 [ ] P3 [x] P4 [x] P5 [x] P6 [x] P7 [x] — see `docs/adr/0007-structure-review-p1-p7.md` (P2 phased modify; P5 Testcontainers suite in `Janus.Infrastructure.Persistence.EF.IntegrationTests`).