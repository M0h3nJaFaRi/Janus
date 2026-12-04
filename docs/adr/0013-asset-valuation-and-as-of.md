# ADR 0013: Append-only valuation and As-of reporting

- **Status:** Accepted
- **Date:** 2026-12-04
- **Related:** M4-spec, `prompts/M4-assets-networth.md`, ADR 0012, `PROJECT_RULES.md` §4

## Context

AST-02 requires manual current values now; AST-07..09 and RPT-09 need reproducible point-in-time net worth and P&amp;L. Editing or deleting past valuations would break historical reports when users add backdated data later.

## Decision

### 1. Append-only valuations

- Table **`asset_valuation`**: one row per observation (`asset_id`, `effective_on` DATE, `market_value`, `currency_code`, `source`, optional `memo`).
- **No updates or soft deletes** on valuation rows in application flows; corrections add a newer row with a later or same **`effective_on`** per product rules below.
- **`source`**: `Manual` in B1; schema reserves `ExternalFeed` and `Derived` for ACL price sources (deferred).

### 2. Effective-date selection (As-of)

- For civil date **`as_of`**, the active valuation is the row with maximum **`effective_on`** where **`effective_on` <= `as_of`**, breaking ties by maximum **`created_at`** (UTC).
- Domain type **`AssetValuationAsOfSelector`** is the single authority for this rule in memory; read-side SQL mirrors it for reports.

### 3. Unrealized P&amp;L (B1 foundation)

- **Cost basis** at `as_of`: sum over lots still open on that date of allocated acquisition cost (remaining quantity only).
- **Market value** at `as_of`: from valuation selector above; if none exists, unrealized P&amp;L is undefined (API returns null markers, not zero).
- **Realized P&amp;L** accumulates from disposal allocations (zero until AST-04).

### 4. As-of guarantee (M4 acceptance)

- Reports and queries that accept **`asOf`** must not read “current” valuation or lot remainders when an As-of date is supplied.
- Integration golden tests (M4-T9) prove stability: run report at `T1`, mutate post-`T1` data, re-run at `T1` → identical outputs.

### 5. Historical rates and commodities (M4 B4)

- **`exchange_rate`**: UTC `effective_at`; lookup via `ExchangeRateSelection` at end of civil `as_of` (see `AsOfCivilDate`).
- **`commodity_quote`** / **`inflation_index_point`**: civil `effective_on`; lookup via `DatedQuoteSelection` (max `effective_on` where `effective_on <= as_of`, tie-break `created_at`).
- Optional `ledger_id` on quotes: ledger row preferred over global row for the same kind/date rule.

## Consequences

- Valuation history grows monotonically; storage and indexing by `(ledger_id, asset_id, effective_on)` support As-of lookups.
- Manual duplicate dates are allowed; tie-break on `created_at` keeps behavior deterministic.
- Later batches add disposal, depreciation, and rate tables without changing the As-of selection rule.