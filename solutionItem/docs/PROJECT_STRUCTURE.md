# Janus — Project structure & dependency graph

Generated reference for the current repository layout, assemblies, and **direct** `ProjectReference` edges (plus runtime composition notes).

| Item | Value |
|------|--------|
| Solution | `Janus.slnx` (repo root) |
| Target framework | **net10.0** |
| .NET projects | **26** (15 production + 9 test + 2 executable hosts via Root) |
| Primary database | **One MySQL** → `JanusDbContext`, config key `Infrastructure:Databases:Janus` |
| Product domain | **Empty shell** (`AssemblyMarker` + `DependencyInjection` only) |

---

## Repository layout

```text
Janus/
├── Janus.slnx
├── README.md
├── src/
│   ├── Application/           Janus.Application, Janus.Application.Contracts
│   ├── Domain/                Janus.Domain
│   ├── Framework/             Janus.Framework
│   ├── Infrastructure/        Janus.Infrastructure, .Persistence.EF, .Acl
│   ├── Common/                Common.* + Common.Infrastructure.*
│   └── Hosts/
│       ├── Root/              Janus.Root (composition root)
│       ├── Api/               Janus.Api (ASP.NET Core)
│       └── Scheduler/         Janus.Scheduler (Worker)
├── tests/
│   ├── UnitTests/             7 projects
│   └── IntegrationTests/      Api + Scheduler
└── solutionItem/              Docker, K8s, Postman, SQL, docs
```

---

## Assemblies (all projects in solution)

### Janus product (7)

| Assembly | Path | Role / current contents |
|----------|------|-------------------------|
| **Janus.Domain** | `src/Domain/Janus.Domain` | Domain hook only; no aggregates yet |
| **Janus.Application.Contracts** | `src/Application/Janus.Application.Contracts` | Public contracts surface; DI registration |
| **Janus.Application** | `src/Application/Janus.Application` | Wires product CQRS on top of `Common.Application` |
| **Janus.Framework** | `src/Framework/Janus.Framework` | Serilog/syslog, health, metrics, encryption, resilience, clock |
| **Janus.Infrastructure** | `src/Infrastructure/Janus.Infrastructure` | Redis (cache, idempotency, rate limit, token, lock, queue, events) |
| **Janus.Infrastructure.Persistence.EF** | `src/Infrastructure/Janus.Infrastructure.Persistence.EF` | Single `JanusDbContext`, UoW, EF interceptors, DB health |
| **Janus.Infrastructure.Acl** | `src/Infrastructure/Janus.Infrastructure.Acl` | HTTP `ICurrentUserAccessor` for API host |

### Common shared (7)

| Assembly | Path | Role |
|----------|------|------|
| **Common.Domain** | `src/Common/Common.Domain` | DDD primitives, domain exceptions, `Ensure` |
| **Common.Application** | `src/Common/Common.Application` | CQRS buses, pipeline behaviors, Redis port interfaces |
| **Common.Framework** | `src/Common/Common.Framework` | Cross-cutting helpers and extensions |
| **Common.Presentation** | `src/Common/Common.Presentation` | API middleware, versioning, Swagger, response envelope |
| **Common.Infrastructure** | `src/Common/Common.Infrastructure` | Infrastructure-layer exceptions |
| **Common.Infrastructure.Persistence** | `src/Common/Common.Infrastructure.Persistence` | Persistence abstractions |
| **Common.Infrastructure.Persistence.EF** | `src/Common/Common.Infrastructure.Persistence.EF` | `BaseDbContext`, `IUnitOfWork`, `PersistenceDatabase.Janus` |

### Hosts (3)

| Assembly | SDK / type | Notes |
|----------|------------|--------|
| **Janus.Root** | Class library | `AddApiDependency`, `AddSchedulerDependency`, `AddConsumerDependency`, `AddWorkerDependency`, `UseApiPipeline` |
| **Janus.Api** | Web | Entry point; `Controllers/` folder exists but **no controllers** yet |
| **Janus.Scheduler** | Worker | Background host entry point |

**Worker** and **Consumer** are composition methods on `Janus.Root` only — there is no separate executable project for them in the solution yet.

### Tests (9)

| Assembly | References (direct) | Test source today |
|----------|---------------------|-------------------|
| **Janus.Commen.UnitTests** | Common.Application, Common.Domain, Common.Framework | 5 helper tests |
| **Janus.Domain.UnitTests** | Janus.Domain | Scaffold only |
| **Janus.Application.UnitTests** | Janus.Application | Scaffold only |
| **Janus.Framework.UnitTests** | Janus.Framework | Scaffold only |
| **Janus.Infrastructure.UnitTests** | Janus.Infrastructure | Scaffold only |
| **Janus.Api.UnitTests** | Janus.Api | Scaffold only |
| **Janus.Scheduler.UnitTests** | Janus.Scheduler | Scaffold only |
| **Janus.Api.IntegrationTests** | Janus.Api | Scaffold only |
| **Janus.Scheduler.IntegrationTests** | Janus.Scheduler | Scaffold only |

---

## Persistence (current)

| Component | Detail |
|-----------|--------|
| DbContext | `JanusDbContext` (`src/Infrastructure/Janus.Infrastructure.Persistence.EF/DbContexts/JanusDbContext.cs`) |
| Config registration | `JanusDbContextRegistration` → key **`Janus`** |
| Unit of work | `EfUnitOfWork<JanusDbContext>`, `UnitOfWorkFactory` → `PersistenceDatabase.Janus` |
| Appsettings | `Infrastructure:Databases:Janus` on Api & Scheduler (all environments) |

---

## Solution items (non-code)

| Area | Location |
|------|----------|
| Docker | `solutionItem/deployment/docker/{development,stage,production}/{api,scheduler}/` |
| Kubernetes | `solutionItem/deployment/k8s/.../configMap.yaml`, `secrets.yaml` |
| Postman | `solutionItem/postman/Janus.postman_collection.json`, `Janus-Local.postman_environment.json` |
| SQL | `solutionItem/scripts/MySql/Migrations/`, `Seed/` |
| Docs | `solutionItem/docs/` (this file) |

---

## Dependency graph — high level (runtime)

Hosts pull almost everything through **Janus.Root**. **Janus.Api** also references **Janus.Application.Contracts** directly (so presentation/contracts stay visible to the API project without duplicating Root’s graph).

```mermaid
flowchart TB
  subgraph executable [Executable hosts]
    Api[Janus.Api]
    Sched[Janus.Scheduler]
  end
  subgraph composition [Composition]
    Root[Janus.Root]
  end
  subgraph product [Janus layers]
    AC[Janus.Application.Contracts]
    App[Janus.Application]
    Dom[Janus.Domain]
    JF[Janus.Framework]
    Inf[Janus.Infrastructure]
    InfEF[Janus.Infrastructure.Persistence.EF]
    Acl[Janus.Infrastructure.Acl]
  end
  subgraph common [Common layers]
    CD[Common.Domain]
    CA[Common.Application]
    CF[Common.Framework]
    CP[Common.Presentation]
    CI[Common.Infrastructure]
    CIP[Common.Infrastructure.Persistence]
    CIPEF[Common.Infrastructure.Persistence.EF]
  end

  Api --> AC
  Api --> Root
  Sched --> Root

  Root --> App
  Root --> CP
  Root --> Dom
  Root --> JF
  Root --> Acl
  Root --> InfEF
  Root --> Inf

  App --> AC
  App --> Dom
  App --> CA
  AC --> CA
  Dom --> CD
  JF --> CF
  JF --> CP
  Inf --> CA
  Inf --> JF
  InfEF --> Dom
  InfEF --> Inf
  InfEF --> JF
  InfEF --> CA
  InfEF --> CD
  InfEF --> CIPEF
  Acl --> App
  Acl --> CA
  Acl --> CF
  Acl --> JF

  CA --> CD
  CA --> CF
  CD --> CF
  CP --> CA
  CP --> CD
  CP --> CF
  CP --> CI
  CI --> CF
  CIPEF --> CIP
  CIP --> CA
  CIP --> CD
```

### What Api gets transitively via Root

`Janus.Api` → `Janus.Root` → Application, Domain, Framework, Infrastructure (EF + Redis + ACL), **Common.Presentation**.

`Janus.Scheduler` → `Janus.Root` only (same transitive closure except it does not need Application.Contracts as a direct reference).

---

## Dependency graph — direct ProjectReference edges

Each row is **project → references → project**. Test projects are listed separately.

### Production projects

| Project | Direct references |
|---------|-------------------|
| **Janus.Api** | Janus.Application.Contracts, Janus.Root |
| **Janus.Scheduler** | Janus.Root |
| **Janus.Root** | Janus.Application, Common.Presentation, Janus.Domain, Janus.Framework, Janus.Infrastructure.Acl, Janus.Infrastructure.Persistence.EF, Janus.Infrastructure |
| **Janus.Application** | Janus.Application.Contracts, Janus.Domain, Common.Application |
| **Janus.Application.Contracts** | Common.Application |
| **Janus.Domain** | Common.Domain |
| **Janus.Framework** | Common.Framework, Common.Presentation |
| **Janus.Infrastructure** | Common.Application, Janus.Framework |
| **Janus.Infrastructure.Persistence.EF** | Common.Application, Common.Domain, Janus.Domain, Common.Infrastructure.Persistence.EF, Janus.Framework, Janus.Infrastructure |
| **Janus.Infrastructure.Acl** | Janus.Application, Common.Application, Common.Framework, Janus.Framework |
| **Common.Domain** | Common.Framework |
| **Common.Application** | Common.Domain, Common.Framework |
| **Common.Presentation** | Common.Application, Common.Domain, Common.Framework, Common.Infrastructure |
| **Common.Infrastructure** | Common.Framework |
| **Common.Infrastructure.Persistence** | Common.Application, Common.Domain |
| **Common.Infrastructure.Persistence.EF** | Common.Infrastructure.Persistence |

### Test projects

| Project | Direct references |
|---------|-------------------|
| **Janus.Commen.UnitTests** | Common.Application, Common.Domain, Common.Framework |
| **Janus.Domain.UnitTests** | Janus.Domain |
| **Janus.Application.UnitTests** | Janus.Application |
| **Janus.Framework.UnitTests** | Janus.Framework |
| **Janus.Infrastructure.UnitTests** | Janus.Infrastructure |
| **Janus.Api.UnitTests** | Janus.Api |
| **Janus.Scheduler.UnitTests** | Janus.Scheduler |
| **Janus.Api.IntegrationTests** | Janus.Api |
| **Janus.Scheduler.IntegrationTests** | Janus.Scheduler |

---

## Dependency graph — Mermaid (all direct edges)

```mermaid
flowchart LR
  Api[Janus.Api]
  Sched[Janus.Scheduler]
  Root[Janus.Root]
  AC[Janus.Application.Contracts]
  App[Janus.Application]
  Dom[Janus.Domain]
  JF[Janus.Framework]
  Inf[Janus.Infrastructure]
  InfEF[Janus.Infrastructure.Persistence.EF]
  Acl[Janus.Infrastructure.Acl]
  CD[Common.Domain]
  CA[Common.Application]
  CF[Common.Framework]
  CP[Common.Presentation]
  CI[Common.Infrastructure]
  CIP[Common.Infrastructure.Persistence]
  CIPEF[Common.Infrastructure.Persistence.EF]

  Api --> AC
  Api --> Root
  Sched --> Root

  Root --> App
  Root --> CP
  Root --> Dom
  Root --> JF
  Root --> Acl
  Root --> InfEF
  Root --> Inf

  App --> AC
  App --> Dom
  App --> CA
  AC --> CA
  Dom --> CD

  JF --> CF
  JF --> CP
  Inf --> CA
  Inf --> JF
  InfEF --> CA
  InfEF --> CD
  InfEF --> Dom
  InfEF --> CIPEF
  InfEF --> JF
  InfEF --> Inf
  Acl --> App
  Acl --> CA
  Acl --> CF
  Acl --> JF

  CA --> CD
  CA --> CF
  CD --> CF
  CP --> CA
  CP --> CD
  CP --> CF
  CP --> CI
  CI --> CF
  CIPEF --> CIP
  CIP --> CA
  CIP --> CD
```

---

## Layering rules (intended)

```text
Janus.Api / Janus.Scheduler
    → Janus.Root (composition)
        → Janus.Application (+ Contracts on Api only)
        → Janus.Domain
        → Janus.Framework
        → Janus.Infrastructure.*
        → Common.Presentation (HTTP cross-cutting)
```

- **Domain** does not reference Application or Infrastructure.
- **Application** references Domain and Common.Application; handlers should stay in Application, contracts in Application.Contracts.
- **Infrastructure** implements technical details (EF, Redis, ACL); Persistence.EF references Domain for future mappings.

---

## Not present yet (intentional gaps)

- Accounting aggregates and repositories in **Janus.Domain**
- Commands/queries/handlers in **Janus.Application**
- API controllers under **Janus.Api/Controllers**
- EF entity configurations / migrations for product tables
- Standalone **Worker** / **Consumer** host projects (composition helpers exist on Root)

---

## Related docs

- Root overview: [README.md](../../README.md)
- API presentation notes: [presentation/api/README.md](presentation/api/README.md)
- Scheduler presentation notes: [presentation/scheduler/README.md](presentation/scheduler/README.md)