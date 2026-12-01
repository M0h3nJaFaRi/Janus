#Requires -Version 7.0
<#
.SYNOPSIS
  Idempotently apply issue/PR labels for the active GitHub profile (Janus or CoreQuant).

.DESCRIPTION
  Set profile: -Profile CoreQuant, or `$env:JANUS_GITHUB_PROFILE = 'CoreQuant'`
  Requires authenticated gh with repo scope. Safe to re-run (create or PATCH).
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
elseif (-not $script:ProfileLabels -or $script:ProfileLabels.Count -eq 0) {
    Initialize-GitHubRepoProfile
}

if (-not $script:ProfileLabels -or $script:ProfileLabels.Count -eq 0) {
    throw 'ProfileLabels is empty. Call Initialize-GitHubRepoProfile first.'
}

$summary = @{ created = 0; updated = 0; unchanged = 0 }
foreach ($label in $script:ProfileLabels) {
    $result = Ensure-RepoLabel -Name $label.Name -Color $label.Color -Description $label.Description
    $summary[$result]++
}

Write-Host "Labels done ($script:ProfileName). created=$($summary.created) updated=$($summary.updated) unchanged=$($summary.unchanged)"