# ADR 0012: Asset lots and FIFO cost basis

- **Status:** Accepted
- **Date:** 2026-12-04
- **Related:** M4-spec, `prompts/M4-assets-networth.md`, ADR 0001, `PROJECT_RULES.md` §4

## Context

M4 tracks capital assets and investment holdings. Purchase cost must support partial disposals and portfolio accounting (AST-04). Users need consistent realized gain/loss and remaining cost basis across quantity changes.

## Decision

### 1. Lot-based cost basis

- Table **`asset_lot`**: each acquisition creates one lot (`asset_id`, `sequence_number`, `quantity`, `unit_cost`, `acquisition_fees`, `currency_code`, `acquired_on`, `remaining_quantity`).
- **`quantity`** and **`remaining_quantity`** use `DECIMAL(28,8)`; **`unit_cost`** and **`acquisition_fees`** are money in the lot currency (ADR 0001).
- **`acquisition_fees`** (commission, stamp duty, etc.) increase cost basis proportionally: allocated cost for a lot = `quantity * unit_cost + acquisition_fees`. On partial disposal, fees allocate by quantity ratio.
- Lots are **immutable** after create except **`remaining_quantity`** decreases when disposals allocate (AST-04, later batch).

### 2. FIFO allocation on disposal

- Disposals (table **`asset_disposal`** in a later batch) allocate sold quantity against open lots ordered by **`acquired_on`**, then **`sequence_number`** (stable FIFO).
- **Realized gain** per allocation = proceeds attributable to the slice − (allocated unit cost + allocated fees).
- Partial lot consumption reduces **`remaining_quantity`**; lots with zero remaining are closed but retained for audit and As-of replay.

### 3. Asset register root

- Table **`asset`**: ledger-scoped register row (`name`, `kind`, `asset_account_id`, default `currency_code`, optional `memo`).
- **`asset_account_id`**: chart asset account (non-liquid investment/property accounts in B1; LED-11 on/off-budget refinement in M4 B7).
- Initial purchase in B1 creates the asset and the first lot in one aggregate transaction.

### 4. Scope boundary (B1)

- B1 persists lots and cost-basis math foundations; **disposal tables and FIFO allocator** ship in M4 B3 (M4-T3 / AST-04).
- Domain service **`FifoLotAllocator`** is specified here; implementation and golden vectors accompany disposals.

## Consequences

- Portfolio and single-unit assets share the same lot model (quantity `1` for indivisible items).
- As-of reports replay lot remaining quantities and disposal allocations as they existed on the date (ADR 0013).
- Golden FIFO tests land with AST-04; B1 adds lot cost-basis and unrealized P&amp;L unit tests only.