# CoreQuant market-data platform GitHub metadata profile (M0h3nJaFaRi/CoreQuant).

$script:ProfileName = 'CoreQuant'
$script:ProfileProjectTitle = 'CoreQuant Roadmap'

$script:ProfileLabels = @(
    # Clean architecture / layer (matches existing CoreQuant labels — space after colon)
    @{ Name = 'area: api';              Color = '175cd3'; Description = 'API endpoints, controllers, contracts, Swagger' }
    @{ Name = 'area: application';      Color = '3538cd'; Description = 'CQRS handlers, use cases, FluentValidation' }
    @{ Name = 'area: authentication';   Color = 'b42318'; Description = 'AuthN/Z, API keys, identity' }
    @{ Name = 'area: database';         Color = '0e7490'; Description = 'EF Core, migrations, MySQL, per-market DbContext' }
    @{ Name = 'area: deployment';       Color = 'b54708'; Description = 'Docker, K8s, CI/CD, environments' }
    @{ Name = 'area: domain';           Color = '6941c6'; Description = 'Aggregates, value objects, domain events' }
    @{ Name = 'area: infrastructure';   Color = '7a5af8'; Description = 'Redis, ACL, resilience, external adapters' }
    @{ Name = 'area: messaging';        Color = '027a48'; Description = 'Queues, consumers, schedulers, async ingest' }

    # Market bounded contexts (README MySQL databases / MarketRoute segments)
    @{ Name = 'market: core';       Color = '475467'; Description = 'Shared CoreQuantDbContext / platform core' }
    @{ Name = 'market: news';       Color = '7a5af8'; Description = 'News feed data plane' }
    @{ Name = 'market: forex';      Color = '175cd3'; Description = 'Foreign exchange market' }
    @{ Name = 'market: crypto';     Color = 'f59e0b'; Description = 'Cryptocurrency market' }
    @{ Name = 'market: stocks';     Color = '0e8a16'; Description = 'Equities / stock market' }
    @{ Name = 'market: metals';     Color = '9ca3af'; Description = 'Precious metals — V1 primary scope' }
    @{ Name = 'market: commodity';  Color = 'd97706'; Description = 'Commodity market' }
    @{ Name = 'market: indices';   Color = '6366f1'; Description = 'Index market' }

    # Four hosts
    @{ Name = 'host: api';        Color = '175cd3'; Description = 'CoreQuant.Api host' }
    @{ Name = 'host: worker';     Color = '027a48'; Description = 'CoreQuant.Worker host' }
    @{ Name = 'host: consumer';   Color = '0e7490'; Description = 'CoreQuant.Consumer host' }
    @{ Name = 'host: scheduler'; Color = 'b54708'; Description = 'CoreQuant.Scheduler host' }

    # Type
    @{ Name = 'type: feature';        Color = '027a48'; Description = 'New capability' }
    @{ Name = 'type: enhancement';    Color = '175cd3'; Description = 'Improve existing behavior' }
    @{ Name = 'type: bug';            Color = 'b42318'; Description = 'Defect' }
    @{ Name = 'type: refactor';        Color = '6941c6'; Description = 'Restructure without behavior change' }
    @{ Name = 'type: test';            Color = '0f766e'; Description = 'Automated tests' }
    @{ Name = 'type: documentation';  Color = '0e7490'; Description = 'Docs only' }
    @{ Name = 'type: maintenance';     Color = '475467'; Description = 'Housekeeping' }

    # Priority
    @{ Name = 'priority: critical'; Color = '7f1d1d'; Description = 'Production / release blocker' }
    @{ Name = 'priority: high';     Color = 'b42318'; Description = 'High urgency' }
    @{ Name = 'priority: medium';   Color = 'b54708'; Description = 'Normal workflow' }
    @{ Name = 'priority: low';      Color = '667085'; Description = 'Deferrable' }

    # Status (aligns with project board Status field)
    @{ Name = 'status: needs-triage';  Color = 'b54708'; Description = 'Needs initial triage' }
    @{ Name = 'status: in-progress';   Color = '175cd3'; Description = 'Active work' }
    @{ Name = 'status: needs-review';  Color = '6941c6'; Description = 'Ready for review' }
    @{ Name = 'status: blocked';       Color = 'b42318'; Description = 'Blocked' }

    # Flags
    @{ Name = 'breaking-change'; Color = '7f1d1d'; Description = 'Breaking API or contract change' }
    @{ Name = 'security';        Color = 'b42318'; Description = 'Security-related' }
    @{ Name = 'release';         Color = '027a48'; Description = 'Release coordination' }
    @{ Name = 'ci/cd';           Color = '475467'; Description = 'Pipelines and GitHub Actions' }
    @{ Name = 'dependencies';    Color = '0e7490'; Description = 'Package / dependency updates' }
)

$script:ProfileMilestones = @(
    @{
        Title = 'v1.0.0'
        Description = @"
Initial stable release: Metal market end-to-end (domain → API → ingest → DB), platform hosts, auth, CI, observability, production deploy path.

**V1 markets in prod:** Core + Metal (per README). Other DbContexts scaffolded.
**Tracking:** Issues #2–#20 and solutionItem/docs/feature/metal/v1/.
"@
        DueOn = $env:COREQUANT_MILESTONE_DUE_V1
    }
    @{
        Title = 'v1.1 — Market expansion'
        Description = 'Forex, Crypto, and Stocks: isolated DbContexts, ingest, and public API routes.'
        DueOn = $env:COREQUANT_MILESTONE_DUE_V11
    }
    @{
        Title = 'v1.2 — Commodity & Indices'
        Description = 'Commodity and Index bounded contexts to parity with Metal V1 pattern.'
        DueOn = $env:COREQUANT_MILESTONE_DUE_V12
    }
    @{
        Title = 'v2.0 — News & platform scale'
        Description = 'News data plane, multi-market ops, production hardening across all eight databases.'
        DueOn = $env:COREQUANT_MILESTONE_DUE_V2
    }
)

$script:ProfileProjectFields = @(
    @{ Name = 'Status'; Options = @('Todo', 'In Progress', 'In Review', 'Done', 'Blocked') }
    @{
        Name = 'Market'
        Options = @('Core', 'News', 'Forex', 'Crypto', 'Stocks', 'Metals', 'Commodity', 'Indices')
    }
    @{
        Name = 'Host'
        Options = @('Api', 'Worker', 'Consumer', 'Scheduler')
    }
    @{
        Name = 'Layer'
        Options = @('Domain', 'Application', 'API', 'Database', 'Infrastructure', 'Messaging', 'Deployment', 'Authentication')
    }
)