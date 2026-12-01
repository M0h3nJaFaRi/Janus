#Requires -Version 7.0
<#
.SYNOPSIS
  Apply Janus GitHub repo settings: allow_auto_merge + branch protection for development and stage.

.DESCRIPTION
  Requires GitHub CLI (`gh`) authenticated with admin access:
    gh auth login

  Required status check context (must match CI job name in .github/workflows/ci.yml):
    build and test

  production is intentionally not modified by this script.
#>
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$Owner = 'M0h3nJaFaRi'
$Repo = 'Janus'
$RepoSlug = "$Owner/$Repo"
$StatusCheck = 'build and test'

$gh = (Get-Command gh -ErrorAction Stop).Source

& $gh auth status | Out-Null

Write-Host "Enabling allow_auto_merge on $RepoSlug ..."
& $gh api -X PATCH "repos/$RepoSlug" -f allow_auto_merge=true | Out-Null

function Protect-Branch {
    param(
        [Parameter(Mandatory)][string]$Branch,
        [Parameter(Mandatory)][string]$JsonPath
    )
    Write-Host "Updating protection for branch '$Branch' ..."
    & $gh api -X PUT "repos/$RepoSlug/branches/$Branch/protection" --input $JsonPath | Out-Null
}

$devPath = Join-Path $env:TEMP 'janus-branch-protection-development.json'
@{
    required_status_checks = @{
        strict = $true
        contexts = @($StatusCheck)
    }
    enforce_admins = $false
    required_pull_request_reviews = @{
        required_approving_review_count = 0
        dismiss_stale_reviews = $false
        require_code_owner_reviews = $false
    }
    restrictions = $null
    required_linear_history = $false
    allow_force_pushes = $false
    allow_deletions = $false
    block_creations = $false
    required_conversation_resolution = $true
    lock_branch = $false
    allow_fork_syncing = $true
} | ConvertTo-Json -Depth 6 | Set-Content -Path $devPath -Encoding utf8

$stagePath = Join-Path $env:TEMP 'janus-branch-protection-stage.json'
@{
    required_status_checks = @{
        strict = $true
        contexts = @($StatusCheck)
    }
    enforce_admins = $true
    required_pull_request_reviews = @{
        required_approving_review_count = 0
        dismiss_stale_reviews = $true
        require_code_owner_reviews = $false
    }
    restrictions = @{
        users = @()
        teams = @()
        apps = @()
    }
    required_linear_history = $true
    allow_force_pushes = $false
    allow_deletions = $false
    block_creations = $false
    required_conversation_resolution = $true
    lock_branch = $false
    allow_fork_syncing = $true
} | ConvertTo-Json -Depth 6 | Set-Content -Path $stagePath -Encoding utf8

Protect-Branch -Branch 'development' -JsonPath $devPath
Protect-Branch -Branch 'stage' -JsonPath $stagePath

Remove-Item -Force $devPath, $stagePath

Write-Host "Done. Verify at: https://github.com/$RepoSlug/settings/branches"