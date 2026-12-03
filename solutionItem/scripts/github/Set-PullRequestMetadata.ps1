#Requires -Version 7.0
<#
.SYNOPSIS
  Apply milestone, labels, and GitHub Project v2 (Janus Roadmap) fields to one pull request.

.EXAMPLE
  ./Set-PullRequestMetadata.ps1 -PullNumber 26 `
    -Milestone 'M2 — Core Ledger' `
    -Labels @('type:feat','area:ledger','area:ingestion','priority:p1-high','status:in-review') `
    -ProjectStatus 'In Review' -ProjectArea 'Ledger'
#>
[CmdletBinding(SupportsShouldProcess = $true, DefaultParameterSetName = 'Explicit')]
param(
    [Parameter(Mandatory)]
    [int]$PullNumber,

    [string]$Milestone,

    [string[]]$Labels = @(),

    [string]$ProjectStatus,

    [string]$ProjectArea,

    [ValidateSet('Janus', 'CoreQuant')]
    [string]$Profile,

    [Parameter(ParameterSetName = 'Preset', Mandatory)]
    [ValidateSet('M1-B1', 'M1-B2', 'M1-B3', 'M1-B4', 'M1-B5')]
    [string]$Preset
)

$Presets = @{
    'M1-B1' = @{
        Milestone     = 'M2 — Core Ledger'
        Labels        = @('type:feat', 'area:ledger', 'area: database', 'area: application', 'area: api', 'host: api', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Ledger'
        ProjectStatus = 'In Review'
    }
    'M1-B2' = @{
        Milestone     = 'M2 — Core Ledger'
        Labels        = @('type:feat', 'area:ledger', 'area:ingestion', 'area: database', 'area: domain', 'area: application', 'area: api', 'host: api', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Ledger'
        ProjectStatus = 'In Review'
    }
    'M1-B3' = @{
        Milestone     = 'M2 — Core Ledger'
        Labels        = @('type:feat', 'area:ledger', 'area:reporting', 'area: database', 'area: application', 'area: api', 'host: api', 'host: scheduler', 'priority:p1-high', 'status:in-review')
        ProjectArea   = 'Reporting'
        ProjectStatus = 'In Review'
    }
}

if ($PSCmdlet.ParameterSetName -eq 'Preset') {
    if (-not $Presets.ContainsKey($Preset)) {
        throw "Preset '$Preset' is not defined in Set-PullRequestMetadata.ps1."
    }
    $cfg = $Presets[$Preset]
    $Milestone = $cfg.Milestone
    $Labels = $cfg.Labels
    $ProjectArea = $cfg.ProjectArea
    $ProjectStatus = $cfg.ProjectStatus
}

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Test-GhGraphQlErrors {
    param($Response)
    if ($null -eq $Response) { return $false }
    if (-not ($Response.PSObject.Properties.Name -contains 'errors')) { return $false }
    return $null -ne $Response.errors -and @($Response.errors).Count -gt 0
}

function Assert-GhGraphQlOk {
    param($Response)
    if (Test-GhGraphQlErrors $Response) {
        throw ($Response.errors | ConvertTo-Json -Depth 5)
    }
}

$here = $PSScriptRoot
. (Join-Path $here 'GitHub-Janus.Common.ps1')

if ($Profile) {
    Initialize-GitHubRepoProfile -Profile $Profile
}
else {
    Initialize-GitHubRepoProfile
}

$gh = Assert-GhAuthenticated
$repo = $script:JanusRepoSlug
$projectTitle = $script:ProfileProjectTitle

function Invoke-GhJson {
    param([Parameter(Mandatory)][string[]]$GhArguments)
    $stdout = & $gh @GhArguments 2>$null
    if ($LASTEXITCODE -ne 0) {
        $stderr = & $gh @GhArguments 2>&1 1>$null
        throw "gh $($GhArguments -join ' ') failed: $stderr"
    }
    if ([string]::IsNullOrWhiteSpace($stdout)) {
        return $null
    }
    return $stdout | ConvertFrom-Json
}

function Get-PullRequestInfo {
    return Invoke-GhJson -GhArguments @(
        'pr', 'view', "$PullNumber", '--repo', $repo,
        '--json', 'id,number,title,url'
    )
}

function Set-PullRequestMilestone {
    param([string]$Title)
    if ([string]::IsNullOrWhiteSpace($Title)) { return }

    if ($PSCmdlet.ShouldProcess("PR #$PullNumber", "set milestone '$Title'")) {
        $stderr = & $gh pr edit $PullNumber --repo $repo --milestone $Title 2>&1 1>$null
        if ($LASTEXITCODE -ne 0) {
            throw "gh pr edit milestone failed: $stderr"
        }
        Write-Host "[milestone] -> $Title"
    }
    else {
        Write-Host "[whatif] milestone: $Title"
    }
}

function Add-PullRequestLabels {
    param([string[]]$LabelNames)
    foreach ($label in $LabelNames) {
        if ([string]::IsNullOrWhiteSpace($label)) { continue }

        if ($PSCmdlet.ShouldProcess("PR #$PullNumber", "add label '$label'")) {
            $stderr = & $gh issue edit $PullNumber --repo $repo --add-label $label 2>&1 1>$null
            if ($LASTEXITCODE -ne 0) {
                $text = "$stderr"
                if ($text -match 'already has') {
                    Write-Host "[label] ok (present): $label"
                    continue
                }
                throw "gh issue edit label '$label' failed: $stderr"
            }
            Write-Host "[label] added: $label"
        }
        else {
            Write-Host "[whatif] label: $label"
        }
    }
}

function Get-UserProjectV2ByTitle {
    param([string]$Title)
    $owner = $script:JanusGitHubOwner
    $query = @"
query {
  user(login: "$owner") {
    projectsV2(first: 20) {
      nodes { id title number }
    }
  }
}
"@
    $list = Invoke-GhGraphQl -Query $query
    Assert-GhGraphQlOk $list
    $project = $list.data.user.projectsV2.nodes | Where-Object { $_.title -eq $Title } | Select-Object -First 1
    if (-not $project) {
        throw "Project v2 '$Title' was not found for user $owner. Run Apply-Project.ps1 first."
    }
    return $project
}

function Get-ProjectV2SingleSelectField {
    param(
        [string]$ProjectId,
        [string]$FieldName
    )
    $query = @"
query {
  node(id: "$ProjectId") {
    ... on ProjectV2 {
      fields(first: 50) {
        nodes {
          ... on ProjectV2SingleSelectField {
            id
            name
            options { id name }
          }
        }
      }
    }
  }
}
"@
    $fields = Invoke-GhGraphQl -Query $query
    Assert-GhGraphQlOk $fields
    $field = $null
    foreach ($node in $fields.data.node.fields.nodes) {
        $name = $node | Select-Object -ExpandProperty name -ErrorAction SilentlyContinue
        if ($name -eq $FieldName) {
            $field = $node
            break
        }
    }
    if (-not $field) {
        throw "Project field '$FieldName' not found. Run Apply-Project.ps1."
    }
    return $field
}

function Get-ProjectV2ItemIdForContent {
    param(
        [string]$ProjectId,
        [string]$ContentNodeId
    )
    $afterClause = ''
    while ($true) {
        $query = @"
query {
  node(id: "$ProjectId") {
    ... on ProjectV2 {
      items(first: 100$afterClause) {
        pageInfo { hasNextPage endCursor }
        nodes {
          id
          content { ... on Issue { id } ... on PullRequest { id } }
        }
      }
    }
  }
}
"@
        $page = Invoke-GhGraphQl -Query $query
        Assert-GhGraphQlOk $page
        $items = $page.data.node.items
        foreach ($node in $items.nodes) {
            if ($null -eq $node.content) { continue }
            $contentId = $node.content | Select-Object -ExpandProperty id -ErrorAction SilentlyContinue
            if ($contentId -eq $ContentNodeId) { return $node.id }
        }
        if (-not $items.pageInfo.hasNextPage) { return $null }
        $cursor = $items.pageInfo.endCursor
        $afterClause = ", after: `"$cursor`""
    }
}

function Add-ProjectV2Item {
    param(
        [string]$ProjectId,
        [string]$ContentNodeId
    )
    $mut = @"
mutation {
  addProjectV2ItemById(input: {projectId: "$ProjectId", contentId: "$ContentNodeId"}) {
    item { id }
  }
}
"@
    $result = Invoke-GhGraphQl -Query $mut
    if (Test-GhGraphQlErrors $result) {
        $msg = ($result.errors | ForEach-Object { $_.message }) -join '; '
        if ($msg -match 'already exists') {
            Write-Host '[project] item already on project.'
            return $null
        }
        throw ($result.errors | ConvertTo-Json -Depth 5)
    }
    Write-Host '[project] added PR to project.'
    return $result.data.addProjectV2ItemById.item.id
}

function Resolve-ProjectV2Option {
    param(
        [object]$Field,
        [string]$OptionName,
        [string]$FieldName
    )
    foreach ($o in $Field.options) {
        if ($o.name -eq $OptionName) { return $o }
    }
    if ($FieldName -eq 'Status' -and $OptionName -eq 'In Review') {
        foreach ($o in $Field.options) {
            if ($o.name -eq 'In Progress') {
                Write-Host "[project] Status 'In Review' not on project; using 'In Progress' (run Apply-Project.ps1 to add options)."
                return $o
            }
        }
    }
    return $null
}

function Set-ProjectV2SingleSelectValue {
    param(
        [string]$ProjectId,
        [string]$ItemId,
        [string]$FieldId,
        [string]$OptionId,
        [string]$FieldName,
        [string]$OptionName
    )
    $mut = @"
mutation {
  updateProjectV2ItemFieldValue(
    input: {
      projectId: "$ProjectId"
      itemId: "$ItemId"
      fieldId: "$FieldId"
      value: { singleSelectOptionId: "$OptionId" }
    }
  ) {
    projectV2Item { id }
  }
}
"@
    $result = Invoke-GhGraphQl -Query $mut
    Assert-GhGraphQlOk $result
    Write-Host "[project] $FieldName = $OptionName"
}

function Assert-ProfileSingleSelectValue {
    param(
        [string]$FieldName,
        [string]$Value
    )
    if ([string]::IsNullOrWhiteSpace($Value)) { return }
    $fieldDef = $script:ProfileProjectFields | Where-Object { $_.Name -eq $FieldName } | Select-Object -First 1
    if (-not $fieldDef) {
        throw "Profile has no project field '$FieldName'."
    }
    if ($fieldDef.Options -notcontains $Value) {
        throw "Invalid $FieldName '$Value'. Allowed: $($fieldDef.Options -join ', ')"
    }
}

Assert-ProfileSingleSelectValue -FieldName 'Status' -Value $ProjectStatus
Assert-ProfileSingleSelectValue -FieldName 'Area' -Value $ProjectArea

$pr = Get-PullRequestInfo
Write-Host "[pr] #$($pr.number) $($pr.url)"

Set-PullRequestMilestone -Title $Milestone
Add-PullRequestLabels -LabelNames $Labels

$needsProject = -not [string]::IsNullOrWhiteSpace($ProjectStatus) -or -not [string]::IsNullOrWhiteSpace($ProjectArea)
if (-not $needsProject) {
    Write-Host '[done] (no project fields requested)'
    return
}

if (-not $PSCmdlet.ShouldProcess("PR #$PullNumber", "update $projectTitle project fields")) {
    Write-Host "[whatif] project Status=$ProjectStatus Area=$ProjectArea"
    return
}

$project = Get-UserProjectV2ByTitle -Title $projectTitle
$projectId = $project.id

$itemId = Get-ProjectV2ItemIdForContent -ProjectId $projectId -ContentNodeId $pr.id
if (-not $itemId) {
    $itemId = Add-ProjectV2Item -ProjectId $projectId -ContentNodeId $pr.id
    if (-not $itemId) {
        $itemId = Get-ProjectV2ItemIdForContent -ProjectId $projectId -ContentNodeId $pr.id
    }
}
else {
    Write-Host '[project] item already on project.'
}

if (-not $itemId) {
    throw 'Could not resolve project item id for this pull request.'
}

if (-not [string]::IsNullOrWhiteSpace($ProjectStatus)) {
    $statusField = Get-ProjectV2SingleSelectField -ProjectId $projectId -FieldName 'Status'
    $opt = Resolve-ProjectV2Option -Field $statusField -OptionName $ProjectStatus -FieldName 'Status'
    if (-not $opt) { throw "Status option '$ProjectStatus' not found on project." }
    Set-ProjectV2SingleSelectValue -ProjectId $projectId -ItemId $itemId -FieldId $statusField.id `
        -OptionId $opt.id -FieldName 'Status' -OptionName $opt.name
}

if (-not [string]::IsNullOrWhiteSpace($ProjectArea)) {
    $areaField = Get-ProjectV2SingleSelectField -ProjectId $projectId -FieldName 'Area'
    $opt = Resolve-ProjectV2Option -Field $areaField -OptionName $ProjectArea -FieldName 'Area'
    if (-not $opt) { throw "Area option '$ProjectArea' not found on project." }
    Set-ProjectV2SingleSelectValue -ProjectId $projectId -ItemId $itemId -FieldId $areaField.id `
        -OptionId $opt.id -FieldName 'Area' -OptionName $ProjectArea
}

Write-Host "[done] https://github.com/users/$($script:JanusGitHubOwner)/projects/$($project.number)" -ForegroundColor Green