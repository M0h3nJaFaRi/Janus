#Requires -Version 7.0
<#
.SYNOPSIS
  Idempotently apply Janus roadmap milestones (due dates optional / TBD).

.DESCRIPTION
  Milestones are open-ended unless JANUS_MILESTONE_DUE_* env vars are set (ISO-8601 UTC, e.g. 2026-06-30T23:59:59Z).
#>
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$here = $PSScriptRoot
. (Join-Path $here 'GitHub-Janus.Common.ps1')

$milestones = @(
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

foreach ($m in $milestones) {
    Ensure-RepoMilestone -Title $m.Title -Description $m.Description -DueOn $m.DueOn
}

Write-Host 'Milestones done.'