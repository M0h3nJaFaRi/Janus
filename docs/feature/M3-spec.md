# M3 — Obligations & cash flow (specification)

> **Status:** In progress (batch **B8**: M3-T10 full Obligations API + OpenAPI).  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M3-obligations-cashflow.md`](../../prompts/M3-obligations-cashflow.md), [ADR 0010](../adr/0010-obligation-hierarchy-and-state-machines.md), [ADR 0011](../adr/0011-cash-flow-forecast-assumptions.md).

## 1. Purpose

M3 models payment commitments and projects future liquidity. B1 lays the obligation hierarchy, forecast assumptions (ADR), and **installment plans** with explicit per-line state machines and pay-with-journal atomicity.

| Batch | Tasks | Feature IDs (primary) | Deliverable |
|-------|-------|----------------------|-------------|
| **B1** | M3-T1, M3-T2 | OBL-01, OBL-14 | ADR 0010–0011; `M3-spec`; installment plan domain + API |
| **B2** | M3-T3 | OBL-02, OBL-03 | Issued/received cheques + state machines |
| **B3** | M3-T4 | OBL-04, OBL-05 | Promissory note, bank guarantee |
| **B4** | M3-T5 | OBL-06, OBL-13 | Cheque book + bulk series |
| **B5** | M3-T6 | OBL-07..09 | Bill, subscription, insurance |
| **B6** | M3-T7 | OBL-10, PLT-07 | Reminders + notification outbox |
| **B7** | M3-T8, M3-T9 | OBL-12, OBL-11 | Ra's-giri + forecast engine |
| **B8** (this PR) | M3-T10 | — | Full Obligations API + OpenAPI polish |

**GitHub milestone:** M3 — Obligations. **Epic:** Part of #7.

## 2. Obligation root (B1)

- **`Obligation`** aggregate (`kind = InstallmentPlan` in B1).
- **`direction`**: payable bank loan installments (OBL-01) vs. receivable debts (OBL-14).
- **`obligation_account_id`**: liability or asset account for open balance tracking.
- Child **`ObligationInstallment`** lines with amounts, `due_on`, and status machine (ADR 0010).

## 3. Installment state machine (summary)

`Scheduled → Due → Paid | Overdue | Prepaid` with early payment `Scheduled|Due → Prepaid`. Illegal transitions rejected in domain; full matrix covered in unit tests.

## 4. Scope in this PR (B1)

### In scope

- ADR 0010 (hierarchy + installment machine), ADR 0011 (forecast assumptions).
- Domain: `Obligation`, `ObligationInstallment`, `InstallmentObligationStateMachine`, `InstallmentLedgerPosting`.
- EF: `obligation`, `obligation_installment`; migration `M3_InstallmentObligationFoundation`.
- Application + API:
  - Create/list/get installment plan
  - Mark installment due / overdue (non-posting)
  - Pay installment (atomic journal + transaction + status)

### Out of scope (later batches)

- Full OpenAPI sweep (delivered in B8).

## 6. Cheques (B2)

- **`ObligationKind.IssuedCheque`** (payable, OBL-02): `Draft → Issued → Presented → Cleared | Bounced | Cancelled`.
- **`ObligationKind.ReceivedCheque`** (receivable, OBL-03): `Received → Deposited → Cleared | Bounced`; also `Endorsed` and `Returned` from `Received`.
- Side table **`obligation_cheque`** (1:1); clearance posts journal + ledger transaction atomically (reuses installment settlement legs).
- API bases: `/api/v1/ledgers/{ledgerId}/obligations/issued-cheques` and `.../received-cheques`.

## 7. Promissory notes and bank guarantees (B3)

### Promissory note (OBL-04)

- **`ObligationKind.PromissoryNote`** with payable vs. receivable `direction`.
- Side table **`obligation_promissory_note`** (1:1).
- Payable: `Draft → Issued → Due → Settled | Defaulted | Cancelled`.
- Receivable: `Received → Due → Collected | Defaulted | Returned`.
- **`Settled` / `Collected`** posts journal + ledger transaction atomically (installment settlement legs).
- API base: `/api/v1/ledgers/{ledgerId}/obligations/promissory-notes`.

### Bank guarantee (OBL-05)

- **`ObligationKind.BankGuarantee`** (payable).
- Side table **`obligation_bank_guarantee`** (1:1); lifecycle `Issued → Active → Expired | Released` (non-posting in B3).
- API base: `/api/v1/ledgers/{ledgerId}/obligations/bank-guarantees`.

## 8. Cheque books and bulk series (B4)

### Cheque book (OBL-06)

- Separate aggregate **`ChequeBook`** with child **`ChequeLeaf`** rows (serial, sequence, status).
- Leaf status: `Available → Used | Spoiled`; used leaves link to issued-cheque obligation id.
- Serial range derived from `serial_start` + `leaf_count` (numeric increment with fixed width, or `{prefix}-{n}`).
- API base: `/api/v1/ledgers/{ledgerId}/obligations/cheque-books`.

### Bulk issued-cheque series (OBL-13)

- Command creates `count` **draft** issued cheques with `first_due_on + i × interval_days` and equal amount.
- Optional `cheque_book_id` consumes consecutive available leaves (sets `cheque_number` and book/leaf FKs on `obligation_cheque`).
- API: `POST .../obligations/issued-cheques/bulk-series`.

### Issued-cheque integration (B2)

- `obligation_cheque` adds optional `cheque_book_id`, `cheque_leaf_id`.
- Single issued-cheque create accepts optional book/leaf and reserves the leaf in the same transaction.

## 9. Utility bills, subscriptions, insurance (B5)

### Utility bill (OBL-07)

- **`ObligationKind.UtilityBill`** (payable).
- Side table **`obligation_utility_bill`** with `bill_id`, `payment_id`, provider, `due_on`, `amount`.
- Lifecycle: `Registered → Due → Paid | Overdue | Cancelled` (`Overdue → Paid`).
- **`Paid`** posts journal + ledger transaction atomically (installment settlement legs).
- API base: `/api/v1/ledgers/{ledgerId}/obligations/utility-bills`.

### Subscription (OBL-08)

- **`ObligationKind.Subscription`** (payable).
- Side table **`obligation_subscription`** with `billing_interval_days`, `due_on`, `amount`.
- Lifecycle: `Active → BillingDue → Paid | Overdue | Cancelled` (`Overdue → Paid`).
- **`Paid`** posts journal + ledger transaction atomically.
- API base: `/api/v1/ledgers/{ledgerId}/obligations/subscriptions`.

### Insurance policy (OBL-09)

- **`ObligationKind.InsurancePolicy`** (payable).
- Side table **`obligation_insurance_policy`** with `policy_number`, `coverage_ends_on`, `premium_due_on`, `premium_amount`.
- Lifecycle: `InForce → PremiumDue → Paid | Lapsed | Cancelled`; `InForce → Expired | Cancelled`.
- **`Paid`** (premium) posts journal + ledger transaction atomically.
- API base: `/api/v1/ledgers/{ledgerId}/obligations/insurance-policies`.

## 5. API (B1)

Base route: `/api/v1/ledgers/{ledgerId}/obligations/installment-plans`

| Method | Path | Description |
|--------|------|-------------|
| POST | `/` | Create plan with installment schedule |
| GET | `/` | List plans |
| GET | `/{obligationId}` | Get plan with installments |
| POST | `/{obligationId}/installments/{installmentId}/mark-due` | `Scheduled → Due` |
| POST | `/{obligationId}/installments/{installmentId}/mark-overdue` | `Due → Overdue` |
| POST | `/{obligationId}/installments/{installmentId}/pay` | Post payment; `→ Paid` or `Prepaid` |

Mutating routes require `Idempotency-Key`.

## 10. Multi-stage reminders and notification outbox (B6)

### Reminder schedule (OBL-10)

- **`obligation_reminder_schedule`** (1:1 with obligation) with child **`obligation_reminder_stage`** rows (`days_before_due`, channel, local `TIME` in **Asia/Tehran**).
- **`obligation_reminder_trigger`** materializes each (obligation, due anchor, stage) with `fire_at_utc` and unique `dedup_key`.
- Due anchors come from open installments, cheque/note/bill/subscription/insurance due dates via `ObligationDueAnchorResolver`.
- Scheduler job **`ObligationReminderDispatchJob`**: refresh triggers + enqueue due rows to outbox (distributed lock, deterministic idempotency).

### Notification outbox (PLT-07)

- Table **`notification_outbox`**: `delivery_id`, channel, `template_code`, `payload_json`, status, retry metadata.
- Port **`INotificationChannelSender`** (Infrastructure logging stub until SMS/push ACL adapters).
- Scheduler job **`NotificationOutboxDispatcherJob`**: dispatch with exponential backoff.

### API

| Area | Base route | Notes |
|------|------------|-------|
| Reminders | `/api/v1/ledgers/{ledgerId}/obligations/{obligationId}/reminders` | `PUT` schedule, `GET`, `POST refresh-triggers` |
| Outbox admin | `/api/v1/ledgers/{ledgerId}/platform/notification-outbox` | `GET` list (owner/editor), `POST {id}/requeue` (owner) |

EF migration: `M3_RemindersNotificationOutbox`.

## 11. Ra's-giri and cash-flow forecast (B7)

### Domain (OBL-12, OBL-11)

- **`RasGiriCalculator`**: `sum(amount × days) / sum(amount)` from a reference civil date; test vectors in `Janus.Domain.UnitTests`.
- **`CashFlowForecastEngine`**: projects liquid balance from opening position + movements; daily buckets for 90 days then weekly aggregates (ADR 0011).
- **`ObligationCashFlowProjection`**: certain obligation-sourced movements (installments, cheques, notes, bills, subscriptions, insurance premiums).

### Read model

- **`ICashFlowForecastReadModel`**: opening liquid balance (posted journal lines on `liquid_kind` asset accounts), pending recurring occurrences, optional budget overlay outflows.

### API

| Area | Base route | Notes |
|------|------------|-------|
| Forecast | `/api/v1/ledgers/{ledgerId}/cash-flow/forecast` | `GET`; query `asOfOn`, `horizonDays` (default 365), `includeBudgetOverlay` |
| Ra's-giri | `/api/v1/ledgers/{ledgerId}/obligations/ras-giri` | `GET` all open cheques; `POST …/selected` with obligation ids |

### Tests

- Domain: `RasGiriCalculatorTests`, `CashFlowForecastEngineGoldenTests` (mixed obligations, recurring income, multi-currency via functional delegate).

No new EF tables in B7 (read-side SQL over existing obligation, journal, recurring, and budget tables).

## 12. API and OpenAPI completeness (B8)

### Contracts

- Typed `*Api` enums in `Janus.Application.Contracts.Obligations` for direction and obligation lifecycle statuses (installments, cheques, notes, guarantees, books, bills, subscriptions, insurance).
- Request bodies for ra's-giri selection and reminder schedules live in Application.Contracts (not controller-nested types).

### HTTP

- All M3 obligation controllers tagged **`Obligations`** (cash-flow forecast tagged **`Cash flow`**).
- Mutating routes continue to require `Idempotency-Key` (documented in OpenAPI via operation filter).

### OpenAPI

- Operation filters document `Idempotency-Key` on POST/PUT/PATCH/DELETE and standard RFC 7807 problem responses (400, 401, 403, 404, 409, 422, 500).
- Integration smoke test parses `swagger/v1/swagger.json` and asserts obligation route prefixes, enum schemas, and idempotency header metadata.

### Route index (v1)

| Area | Base route |
|------|------------|
| Installment plans | `/api/v1/ledgers/{ledgerId}/obligations/installment-plans` |
| Issued cheques | `.../obligations/issued-cheques` (+ `/bulk-series`) |
| Received cheques | `.../obligations/received-cheques` |
| Promissory notes | `.../obligations/promissory-notes` |
| Bank guarantees | `.../obligations/bank-guarantees` |
| Cheque books | `.../obligations/cheque-books` |
| Utility bills | `.../obligations/utility-bills` |
| Subscriptions | `.../obligations/subscriptions` |
| Insurance | `.../obligations/insurance-policies` |
| Reminders | `.../obligations/{obligationId}/reminders` |
| Ra's-giri | `.../obligations/ras-giri` |
| Forecast | `/api/v1/ledgers/{ledgerId}/cash-flow/forecast` |
| Notification outbox | `.../platform/notification-outbox` |