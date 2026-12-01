#Requires -Version 7.0
<#
.SYNOPSIS
  Apply CoreQuant GitHub metadata: labels, milestones, project fields (targets M0h3nJaFaRi/CoreQuant).

.DESCRIPTION
  Does not change branch rulesets or deployment environments unless -IncludeRepoPolicy is set.
  Saved Project views must be created in the UI — see docs/github/corequant-project-views.md
#>
[CmdletBinding()]
param(
    [switch]$SkipProject,
    [switch]$IncludeRepoPolicy
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$here = $PSScriptRoot
. (Join-Path $here 'GitHub-Janus.Common.ps1')
Initialize-GitHubRepoProfile -Profile CoreQuant

$null = Assert-GhAuthenticated

Write-Host "=== CoreQuant GitHub metadata ($script:JanusRepoSlug) ===" -ForegroundColor Cyan

& (Join-Path $here 'Apply-Labels.ps1') -Profile CoreQuant
& (Join-Path $here 'Apply-Milestones.ps1') -Profile CoreQuant

if (-not $SkipProject) {
    & (Join-Path $here 'Apply-Project.ps1') -Profile CoreQuant
}

if ($IncludeRepoPolicy) {
    & (Join-Path $here 'Apply-Environments.ps1')
    & (Join-Path $here 'Apply-Rulesets.ps1')
}

Write-Host '=== CoreQuant GitHub metadata finished ===' -ForegroundColor Green
Write-Host 'Next: create Project views per docs/github/corequant-project-views.md' -ForegroundColor Yellow