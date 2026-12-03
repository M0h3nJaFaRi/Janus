# M1 — Simple ledger (B1 slice specification)

> **Status:** In progress (batch B1: M1-T1 + M1-T2).  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M1-simple-ledger.md`](../../prompts/M1-simple-ledger.md).

## 1. Purpose

M1 delivers the first product slice: record daily money movement (income, expense, transfer) across liquid accounts, then extend with categories, import, and reports in later batches.

**Batch B1 (this PR)** covers:

| Task | Feature IDs | Deliverable |
|------|-------------|-------------|
| M1-T1 | Spec + fixtures | This document + [`M1-sample-fixtures.md`](./M1-sample-fixtures.md) |
| M1-T2 | LED-01..03 | Accounts API, transaction facade over journal, EF migration |

## 2. Scope (B1)

### In scope

- **LED-01** Liquid accounts: bank, foreign-currency, wallet, cash (`liquid_kind` on asset accounts).
- **LED-02** Income and expense via posted journal entries (two-line postings).
- **LED-03** Transfers between liquid accounts, including cross-currency with explicit rate (ADR 0003).
- REST API under `/api/v1/ledgers/{ledgerId}/accounts` and `/transactions`.
- Application contracts per [`application-contracts-standards.md`](../../docs/application-contracts-standards.md) (project store).

### Out of scope (later B2+)

Categories/tags/splits (LED-04..06), import (ING-01), reports, export, i18n API, client sync contracts.

## 3. Architecture

1. **Facade pattern:** `ledger_transaction` rows point at immutable `journal_entry` / `journal_line` (LED-08). Handlers never insert journal lines without domain validation.
2. **Account model:** Chart-of-accounts `account.type` remains `asset|income|expense|…`. User liquid accounts are `asset` + non-null `liquid_kind`.
3. **Currency (B1):** Income/expense commands require a single `currency_code` matching both legs' functional currency. Transfers support same-currency or FX with `exchange_rate` (1 source = rate destination).
4. **Dates:** `occurred_on` is civil `DATE` (UTC storage for audit timestamps). Jalali presentation is client/API helper (LED-09); see sample fixtures.
5. **Tenant:** All routes include `ledgerId`; `LedgerTenantMiddleware` scopes EF filters.

## 4. API surface (B1)

| Method | Route | Notes |
|--------|-------|-------|
| GET | `ledgers/{ledgerId}/accounts` | List accounts |
| GET | `ledgers/{ledgerId}/accounts/{accountId}` | `accountId` is numeric (ulong stored) |
| POST | `ledgers/{ledgerId}/accounts` | Requires `Idempotency-Key` |
| GET | `ledgers/{ledgerId}/transactions` | Facade list |
| GET | `ledgers/{ledgerId}/transactions/{transactionId}` | |
| POST | `ledgers/{ledgerId}/transactions/income` | |
| POST | `ledgers/{ledgerId}/transactions/expense` | |
| POST | `ledgers/{ledgerId}/transactions/transfer` | Optional `exchangeRate` |

## 5. Data model delta (B1 migration)

- `account.liquid_kind` — `TINYINT UNSIGNED NULL` (LED-01).
- `ledger_transaction` — facade table linked to `journal_entry.id`.

## 6. Acceptance (B1)

- Posted journal lines for each transaction sum to zero (same currency or functional basis).
- Liquid account CRUD respects ledger membership (editor+ for writes).
- Cross-currency transfer golden case in domain tests (IRR ledger, USD→IRR at 42_000).
- `dotnet build` + unit/architecture tests green; API smoke serves OpenAPI including new routes.

## 7. References

- M0 journal invariants: [`M0-spec.md`](./M0-spec.md) §4.3–§5.
- Multi-currency: ADR 0003.
- EF conventions: [`docs/ef-configuration-conventions.md`](../ef-configuration-conventions.md).