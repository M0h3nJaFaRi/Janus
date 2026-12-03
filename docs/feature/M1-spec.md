# M1 — Simple ledger (B1 slice specification)

> **Status:** In progress (batch B2: M1-T3 + M1-T4; B1 merged).  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M1-simple-ledger.md`](../../prompts/M1-simple-ledger.md).

## 1. Purpose

M1 delivers the first product slice: record daily money movement (income, expense, transfer) across liquid accounts, then extend with categories, import, and reports in later batches.

| Batch | Tasks | Feature IDs | Deliverable |
|-------|-------|-------------|-------------|
| **B1** (done) | M1-T1, M1-T2 | LED-01..03 | Accounts/transactions API |
| **B2** (this PR) | M1-T3, M1-T4 | LED-04..06, ING-01 | Categories, tags, splits, CSV/Xlsx import |

## 2. Scope (B2)

### In scope

- **LED-01** Liquid accounts: bank, foreign-currency, wallet, cash (`liquid_kind` on asset accounts).
- **LED-02** Income and expense via posted journal entries (two-line postings).
- **LED-03** Transfers between liquid accounts, including cross-currency with explicit rate (ADR 0003).
- REST API under `/api/v1/ledgers/{ledgerId}/accounts` and `/transactions`.
- Application contracts per [`application-contracts-standards.md`](../../docs/application-contracts-standards.md) (project store).

### In scope (B2)

- **LED-04** Hierarchical transaction categories (`transaction_category`).
- **LED-05** Tags and transaction–tag links.
- **LED-06** Category splits on `ledger_transaction` (amounts must sum to transaction total).
- **ING-01** CSV/Xlsx import: dry-run preview, commit with row-hash idempotency, Persian digits / Jalali dates / toman multiplier.

### Out of scope (later B3+)

Reports, export, i18n API, client sync contracts; import profiles persisted separately from inline form mapping (schema ready via `import_profile`).

## 3. Architecture

1. **Facade pattern:** `ledger_transaction` rows point at immutable `journal_entry` / `journal_line` (LED-08). Handlers never insert journal lines without domain validation.
2. **Account model:** Chart-of-accounts `account.type` remains `asset|income|expense|…`. User liquid accounts are `asset` + non-null `liquid_kind`.
3. **Currency (B1):** Income/expense commands require a single `currency_code` matching both legs' functional currency. Transfers support same-currency or FX with `exchange_rate` (1 source = rate destination).
4. **Dates:** `occurred_on` is civil `DATE` (UTC storage for audit timestamps). Jalali presentation is client/API helper (LED-09); see sample fixtures.
5. **Tenant:** All routes include `ledgerId`; `LedgerTenantMiddleware` scopes EF filters.

## 4. API surface (B1 + B2)

| Method | Route | Notes |
|--------|-------|-------|
| GET/POST | `ledgers/{ledgerId}/accounts` | B1 |
| GET/POST | `ledgers/{ledgerId}/transactions/...` | B1 income/expense/transfer |
| GET/POST/PUT | `ledgers/{ledgerId}/categories` | B2 LED-04 |
| GET/POST | `ledgers/{ledgerId}/tags` | B2 LED-05 |
| GET/PUT | `ledgers/{ledgerId}/transactions/{id}/classification` | B2 LED-05/06 |
| POST | `ledgers/{ledgerId}/imports/preview` | B2 ING-01 multipart |
| POST | `ledgers/{ledgerId}/imports/commit` | B2 ING-01 multipart |

## 5. Data model delta (B2 migration)

- B1: `account.liquid_kind`, `ledger_transaction`.
- B2: `transaction_category`, `transaction_tag`, `ledger_transaction_category_split`, `ledger_transaction_tag_link`, `import_profile`, `import_row_fingerprint`.

## 6. Acceptance (B2)

- Category reparenting rejects cycles.
- Split lines sum to transaction amount.
- Re-importing identical rows skips duplicates (`import_row_fingerprint`).
- Import preview flags invalid Jalali/Persian amount rows.

- Posted journal lines for each transaction sum to zero (same currency or functional basis).
- Liquid account CRUD respects ledger membership (editor+ for writes).
- Cross-currency transfer golden case in domain tests (IRR ledger, USD→IRR at 42_000).
- `dotnet build` + unit/architecture tests green; API smoke serves OpenAPI including new routes.

## 7. References

- M0 journal invariants: [`M0-spec.md`](./M0-spec.md) §4.3–§5.
- Multi-currency: ADR 0003.
- EF conventions: [`docs/ef-configuration-conventions.md`](../ef-configuration-conventions.md).