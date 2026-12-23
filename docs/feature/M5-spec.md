# M5 — Ingestion & automation (specification)

> **Status:** In progress — **B1–B5** merged; **B6** (M5-T7) in flight.  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M5-ingestion-automation.md`](../../prompts/M5-ingestion-automation.md), [ADR 0014](../adr/0014-ingestion-rules-engine-model.md), [ADR 0015](../adr/0015-offline-sync-conflict-policy.md), [ADR 0016](../adr/0016-ledger-transaction-search.md).

## 1. Purpose

Reduce manual entry with SMS capture, rules, recurring detection, reconciliation, anomalies, bulk edit/undo, saved search, webhooks, and offline sync. **Hybrid model:** bank SMS text is parsed on the **client**; the **server** ships versioned template packs and validates structured drafts.

| Batch | Tasks | Feature IDs (primary) | Deliverable |
|-------|-------|----------------------|-------------|
| **B1** | M5-T1, M5-T2 | ING-02 | ADR 0014–0015; this spec; SMS template pack model, API, bundled samples + test harness |
| **B2** | M5-T3 | ING-03 | Rules engine **dry-run** (apply deferred) |
| **B3** | M5-T4 | ING-04..06 | Recurring suggestions, reconciliation sessions, anomaly flags |
| **B4** | M5-T5 | LED-14..16 | Payee normalize, bulk edit/undo, search |
| **B5** | M5-T6 | PLT-05 | Webhooks |
| **B6** | M5-T7 | PLT-06 | Offline sync |

**GitHub epic:** Part of #9 (verify in repo issues).

## 2. SMS template library (B1, ING-02)

### 2.1 Pack model

- **`SmsTemplatePack`** (platform aggregate): semantic `version_label`, `published_at_utc`, unique `pack_key`.
- **`SmsTemplatePattern`** (entity): `bank_code`, `message_kind`, .NET regex `pattern`, ordered **named groups**, `sort_order`.
- **`SmsTemplateSample`** (entity): fixture SMS body + expected capture map for harness tests.

### 2.2 API (skeleton)

- `GET /api/v1/ingestion/sms-template-packs/latest` — returns the newest published pack (DTO includes patterns and named groups; **not** sample messages).
- `GET /api/v1/ingestion/sms-template-packs/{versionLabel}` — fetch by version label.
- Anonymous read allowed (catalog, like platform currencies).

### 2.3 Client parsing (documented only)

- Clients download the pack, compile regexes locally, extract named groups, map to draft fields (amount, balance, card mask, etc.), then submit drafts with **idempotency** (commit path in a later batch).
- Server does not execute parsing in the request hot path except in the **template test harness** used in CI.

### 2.4 Template test harness

- **`SmsTemplatePatternMatcher`** (domain): match message → captures dictionary.
- **`SmsTemplatePackTestHarness`**: every bundled sample must match its pattern and equal expected captures.
- Bundled pack **`iran-banks` v1.0.0**: sample patterns for Mellat, Melli, Saman (synthetic messages; no real PAN).

## 3. Rules engine (ADR 0014)

### 3.1 Rule model (B2)

- **`ingestion_rule`**: `name`, `is_enabled`, `sort_order`, `stop_processing`, `definition_json` (schema v1).
- **Conditions:** `and` / `or` groups and `compare` leaves on amount, occurred date, payee text (memo), account ids, category id, tag id.
- **Actions (declarative):** `SetCategory`, `AddTag`, `SplitByCategory`, `AssignBudgetEnvelope`, `AssignProject`, `EmitWebhook`.

### 3.2 Dry-run API (B2, ING-03)

- `POST /api/v1/ledgers/{ledgerId}/ingestion/rules/dry-run` — evaluates enabled rules for a transaction snapshot; returns proposed actions; **no DB writes** (no execution rows, no ledger mutations).
- `POST /api/v1/ledgers/{ledgerId}/ingestion/rules` — create rule (idempotent); `GET` lists rules.

### 3.3 Execution log (stub)

- Table **`ingestion_rule_execution`** exists for apply mode; dry-run returns log DTO in the response only. `IIngestionRuleExecutionRecorder` is a no-op until apply ships.

### 3.4 Deferred

- Apply mode, scheduler re-application, webhook side effects.

## 4. Recurring, reconciliation, anomalies (B3)

### 4.1 Recurring suggestions (ING-04)

- **`ingestion_recurring_suggestion`**: detected patterns only; statuses `Pending` / `Dismissed`; **never auto-posts**.
- `POST .../ingestion/recurring-suggestions/refresh` runs `RecurringTransactionPatternDetector` with configurable amount/cadence tolerance.
- `POST .../recurring-suggestions/{id}/dismiss` dismisses a suggestion.

### 4.2 Reconciliation (ING-05)

- **`reconciliation_session`** + **`reconciliation_session_line`** cleared marks per transaction.
- `POST .../reconciliation/sessions` opens a session (statement ending balance/date for a liquid account).
- `POST .../reconciliation/sessions/{id}/mark-cleared` marks a transaction cleared; `GET` returns cleared ledger balance and **difference** vs statement.

### 4.3 Anomaly flags (ING-06)

- **`ingestion_anomaly_flag`**: duplicate window detection and category amount anomalies (median/MAD); dismissible.
- `POST .../anomaly-flags/scan` creates open flags idempotently; `POST .../{id}/dismiss` dismisses.

## 5. Payee, bulk edit, search (B4)

### 5.1 Payee normalization (LED-14)

- **`ledger_payee`** canonical display names; **`ledger_payee_alias`** maps raw memo text to a payee.
- Transaction **memo is never rewritten**; `GET .../payees/resolve-display` returns a display name when an alias exists.
- Alias suggestions from distinct memos not yet mapped.

### 5.2 Bulk edit and undo (LED-15)

- **`ledger_bulk_edit_session`** + **`ledger_bulk_edit_change`** store before-state JSON per transaction.
- Patch supports memo and/or classification (splits + tags); **month lock** enforced via `MonthLockPostingGuard`.
- `POST .../bulk-edits/by-ids` and `.../by-search`; `POST .../{sessionId}/undo` restores snapshots.

### 5.3 Search and saved filters (LED-16, ADR 0016)

- `POST .../transaction-search/query` with `LedgerTransactionSearchSpecDto`.
- **`ledger_saved_search_filter`** CRUD under `.../transaction-search/saved-filters`.

## 6. Webhooks (B5, PLT-05)

### 6.1 Subscriptions

- **`webhook_subscription`**: ledger-scoped target URL, signing secret, optional event filter, enabled flag.
- CRUD under `/api/v1/ledgers/{ledgerId}/platform/webhooks/subscriptions`.

### 6.2 Outbox and delivery

- **`webhook_outbox`**: queued payloads with global unique **`delivery_id`** (idempotent enqueue).
- **`webhook_delivery_log`**: append-only attempt history per outbox row.
- HMAC-SHA256 headers: `X-Janus-Delivery-Id`, `X-Janus-Timestamp`, `X-Janus-Signature`, `X-Janus-Event-Type`.
- `DispatchWebhookOutboxCommand` + Quartz `WebhookOutboxDispatcherJob` with exponential backoff.

## 7. Offline sync (B6, PLT-06, ADR 0015)

### 7.1 Change feed

- **`ledger_sync_cursor`**: per-ledger `next_seq` allocator; rows appended to **`change_log`** on tracked mutations in the same transaction (ADR 0005).
- Tracked entity types (initial): `ledger_transaction`, `ledger_payee`.
- `GET .../platform/sync/cursor` — latest seq.
- `GET .../platform/sync/changes?afterSeq=&limit=` — monotonic tail; `delete` operations are tombstones.

### 7.2 Client push (metadata)

- `POST .../platform/sync/push/transaction-memo` — requires `expectedRowVersion`; on mismatch returns **409** with server snapshot and `latestChangeSeq` unless `forceMergeMetadata` (editor-only, memo-only per ADR 0015).
- All pushes require idempotency header.
## 8. Acceptance

### B1

- ADRs 0014–0015 and this spec merged.
- Every bundled SMS template sample passes harness tests.
- API returns latest pack DTO with patterns and named groups.

### B2

- Dry-run produces match list with proposed actions and persists nothing.
- Invalid `definition_json` rejected at rule create.

### B3

- Recurring refresh creates/updates suggestions without posting transactions.
- Reconciliation report exposes statement vs cleared ledger difference.
- Anomaly scan creates dismissible flags; duplicates respect window days.

### B4

- Payee aliases map memos to canonical names without mutating transaction memos.
- Bulk edit undo restores memo and classification snapshots; locked months reject edits.
- Search spec compiles to SQL; saved filters round-trip JSON.

### B5

- Webhook subscriptions CRUD; secrets not echoed in list DTOs beyond create/update request.
- Duplicate `delivery_id` enqueue returns existing outbox row (no second message).
- Delivery log records each attempt; receiver can key idempotency on `X-Janus-Delivery-Id`.

### B6

- Change feed returns strictly increasing `seq` per ledger; deletes emit tombstones.
- Memo push rejects on `row_version` mismatch with recoverable snapshot (409).
- `forceMergeMetadata` allows memo-only merge for editors when versions differ.
