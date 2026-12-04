# M4 — Assets & net worth (specification)

> **Status:** In progress (batch **B3**: M4-T4 delivered; B1–B2 merged).  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M4-assets-networth.md`](../../prompts/M4-assets-networth.md), [ADR 0012](../adr/0012-asset-lot-fifo-accounting.md), [ADR 0013](../adr/0013-asset-valuation-and-as-of.md).

## 1. Purpose

M4 records assets with purchase cost, manual valuations, FIFO portfolios, depreciation, deposit interest, and multi-basis net worth with reproducible As-of reports.

| Batch | Tasks | Feature IDs (primary) | Deliverable |
|-------|-------|----------------------|-------------|
| **B1** | M4-T1, M4-T2 | AST-01..03 | ADR 0012–0013; asset register + lots + append-only valuations; unrealized P&amp;L foundation |
| **B2** | M4-T3 | AST-04 | `asset_disposal`, FIFO allocator, dispose API, golden vectors |
| **B3** (this PR) | M4-T4 | AST-05, AST-06 | Depreciation schedules; deposit interest accrual job |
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

## 3. FIFO disposals (B2)

- **`asset_disposal`**: `disposed_on`, `quantity`, `gross_proceeds`, `disposal_fees`, `total_realized_gain_loss`.
- **`asset_disposal_lot_allocation`**: FIFO slice per lot (`allocated_cost_basis`, `allocated_proceeds`, `realized_gain_loss`).
- **`FifoLotAllocator`**: orders open lots by `acquired_on`, `sequence_number`; fees in cost basis per ADR 0012; net proceeds = gross − disposal fees.
- API: `POST /api/v1/ledgers/{ledgerId}/assets/{assetId}/disposals` (idempotent).

## 4. P&amp;L (B1–B2)

- **`AssetCostBasisCalculator`**: remaining acquisition cost from open lots.
- **`AssetValuationAsOfSelector`**: market value on a civil date.
- **`AssetProfitLossCalculator`**: unrealized = market − cost basis when valuation exists; realized = sum of disposal gains (B2).

## 5. Depreciation (B3, AST-05)

- **`asset_depreciation_schedule`** + **`asset_depreciation_period`**: one schedule per non-deposit asset; periods end on calendar month-ends from `start_on`.
- Methods: **straight-line** (equal monthly charge; last period absorbs rounding to `salvage_value`) and **declining balance** (`multiplier / life_months` per period, floored at salvage).
- **`DepreciationScheduleGenerator`**: pure, deterministic regeneration of period rows.
- API: `PUT /api/v1/ledgers/{ledgerId}/assets/{assetId}/depreciation-schedule` (idempotent) replaces the schedule.

## 6. Deposit interest (B3, AST-06)

- **`asset_deposit_interest_plan`**: nominal annual rate, accrual day (1–28), income account, `accrues_from`, active flag (deposit assets only).
- **`asset_deposit_interest_accrual`**: deterministic id (`asset_id` + `period_end_on`); ACT/365 interest from remaining lot cost basis.
- **`DepositInterestAccrualJob`**: daily UTC scheduler with Redis lock; posts income journal entries idempotently.
- API: `PUT /api/v1/ledgers/{ledgerId}/assets/{assetId}/deposit-interest-plan` (idempotent).

## 7. Scope in this PR (B3)

### In scope

- Domain services and schedule/accrual entities above.
- EF migration `M4_AssetDepreciationDepositInterest`.
- Application commands + asset API endpoints; scheduler job registration.
- Golden unit tests for depreciation math, interest math, and accrual id keys.

### Out of scope (later batches)

- Depreciation journal posting, rate tables, net-worth reports, gold/coin attributes, full OpenAPI sweep.