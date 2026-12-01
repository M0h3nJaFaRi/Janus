# M0 — Foundations (technical specification)

> **Status:** Accepted for implementation (Slices S1+).  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M0-foundations.md`](../../prompts/M0-foundations.md).  
> **Decisions:** [`docs/adr/`](../adr/).

## 1. Purpose

M0 delivers the backend foundation for Janus: identity/workspace primitives, ledger core schema, double-entry engine, multi-currency, audit and change-log, sync-ready metadata, and operational skeleton (API, scheduler, CI). No end-user product features beyond what is listed here.

## 2. Scope

### 2.1 In scope (feature IDs)

| ID | Name | M0 deliverable |
|----|------|----------------|
| IDN-01 | Auth & sessions | Schema hooks + minimal API placeholders (full auth provider TBD) |
| IDN-02 | Multi-ledger (workspace) | `ledger` aggregate, tenant isolation |
| IDN-03 | Membership & roles | `ledger_member`, authorization in Application layer |
| LED-07 | Multi-currency + historical rates | `currency`, `exchange_rate`, posting rules (ADR 0003) |
| LED-08 | Double-entry ledger | `account`, `journal_entry`, `journal_line`, invariants |
| LED-09 | Jalali + rial/toman (backend) | Domain/helpers + API presentation endpoints for conversion and display units |
| PLT-01 | Audit log | `audit_log` + interceptor (ADR 0005) |
| PLT-02 | Soft delete | `deleted_at` + global query filters |
| PLT-06 (design) | Offline sync readiness | UUIDv7, `row_version`, monotonic `change_log` (ADR 0002, 0005) |

**Reserved (schema only, no behavior):** `ledger.encryption_mode`, disabled `attachment` abstraction for future file storage.

### 2.2 Out of scope

UI, budgets, obligations, assets, reports, file storage, E2EE, notifications, bank SMS ingestion, webhooks (beyond outbox design notes).

## 3. Cross-cutting conventions

| Concern | Rule | ADR |
|---------|------|-----|
| Money | `decimal` / `DECIMAL(28,8)` per amount column + `currency_code` | [0001](../adr/0001-money-decimal-representation.md) |
| IDs | UUIDv7 stored as `BINARY(16)` | [0002](../adr/0002-uuidv7-identifier-strategy.md) |
| Timestamps | `created_at`, `updated_at` UTC `DATETIME(6)`; business date `occurred_on DATE` | — |
| Tenant | Every business row has `ledger_id`; no cross-ledger queries | — |
| Concurrency | `row_version` (`BIGINT` or `BINARY(8)` optimistic token) | [0002](../adr/0002-uuidv7-identifier-strategy.md) |
| Soft delete | `deleted_at` nullable; global filter | PLT-02 |
| Audit | Append-only `audit_log` on every mutating write | [0005](../adr/0005-audit-and-change-log.md) |
| Sync cursor | Per-ledger monotonic `change_log.seq` | [0005](../adr/0005-audit-and-change-log.md) |
| DB provider | EF Core code-first, MySQL 8 `utf8mb4` | [0004](../adr/0004-ef-core-mysql-provider.md) |
| Invariants | Domain + single transaction; no cross-row CHECK | [0006](../adr/0006-mysql-constraint-strategy.md) |

**Standard columns on every business table:**

| Column | Type | Notes |
|--------|------|-------|
| `id` | `BINARY(16)` | UUIDv7 |
| `ledger_id` | `BINARY(16)` | FK → `ledger.id` |
| `created_at` | `DATETIME(6)` | UTC, set on insert |
| `updated_at` | `DATETIME(6)` | UTC, set on update |
| `created_by` | `BINARY(16)` NULL | User id when known |
| `row_version` | `BIGINT` UNSIGNED | Incremented on each update |
| `deleted_at` | `DATETIME(6)` NULL | Soft delete |

Platform tables that are not ledger-scoped (`user`, and global `currency` if shared) omit `ledger_id` where noted below.

## 4. Data model

### 4.1 Identity & workspace

#### `user`

| Column | Type | Notes |
|--------|------|-------|
| `id` | `BINARY(16)` PK | UUIDv7 |
| `email` | `VARCHAR(320)` NULL | Unique when set |
| `phone` | `VARCHAR(20)` NULL | E.164 normalized; unique when set |
| `display_name` | `VARCHAR(200)` | |
| `preferred_locale` | `CHAR(5)` | `fa-IR` / `en-US` default `fa-IR` |
| `created_at`, `updated_at` | `DATETIME(6)` | |
| `deleted_at` | `DATETIME(6)` NULL | |

Indexes: unique `email`, unique `phone` (partial: non-null).

#### `ledger`

| Column | Type | Notes |
|--------|------|-------|
| `id` | `BINARY(16)` PK | |
| `name` | `VARCHAR(200)` | |
| `base_currency_code` | `CHAR(3)` | ISO 4217, e.g. `IRR` |
| `encryption_mode` | `TINYINT` | `0=none` (reserved for E2EE) |
| `created_at`, `updated_at`, `created_by`, `row_version`, `deleted_at` | | `ledger_id` **not** on ledger itself |

#### `ledger_member`

| Column | Type | Notes |
|--------|------|-------|
| `id` | `BINARY(16)` PK | |
| `ledger_id` | `BINARY(16)` FK | |
| `user_id` | `BINARY(16)` FK | |
| `role` | `ENUM` | `owner`, `editor`, `viewer` |
| standard audit columns | | |

Unique: (`ledger_id`, `user_id`).

### 4.2 Currency & rates

#### `currency`

| Column | Type | Notes |
|--------|------|-------|
| `code` | `CHAR(3)` PK | ISO 4217 |
| `name` | `VARCHAR(100)` | |
| `decimal_places` | `TINYINT` | e.g. IRR=0, USD=2 (stored amounts use up to 8 in DECIMAL) |
| `is_active` | `BIT(1)` | |

Seed: `IRR`, common fiat codes used in Iran (`USD`, `EUR`, `AED`, `TRY`, `GBP`, gold proxy codes as needed later).

#### `exchange_rate`

| Column | Type | Notes |
|--------|------|-------|
| `id` | `BINARY(16)` PK | |
| `ledger_id` | `BINARY(16)` NULL | NULL = system-wide rate; non-null = ledger override |
| `base_currency_code` | `CHAR(3)` | |
| `quote_currency_code` | `CHAR(3)` | |
| `rate` | `DECIMAL(28,8)` | 1 base = `rate` quote |
| `effective_at` | `DATETIME(6)` | UTC instant rate is valid from |
| `source` | `VARCHAR(50)` | `manual`, `api`, `import` |
| standard columns except `ledger_id` optional | | When scoped, include full tenant columns |

Unique index candidate: (`ledger_id`, `base_currency_code`, `quote_currency_code`, `effective_at`).

### 4.3 Chart of accounts & journal

#### `account`

| Column | Type | Notes |
|--------|------|-------|
| `id` | `BINARY(16)` PK | |
| `ledger_id` | `BINARY(16)` FK | |
| `code` | `VARCHAR(50)` | Optional human code |
| `name` | `VARCHAR(200)` | |
| `type` | `ENUM` | `asset`, `liability`, `equity`, `income`, `expense` |
| `currency_code` | `CHAR(3)` | Account functional currency |
| `is_system` | `BIT(1)` | System accounts (e.g. FX clearing) |
| `parent_account_id` | `BINARY(16)` NULL | Hierarchy optional in M0 |
| standard columns | | |

Unique: (`ledger_id`, `code`) where `code` is not null.

#### `journal_entry`

| Column | Type | Notes |
|--------|------|-------|
| `id` | `BINARY(16)` PK | |
| `ledger_id` | `BINARY(16)` FK | |
| `status` | `ENUM` | `draft`, `posted` |
| `occurred_on` | `DATE` | Civil business date |
| `posted_at` | `DATETIME(6)` NULL | Set when posted |
| `memo` | `VARCHAR(500)` NULL | |
| `reverses_entry_id` | `BINARY(16)` NULL | FK → `journal_entry` for reversal corrections |
| standard columns | | |

**Invariant:** `posted` rows are immutable; corrections create a new posted entry with `reverses_entry_id` pointing to the original.

#### `journal_line`

| Column | Type | Notes |
|--------|------|-------|
| `id` | `BINARY(16)` PK | |
| `ledger_id` | `BINARY(16)` FK | Denormalized for filters |
| `journal_entry_id` | `BINARY(16)` FK | |
| `account_id` | `BINARY(16)` FK | |
| `amount` | `DECIMAL(28,8)` | Signed; debit positive convention documented in domain |
| `currency_code` | `CHAR(3)` | Line currency |
| `functional_amount` | `DECIMAL(28,8)` | Amount in ledger base currency when FX applies |
| `exchange_rate` | `DECIMAL(28,8)` NULL | Applied rate when `currency_code` ≠ account currency |
| `memo` | `VARCHAR(500)` NULL | |
| standard columns | | |

**Invariant:** For a `posted` entry, sum of signed `amount` in a single valuation basis is zero (see ADR 0003 for FX lines).

### 4.4 Platform audit & sync

#### `audit_log` (append-only)

| Column | Type | Notes |
|--------|------|-------|
| `id` | `BINARY(16)` PK | |
| `ledger_id` | `BINARY(16)` | |
| `entity_type` | `VARCHAR(100)` | e.g. `journal_entry` |
| `entity_id` | `BINARY(16)` | |
| `action` | `VARCHAR(50)` | `create`, `update`, `delete`, `post`, … |
| `actor_user_id` | `BINARY(16)` NULL | |
| `occurred_at` | `DATETIME(6)` | UTC |
| `correlation_id` | `CHAR(36)` NULL | Request / idempotency trace |
| `payload_json` | `JSON` | Redacted snapshot of changed fields (no secrets) |

No `updated_at` / soft delete.

#### `change_log` (append-only, per-ledger sequence)

| Column | Type | Notes |
|--------|------|-------|
| `ledger_id` | `BINARY(16)` PK part | |
| `seq` | `BIGINT UNSIGNED` PK part | Monotonic per ledger |
| `change_id` | `BINARY(16)` | UUIDv7 id for this change |
| `entity_type` | `VARCHAR(100)` | |
| `entity_id` | `BINARY(16)` | |
| `operation` | `VARCHAR(20)` | `upsert`, `delete` |
| `occurred_at` | `DATETIME(6)` | |
| `audit_log_id` | `BINARY(16)` NULL | Link to audit row |

### 4.5 Reserved

- **`attachment`:** table stub with `id`, `ledger_id`, `entity_type`, `entity_id`, `deleted_at` — no blob storage in M0.
- **`ledger.encryption_mode`:** documented; only `0` used in M0.

## 5. Domain invariants (M0)

1. **Double-entry:** A posted `journal_entry` has ≥2 lines; signed amounts sum to zero per entry valuation rules (ADR 0003).
2. **Immutability:** Posted entries and lines cannot be updated or hard-deleted; only reversal entries.
3. **Tenant isolation:** All queries and commands are scoped by `ledger_id` from membership; cross-tenant access fails authorization.
4. **Soft delete:** Deleted rows excluded by global filters; no physical delete of business data in M0.
5. **Money:** No floating-point; rounding per `currency.decimal_places` at posting boundaries (ADR 0001).
6. **Clock:** No `DateTime.UtcNow` in domain; use `IClock`.
7. **Writes:** Every successful mutating transaction appends `audit_log` and `change_log` (ADR 0005).
8. **Idempotency:** Mutating API accepts `Idempotency-Key`; duplicate keys return same result without double write.

## 6. API surface (v1 skeleton)

Base: `/api/v1`. Errors: RFC 7807 ProblemDetails with stable `code`. Headers: `Idempotency-Key` on POST/PUT/PATCH/DELETE; `Accept-Language` fa/en.

| Method | Route | Purpose |
|--------|-------|---------|
| GET | `/health` | Liveness |
| GET | `/version` | Build/version metadata |
| GET | `/ledgers` | List ledgers for current user |
| POST | `/ledgers` | Create ledger |
| GET | `/ledgers/{ledgerId}` | Get ledger |
| PATCH | `/ledgers/{ledgerId}` | Update name/settings |
| GET | `/ledgers/{ledgerId}/members` | List members |
| POST | `/ledgers/{ledgerId}/members` | Invite/add member |
| PATCH | `/ledgers/{ledgerId}/members/{memberId}` | Change role |
| DELETE | `/ledgers/{ledgerId}/members/{memberId}` | Remove member (soft) |
| GET | `/ledgers/{ledgerId}/accounts` | Chart of accounts |
| POST | `/ledgers/{ledgerId}/accounts` | Create account |
| GET | `/ledgers/{ledgerId}/exchange-rates` | Query rates |
| POST | `/ledgers/{ledgerId}/exchange-rates` | Add rate |
| GET | `/ledgers/{ledgerId}/journal-entries` | List/filter entries |
| POST | `/ledgers/{ledgerId}/journal-entries` | Create draft entry |
| POST | `/ledgers/{ledgerId}/journal-entries/{id}/post` | Post entry |
| POST | `/ledgers/{ledgerId}/journal-entries/{id}/reverse` | Post reversal |
| GET | `/platform/currencies` | Active currencies |
| GET | `/platform/jalali/convert` | Gregorian ↔ Jalali (query params) |
| GET | `/platform/money/display` | Rial ↔ toman display helpers |

OpenAPI documents all DTOs; no domain entities in responses.

## 7. Non-functional (M0)

- **Migrations:** Additive, reversible in dev; never edit applied migrations.
- **Jobs:** Nightly ledger integrity verification (sum of posted lines per entry); **Quartz.NET** with MySQL job store/locks (ADR 0007 P6).
- **CI:** `dotnet build`, unit + architecture tests; persistence integration tests (Testcontainers) in a follow-up slice per P5.
- **docker-compose:** MySQL 8 + Redis for local dev (deliverable in implementation slices).

## 8. Acceptance criteria (M0 complete)

- Property-based tests: every posted entry balances.
- Tenant isolation tests with two ledgers.
- Soft-deleted rows never returned from EF queries.
- 100% of mutating operations produce audit + change_log rows (integration tests).
- Migrations apply from empty database.
- ADRs accepted; structure review P1–P7 recorded in [ADR 0007](../adr/0007-structure-review-p1-p7.md).

## 9. Implementation slices (reference)

| Slice | Focus |
|-------|--------|
| S0 | Spec + ADRs + structure review (this document) |
| S1+ | Domain, persistence, API, tests per backlog |

See project coordination doc `m0-implementation-slices` (Agent Store) for slice breakdown.