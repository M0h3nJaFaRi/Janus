# ADR 0006: MySQL constraint and integrity strategy

- **Status:** Accepted
- **Date:** 2025-12-01
- **Related:** `PROJECT_RULES.md` §7, M0 invariants

## Context

MySQL 8 (InnoDB) supports CHECK constraints but **not** constraints that assert a aggregate sum across child rows (e.g. journal lines of an entry sum to zero). DDL is also non-transactional on MySQL; failed migrations must be re-runnable safely.

## Decision

### Enforce in application (domain + transaction)

| Invariant | Enforcement |
|-----------|-------------|
| Double-entry balance | Domain service on `post`; single transaction |
| Posted immutability | Domain state machine; no UPDATE on posted rows |
| Tenant `ledger_id` | Command authorization + EF global query filters |
| Soft delete visibility | EF global query filter `deleted_at IS NULL` |
| Valid enums / FK | DB FK where cheap; enums as MySQL ENUM or tinyint with domain guard |

### Enforce in database (where valuable)

- Primary and foreign keys on all relations.
- UNIQUE constraints: (`ledger_id`, `user_id`), (`ledger_id`, `account.code`), exchange rate effective tuple, etc.
- CHECK constraints for **row-local** rules only (e.g. `amount <> 0`, `decimal_places BETWEEN 0 AND 8`).
- No cross-row CHECK for journal balance.

### Integrity verification job

- Nightly (and on-demand) **scheduler job** runs SQL aggregate: per `posted` entry, sum of line amounts in validation basis; flag mismatches to logs/ops table.
- Job is idempotent; uses DB-backed lock (P6).

### Migrations

- Small, additive migrations; backward compatible where possible.
- Document manual recovery steps when DDL partially applies.

## Consequences

- Correctness relies on tests (property-based balance, tenant isolation) plus the integrity job as safety net.
- Domain layer must be the single authority for posting rules; raw SQL read paths must not bypass invariants.