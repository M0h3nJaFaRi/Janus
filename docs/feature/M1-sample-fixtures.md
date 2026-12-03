# M1 — Sample data notes (Jalali & multi-currency)

Use these narratives when seeding integration tests or manual API checks. Amounts are illustrative; never use real credentials in repos.

## Fixture A — Tehran household (IRR, Jalali month boundaries)

| Item | Value |
|------|--------|
| Ledger | `base_currency_code = IRR` |
| Business date | `occurred_on = 2025-12-03` (civil) ↔ **1404/09/12** Jalali |
| Liquid account | Bank Melli, `liquid_kind = bank`, `currency = IRR` |
| Income account | Salary, `type = income` |
| Expense account | Groceries, `type = expense` |
| Sample income | `5_000_000` IRR salary credit |
| Sample expense | `1_200_000` IRR groceries |
| Jalali reporting | Group by `1404/09` using presentation helpers (`JalaliCalendarConversion` in domain); stored `occurred_on` stays civil |

**Golden check:** After income + expense, integrity job reports zero violations; sum of IRR journal lines per entry is zero.

## Fixture B — Mixed currency (USD wallet → IRR cash)

| Item | Value |
|------|--------|
| Ledger base | `IRR` |
| From | USD wallet, `liquid_kind = foreign_currency`, `currency = USD` |
| To | Cash home, `liquid_kind = cash`, `currency = IRR` |
| Transfer | `100` USD at rate `42000` (1 USD = 42_000 IRR) |
| Command | `currency_code = USD`, `exchange_rate = 42000` |
| Expected lines | −100 USD / +4_200_000 IRR with functional amounts netting zero in IRR |

Domain test: `SimpleLedgerPostingTests.PostTransfer_cross_currency_uses_functional_balance`.

## Fixture C — Units (rial / toman)

- API and storage use **rial** (IRR) as the ledger base unless the workspace is explicitly USD/EUR.
- Clients may display toman (÷10) via LED-09 helpers; do not persist toman as a separate currency in B1.

## Fixture D — Persian digits (import preview, B2)

Not implemented in B1; document for import pipeline (M1-T4):

- Column `مبلغ` may contain `۱٬۲۳۰٬۰۰۰` → normalize to `1230000` before posting.
- Dates like `۱۴۰۴/۰۹/۱۲` → parse to `occurred_on` civil date.

## Seeding order (manual / test)

1. Create ledger (`IRR`).
2. Create accounts: liquid bank (IRR), income, expense; optional USD liquid for FX demos.
3. POST income / expense / transfer with `Idempotency-Key` headers.
4. GET transactions list; run scheduler integrity check in stage environments.