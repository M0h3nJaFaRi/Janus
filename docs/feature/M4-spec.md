# M4 — Assets & net worth (specification)

> **Status:** Complete through **B8** (M4-T9 golden dataset + spreadsheet parity on `development` via B8 PR).  
> **Authoritative rules:** [`PROJECT_RULES.md`](../../PROJECT_RULES.md), [`00-context.md`](../../00-context.md), [`prompts/M4-assets-networth.md`](../../prompts/M4-assets-networth.md), [ADR 0012](../adr/0012-asset-lot-fifo-accounting.md), [ADR 0013](../adr/0013-asset-valuation-and-as-of.md).

## 1. Purpose

M4 records assets with purchase cost, manual valuations, FIFO portfolios, depreciation, deposit interest, multi-basis net worth, and gold/coin attributes with reproducible As-of reports.

| Batch | Tasks | Feature IDs (primary) | Deliverable |
|-------|-------|----------------------|-------------|
| **B1** | M4-T1, M4-T2 | AST-01..03 | ADR 0012–0013; asset register + lots + append-only valuations; unrealized P&amp;L foundation |
| **B2** | M4-T3 | AST-04 | `asset_disposal`, FIFO allocator, dispose API, golden vectors |
| **B3** | M4-T4 | AST-05, AST-06 | Depreciation schedules; deposit interest accrual job |
| **B4** | M4-T5 | AST-07, AST-08 | Net worth + multi-basis (IRR / USD / gold gram) + inflation |
| **B5** | M4-T6 | AST-09 | Gold/coin weight, karat, ojrat, tax |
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
- Methods: **straight-line** and **declining balance** (`DepreciationScheduleGenerator`).
- API: `PUT /api/v1/ledgers/{ledgerId}/assets/{assetId}/depreciation-schedule` (idempotent).

## 6. Deposit interest (B3, AST-06)

- **`asset_deposit_interest_plan`** + **`asset_deposit_interest_accrual`**; **`DepositInterestAccrualJob`** (idempotent).
- API: `PUT /api/v1/ledgers/{ledgerId}/assets/{assetId}/deposit-interest-plan` (idempotent).

## 7. Net worth (B4, AST-07)

- **Definition:** functional-currency net worth = sum posted **`AccountType.Asset`** balances minus liabilities encoded as **`AccountType.Liability`** signed journal totals through `as_of` (`occurred_on` on posted entries).
- **`NetWorthReadModel`**: groups journal lines by account type; uses `functional_amount ?? signed_amount`.
- **`NetWorthLedgerTotals`**: pure aggregation for API/reporting.
- API: `GET /api/v1/ledgers/{ledgerId}/net-worth?asOf=&inflationBaseOn=`.

## 8. Multi-basis and inflation (B4, AST-08)

- **`exchange_rate`**: persists `ExchangeRate` (ADR 0008); UTC `effective_at` with `ExchangeRateSelection` carry-forward (last rate on or before end of civil `as_of` day).
- **`commodity_quote`**: gold gram price in quote currency (default IRR); civil `effective_on` with **`DatedQuoteSelection`** carry-forward; optional ledger override.
- **`inflation_index_point`**: manual/CPI index by civil date; real functional net worth = nominal × `indexBase / indexAsOf` (`InflationRealValueCalculator`); default base date = earliest index in series unless `inflationBaseOn` is supplied.
- **`MultiBasisNetWorthConverter`**: expresses functional net worth in **IRR**, **USD**, and **gold grams** (via IRR cross-rate + gram price).
- Unit tests: dated carry-forward, FX orientation, ledger gold override, inflation ratio.

## 9. Gold and coin (B5, AST-09)

- **`AssetKind.Gold`** / **`AssetKind.Coin`**; lot **`quantity`** is **grams** for these kinds.
- **`asset_precious_metal_profile`** (1:1): `weight_grams`, `purity_karat` (fine weight = remaining grams × karat/24), `making_charge_amount` (ojrat), `tax_amount`, optional `coin_denomination` (required for coins).
- **`PreciousMetalCostBasisCalculator`**: lot remaining cost + prorated ojrat/tax by remaining weight / profile weight; used in P&amp;L cost basis on API responses.
- API: optional profile on `POST …/assets` for gold/coin; `PUT …/assets/{id}/precious-metal-profile` (idempotent).

## 10. On/off-budget accounts (B6, LED-11)

- **`BudgetParticipation`** on asset **`Account`** rows: `OnBudget` (liquid cash pool) vs `OffBudget` (net worth only).
- Defaults (`AccountBudgetParticipationDefaults`): liquid asset → on-budget; non-liquid asset → off-budget; non-asset → `null`.
- **Cash-flow forecast** opening liquid balance uses only on-budget liquid asset accounts (`ContributesToBudgetCashPool`).
- **Asset create** requires linked account off-budget when `AssetKind` is not `Deposit`.
- API: optional `budgetParticipation` on create; `PUT /api/v1/ledgers/{ledgerId}/accounts/{accountId}/budget-participation`.
- EF migration `M4_AccountBudgetParticipation` + SQL backfill for existing asset rows.

## 11. Asset reports (B7, RPT-04..07, RPT-09)

- **RPT-04** `GET .../reports/balance-sheet?asOf=` — posted functional balances per asset/liability account (`PersonalBalanceSheetComposer`).
- **RPT-05** `GET .../reports/asset-profit-loss?asOf=` — per-asset cost, market, realized/unrealized P&amp;L (`AssetProfitLossReportComposer`).
- **RPT-06** `GET .../reports/net-worth-trend?from=&to=` — civil month-end net worth series (`NetWorthTrendSampler`, capped at 60 points).
- **RPT-07** `GET .../reports/tax-deductible-expenses?from=&to=` — expenses tagged with `transaction_tag.is_tax_deductible`; tag flag via create or `PUT .../tags/{id}/tax-deductible`.
- **RPT-09** `GET .../reports/as-of?asOf=` — time-machine bundle: balance sheet + asset P&amp;L + multi-basis net worth (ADR 0013 as-of filters on journal `occurred_on` and valuation effective dates).

## 12. Golden dataset (B8, M4-T9)

- Fixture **M4-GOLDEN-01**: [`M4-golden-dataset.md`](M4-golden-dataset.md) and `tests/.../Fixtures/m4-networth-golden.json`.
- Harness: `M4NetWorthSpreadsheetParityTests` (balance sheet, multi-basis, inflation, asset P&amp;L, As-of stability vs post–as-of journal and valuation rows).

### Deferred

- RPT-08 Excel/PDF export for M4 report types (balance sheet, net-worth trend, as-of bundle).

### Out of scope

- Live bullion/coin price feeds and jewelry SKU catalog beyond manual valuations.