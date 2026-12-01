# ADR 0001: Money as decimal (never floating point)

- **Status:** Accepted
- **Date:** 2025-12-01
- **Related:** M0-spec §3–§4, `PROJECT_RULES.md` §2.1, §7

## Context

Janus stores personal financial data with multi-currency support. Binary floating point (`float`/`double`) introduces representation error that breaks accounting invariants (balanced entries, reconciliation).

Iranian users work in IRR; display may use toman (1 toman = 10 rials) while storage remains rial-denominated logic per product glossary.

## Decision

1. **Runtime:** Use C# `decimal` for all monetary quantities in Domain and Application. Introduce a `Money` value object pairing `decimal amount` with `CurrencyCode`.
2. **Database:** Store amounts as `DECIMAL(28,8)` with a sibling `currency_code` (`CHAR(3)`) on each monetary row (or derivable from `account` for journal lines).
3. **Rounding:** Apply rounding only at defined boundaries (posting, display, report export) using `currency.decimal_places`. Internal ledger math uses full precision until the boundary.
4. **Display:** Rial/toman conversion is presentation-only (LED-09); never persist toman as a separate stored unit for ledger amounts.
5. **Prohibited:** `float`, `double`, and JSON serializers configured to emit monetary values as floats.

## Consequences

- EF Core maps amounts to `decimal` without surprise on MySQL.
- Property-based balance tests operate on exact rational sums at posting time.
- FX postings must document which amount is authoritative when two currencies appear on one entry (see ADR 0003).
- Slightly wider columns than typical `DECIMAL(19,4)` but safe headroom for FX and aggregation.