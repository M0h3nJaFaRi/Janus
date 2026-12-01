#Requires -Version 7.0
<#
.SYNOPSIS
  Apply full Janus GitHub repo operations (labels, milestones, environments, rulesets, project).

.PARAMETER SkipProject
  Skip GitHub Project v2 GraphQL setup (e.g. when token lacks project scope).

.PARAMETER SkipEnvironments
  Skip deployment environment configuration.

.PARAMETER IncludeLegacyBranchProtection
  Also run Apply-BranchProtection.ps1 (legacy REST API) after rulesets.
#>
[CmdletBinding()]
param(
    [ValidateSet('Janus', 'CoreQuant')]
    [string]$Profile = 'Janus',
    [switch]$SkipProject,
    [switch]$SkipEnvironments,
    [switch]$IncludeLegacyBranchProtection
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$here = $PSScriptRoot
. (Join-Path $here 'GitHub-Janus.Common.ps1')
Initialize-GitHubRepoProfile -Profile $Profile

$null = Assert-GhAuthenticated

Write-Host "=== GitHub operations ($script:ProfileName / $script:JanusRepoSlug) ===" -ForegroundColor Cyan

& (Join-Path $here 'Apply-Labels.ps1') -Profile $Profile
& (Join-Path $here 'Apply-Milestones.ps1') -Profile $Profile

if (-not $SkipEnvironments) {
    & (Join-Path $here 'Apply-Environments.ps1')
}

& (Join-Path $here 'Apply-Rulesets.ps1')

if ($IncludeLegacyBranchProtection) {
    & (Join-Path $here 'Apply-BranchProtection.ps1')
}

if (-not $SkipProject) {
    & (Join-Path $here 'Apply-Project.ps1') -Profile $Profile
}

Write-Host '=== All requested steps finished ===' -ForegroundColor Green