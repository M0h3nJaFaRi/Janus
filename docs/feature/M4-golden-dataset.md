# M4 — Golden dataset (spreadsheet parity)

Reference id **M4-GOLDEN-01** locks net worth, multi-basis conversion, inflation-adjusted real net worth, and asset P&amp;L to an independent spreadsheet model.

## Machine-readable fixture

| File | Role |
|------|------|
| [`tests/UnitTests/Janus.Application.UnitTests/Reporting/Fixtures/m4-networth-golden.json`](../../tests/UnitTests/Janus.Application.UnitTests/Reporting/Fixtures/m4-networth-golden.json) | Expected totals, market rows, asset rows, and posted-balance timeline |
| [`M4NetWorthSpreadsheetParityTests.cs`](../../tests/UnitTests/Janus.Application.UnitTests/Reporting/M4NetWorthSpreadsheetParityTests.cs) | Parity + As-of stability harness |

FIFO realized-gain vectors remain in `FifoLotAllocatorTests` (M4 B2).

## Narrative (spreadsheet tab *NetWorth*)

- **Ledger:** IRR functional currency  
- **As-of:** `2025-06-30` (civil)  
- **Inflation base:** `2025-01-01` (index 100 → 110 at as-of)

### Balance sheet (posted functional balances)

| Account | Type | Balance (IRR) |
|---------|------|---------------|
| Bank Melli | Asset | 120,000,000 |
| Brokerage | Asset | 80,000,000 |
| Home | Asset | 200,000,000 |
| Mortgage | Liability | −150,000,000 |
| Personal loan | Liability | −30,000,000 |

**Totals:** assets 400,000,000; liabilities −180,000,000; **net worth 220,000,000 IRR**.

### Multi-basis (AST-08)

| Input | Value |
|-------|--------|
| USD/IRR | 1 USD = 50,000 IRR (effective 2025-01-15, carry-forward) |
| Gold gram | 5,000,000 IRR/g (effective 2025-01-01, carry-forward) |

| Basis | Net worth |
|-------|-----------|
| IRR | 220,000,000 |
| USD | 4,400 |
| Gold (g) | 44 |

### Inflation (real net worth)

`real = nominal × indexBase / indexAsOf` → `220,000,000 × 100 / 110 = 200,000,000 IRR`.

### Asset P&amp;L at as-of

| Asset | Cost | Market | Unrealized |
|-------|------|--------|------------|
| Equity ETF | 1,050 | 1,200 | +150 |
| Tehran flat | 1,000,000 | 950,000 | −50,000 |

Later manual valuations (Aug/Sep) exist in the fixture only to prove **As-of stability** at `2025-06-30` (ADR 0013).

### Posted activity after as-of

A **+50,000,000 IRR** bank credit on `2025-07-15` must not change net worth when the report is re-run at `2025-06-30`.