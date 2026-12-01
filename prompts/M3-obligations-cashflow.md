# Prompt M3 — Obligations and Cash Flow (Core Differentiator)

> Product: **Janus** (working name). Root namespace and solution name: `Janus`.

**Role:** You are a senior .NET backend engineer with strong domain-modeling skills.

**Before you start:** Read `00-context.md` and `PROJECT_RULES.md` (especially the glossary: cheque, promissory note, bank guarantee, ra's-giri). M0–M2 must be complete.

## Objective
Model every payment obligation and produce a trustworthy **future cash-flow forecast**. This is the product's key differentiator; prioritize correctness over breadth.

## In scope
OBL-01 bank installments, OBL-02 issued cheques, OBL-03 received cheques, OBL-04 promissory notes, OBL-05 bank guarantees, OBL-06 cheque books, OBL-07 utility bills with bill/payment ID, OBL-08 subscriptions, OBL-09 insurance, OBL-10 multi-stage reminders, OBL-11 cash-flow forecast, OBL-12 ra's-giri, OBL-13 bulk cheque series, OBL-14 receivable installments/debts, PLT-07 notification infrastructure (server side).

## Out of scope
Late-penalty calculation, live prices, client UI, file attachments.

## Technical requirements
1. A base `Obligation` concept with typed specializations. Each type has an explicit **state machine**; illegal transitions are rejected.
   - Issued cheque: draft -> issued -> presented -> cleared | bounced | cancelled.
   - Received cheque: received -> deposited -> cleared | bounced | endorsed | returned.
   - Installment plan: scheduled -> due -> paid | overdue | prepaid.
   - Guarantee: issued -> active -> expired | released.
2. State changes that move money (e.g., "cleared") create journal entries atomically with the transition.
3. Cheque book: serial range, per-leaf status, bulk series generation with fixed interval.
4. Ra's-giri: `sum(amount_i * days_i) / sum(amount_i)` relative to a reference date; supply test vectors.
5. Forecast engine: combines account balances, scheduled obligations, recurring items and (optionally) budgets; returns daily/weekly projected balances, lowest-balance date, shortfall windows, and labels items as certain vs. probable.
6. Reminders: multiple offsets per obligation, scheduled server-side, idempotent and deduplicated, time zone Asia/Tehran (verify tzdata). Notification providers behind an abstraction (push, SMS) with the outbox pattern and retries.
7. Receivable vs. payable direction is a first-class attribute.

## Where the code goes (Janus solution)
- **Janus.Domain/Obligations:** Obligation hierarchy with state machines, ChequeBook/ChequeLeaf, ra's-giri and the forecast calculation as pure domain services.
- **Janus.Application/Obligations and Platform:** handlers; forecast query handler that loads data through ports and calls the pure forecast; reminder scheduling; notification ports.
- **Janus.Infrastructure.Acl:** SMS and push provider adapters behind Application ports.
- **Janus.Infrastructure.Persistence.EF:** configurations, migrations, outbox table, read-side queries for forecast inputs.
- **Janus.Scheduler/Jobs:** due-reminder dispatch and outbox dispatcher (idempotent, retried with backoff, distributed lock).
- **Janus.Api and Contracts:** obligation, cheque book, bill, subscription, insurance, forecast and reminder endpoints.
- **Tests:** state-machine and ra's-giri tests in Domain.UnitTests; forecast golden scenarios; atomicity fault-injection and reminder tests in integration projects.

## Deliverables
Schema, domain models with state machines and tests, forecast service, reminder scheduler, endpoints, OpenAPI, ADR for obligation modeling and forecast assumptions, golden forecast scenarios.

## Acceptance criteria
- 100% of allowed/forbidden transitions covered by tests.
- Ledger postings and state changes are atomic (fault-injection test).
- Forecast golden scenarios pass (mixed cheques, installments, recurring income, multi-currency).
- Reminders fire exactly once per offset under retries and restarts.
- Ra's-giri matches the provided vectors.

**Always:** follow `PROJECT_RULES.md`. The stage is not done until the architecture/dependency tests pass.
