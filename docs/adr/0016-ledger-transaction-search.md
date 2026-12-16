# ADR 0016: Ledger transaction search (LED-16)

- **Status:** Accepted
- **Date:** 2026-12-16
- **Related:** LED-16, M5 B4

## Context

Users need saved filters and server-side search over ledger transactions. Persian memo text and utf8mb4 collation matter, but M5 B4 scope is ledger-scoped structured filters without an external search engine.

## Decision

- **Query model:** `LedgerTransactionSearchSpec` (date range, amount bounds, kinds, accounts, category id, tag id, memo substring).
- **Execution:** EF Core compiles the spec to SQL against `ledger_transaction` with EXISTS subqueries for splits/tags; memo filter uses `EF.Functions.Like` (MySQL `LIKE`, case-insensitive per collation).
- **Saved filters:** `ledger_saved_search_filter` stores name + JSON spec (same DTO as API).
- **Deferred:** MySQL FULLTEXT, Elasticsearch/OpenSearch, fuzzy Persian normalization beyond payee alias tables.

## Consequences

- Memo search is substring `LIKE`, not ranked relevance.
- Category/tag filters require indexed foreign keys on split/link tables (existing).
- Future engines can implement the same Application port without API changes.