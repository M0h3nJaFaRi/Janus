# Prompt M4 — Assets and Net Worth

> Product: **Janus** (working name). Root namespace and solution name: `Janus`.

**Role:** You are a senior .NET backend engineer with experience in financial calculations.

**Before you start:** Read `00-context.md` and `PROJECT_RULES.md`. M0–M3 must be complete.

## Objective
Let users record assets with their purchase cost and compute profit/loss, net worth in multiple bases, and reproducible point-in-time (As-of) reports.

## In scope
AST-01 assets with purchase price, AST-02 manual current value, AST-03 realized/unrealized P&L, AST-04 portfolio with FIFO, AST-05 depreciation, AST-06 automatic deposit interest, AST-07 net worth, AST-08 multi-basis net worth (IRR rial, USD, gram of gold) with inflation adjustment, AST-09 gold and coins (weight, purity/karat, making charge, tax), LED-11 on/off-budget accounts, RPT-04 balance sheet, RPT-05 asset P&L, RPT-06 net-worth trend, RPT-07 tax report with deductible tags, RPT-09 As-of report.

## Out of scope
XIRR/benchmarks, allocation, retirement (M7), live price feeds, file storage.

## Technical requirements
1. Lot-based model: `asset`, `asset_lot(qty, unit_cost, currency, acquired_on, fees)`, `disposal` allocations by FIFO; fees affect cost basis; document the rule in an ADR.
2. `valuation` is **append-only** with effective dates (manual entries now; the schema must allow external sources later).
3. Historical rate and price tables (currency, gold, coin) with a documented fallback (carry forward the last known rate).
4. Inflation index table (manual/CPI) and real-vs-nominal net worth.
5. Depreciation: straight-line and declining-balance schedules generated deterministically.
6. Deposit interest accrual posts journal entries on schedule, idempotently.
7. **As-of guarantee:** any balance, valuation or report for a past date must be reproducible exactly; add tests that run the same report before and after later data changes.
8. Net worth = assets minus liabilities (installments, unpaid cheques, credit cards), consistently with the ledger.

## Where the code goes (Janus solution)
- **Janus.Domain/Assets:** Asset, AssetLot, Disposal, Valuation, depreciation schedules, InflationIndex, gold/coin attributes, and the FIFO and valuation domain services.
- **Janus.Application/Assets and Reporting:** handlers; net-worth, balance-sheet, P&L and As-of report queries.
- **Janus.Infrastructure.Persistence.EF:** append-only valuation tables, effective-date queries, read-side SQL.
- **Janus.Infrastructure.Acl:** only a rate/price-source port with a manual implementation now (live feeds are deferred).
- **Janus.Scheduler/Jobs:** deposit-interest accrual job (idempotent).
- **Janus.Api and Contracts:** asset, valuation, net-worth and report endpoints.
- **Tests:** FIFO vectors in Domain.UnitTests; As-of stability and multi-basis golden datasets in integration tests.

## Deliverables
Schema, services, endpoints, report queries, ADRs (lot accounting, valuation/as-of model, fallback rules), golden datasets.

## Acceptance criteria
- FIFO realized-gain test vectors pass, including partial disposals and fees.
- As-of reports are stable under later edits/backdated entries as designed.
- Net worth matches independent spreadsheet calculations on the golden dataset.
- Multi-basis conversion respects historical rates and fallback rules.

**Always:** follow `PROJECT_RULES.md`. The stage is not done until the architecture/dependency tests pass.
