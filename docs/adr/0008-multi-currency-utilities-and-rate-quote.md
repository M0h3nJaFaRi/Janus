# ADR 0008: Multi-currency utilities and rate quoting (LED-07 / LED-09)

- **Status:** Accepted
- **Date:** 2025-12-02
- **Related:** ADR 0001, ADR 0003, LED-07, LED-09, M0-spec §4.2–§4.3

## Context

ADR 0003 defines cross-currency posting invariants but does not locate implementation types or rate lookup rules. M0 slice S3 adds domain aggregates and pure helpers without persistence or API hosts.

## Decision

1. **Aggregates:** `Currency` (platform, ISO code as id) and `ExchangeRate` (optional `ledger_id`, append-first history) live under `Janus.Domain.Models.Core.Aggregate`.
2. **Rate semantics:** Stored `rate` means **1 `base_currency_code` = `rate` `quote_currency_code`**. All conversions use `CrossCurrencyConversion` helpers (multiply quote→base divide, or inverse).
3. **Posting lookup:** `ExchangeRateSelection.SelectForPosting` chooses the latest row with `effective_at <= postingTime`, preferring ledger-scoped rows over global rows for the same pair (direct pair first, then inverse pair).
4. **Functional amounts:** Journal lines store `functional_amount` in ledger `base_currency_code`. Same-currency lines use signed amount; FX lines use `CrossCurrencyConversion.ToFunctionalAmount`.
5. **LED-09 helpers:** `IranianMoneyUnits` (rial↔toman math) and `JalaliCalendarConversion` (civil date only) live in **Domain** as pure static services. Persian digit formatting and UI strings remain in `Common.Framework` presentation extensions.
6. **Rounding:** `MoneyRounding.RoundAtBoundary` applies at posting boundaries using `currency.decimal_places` (banker's rounding).

## Consequences

- Application handlers compose selection + conversion; domain stays free of I/O.
- API slice S5 exposes `/platform/jalali/convert` and `/platform/money/display` using these helpers.
- ACL rate imports create `ExchangeRate` rows with `ExchangeRateSource.Api`.