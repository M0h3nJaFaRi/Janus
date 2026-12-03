# Janus

Accounting backend on **.NET 10**. This repository is the production foundation for **Janus**:

**Project rules (engineers and AI):** [PROJECT_RULES.md](./PROJECT_RULES.md) · [AGENTS.md](./AGENTS.md) · read with `00-context.md` when present · ADRs in [`docs/adr/`](./docs/adr/). Clean Architecture, CQRS, four isolated hosts, and shared infrastructure for API, Worker, Consumer, and Scheduler.

The shared pipeline, persistence, Redis, health, and auth wiring is in place. Domain and public HTTP endpoints are still being filled in.

---

## Architecture

Dependencies point inward. Presentation consumes `Application.Contracts`. It does not reach Domain internals, repositories, or `DbContext`.

```text
HTTP / Host
    ↓
Presentation (controllers, middleware)
    ↓
Application.Contracts  →  Application (handlers + CQRS pipeline)
    ↓
Domain
    ↓
Infrastructure (EF / Redis / ACL)
```

All layers are composed in `Janus.Root`. Each host keeps a thin `Program.cs` and calls its own composition method.

| Layer | Project | Responsibility |
|-------|---------|----------------|
| Shared domain | `Common.Domain` | `Entity`, `AggregateRoot`, `ValueObject`, `Ensure`, domain events, soft delete, audit |
| Product domain | `Janus.Domain` | Accounting aggregates and domain services (to be added) |
| Shared application | `Common.Application` | `ICommandBus` / `IQueryBus` and pipeline behaviors |
| Product application | `Janus.Application` + `.Contracts` | Product contracts and handlers |
| Shared presentation | `Common.Presentation` | Versioning, Swagger, response envelope, middleware |
| Framework | `Janus.Framework` | Serilog/Syslog, health, metrics, encryption, resilience, clock |
| Persistence | `Janus.Infrastructure.Persistence.EF` | Single MySQL `JanusDbContext`, unit of work, interceptors |
| Redis | `Janus.Infrastructure` | Cache, idempotency, rate limit, token, lock, event store, queue |
| ACL | `Janus.Infrastructure.Acl` | HTTP current-user accessor (API host only) |
| Composition | `Janus.Root` | Service registration and HTTP pipeline |

### CQRS

Commands and queries stay separate. Controllers do not instantiate handlers; they dispatch through the buses.

Default pipeline (registration order):

Logging → Metrics → Validation → Authorization → RateLimit → Idempotency → Caching → Handler

Validation belongs in the CQRS pipeline, not in controllers.

---

## Hosts

Four processes, each identified by `Name` / `Component`:

| Host | Project | Kind | Role |
|------|---------|------|------|
| **Api** | `Janus.Api` | ASP.NET Core | Public HTTP, versioning, API key, ACL |
| **Worker** | `Janus.Worker` | Generic Host | Background work |
| **Consumer** | `Janus.Consumer` | Generic Host | Queue / event consumption |
| **Scheduler** | `Janus.Scheduler` | Generic Host | Scheduled jobs |

Composition:

- API: `AddApiDependency` + `UseApiPipeline` + `MapApiEndpoints`
- Others: `AddWorkerDependency` / `AddConsumerDependency` / `AddSchedulerDependency`

Worker, Consumer, and Scheduler do not register HTTP ACL. They keep the null user accessor and allow-all authorization defaults.

---

## Repository layout

```text
Janus.slnx
src/
  Application/          Janus.Application[.Contracts]
  Common/               Domain, Application, Framework, Presentation, Infrastructure
  Domain/               Janus.Domain
  Framework/            Janus.Framework
  Infrastructure/       Redis, EF, ACL
  Hosts/
    Root/               composition root
    Api | Worker | Consumer | Scheduler
tests/
  UnitTests/
  IntegrationTests/     per host
solutionItem/
  deployment/           Docker + Kubernetes (development / stage / production)
  docs/                 per-host README stubs
  postman/
  scripts/MySql/        migrations and seed
```

Versioned controllers live under `Controllers/V1` (then `V2`) and inherit `ControllerV1`. Resource URLs are declared with `[ApiRoute]` or `[MarketRoute]`, not derived from the controller type name.

---

## Stack

- **.NET 10** (`net10.0`), nullable reference types, implicit usings
- **ASP.NET Core** with URL versioning (`Asp.Versioning`) and Swagger
- **EF Core 10** + **MySQL 8** (`Microting.EntityFrameworkCore.MySql`)
- **Redis** (multiple logical databases)
- **FluentValidation**, **Serilog** (console / syslog RFC5424)
- **xUnit** for unit and integration tests
- Docker and Kubernetes per host and environment

### MySQL database

A single MySQL database is configured under `Infrastructure:Databases:Janus` and wired to `JanusDbContext`. Development defaults use database name `janus` on `127.0.0.1:3306`.

Endpoints without Host/Name are not registered in readiness.

### Redis logical databases

| DB | Use |
|----|-----|
| 0 | Cache |
| 1 | Idempotency |
| 2 | Rate limit |
| 3 | Token |
| 4 | Distributed lock |
| 5 | Event store |
| 6 | Queue |

---

## Prerequisites

- **.NET 10** SDK
- **Docker** (recommended) or locally installed **MySQL 8.0** (`8.0.36`) and **Redis** at `127.0.0.1:6379`
- Schema scripts in `solutionItem/scripts/MySql/` (legacy SQL); prefer EF migrations for the product schema

Do not commit real passwords. Use `launchSettings.json`, user secrets, or environment ConfigMaps.

### Local dependencies (Docker)

[`docker-compose.yml`](./docker-compose.yml) starts **MySQL 8.0.36** and **Redis 7** with defaults that match `appsettings.Development.json` on the API host (`root` / `changeme`, database `janus`, ports `3306` and `6379`):

```bash
docker compose up -d
docker compose ps   # wait until mysql and redis are healthy
```

To stop and remove containers:

```bash
docker compose down
```

---

## Run locally

```bash
dotnet restore Janus.slnx
dotnet build Janus.slnx
```

API (Development profile):

```bash
dotnet run --project src/Hosts/Api/Janus.Api/Janus.Api.csproj --launch-profile Development
```

Default URLs: `https://localhost:7001` and `http://localhost:5001`.

`UsePathBase` is taken from `Name` (`Janus`), so HTTP paths sit under that prefix:

| Path | Purpose |
|------|---------|
| `/Janus/health/live` | Liveness |
| `/Janus/health/ready` | Readiness (DB + Redis when configured) |
| `/Janus/health/startup` | Startup |
| `/Janus/health/details` | Check details (requires authorization) |
| `/Janus/swagger` | OpenAPI UI (when enabled) |
| `/Janus/api/v1/{resource}` | REST v1 |

Market routes:

```text
/api/v{version}/markets/{forex|crypto|stocks|metals|commodity|indices}/...
```

Other hosts:

```bash
dotnet run --project src/Hosts/Worker/Janus.Worker/Janus.Worker.csproj --launch-profile Development
dotnet run --project src/Hosts/Consumer/Janus.Consumer/Janus.Consumer.csproj --launch-profile Development
dotnet run --project src/Hosts/Scheduler/Janus.Scheduler/Janus.Scheduler.csproj --launch-profile Development
```

---

## Configuration

Layered: `appsettings.json` → `appsettings.{Environment}.json` → environment variables → `launchSettings`.

| Section | Contents |
|---------|----------|
| `Name` / `Component` | Service identity and path base |
| `Framework:Serilog` / `Syslog` | Logging |
| `Framework:Health` / `Metrics` | Health and metrics paths |
| `Framework:Resilience` | Retry, timeout, circuit breaker |
| `Framework:Encryption` | RSA / AES |
| `Infrastructure:Databases` | MySQL endpoints |
| `Infrastructure:Redis` | Connection and logical DBs |
| `Infrastructure:Persistence:SlowQuery` | Slow-query thresholds |
| `Infrastructure:Acl:DevAuthEnabled` | DevUser scheme (Development only) |
| `Middlewares:ApiKey` | `X-API-Key` header and clients |
| `Middlewares:Maintenance` | 503 during maintenance |
| `Middlewares:RequestTimeouts` | Request timeout policies |

API-key exclusions default to `/health`, `/swagger`, and `/openapi`.

---

## HTTP contract

- Thin controllers: bind, dispatch to the bus, map the result to HTTP.
- No business rules, domain validation, transactions, or generic exception handling in controllers.
- Success uses `ApiResponse` / `ApiResponse<T>`. Errors become Problem Details from central middleware.
- URL versioning (`ControllerV1`, `ControllerV2`). The Application layer is not versioned.
- Propagate `CancellationToken` through handlers and persistence.

API pipeline (order): PathBase → Correlation → Observability → Request logging → Exception handling → Routing → CORS → Maintenance → Request timeouts → API key → Authentication → Authorization.

---

## Tests

```bash
dotnet test Janus.slnx
```

- Unit: Domain, Application, Common, Framework, Infrastructure, ACL, EF, and each host.
- Architecture: `Janus.ArchitectureTests` (NetArchTest; layer dependency rules).
- Integration: Api and Scheduler hosts; **persistence** (`Janus.Infrastructure.Persistence.EF.IntegrationTests`) uses Testcontainers with `mysql:8.0.36` (requires Docker).

### Continuous integration

GitHub Actions workflow [`.github/workflows/ci.yml`](.github/workflows/ci.yml) restores, builds, and tests `Janus.slnx` on **.NET 10**. It runs on pull requests into `development` or `stage`, and on pushes to `development`.

Branch protection expects the status check named **`build and test`**. After the workflow exists on the default branch, apply repo settings with:

```powershell
gh auth login   # once, if needed
./solutionItem/scripts/github/Apply-BranchProtection.ps1
```

That enables **auto-merge** on the repository and protects `development` and `stage` (not `production`).

---

## Branching

Long-lived branches on GitHub:

| Branch | Purpose |
|--------|---------|
| **development** | Default integration branch; day-to-day work merges here |
| **stage** | Pre-production; kept aligned with what runs in stage |
| **production** | Release line; promoted from `stage` when ready |

Feature work uses short-lived branches (for example `cursor/<topic>-<id>`) opened against `development`. Deployment paths under `solutionItem/deployment/` map to these three environments.

---

## Deployment

Per host and environment (`development` / `stage` / `production`):

- Docker: `solutionItem/deployment/docker/{env}/{host}/Dockerfile`
- Kubernetes ConfigMap / Secret: `solutionItem/deployment/k8s/{env}/{host}/`
- NuGet config: `solutionItem/deployment/packages/{env}/{host}/`

Runtime image: `mcr.microsoft.com/dotnet/aspnet:10.0`. The process runs as a non-root user. Container timezone is `Asia/Tehran`.

---

## Current status

Wired and ready:

- Composition for all four hosts
- CQRS pipeline
- API middleware, versioning, health
- Redis adapters
- Single MySQL `JanusDbContext`
- ACL on the API host
- Docker / Kubernetes / Postman scaffolding

Still thin:

- Product domain model is empty and ready for accounting aggregates
- Application registers the pipeline without product handlers yet
- `Janus.Api/Controllers` is empty; the Postman collection has no requests yet

Add accounting capabilities on this contract. Do not bypass the layers.

---

## Host docs

- [API](solutionItem/docs/presentation/api/README.md)
- [Scheduler](solutionItem/docs/presentation/scheduler/README.md)
