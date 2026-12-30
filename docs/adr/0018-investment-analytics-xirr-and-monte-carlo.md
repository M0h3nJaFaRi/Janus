# ADR 0018: Investment analytics — XIRR solver and seeded Monte Carlo

## Status

Accepted (M7-B1, AST-10..13)

## Context

Track 7A needs money-weighted personal returns, benchmark comparison, allocation drift, portfolio income aggregation, and reproducible retirement simulations. Returns must match reference spreadsheets within stated tolerance; simulations must repeat for the same seed.

## Decision

1. **XIRR (AST-10):** Implement in `Janus.Domain.Models.Core.Services.Assets.XirrCalculator` using a 365-day year fraction (Excel-style), Newton–Raphson with a bisection bracket fallback on \([-0.99, r_{\max}]\). Document non-convergence (`NoSignChange`, `InsufficientFlows`) as explicit result statuses instead of throwing.
2. **Portfolio cash flows:** Derive investor flows from asset lots (outflows), disposals (inflows), and terminal market value from valuations at as-of (ADR 0013 selector). No separate cash-flow ledger table in B1.
3. **Benchmarks:** Compare personal annualized XIRR to caller-supplied annual benchmark rates (USD, gold, inflation); compounded benchmark return uses the same civil period length as the personal return window.
4. **Allocation (AST-11):** Stateless analysis: target weights are supplied on each query; drift and suggested trades use functional market values from asset valuations with FX conversion via existing `ExchangeRateSelection`.
5. **Portfolio income (AST-12):** Deposit interest from posted `asset_deposit_interest_accrual` rows; dividends from income transactions split into caller-selected categories (no dividend entity in B1).
6. **Monte Carlo (AST-13):** Monthly steps with log-normal shocks via Box–Muller on `System.Random` constructed from an explicit `RandomSeed` in `SeededRandomSource`. All assumptions are echoed in the API response.

## Consequences

- Handlers stay thin; calculators remain pure and unit-testable against spreadsheet fixtures.
- Dividend coverage depends on category tagging until a dedicated dividend register exists.
- XIRR on multi-currency portfolios without unified functional cash flows is out of scope for B1 (amounts are per asset currency as recorded on lots/valuations).

## Alternatives considered

- **IRR without dates (Modified Dietz):** Rejected for AST-10; product requires XIRR parity with spreadsheets.
- **Non-deterministic RNG:** Rejected; reproducibility is an acceptance criterion.