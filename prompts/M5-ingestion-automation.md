# Prompt M5 — Ingestion and Automation

> Product: **Janus** (working name). Root namespace and solution name: `Janus`.

**Role:** You are a senior .NET backend engineer.

**Before you start:** Read `00-context.md` and `PROJECT_RULES.md`. M0–M4 must be complete. Remember the hybrid model: SMS parsing runs on the client; the server delivers templates and validates results.

## Objective
Reduce manual data entry and add trustworthy automation: SMS-based capture, rules, recurring detection, reconciliation, anomaly flags, bulk edit with undo, saved search, webhooks and offline sync.

## In scope
ING-02 SMS template library, ING-03 general rules engine, ING-04 recurring-transaction detection, ING-05 bank reconciliation, ING-06 anomaly/duplicate detection, LED-14 payee normalization, LED-15 bulk edit and undo, LED-16 advanced search and saved filters, PLT-05 API and webhooks, PLT-06 offline sync.

## Out of scope
OCR, file storage, natural-language queries.

## Technical requirements
1. **SMS templates:** versioned template packs served by the API (pattern DSL or regex with named groups, per bank, sample messages as tests). Clients parse locally and submit structured drafts with an idempotency key; the server validates, deduplicates and stores. Provide a template test harness.
2. **Rules engine:** JSON rule definitions (conditions -> actions: set category, add tag, split, assign budget/project, emit webhook), ordering and stop-processing flags, **dry-run mode**, execution log, and safe re-application to historical data.
3. Payee normalization: alias mapping with suggestions; never rewrite originals destructively.
4. Recurring detection produces **suggestions**, never auto-applies; tolerance rules for amount and cadence are configurable.
5. Reconciliation: statement balance vs. ledger, mark transactions as cleared, report differences.
6. Anomalies: robust statistics per category (e.g., median/MAD) plus duplicate window detection; flags can be dismissed.
7. Bulk edit and undo: command log with compensating operations; respects month lock.
8. Search: query specification compiled to SQL; decide in an ADR between MySQL FULLTEXT and an external engine (consider Persian text behavior).
9. Webhooks: HMAC-signed, outbox pattern, exponential backoff, delivery log.
10. Sync: change-feed API based on `change_log`, tombstones for deletes, documented conflict policy (per-field last-writer-wins or reject on `row_version` mismatch).

## Where the code goes (Janus solution)
- **Janus.Domain/Ingestion and Ledger:** Rule model, payee alias, reconciliation session, anomaly flag, command-log entries for undo.
- **Janus.Application/Ingestion:** rules engine orchestration (dry-run), template-pack delivery, recurring-detection suggestions, reconciliation, bulk edit and undo, saved-search compilation.
- **Janus.Infrastructure.Acl:** webhook sender (HMAC, retries) behind a port.
- **Janus.Infrastructure.Persistence.EF:** change_log feed, tombstones, search queries.
- **Janus.Scheduler/Jobs:** rule re-application batches, anomaly scans, webhook delivery (outbox).
- **Janus.Api and Contracts:** template, rules, reconciliation, search, webhook and sync endpoints.
- **Tests:** SMS template sample tests, rule dry-run and idempotency tests, sync round-trip tests, undo property tests.

## Deliverables
Schema, services, endpoints, template harness, ADRs (rules model, sync conflict policy, search engine), integration and fault-injection tests.

## Acceptance criteria
- Every bundled SMS template passes its sample-message tests.
- Rules in dry-run produce no writes; real runs are idempotent.
- Undo restores the exact previous state (property tests).
- Sync round-trip tests with concurrent edits meet the documented policy and lose no data.
- Webhook retries never duplicate side effects on the receiver when keyed by delivery ID.

**Always:** follow `PROJECT_RULES.md`. The stage is not done until the architecture/dependency tests pass.
