# Project Context: Janus — Personal Finance Software (Iran-focused)

> Purpose of this file: give any engineer or AI assistant the full background of the project so work can start without re-reading the original conversation. Read it before any stage prompt in `prompts/`.

## 1. What we are building
**Product name:** **Janus** (working name chosen by the owner; domain, store and trademark availability were NOT verified, and "Janus" is already widely used in finance, so clear it before public launch).

A personal accounting / finance-management product for Persian-speaking users in Iran. The owner (product owner + developer) is designing the backend first. The product records income and expenses, manages multiple financial accounts (bank, foreign-currency, wallets, cash), tracks obligations (bank installments, cheques, promissory notes, bank guarantees), budgets, assets with profit/loss, and produces financial reports.

**Differentiator (agreed):** obligation and cash-flow management (cheques, installments, notes, guarantees, forecast of future balance) is the core value. Everything else supports it. International apps (YNAB, Monarch, Copilot, Firefly III, Actual Budget, Wealthfolio) barely cover this. Iranian apps on Cafe Bazaar already cover parts of it (cheque/installment trackers such as Sarresid, Bikaran and Qest-yad; Ghollak with ra's-giri and bulk cheque series; Kimia with net worth and a health score), mostly with small install counts. So the differentiation must come from depth and combination (cash-flow forecast + double-entry ledger + multi-basis net worth), not from "nobody has it".

## 2. Confirmed technical stack and architecture
- **Backend:** .NET (latest LTS), C#. **Database:** MySQL 8.x (InnoDB, utf8mb4).
- **Processing model: hybrid.**
  - Server-side: rule engine, forecasting, XIRR/returns, summaries, recurring generation, rebalancing/budget suggestions, reminders scheduling, reports.
  - Client-side: budget-cap alerts, local notifications, SMS parsing using server-delivered templates, app lock, hide-amounts mode.
- **No file storage in the current phase** (cost). Invoice photo attachments, OCR and the documents vault are postponed. A disabled `attachment` table/abstraction may exist in the schema only.
- **E2EE is postponed** (incompatible with server-side processing). Reserve `ledger.encryption_mode` and key-slot columns so optional per-ledger E2EE can be added later. For now: TLS + encryption at rest + encrypted backups.
- Client platform (web vs mobile) and team size are **not decided yet**.

## 3. Decisions log (summary of the conversation)
1. Started from a free-form wish list (accounts, wallets, installments, cheques, promissory notes, guarantees, budgeting, assets with purchase price for P&L, categories, reports).
2. Features were expanded and approved through interactive checklists (v1 core, v2 extras, v3 from market research). Almost everything was approved.
3. Market research (YNAB, Monarch, Copilot, Firefly III, Actual Budget, Wealthfolio/Ghostfolio, Iranian apps such as Ghollak, Dakhlyar, Pargar, installment/loan trackers) added: age of money, sinking funds, rules engine, payee normalization, XIRR/benchmarks, allocation rebalancing, bulk edit/undo, cheque "ra's-giri", bulk cheque series, receivable installments, bank-SMS template library, etc.
4. **Deferred / rejected for now:** invoice photo attachment, late-penalty calculation, live asset prices, natural-language queries, zakat/khums, product warranty tracking, quick entry (widget/voice), small-business mode, OCR, documents vault, E2EE.
5. Feature base review score: **7.5/10**. Strengths: coverage, differentiation, architecture readiness. Weaknesses: scope too large for a small team, no clear MVP, no "simple mode". Agreed to slice the work into value-based milestones M0–M7.
6. Naming: candidates were checked against existing apps (Hamyan, Sarresid, Zurvan/Zarvan, Homa, Tyche, Seshat were found to conflict); the owner picked **Janus**.
7. Gaps identified (not yet features): onboarding/import from Excel, notification infrastructure (push/SMS), quality of the bank-SMS parser (no open banking in Iran), monetization/tiering, legal and data-residency considerations.

## 4. Roadmap in one glance
M0 Foundations -> M1 Simple ledger (Excel replacement) -> M2 Budgeting -> M3 Obligations and cash flow (core differentiator, public beta here) -> M4 Assets and net worth -> M5 Ingestion and automation -> M6 Collaboration and planning -> M7 Advanced analytics and postponed items.
Project rules: `PROJECT_RULES.md`. See `03-roadmap.md`, `04-planning.md`, `02-modules.md`, `01-feature-base.md`. Stage prompts are in `prompts/`.

## 5. Domain glossary (Iran-specific terms)
- **Cheque (چک):** post-dated payment instrument; has a **Sayad ID (شناسه صیاد)**, due date, bank, amount, status (issued, presented, cleared, bounced, endorsed, returned).
- **Promissory note (سفته):** debt instrument with amount, due date, counterparty.
- **Bank guarantee (ضمانت‌نامه بانکی):** guarantee issued by a bank, with amount, beneficiary, expiry and collateral.
- **Cheque book (دسته‌چک):** a booklet of cheque leaves with serial numbers; track used/unused leaves.
- **Ra's-giri (رأس‌گیری):** weighted-average due date of a set of cheques: sum(amount_i * days_i) / sum(amount_i), relative to a reference date.
- **Rial / Toman (ریال / تومان):** 1 toman = 10 rials. Store in rial-based minor logic; toman is a display unit.
- **Jalali (Shamsi) calendar:** all user-facing dates and budget months follow Jalali months. Store civil dates in Gregorian/UTC; convert only at the presentation and budget-period boundaries.
- **BNPL (اعتبار خرید):** buy-now-pay-later credit, treated as a liability with installments.
- Gold/coin assets carry weight, purity (karat/ayar), making charge (ojrat) and tax.

## 6. Engineering conventions (PROPOSED defaults, confirm in M0 via ADRs)
- Existing owner-provided solution structure (Api, Scheduler, Root composition, Application + Contracts, Domain, Framework, Infrastructure + Persistence.EF + Acl, shared Common.*): see `PROJECT_RULES.md` section 3. Redis is used for cache, idempotency keys and locks (never source of truth).
- Modular monolith in .NET; EF Core code-first with migrations (Pomelo or Oracle MySQL provider, decide in M0); xUnit + Testcontainers (MySQL) for integration tests.
- IDs: time-ordered UUIDv7 stored as `BINARY(16)`.
- Money/quantities: `DECIMAL(28,8)` with currency per row; rounding by currency `decimal_places`; never floating point.
- Timestamps `DATETIME(6)` in UTC plus a civil `occurred_on DATE`; display time zone Asia/Tehran (verify tzdata rules).
- Every business table: `ledger_id`, `created_at`, `updated_at`, `created_by`, `row_version`, `deleted_at` (soft delete). Global query filters enforce tenant (`ledger_id`) isolation and soft delete.
- **Double-entry ledger:** `journal_entry` + `journal_line`; posted entries are immutable, corrections use reversal entries. MySQL has no cross-row CHECK, so the "lines sum to zero" invariant is enforced in the domain layer inside one DB transaction, plus an integrity-verification job and tests.
- Append-only `audit_log` and a per-ledger monotonically increasing `change_log` sequence (ready for offline sync and webhooks).
- REST + OpenAPI, versioned; `Idempotency-Key` on mutating endpoints; stable machine-readable error codes; all user-facing strings via resource files (fa/en).
- Background jobs run in `Janus.Scheduler` (Quartz.NET or Hangfire, decide in M0; see PROJECT_RULES P6). Outbox pattern for webhooks/notifications.

## 7. Open questions
1. Team size/roles and client platform (web, Android/iOS, cross-platform)?
2. Authentication method (SMS OTP, email, passkeys)?
3. Monetization and free/paid tiering?
4. Hosting location and legal/data-residency constraints?
5. Notification channels (push provider, SMS provider)?
6. "Simple mode vs advanced mode" boundaries for the UI.

## 8. Working agreement for assistants
- Do not invent requirements; if something is ambiguous, list assumptions and ask.
- Write ADRs for irreversible choices (money model, IDs, multi-currency booking, sync, constraints strategy).
- Every deliverable ships with tests and updated docs. Keep the double-entry invariant sacred.
