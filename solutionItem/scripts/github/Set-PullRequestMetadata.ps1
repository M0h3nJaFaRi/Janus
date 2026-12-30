#Requires -Version 7.0
<#
.SYNOPSIS
  Apply milestone, labels, and Janus Roadmap project v2 fields to a pull request.

.PARAMETER PullNumber
  PR number in the target repo.

.PARAMETER Preset
  Optional batch/slice key from docs/github-pr-metadata.md (e.g. M1-B2). When set, overrides -Milestone/-Labels/-Project*.

.PARAMETER Milestone
  GitHub milestone title (repo milestones).

.PARAMETER Labels
  Label names to add (idempotent add).

.PARAMETER ProjectStatus
  Janus Roadmap single-select Status (default In Review).

.PARAMETER ProjectArea
  Janus Roadmap single-select Area (default Ledger).
#>
[CmdletBinding(DefaultParameterSetName = 'Explicit')]
param(
    [Parameter(Mandatory)]
    [Alias('PullRequestNumber')]
    [int]$PullNumber,

    [Parameter(ParameterSetName = 'Preset', Mandatory)]
    [ValidateSet(
        'M0-S0', 'M0-S1', 'M0-S2', 'M0-S3', 'M0-S4', 'M0-S5', 'M0-S6', 'M0-S7',
        'M1-B1', 'M1-B2', 'M1-B3', 'M1-B4', 'M1-B5',
        'M2-B1', 'M2-B2', 'M2-B3', 'M2-B4', 'M2-B5', 'M2-B6',
        'M3-B1', 'M3-B2', 'M3-B3', 'M3-B4', 'M3-B5', 'M3-B6', 'M3-B7', 'M3-B8',
        'M4-B1', 'M4-B2', 'M4-B3', 'M4-B4', 'M4-B5', 'M4-B6', 'M4-B7', 'M4-B8',
        'M5-B1', 'M5-B2', 'M5-B3', 'M5-B4', 'M5-B5', 'M5-B6',
        'M6-B1', 'M6-B2', 'M6-B3', 'M6-B4', 'M6-B5',
        'M7-B1', 'M7-B2', 'M7-B3'
    )]
    [string]$Preset,

    [Parameter(ParameterSetName = 'Explicit')]
    [string]$Milestone = 'M2 — Core Ledger',

    [Parameter(ParameterSetName = 'Explicit')]
    [string[]]$Labels = @('type:feat', 'area:ledger', 'priority:p1-high', 'status:in-review'),

    [Parameter(ParameterSetName = 'Explicit')]
    [string]$ProjectStatus = 'In Review',

    [Parameter(ParameterSetName = 'Explicit')]
    [string]$ProjectArea = 'Ledger',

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
else {
    Initialize-GitHubRepoProfile
}

$script:JanusProjectNumber = 3

$Presets = @{
    'M1-B2' = @{
        Milestone     = 'M2 — Core Ledger'
        Labels        = @(
            'type:feat', 'area:ledger', 'area:ingestion', 'area: database', 'area: domain',
            'area: application', 'area: api', 'host: api', 'priority:p1-high', 'status:in-review'
        )
        ProjectArea   = 'Ledger'
        ProjectStatus = 'In Review'
    }
    'M1-B1' = @{
        Milestone     = 'M2 — Core Ledger'
        Labels        = @('type:feat', 'area:ledger', 'area: database', 'area: application', 'area: api', 'host: api', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Ledger'
        ProjectStatus = 'In Review'
    }
    'M1-B3' = @{
        Milestone     = 'M2 — Core Ledger'
        Labels        = @('type:feat', 'area:ledger', 'area:reporting', 'area: database', 'area: application', 'area: api', 'host: api', 'host: scheduler', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Reporting'
        ProjectStatus = 'In Review'
    }
    'M1-B4' = @{
        Milestone     = 'M2 — Core Ledger'
        Labels        = @('type:feat', 'area:platform', 'area: api', 'area: application', 'host: api', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Platform'
        ProjectStatus = 'In Review'
    }
    'M1-B5' = @{
        Milestone     = 'M2 — Core Ledger'
        Labels        = @('type:test', 'area:ingestion', 'area:ledger', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Ledger'
        ProjectStatus = 'In Review'
    }
    'M2-B1' = @{
        Milestone     = 'M4 — Budgeting & Planning'
        Labels        = @('type:feat', 'type:docs', 'area:budgeting', 'area:ledger', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Budgeting'
        ProjectStatus = 'In Review'
    }
    'M2-B2' = @{
        Milestone     = 'M4 — Budgeting & Planning'
        Labels        = @('type:feat', 'area:budgeting', 'area:ledger', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Budgeting'
        ProjectStatus = 'In Review'
    }
    'M2-B3' = @{
        Milestone     = 'M4 — Budgeting & Planning'
        Labels        = @('type:feat', 'area:budgeting', 'type:test', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Budgeting'
        ProjectStatus = 'In Review'
    }
    'M2-B4' = @{
        Milestone     = 'M4 — Budgeting & Planning'
        Labels        = @('type:feat', 'area:ledger', 'area:budgeting', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'host: scheduler', 'type:test', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Budgeting'
        ProjectStatus = 'In Review'
    }
    'M2-B5' = @{
        Milestone     = 'M4 — Budgeting & Planning'
        Labels        = @('type:feat', 'area:ledger', 'area:budgeting', 'area:platform', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Budgeting'
        ProjectStatus = 'In Review'
    }
    'M2-B6' = @{
        Milestone     = 'M4 — Budgeting & Planning'
        Labels        = @('type:feat', 'area:reporting', 'area:budgeting', 'area:ledger', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Reporting'
        ProjectStatus = 'In Review'
    }
    'M3-B1' = @{
        Milestone     = 'M3 — Obligations'
        Labels        = @('type:feat', 'type:docs', 'area:obligations', 'area:ledger', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Obligations'
        ProjectStatus = 'In Review'
    }
    'M3-B2' = @{
        Milestone     = 'M3 — Obligations'
        Labels        = @('type:feat', 'area:obligations', 'area:ledger', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Obligations'
        ProjectStatus = 'In Review'
    }
    'M3-B3' = @{
        Milestone     = 'M3 — Obligations'
        Labels        = @('type:feat', 'area:obligations', 'area:ledger', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Obligations'
        ProjectStatus = 'In Review'
    }
    'M3-B4' = @{
        Milestone     = 'M3 — Obligations'
        Labels        = @('type:feat', 'area:obligations', 'area:ledger', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Obligations'
        ProjectStatus = 'In Review'
    }
    'M3-B5' = @{
        Milestone     = 'M3 — Obligations'
        Labels        = @('type:feat', 'area:obligations', 'area:ledger', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Obligations'
        ProjectStatus = 'In Review'
    }
    'M3-B6' = @{
        Milestone     = 'M3 — Obligations'
        Labels        = @('type:feat', 'area:obligations', 'area:platform', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'host: scheduler', 'type:test', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Obligations'
        ProjectStatus = 'In Review'
    }
    'M3-B7' = @{
        Milestone     = 'M3 — Obligations'
        Labels        = @('type:feat', 'area:obligations', 'area:planning', 'area:ledger', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Obligations'
        ProjectStatus = 'In Review'
    }
    'M3-B8' = @{
        Milestone     = 'M3 — Obligations'
        Labels        = @('type:feat', 'area:obligations', 'area: api', 'host: api', 'type:test', 'type:docs', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Obligations'
        ProjectStatus = 'In Review'
    }
    'M4-B1' = @{
        Milestone     = 'M5 — Assets & Projects'
        Labels        = @('type:feat', 'type:docs', 'area:assets', 'area:ledger', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p2-medium', 'status:in-review')
        ProjectArea   = 'Assets'
        ProjectStatus = 'In Review'
    }
    'M4-B2' = @{
        Milestone     = 'M5 — Assets & Projects'
        Labels        = @('type:feat', 'type:docs', 'area:assets', 'area:ledger', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p2-medium', 'status:in-review')
        ProjectArea   = 'Assets'
        ProjectStatus = 'In Review'
    }
    'M4-B3' = @{
        Milestone     = 'M5 — Assets & Projects'
        Labels        = @('type:feat', 'type:docs', 'area:assets', 'area:ledger', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'host: scheduler', 'type:test', 'priority:p2-medium', 'status:in-review')
        ProjectArea   = 'Assets'
        ProjectStatus = 'In Review'
    }
    'M4-B4' = @{
        Milestone     = 'M5 — Assets & Projects'
        Labels        = @('type:feat', 'type:docs', 'area:assets', 'area:ledger', 'area:reporting', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p2-medium', 'status:in-review')
        ProjectArea   = 'Assets'
        ProjectStatus = 'In Review'
    }
    'M4-B5' = @{
        Milestone     = 'M5 — Assets & Projects'
        Labels        = @('type:feat', 'type:docs', 'area:assets', 'area:ledger', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p2-medium', 'status:in-review')
        ProjectArea   = 'Assets'
        ProjectStatus = 'In Review'
    }
    'M4-B6' = @{
        Milestone     = 'M5 — Assets & Projects'
        Labels        = @('type:feat', 'type:docs', 'area:ledger', 'area:budgeting', 'area:assets', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p2-medium', 'status:in-review')
        ProjectArea   = 'Assets'
        ProjectStatus = 'In Review'
    }
    'M4-B7' = @{
        Milestone     = 'M5 — Assets & Projects'
        Labels        = @('type:feat', 'type:docs', 'area:assets', 'area:ledger', 'area:reporting', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'type:test', 'priority:p2-medium', 'status:in-review')
        ProjectArea   = 'Assets'
        ProjectStatus = 'In Review'
    }
    'M4-B8' = @{
        Milestone     = 'M5 — Assets & Projects'
        Labels        = @('type:test', 'type:docs', 'area:assets', 'area:ledger', 'area:reporting', 'area: domain', 'area: application', 'priority:p2-medium', 'status:in-review')
        ProjectArea   = 'Assets'
        ProjectStatus = 'In Review'
    }
    'M5-B1' = @{
        Milestone     = $null
        Labels        = @(
            'type:feat', 'type:docs', 'type:test', 'area:ingestion', 'area: domain', 'area: application',
            'area: api', 'host: api', 'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Ingestion'
        ProjectStatus = 'In Review'
    }
    'M5-B2' = @{
        Milestone     = $null
        Labels        = @(
            'type:feat', 'type:docs', 'type:test', 'area:ingestion', 'area:ledger', 'area: domain', 'area: application',
            'area: database', 'area: api', 'host: api', 'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Ingestion'
        ProjectStatus = 'In Review'
    }
    'M5-B3' = @{
        Milestone     = $null
        Labels        = @(
            'type:feat', 'type:docs', 'type:test', 'area:ingestion', 'area:ledger', 'area: domain', 'area: application',
            'area: database', 'area: api', 'host: api', 'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Ingestion'
        ProjectStatus = 'In Review'
    }
    'M5-B4' = @{
        Milestone     = $null
        Labels        = @(
            'type:feat', 'type:docs', 'type:test', 'area:ledger', 'area: domain', 'area: application',
            'area: database', 'area: api', 'host: api', 'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Ledger'
        ProjectStatus = 'In Review'
    }
    'M5-B5' = @{
        Milestone     = $null
        Labels        = @(
            'type:feat', 'type:docs', 'type:test', 'area:platform', 'area: domain', 'area: application',
            'area: database', 'area: api', 'host: api', 'host: scheduler', 'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Platform'
        ProjectStatus = 'In Review'
    }
    'M5-B6' = @{
        Milestone     = $null
        Labels        = @(
            'type:feat', 'type:docs', 'type:test', 'area:platform', 'area: application',
            'area: database', 'area: api', 'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Platform'
        ProjectStatus = 'In Review'
    }
    'M6-B1' = @{
        Milestone     = $null
        Labels        = @(
            'type:feat', 'type:docs', 'type:test', 'area:collaboration', 'area: application',
            'area: database', 'area: api', 'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Collaboration'
        ProjectStatus = 'In Review'
    }
    'M6-B2' = @{
        Milestone     = $null
        Labels        = @(
            'type:feat', 'type:docs', 'type:test', 'area:collaboration', 'area: application',
            'area: database', 'area: api', 'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Collaboration'
        ProjectStatus = 'In Review'
    }
    'M6-B3' = @{
        Milestone     = $null
        Labels        = @(
            'type:feat', 'type:docs', 'type:test', 'area:collaboration', 'area: application',
            'area: database', 'area: api', 'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Collaboration'
        ProjectStatus = 'In Review'
    }
    'M6-B4' = @{
        Milestone     = $null
        Labels        = @(
            'type:feat', 'type:docs', 'type:test', 'area:collaboration', 'area:budgeting', 'area:reporting',
            'area: application', 'area: database', 'area: api', 'host: api', 'host: scheduler',
            'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Collaboration'
        ProjectStatus = 'In Review'
    }
    'M6-B5' = @{
        Milestone     = $null
        Labels        = @(
            'type:test', 'type:docs', 'area:collaboration', 'area:budgeting', 'area:reporting',
            'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Collaboration'
        ProjectStatus = 'In Review'
    }
    'M7-B1' = @{
        Milestone     = 'M7 — Production Readiness'
        Labels        = @(
            'type:feat', 'type:docs', 'type:test', 'area:assets', 'area:reporting', 'area:ledger',
            'area: domain', 'area: application', 'area: api', 'host: api',
            'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Assets'
        ProjectStatus = 'In Review'
    }
    'M7-B2' = @{
        Milestone     = 'M7 — Production Readiness'
        Labels        = @(
            'type:feat', 'type:docs', 'type:test', 'area:ledger', 'area:reporting', 'area:platform',
            'area: domain', 'area: application', 'area: api', 'host: api',
            'priority:p2-medium', 'status:in-review'
        )
        ProjectArea   = 'Platform'
        ProjectStatus = 'In Review'
    }
    'M7-B3' = @{
        Milestone     = 'M7 — Production Readiness'
        Labels        = @('type:docs', 'area:platform', 'priority:p3-low', 'status:in-review')
        ProjectArea   = 'Platform'
        ProjectStatus = 'In Review'
    }
}

if ($PSCmdlet.ParameterSetName -eq 'Preset') {
    if (-not $Presets.ContainsKey($Preset)) {
        throw "Preset '$Preset' is not defined in this script yet; use -Milestone/-Labels explicitly or extend Set-PullRequestMetadata.ps1."
    }
    $cfg = $Presets[$Preset]
    $Milestone = $cfg.Milestone
    $Labels = $cfg.Labels
    $ProjectArea = $cfg.ProjectArea
    $ProjectStatus = $cfg.ProjectStatus
}

$gh = Assert-GhAuthenticated
$pr = Invoke-GhRest -Method GET -Endpoint "repos/$script:JanusRepoSlug/pulls/$PullNumber"
$prUrl = $pr.html_url
Write-Host "[pr] #$PullNumber $prUrl" -ForegroundColor Cyan

if (-not [string]::IsNullOrWhiteSpace($Milestone)) {
    Write-Host "[pr] milestone: $Milestone"
    & $gh pr edit $PullNumber --repo $script:JanusRepoSlug --milestone $Milestone
    if ($LASTEXITCODE -ne 0) { throw 'gh pr edit milestone failed' }
}
else {
    Write-Host '[pr] milestone: (none — product M5 ingestion)'
}

if ($Labels.Count -gt 0) {
    $labelArg = ($Labels | ForEach-Object { '--add-label'; $_ })
    Write-Host "[pr] labels: $($Labels -join ', ')"
    & $gh issue edit $PullNumber --repo $script:JanusRepoSlug @labelArg
    if ($LASTEXITCODE -ne 0) { throw 'gh issue edit labels failed' }
}

Write-Host "[project] Janus Roadmap #$($script:JanusProjectNumber)"
$null = & $gh project item-add $script:JanusProjectNumber --owner $script:JanusGitHubOwner --url $prUrl 2>&1
if ($LASTEXITCODE -ne 0) {
    $err = if ($Error.Count -gt 0) { $Error[0].Exception.Message } else { 'gh project item-add failed (see gh output)' }
    if ($err -notmatch 'already') {
        Write-Host "[project] item-add note: $err (continuing if item exists)"
    }
}

function Get-ProjectContext {
    param([string]$ContentUrl)
    $q = @"
query {
  user(login: "$($script:JanusGitHubOwner)") {
    projectV2(number: $($script:JanusProjectNumber)) {
      id
      fields(first: 40) {
        nodes {
          ... on ProjectV2SingleSelectField {
            id
            name
            options { id name }
          }
        }
      }
      items(first: 50) {
        nodes {
          id
          content { ... on PullRequest { url number } ... on Issue { url number } }
        }
      }
    }
  }
}
"@
    $data = Invoke-GhGraphQl -Query $q
    if ($null -ne $data.PSObject.Properties['errors'] -and $null -ne $data.errors -and @($data.errors).Count -gt 0) {
        throw ($data.errors | ConvertTo-Json -Depth 5)
    }
    $project = $data.data.user.projectV2
    $item = $project.items.nodes | Where-Object { $_.content.url -eq $ContentUrl } | Select-Object -First 1
    return @{ Project = $project; Item = $item }
}

$resolved = Get-ProjectContext -ContentUrl $prUrl
if (-not $resolved.Item) {
    throw 'Project item not found for PR; verify project item-add and scopes (project).'
}

$projectId = $resolved.Project.id
$itemId = $resolved.Item.id

function Set-ProjectSingleSelect {
    param(
        [string]$FieldName,
        [string]$OptionName,
        [object]$ProjectNode
    )
    $field = $ProjectNode.fields.nodes | Where-Object { $_.name -eq $FieldName } | Select-Object -First 1
    if (-not $field) {
        Write-Warning "Project field '$FieldName' not found."
        return
    }
    $option = $field.options | Where-Object { $_.name -eq $OptionName } | Select-Object -First 1
    if (-not $option -and $FieldName -eq 'Status' -and $OptionName -eq 'In Review') {
        $option = $field.options | Where-Object { $_.name -eq 'In Progress' } | Select-Object -First 1
        if ($option) { Write-Host "[project] Status 'In Review' mapped to 'In Progress' (project options)." }
    }
    if (-not $option) {
        Write-Warning "Option '$OptionName' not on '$FieldName'."
        return
    }
    $mut = "mutation { updateProjectV2ItemFieldValue(input: { projectId: `"$projectId`", itemId: `"$itemId`", fieldId: `"$($field.id)`", value: { singleSelectOptionId: `"$($option.id)`" } }) { projectV2Item { id } } }"
    Invoke-GhGraphQl -Query $mut | Out-Null
    Write-Host "[project] $FieldName = $OptionName"
}

Set-ProjectSingleSelect -FieldName 'Status' -OptionName $ProjectStatus -ProjectNode $resolved.Project
Set-ProjectSingleSelect -FieldName 'Area' -OptionName $ProjectArea -ProjectNode $resolved.Project

Write-Host "Done PR #$PullNumber → https://github.com/users/$($script:JanusGitHubOwner)/projects/$($script:JanusProjectNumber)" -ForegroundColor Green