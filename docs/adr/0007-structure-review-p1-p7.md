# ADR 0007: Structure review — proposals P1–P7

- **Status:** Accepted (per-item outcomes below)
- **Date:** 2025-12-01
- **Related:** `PROJECT_RULES.md` §16, M0 S0

This ADR records adopt / modify / reject for dependency-structure proposals **P1–P7**. Defaults per slice S0: adopt **P1, P3, P4, P5** recommendations unless the repo forbids; **P6** adopted per owner (Quartz.NET, MySQL distributed coordination); **P7** adopted — Common.* in-repo project references through M0–M1 (NuGet/shared repo when a second product consumes Common).

---

## P1 — Persistence.EF and Application (read-side query ports)

| | |
|---|---|
| **Recommendation** | `Janus.Infrastructure.Persistence.EF` references `Janus.Application` to implement query ports for reports/forecasts. |
| **Current state** | Persistence.EF does **not** reference Application; Acl does reference Application. |
| **Outcome** | **Adopt** |
| **S0 action** | Document only; add project reference in implementation slice when first read-side port lands. |
| **Rationale** | Keeps SQL in Persistence while implementing interfaces declared next to use cases; matches modular monolith pattern. |

---

## P2 — Framework vs Presentation dependency

| | |
|---|---|
| **Recommendation** | Keep `Janus.Framework` free of web/presentation concerns; avoid pulling ASP.NET stack into Infrastructure and Scheduler via `Common.Presentation`. |
| **Current state** | `Janus.Framework` → `Common.Presentation` → `Common.Infrastructure` (inverted edge). |
| **Outcome** | **Modify (phased)** |
| **S0 action** | No project reference changes in S0 (would ripple through Root and hosts). Track decoupling: extract shared non-web helpers, then drop Framework→Presentation. |
| **Rationale** | Goal accepted; immediate cut breaks existing DI and health/metrics wiring. |

---

## P3 — Architecture tests (NetArchTest)

| | |
|---|---|
| **Recommendation** | Add `Janus.ArchitectureTests` enforcing §3 dependency rules. |
| **Outcome** | **Adopt** |
| **S0 action** | Skeleton project + core forbidden-dependency tests; expand as modules appear. |

---

## P4 — Module folders in single assemblies

| | |
|---|---|
| **Recommendation** | Keep single Domain/Application assemblies; enforce module folders/namespaces; split only if build/team needs. |
| **Outcome** | **Adopt** |
| **S0 action** | Document module list in M0-spec; architecture tests may add namespace rules later. |

---

## P5 — Persistence integration tests + rename typo project

| | |
|---|---|
| **Recommendation** | Testcontainers MySQL integration tests; rename `Janus.Commen.UnitTests` → `Janus.Common.UnitTests`. |
| **Outcome** | **Adopt** |
| **S0 action** | Mechanical rename in solution; **persistence integration test project deferred** to implementation slice (after first migrations). |

---

## P6 — Scheduler engine, locks, outbox host

| | |
|---|---|
| **Recommendation** | Decide Quartz.NET vs Hangfire, lock mechanism, outbox dispatcher placement. |
| **Outcome** | **Adopt** (owner confirmed) |

### Decision

1. **Scheduler engine:** **Quartz.NET 3.x** hosted in `Janus.Scheduler`, with jobs defined as thin triggers that call Application handlers (no business logic in the Worker host).
2. **Job store / clustering:** **Quartz ADO.NET job store on MySQL** (same database as the product) so trigger state and cluster membership survive restarts and coordinate firing across replicas.
3. **Distributed lock (pick one):** **MySQL** — not Redis.

   **Rationale (MySQL over Redis for job exclusivity):**

   - `PROJECT_RULES.md` §9 requires the system to **degrade safely when Redis is unavailable**; Redis must not be the source of truth. Exclusive background work (integrity verification, outbox dispatch) must not double-run because a cache layer disappeared.
   - Quartz clustering and `QRTZ_*` tables already require a durable store; using **one MySQL cluster** for app data, Quartz metadata, and advisory/`FOR UPDATE` lease rows avoids split-brain between “job scheduled in Quartz” and “lock held in Redis.”
   - Redis remains appropriate for **ephemeral** concerns already in scope: idempotency keys, cache, rate limits (with TTL), per §9 — not serializing financial integrity jobs.

   **Implementation pattern:** Quartz clustered scheduler + per-job **lease row** or `GET_LOCK('janus:job:{name}', timeout)` around handler execution for jobs that must not overlap even if misconfigured; prefer Quartz’s built-in clustering as the primary mutex.

4. **Outbox dispatcher:** **`Janus.Scheduler`** polls an `outbox` table (future migration), dispatches via Application handlers, idempotent by delivery id (same transaction boundaries as §8 Scheduler rules).

| **S0 action** | Document only (no Quartz packages in S0). Wire packages and tables in M0 implementation slices. |

---

## P7 — Common.* sharing across products

| | |
|---|---|
| **Recommendation** | Decide NuGet vs submodule vs project reference. |
| **Outcome** | **Adopt** (owner confirmed) |

### Decision (M0–M1)

**Keep `Common.*` as project references inside this Janus solution/repo** (`src/Common/**`). No NuGet publish, no git submodule for M0–M1.

- **Versioning:** implicit — all consumers build from the same commit (monorepo).
- **Rationale:** Single product in flight; fastest iteration; architecture tests and CI already cover the whole graph.

### Migration trigger (reopen ADR when any apply)

Extract `Common.*` to a **shared repository or internal NuGet feed** when **any** of:

1. A **second product** (separate solution/repo) must consume `Common.*` without vendoring a copy.
2. **Release cadence diverges** — Janus ships weekly but Common must stay stable for another consumer.
3. **Access control** — contributors who must not see Janus product code still need Common packages.

**Extraction options** (choose in follow-up ADR at migration time):

| Option | When to prefer |
|--------|----------------|
| Internal NuGet feed | Independent semver per Common assembly; CI already publishes packages |
| Shared git repo + submodule | Tight coupling, same owner, few consumers |

Until a trigger fires, do not split assemblies solely for hygiene.

| **S0 action** | Document only; no packaging or repo split. |

---

## Summary table

| Proposal | Outcome |
|----------|---------|
| P1 | Adopt (implement ref later) |
| P2 | Modify — phased decoupling |
| P3 | Adopt — architecture tests |
| P4 | Adopt — module folders |
| P5 | Adopt — rename now; Testcontainers later |
| P6 | Adopt — Quartz.NET + MySQL locks/job store |
| P7 | Adopt — in-solution project refs through M1; extract on 2nd consumer |