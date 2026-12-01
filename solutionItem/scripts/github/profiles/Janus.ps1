# Janus (personal accounting) GitHub metadata profile.

$script:ProfileName = 'Janus'
$script:ProfileProjectTitle = 'Janus Roadmap'

$script:ProfileLabels = @(
    # Area (Janus modules)
    @{ Name = 'area:ledger';         Color = '1d76db'; Description = 'Double-entry ledger, journal, accounts' }
    @{ Name = 'area:obligations';    Color = '5319e7'; Description = 'Cheques, installments, guarantees, notes' }
    @{ Name = 'area:budgeting';       Color = '0e8a16'; Description = 'Budgets and Jalali periods' }
    @{ Name = 'area:assets';          Color = 'fbca04'; Description = 'Assets and valuations' }
    @{ Name = 'area:projects';        Color = '006b75'; Description = 'Projects module' }
    @{ Name = 'area:identity';        Color = 'c5def5'; Description = 'Users, auth, ledger membership' }
    @{ Name = 'area:collaboration';   Color = 'bfdadc'; Description = 'Sharing and collaboration' }
    @{ Name = 'area:ingestion';       Color = 'd4c5f9'; Description = 'Data ingestion pipelines' }
    @{ Name = 'area:reporting';       Color = 'e99695'; Description = 'Reports and exports' }
    @{ Name = 'area:planning';        Color = 'f9d0c4'; Description = 'Forecasting and planning' }
    @{ Name = 'area:platform';        Color = 'ededed'; Description = 'Cross-cutting platform concerns' }
    @{ Name = 'area:infrastructure'; Color = '333333'; Description = 'EF, Redis, hosting, DevOps' }

    @{ Name = 'type:feat';  Color = 'a2eeef'; Description = 'New feature or user-visible capability' }
    @{ Name = 'type:fix';   Color = 'd73a4a'; Description = 'Bug fix' }
    @{ Name = 'type:chore'; Color = 'fef2c0'; Description = 'Maintenance without product change' }
    @{ Name = 'type:docs';  Color = '0075ca'; Description = 'Documentation only' }
    @{ Name = 'type:test';  Color = 'bfd4f2'; Description = 'Tests only' }
    @{ Name = 'type:infra'; Color = '5319e7'; Description = 'CI/CD, GitHub, deployment tooling' }

    @{ Name = 'priority:p0-critical'; Color = 'b60205'; Description = 'Blocker / production-impacting' }
    @{ Name = 'priority:p1-high';     Color = 'd93f0b'; Description = 'High priority' }
    @{ Name = 'priority:p2-medium';   Color = 'fbca04'; Description = 'Normal priority' }
    @{ Name = 'priority:p3-low';      Color = '0e8a16'; Description = 'Low priority / nice-to-have' }

    @{ Name = 'status:ready';       Color = '1d76db'; Description = 'Ready to pick up' }
    @{ Name = 'status:in-progress'; Color = 'fbca04'; Description = 'Actively being worked' }
    @{ Name = 'status:in-review';   Color = '5319e7'; Description = 'Awaiting review' }
    @{ Name = 'status:blocked';     Color = 'b60205'; Description = 'Blocked on dependency or decision' }
    @{ Name = 'good first issue';   Color = '7057ff'; Description = 'Good entry point for new contributors' }
)

$script:ProfileMilestones = @(
    @{
        Title = 'M1 — Foundation & Platform'
        Description = 'Solution structure, CI, identity scaffolding, shared platform libraries.'
        DueOn = $env:JANUS_MILESTONE_DUE_M1
    }
    @{
        Title = 'M2 — Core Ledger'
        Description = 'Double-entry ledger, journal immutability, Money/decimal invariants.'
        DueOn = $env:JANUS_MILESTONE_DUE_M2
    }
    @{
        Title = 'M3 — Obligations'
        Description = 'Cheques, installments, guarantees, state machines.'
        DueOn = $env:JANUS_MILESTONE_DUE_M3
    }
    @{
        Title = 'M4 — Budgeting & Planning'
        Description = 'Jalali budget periods, forecasts, planning APIs.'
        DueOn = $env:JANUS_MILESTONE_DUE_M4
    }
    @{
        Title = 'M5 — Assets & Projects'
        Description = 'Asset tracking and project-scoped finance.'
        DueOn = $env:JANUS_MILESTONE_DUE_M5
    }
    @{
        Title = 'M6 — Reporting & Collaboration'
        Description = 'Reporting, exports, multi-user collaboration.'
        DueOn = $env:JANUS_MILESTONE_DUE_M6
    }
    @{
        Title = 'M7 — Production Readiness'
        Description = 'Hardening, observability, release line, operational runbooks.'
        DueOn = $env:JANUS_MILESTONE_DUE_M7
    }
)

$script:ProfileProjectFields = @(
    @{ Name = 'Status'; Options = @('Todo', 'In Progress', 'In Review', 'Done', 'Blocked') }
    @{
        Name = 'Area'
        Options = @(
            'Ledger', 'Obligations', 'Budgeting', 'Assets', 'Projects', 'Identity',
            'Collaboration', 'Ingestion', 'Reporting', 'Planning', 'Platform', 'Infrastructure'
        )
    }
)