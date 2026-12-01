# ADR 0004: EF Core MySQL provider (Pomelo)

- **Status:** Accepted
- **Date:** 2025-12-01
- **Related:** M0 persistence, current skeleton package reference

## Context

Janus uses EF Core 10, code-first migrations, and MySQL 8 (`utf8mb4`). The solution skeleton currently references **`Microting.EntityFrameworkCore.MySql`** (a community fork aligned with Pomelo). `PROJECT_RULES.md` asked for an explicit **Pomelo vs Oracle** decision.

### Options considered

| Provider | Pros | Cons |
|----------|------|------|
| **Pomelo.EntityFrameworkCore.MySql** | De facto OSS standard for MySQL + EF; extensive docs, Testcontainers examples, large community; tracks EF releases quickly | Not “vendor official”; support via community |
| **Oracle.MySqlConnector + Oracle EF** | Oracle-backed maintenance; attractive if org standardizes on Oracle drivers | Smaller EF-specific community; fewer Janus-team examples; historically lagged edge EF versions |
| **Microting fork (current)** | Already wired in skeleton; API compatible with Pomelo patterns | Extra indirection; fewer public docs under “Microting” name; duplicates Pomelo maintenance story |

## Decision

**Adopt `Pomelo.EntityFrameworkCore.MySql`** as the canonical provider for Janus M0+.

**Migration note:** Replace `Microting.EntityFrameworkCore.MySql` with Pomelo on the same EF Core major version during the first persistence implementation slice (S2+). Configuration (`UseMySql`, server version, charset `utf8mb4`, migration assembly) stays equivalent.

**Guidelines:**

- Server version: pin `ServerVersion` explicitly (auto-detect only in local dev).
- Charset/collation: `utf8mb4_0900_ai_ci` (MySQL 8 default) unless deployment requires otherwise.
- No raw SQL in Domain/Application; migrations remain additive.

## Consequences

- README and ops runbooks should say “Pomelo” for support web searches.
- CI integration tests target official `mysql:8` images via Testcontainers.
- If Oracle driver becomes a hard organizational requirement, reopen this ADR; Domain and schema decisions are provider-agnostic.