# ADR 0015: Offline sync conflict policy (PLT-06)

- **Status:** Accepted
- **Date:** 2026-12-16
- **Related:** ADR 0005 (`change_log`), M5-spec, `prompts/M5-ingestion-automation.md`, `PROJECT_RULES.md` §7

## Context

Offline clients consume a per-ledger **`change_log`** tail (ADR 0005) and push mutations with idempotency keys. Concurrent edits from multiple devices or web must not lose committed server data or silently merge incompatible financial state.

## Decision

### 1. Server source of truth

- The server commit wins for **posted** journal state; clients never overwrite posted entries except via explicit reversal/replace flows already defined in the ledger module.
- Sync payloads carry the client’s last known **`row_version`** (optimistic token) for updatable aggregates.

### 2. Default strategy: reject on version mismatch

- For mutable entities exposed on the sync feed, an update or soft-delete from the client **must** include `row_version` (or `change_id` of the base revision).
- If the stored `row_version` differs, the server **rejects** with a stable conflict error and returns the current server snapshot (entity DTO + latest `row_version` + `change_log` cursor).
- No silent last-writer-wins for money-moving rows (journal, ledger transaction, obligation pay events).

### 3. Last-writer-wins only for safe metadata

- Fields explicitly marked **mergeable** in the sync schema (e.g. transaction memo, tag ordering, import profile name) may use per-field LWW when the client sends a field-level patch and `row_version` matches.
- If `row_version` mismatches even for mergeable fields, fall back to **reject** unless the client opts into `force_merge_metadata` (editor role only) and the patch touches only mergeable fields.

### 4. Deletes and tombstones

- Soft deletes propagate as `delete` operations on `change_log` with tombstones; clients must purge or mark local copies deleted.
- Hard deletes are not used for business entities.

### 5. Idempotency and ordering

- Mutating sync commands require **`Idempotency-Key`**; duplicates return the original result without double writes.
- Clients read `change_log` strictly increasing by `(ledger_id, seq)`; gaps trigger resync from last acknowledged seq.

### 6. SMS ingestion (ING-02)

- Parsed SMS drafts use idempotency on `(ledger_id, fingerprint)` at commit time (dedup window documented in M5-spec); sync conflict rules apply after draft promotion to ledger transactions.

## Consequences

- B6 implements change-feed API and conflict responses per this policy.
- Integration tests must cover concurrent edit + round-trip without data loss (reject path returns recoverable snapshots).
- UI clients implement conflict resolution UX; server does not auto-merge conflicting amounts or categories.