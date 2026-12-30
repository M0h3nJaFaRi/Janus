# ADR 0019: Ledger custom fields — typed EAV storage

## Status

Accepted (M7-B2, LED-13)

## Context

LED-13 requires per-ledger custom fields with typed values (text, number, boolean, date, single-select) attachable to ledger transactions. Values must be queryable per ledger without cross-tenant leakage. We must choose between typed entity-attribute-value (EAV) columns versus a single JSON payload column with generated virtual indexes (MySQL 8).

## Decision

1. **Storage:** Typed EAV in two tables: `ledger_custom_field_definition` (aggregate metadata, options for select lists) and `ledger_custom_field_value` (one row per ledger + definition + transaction) with mutually exclusive typed columns (`value_text`, `value_number`, `value_boolean`, `value_date`, `value_option_key`).
2. **Scope (B2):** Definitions target `LedgerTransaction` only; additional `CustomFieldAppliesTo` values are reserved.
3. **Validation:** `CustomFieldValueNormalizer` in Domain enforces type and select-option membership before persist.
4. **Indexing:** Unique `(ledger_id, definition_id, ledger_transaction_id)` on values; `(ledger_id, name)` unique on definitions.

## Consequences

- Filtering reports on custom fields in a future slice can use typed columns and indexes without JSON path expressions.
- Wider entity coverage (accounts, assets) adds new `applies_to` values and optional target columns without migrating existing rows.
- More columns than JSON document storage, but clearer invariants and EF mappings.

## Alternatives considered

- **JSON column + STORED generated columns:** Rejected for B2 — every new indexed field type needs migration DDL; validation is weaker at the database layer.
- **Single untyped string column:** Rejected — loses type safety and complicates Persian/decimal formatting rules.