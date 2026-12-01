# ADR 0005: Audit log and per-ledger change log

- **Status:** Accepted
- **Date:** 2025-12-01
- **Related:** PLT-01, PLT-06, M0-spec §4.4

## Context

Financial software requires traceability (who changed what, when). Offline sync and future webhooks (PLT-05/06) need a stable, per-ledger cursor clients can consume without scanning every table.

## Decision

### `audit_log` (human/compliance oriented)

- Append-only; no updates or soft delete.
- Written on **every successful mutating** operation (create, update, soft delete, post, reverse).
- Implemented primarily via **EF interceptors** in `Janus.Infrastructure.Persistence.EF`, using Application-provided actor and correlation context.
- `payload_json` stores field-level before/after or snapshot; **must redact** secrets, tokens, and full PAN/account numbers.

### `change_log` (sync oriented)

- Append-only rows keyed by (`ledger_id`, `seq`) where `seq` is **monotonic increasing per ledger** (allocate with `SELECT … FOR UPDATE` on a ledger counter row or equivalent serializable pattern in the same transaction as the business write).
- Each row references entity type/id, operation (`upsert`/`delete`), `change_id` (UUIDv7), `occurred_at`, and optional `audit_log_id`.
- Soft delete emits `delete`; hard delete is not used for business entities.

### Ordering

- `audit_log` and `change_log` rows commit in the **same database transaction** as the business change.
- If the transaction rolls back, neither log receives rows.

### Read APIs

- M0 may expose only internal/sync ports; public “audit trail” UI is later. Schema and write path are mandatory in M0.

## Consequences

- Interceptor ordering must be documented (soft delete, audit, change seq).
- High write volume ledgers need index on (`ledger_id`, `seq`) for tail reads.
- Tests assert 100% mutation coverage in integration tests (P5 slice).