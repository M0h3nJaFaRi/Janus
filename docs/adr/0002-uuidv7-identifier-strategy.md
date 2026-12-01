# ADR 0002: UUIDv7 identifiers (BINARY(16))

- **Status:** Accepted
- **Date:** 2025-12-01
- **Related:** PLT-06 sync readiness, M0-spec §3

## Context

Janus needs opaque, non-sequential IDs safe for APIs and offline clients, with roughly time-ordered clustering for MySQL B-tree indexes. Auto-increment integers leak volume and complicate multi-device sync.

## Decision

1. **Format:** Generate **UUIDv7** (RFC 9562) for all primary keys and public resource identifiers unless an external system supplies its own stable key.
2. **Storage:** Persist as `BINARY(16)` in MySQL; convert at the application boundary via a dedicated `IIdGenerator` in Infrastructure.
3. **API:** Expose IDs as lowercase hyphenated UUID strings in JSON; parse strictly on input.
4. **Optimistic concurrency:** Use a separate `row_version` column (`BIGINT UNSIGNED`, increment per update), not the UUID, for EF optimistic tokens.
5. **Indexing:** Primary keys are clustered; secondary indexes include `ledger_id` first for tenant-scoped queries.

## Consequences

- Inserts remain reasonably sequential in time, reducing page splits versus random UUIDv4.
- 16-byte keys are larger than `BIGINT` but uniform across entities and safe for client-generated IDs later (PLT-06).
- All migrations and DTOs must treat IDs as opaque; no “latest id” business logic.