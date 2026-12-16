# ADR 0014: Ingestion rules engine model (ING-03)

- **Status:** Accepted
- **Date:** 2026-12-16
- **Related:** M5-spec, `prompts/M5-ingestion-automation.md`, ADR 0005, `PROJECT_RULES.md` §4–5

## Context

M5 introduces automation that classifies and enriches ledger data (categories, tags, splits, budget/project assignment, webhooks) from user-defined rules. Rules must be auditable, orderable, safe to dry-run, idempotent on replay, and applicable to historical transactions without corrupting posted journal immutability.

## Decision

### 1. Rule as ledger-scoped aggregate

- Table **`ingestion_rule`**: `ledger_id`, `name`, `is_enabled`, `sort_order`, `stop_processing`, `definition_json`, audit columns.
- **`definition_json`** is the versioned contract (schema version field inside JSON). Conditions and actions are declarative; no arbitrary code execution on server or client.
- Rules are ordered per ledger by `sort_order` (stable tie-break on `id`). **`stop_processing`** ends the chain for the matched entity when true.

### 2. Condition / action shape

- **Conditions:** typed nodes (AND/OR groups, field comparisons on transaction draft or posted facade fields). Supported fields grow per batch; B2 starts with amount, occurred date, payee text, account id, category id, tag presence.
- **Actions:** `set_category`, `add_tag`, `split_by_category`, `assign_budget_envelope`, `assign_project`, `emit_webhook`. Each action entry includes parameters validated at publish time.
- Validation runs on create/update; invalid graphs return stable application error codes.

### 3. Execution modes

- **Dry-run:** evaluates conditions and produces an **execution log** DTO (matched rules, proposed mutations) with **no persistence** and no domain events.
- **Apply:** runs in one handler transaction; writes mutations through existing ledger command paths (never bypassing month lock or posting invariants).
- **Re-application job:** scheduler batches historical targets with cursor + idempotency key per `(rule_id, target_id, rule_version)` so retries do not double-apply.

### 4. Execution log

- Table **`ingestion_rule_execution`** (append-only): `ledger_id`, `rule_id`, `target_kind`, `target_id`, `applied_at`, `dry_run`, `outcome_json`, correlation id.
- Dry-run rows optional in B2; apply rows mandatory.

### 5. Integration boundaries

- Rules engine orchestration lives in **`Janus.Application/Ingestion`** behind ports; domain types for `Rule` and invariants in **`Janus.Domain/Ingestion`**.
- Webhook actions enqueue outbox messages (PLT-05); rule engine does not call HTTP directly.

## Consequences

- B2 implements dry-run + single-transaction apply without redefining the JSON contract.
- Search/indexing of rule definitions deferred until LED-16.
- Client may mirror rule preview; server remains authoritative for apply and audit.