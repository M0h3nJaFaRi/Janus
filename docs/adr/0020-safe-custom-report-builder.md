# ADR 0020: Safe custom report builder (RPT-12)

## Status

Accepted (M7-B2, RPT-12)

## Context

Users need ad-hoc aggregation over ledger transactions without submitting raw SQL. The builder must resist injection, oversize specs, and cross-ledger reads, with documented row limits and query timeouts.

## Decision

1. **Specification:** Clients send a `CustomReportQuerySpec` DTO (dimensions, measures, filters, sort, row limit). Never accept SQL strings.
2. **Allow-list:** `CustomReportCatalog` in Application defines dimension and measure identifiers, filter fields, max counts, and default/max row limits (500 / 5_000).
3. **Compilation:** `CustomReportCompiler` validates the spec (unknown ids, duplicate dimensions, oversize filter lists, date windows) and returns a `CompiledCustomReport` or validation errors.
4. **Execution:** `ICustomReportReadModel` in Infrastructure runs **parameterized EF LINQ** with switches only on compiled enum ids — no dynamic SQL concatenation. `ledger_id` is always applied first.
5. **Timeouts:** Handler links a cancellation token (30s default for custom reports) in addition to the database command timeout.
6. **Metadata API:** `GET .../custom-reports/catalog` exposes allow-lists for UI builders.

## Consequences

- New dimensions/measures require code changes and tests (intentional security boundary).
- Complex joins (multi-tag cardinality) are limited to catalogued dimensions in B2.

## Alternatives considered

- **Raw SQL template compiler:** Rejected — higher injection risk and harder to audit.
- **Full OLAP engine:** Out of scope for personal finance scale in M7.

## Performance targets (B2)

- Typical ledger (&lt;50k transactions), 1–2 dimensions, 500 row cap: p95 &lt; 3s on reference Testcontainers MySQL (documented in abuse tests).