# ADR 0003: Multi-currency posting model

- **Status:** Accepted
- **Date:** 2025-12-01
- **Related:** LED-07, M0-spec §4.3, ADR 0001

## Context

Users hold accounts in IRR, USD, and other currencies. Transfers may cross currencies. Double-entry still requires each **posted** `journal_entry` to balance in a defined valuation basis. MySQL cannot enforce cross-line sums (ADR 0006).

## Decision

### Account functional currency

Each `account` has a `currency_code`. Lines posted to that account use amounts in that currency unless using the FX clearing pattern below.

### Same-currency entries

All lines share one currency. **Invariant:** sum of signed `amount` on lines = 0.

### Cross-currency transfer (two cash accounts)

Use a **system FX clearing account** per ledger (asset, functional currency = ledger `base_currency_code`):

1. Line A: source account, `-amount_src` in source currency.
2. Line B: dest account, `+amount_dest` in dest currency.
3. Line C: FX clearing, balancing amount in **base currency** so the entry sums to zero in base.

Store on each FX-affected line:

- `exchange_rate` — rate used (1 base = rate quote, or documented inverse in domain)
- `functional_amount` — amount expressed in ledger base currency

Rate selection: nearest `exchange_rate` row with `effective_at <= posting time` for the pair, ledger override preferred over global.

### Gains/losses

Rounding residual after FX math posts to a dedicated **FX gain/loss** expense/income system account (created with chart seed).

### Draft vs posted

Draft entries may be incomplete; invariants enforced only on `post` transition inside one DB transaction.

## Consequences

- Domain service performs posting validation and FX math; handlers stay thin.
- Reports in base currency can sum `functional_amount`; account statements use line `amount` in account currency.
- LED-03 (M1) builds on this model without ADR change if clearing accounts are seeded at ledger creation.