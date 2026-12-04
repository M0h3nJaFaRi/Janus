# M4 — Assets & net worth (specification)

> **Status:** In progress (batch **B1**: M4-T1 + M4-T2).  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M4-assets-networth.md`](../../prompts/M4-assets-networth.md), [ADR 0012](../adr/0012-asset-lot-fifo-accounting.md), [ADR 0013](../adr/0013-asset-valuation-and-as-of.md).

## 1. Purpose

M4 records assets with purchase cost, manual valuations, FIFO portfolios, depreciation, deposit interest, and multi-basis net worth with reproducible As-of reports.

| Batch | Tasks | Feature IDs (primary) | Deliverable |
|-------|-------|----------------------|-------------|
| **B1** (this PR) | M4-T1, M4-T2 | AST-01..03 | ADR 0012–0013; `M4-spec`; asset register + lots + append-only valuations; unrealized P&amp;L foundation |
| **B2** | M4-T3 | AST-04 | Disposals + FIFO allocator + golden vectors |
| **B3** | M4-T4 | AST-05, AST-06 | Depreciation schedules; deposit interest accrual job |
| **B4** | M4-T5 | AST-07, AST-08 | Net worth + multi-basis conversion |
| **B5** | M4-T6 | AST-09 | Gold/coin attributes |
| **B6** | M4-T7 | LED-11 | On/off-budget asset accounts |
| **B7** | M4-T8 | RPT-04..07, RPT-09 | Balance sheet, P&amp;L, net-worth trend, tax, As-of reports |
| **B8** | M4-T9 | — | Golden dataset + spreadsheet parity |

**GitHub milestone:** M5 — Assets & Projects. **Epic:** Part of #8.

## 2. Asset register (B1)

- **`Asset`** aggregate: `name`, `kind`, `asset_account_id`, default `currency_code`, optional `memo`.
- **`asset_lot`**: acquisitions with `quantity`, `unit_cost`, `acquisition_fees`, `acquired_on`, `remaining_quantity` (ADR 0012).
- **`asset_valuation`**: append-only manual values with `effective_on` (ADR 0013).

## 3. P&amp;L foundation (B1)

- **`AssetCostBasisCalculator`**: remaining acquisition cost from open lots.
- **`AssetValuationAsOfSelector`**: market value on a civil date.
- **`AssetProfitLossCalculator`**: unrealized = market − cost basis; realized = 0 until disposals (B2).

## 4. Scope in this PR (B1)

### In scope

- ADR 0012 (lots/FIFO rules), ADR 0013 (valuation/As-of).
- Domain, EF migration `M4_AssetRegisterFoundation`, repository.
- Application + API: create asset with initial lot, add lot, record valuation, list/get with P&amp;L snapshot.

### Out of scope (later batches)

- Disposals/FIFO execution (B2), depreciation, rates, net-worth reports, gold/coin attributes, full OpenAPI sweep.