#Requires -Version 7.0
<#
.SYNOPSIS
  Idempotently apply Janus issue/PR labels (area, type, priority, status helpers).

.DESCRIPTION
  Requires authenticated gh with repo scope. Safe to re-run (create or PATCH).
#>
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$here = $PSScriptRoot
. (Join-Path $here 'GitHub-Janus.Common.ps1')

$labels = @(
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

    # Type (conventional)
    @{ Name = 'type:feat';  Color = 'a2eeef'; Description = 'New feature or user-visible capability' }
    @{ Name = 'type:fix';   Color = 'd73a4a'; Description = 'Bug fix' }
    @{ Name = 'type:chore'; Color = 'fef2c0'; Description = 'Maintenance without product change' }
    @{ Name = 'type:docs';  Color = '0075ca'; Description = 'Documentation only' }
    @{ Name = 'type:test';  Color = 'bfd4f2'; Description = 'Tests only' }
    @{ Name = 'type:infra'; Color = '5319e7'; Description = 'CI/CD, GitHub, deployment tooling' }

    # Priority
    @{ Name = 'priority:p0-critical'; Color = 'b60205'; Description = 'Blocker / production-impacting' }
    @{ Name = 'priority:p1-high';     Color = 'd93f0b'; Description = 'High priority' }
    @{ Name = 'priority:p2-medium';   Color = 'fbca04'; Description = 'Normal priority' }
    @{ Name = 'priority:p3-low';      Color = '0e8a16'; Description = 'Low priority / nice-to-have' }

    # Status helpers (issues & project workflow)
    @{ Name = 'status:ready';       Color = '1d76db'; Description = 'Ready to pick up' }
    @{ Name = 'status:in-progress'; Color = 'fbca04'; Description = 'Actively being worked' }
    @{ Name = 'status:in-review';   Color = '5319e7'; Description = 'Awaiting review' }
    @{ Name = 'status:blocked';     Color = 'b60205'; Description = 'Blocked on dependency or decision' }
    @{ Name = 'good first issue';   Color = '7057ff'; Description = 'Good entry point for new contributors' }
)

$summary = @{ created = 0; updated = 0; unchanged = 0 }
foreach ($label in $labels) {
    $result = Ensure-RepoLabel -Name $label.Name -Color $label.Color -Description $label.Description
    $summary[$result]++
}

Write-Host "Labels done. created=$($summary.created) updated=$($summary.updated) unchanged=$($summary.unchanged)"