#Requires -Version 7.0
<#
.SYNOPSIS
  Configure GitHub deployment environments: development, stage, production.

.DESCRIPTION
  Creates or updates environment protection rules. Reviewer user/team IDs are placeholders;
  set JANUS_ENV_STAGE_REVIEWERS and JANUS_ENV_PRODUCTION_REVIEWERS to comma-separated GitHub node IDs
  (gh api user -q .node_id) before running for enforced reviews.

  Secrets are never written by this script; configure in UI or:
    gh secret set MY_SECRET --env production
#>
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$here = $PSScriptRoot
. (Join-Path $here 'GitHub-Janus.Common.ps1')

function Set-DeploymentEnvironment {
    param(
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)][hashtable]$Body
    )
    $path = Join-Path $env:TEMP "janus-env-$(New-Guid).json"
    try {
        $Body | ConvertTo-Json -Depth 8 | Set-Content $path -Encoding utf8NoBOM
        Invoke-GhRest -Method PUT -Endpoint "repos/$script:JanusRepoSlug/environments/$Name" -InputPath $path | Out-Null
        Write-Host "[environment] applied: $Name"
    }
    finally {
        Remove-Item -Force $path -ErrorAction SilentlyContinue
    }
}

function Parse-ReviewerNodeIds {
    param([string]$Raw)
    if ([string]::IsNullOrWhiteSpace($Raw)) { return @() }
    return $Raw.Split(',') | ForEach-Object { $_.Trim() } | Where-Object { $_ }
}

$stageReviewers = Parse-ReviewerNodeIds $env:JANUS_ENV_STAGE_REVIEWERS
$prodReviewers = Parse-ReviewerNodeIds $env:JANUS_ENV_PRODUCTION_REVIEWERS

# development — integration deploys from development / feat branches (documented; no branch lock in GitHub env)
Set-DeploymentEnvironment -Name 'development' -Body @{
    wait_timer = 0
    reviewers = @()
    prevent_self_review = $false
}

# stage — pre-production; optional reviewers via env var
$stageBody = @{
    wait_timer = 0
    prevent_self_review = $true
    deployment_branch_policy = @{
        protected_branches = $false
        custom_branch_policies = $true
    }
}
if ($stageReviewers.Count -gt 0) {
    $stageBody['reviewers'] = @($stageReviewers | ForEach-Object { @{ type = 'User'; id = $_ } })
}
else {
    $stageBody['reviewers'] = @()
    Write-Host '[environment] stage: no JANUS_ENV_STAGE_REVIEWERS; deployment runs without required reviewers.'
}
Set-DeploymentEnvironment -Name 'stage' -Body $stageBody

# production — release line only
$prodBody = @{
    wait_timer = 5
    prevent_self_review = $true
    deployment_branch_policy = @{
        protected_branches = $true
        custom_branch_policies = $false
    }
}
if ($prodReviewers.Count -gt 0) {
    $prodBody['reviewers'] = @($prodReviewers | ForEach-Object { @{ type = 'User'; id = $_ } })
}
else {
    $prodBody['reviewers'] = @()
    Write-Host '[environment] production: no JANUS_ENV_PRODUCTION_REVIEWERS; add reviewers in UI or env var.'
}
Set-DeploymentEnvironment -Name 'production' -Body $prodBody

function Ensure-EnvironmentBranchPolicy {
    param(
        [Parameter(Mandatory)][string]$EnvironmentName,
        [Parameter(Mandatory)][string]$BranchName
    )
    try {
        $existing = Invoke-GhRest -Method GET -Endpoint "repos/$script:JanusRepoSlug/environments/$EnvironmentName/deployment-branch-policies"
    }
    catch {
        $existing = @()
    }
    $match = @($existing) | Where-Object { $_.name -eq $BranchName } | Select-Object -First 1
    if ($match) {
        Write-Host "[environment] branch policy exists: $EnvironmentName -> $BranchName"
        return
    }
    $path = Join-Path $env:TEMP "janus-env-branch-$(New-Guid).json"
  try {
        @{ name = $BranchName } | ConvertTo-Json | Set-Content $path -Encoding utf8NoBOM
        Invoke-GhRest -Method POST -Endpoint "repos/$script:JanusRepoSlug/environments/$EnvironmentName/deployment-branch-policies" -InputPath $path | Out-Null
        Write-Host "[environment] branch policy added: $EnvironmentName -> $BranchName"
    }
    finally {
        Remove-Item -Force $path -ErrorAction SilentlyContinue
    }
}

Ensure-EnvironmentBranchPolicy -EnvironmentName 'stage' -BranchName 'stage'

Write-Host @"

Environment secrets (placeholders — set manually, never commit values):
  development: APP_SETTINGS_URL, DATABASE_URL (optional for preview deploys)
  stage:       DATABASE_URL, REDIS_URL, JWT_SIGNING_KEY (names only)
  production:  same as stage with production values

Verify: https://github.com/$script:JanusRepoSlug/settings/environments
"@