#Requires -Version 7.0
<#
.SYNOPSIS
  Idempotently apply roadmap milestones for the active GitHub profile.

.DESCRIPTION
  CoreQuant due dates: COREQUANT_MILESTONE_DUE_V1, _V11, _V12, _V2 (ISO-8601 UTC).
  Janus due dates: JANUS_MILESTONE_DUE_M1 … M7.
#>
[CmdletBinding()]
param(
    [ValidateSet('Janus', 'CoreQuant')]
    [string]$Profile
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$here = $PSScriptRoot
. (Join-Path $here 'GitHub-Janus.Common.ps1')

if ($Profile) {
    Initialize-GitHubRepoProfile -Profile $Profile
}
elseif (-not $script:ProfileMilestones -or $script:ProfileMilestones.Count -eq 0) {
    Initialize-GitHubRepoProfile
}

foreach ($m in $script:ProfileMilestones) {
    Ensure-RepoMilestone -Title $m.Title -Description $m.Description -DueOn $m.DueOn
}

Write-Host "Milestones done ($script:ProfileName)."