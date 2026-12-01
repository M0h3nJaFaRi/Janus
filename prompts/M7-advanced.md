# Prompt M7 — Advanced Analytics, Flexibility and Postponed Items

> Product: **Janus** (working name). Root namespace and solution name: `Janus`.

**Role:** You are a senior .NET backend engineer. This stage is split into independent tracks; deliver one track per iteration.

**Before you start:** Read `00-context.md` and `PROJECT_RULES.md`. M0–M6 must be complete.

## Track 7A — Investment analytics
**Scope:** AST-10 personal rate of return (XIRR) with benchmarks (USD, gold, inflation), AST-11 target allocation and rebalancing suggestions, AST-12 portfolio income (dividends, deposit interest), AST-13 retirement/financial-independence simulation.
**Requirements:** XIRR with a robust solver (Newton with bracketing fallback) and documented edge cases (sign changes, no solution); allocation drift and suggested trades; Monte Carlo with a **seeded** RNG so results are reproducible; all assumptions returned in the response.
**Acceptance:** results match reference spreadsheets within a stated tolerance; simulations are reproducible for the same seed.

## Track 7B — Flexibility
**Scope:** LED-13 custom fields, RPT-12 custom report builder, PLT-08 contextual financial education content API.
**Requirements:** custom fields with typed values (choose between typed EAV and JSON columns with generated indexes via an ADR); the report builder accepts a **safe query specification** (never raw SQL), with allow-listed dimensions/measures, row limits and timeouts; per-ledger isolation.
**Acceptance:** injection and abuse tests (oversized specs, forbidden fields); performance targets documented.

## Track 7C — Postponed items (design only unless a storage decision is made)
**Scope:** PLT-09 optional per-ledger E2EE, ING-07 receipt OCR, DOC-01 documents vault, invoice/receipt attachments.
**Requirements:** produce a design document, not code, covering: a storage abstraction and cost model; E2EE key management (device keys, recovery, shared-ledger key distribution); a matrix of which server-side features break under E2EE and the fallback for each; OCR pipeline options and privacy impact.
**Acceptance:** the design is reviewed and approved before any implementation prompt is written.

## Where the code goes (Janus solution)
- **7A Analytics:** pure calculators (XIRR, allocation drift, Monte Carlo with a seeded RNG) in Janus.Domain/Assets; query handlers in Janus.Application; endpoints in Janus.Api.
- **7B Flexibility:** custom-field model in Janus.Domain/Ledger; report-builder specification and safe SQL compilation in Janus.Application with execution in Janus.Infrastructure.Persistence.EF; content API in Janus.Api.
- **7C Postponed items:** design documents only; a storage abstraction would be a port in Janus.Application with an adapter in Janus.Infrastructure.Acl once approved.
- **Tests:** reference-spreadsheet comparisons, seed reproducibility, abuse/injection tests for the report builder.

## Common rules
Write ADRs for each irreversible choice, include tests, update OpenAPI and docs, and keep the double-entry invariant intact.

**Always:** follow `PROJECT_RULES.md`. The stage is not done until the architecture/dependency tests pass.
