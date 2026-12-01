#Requires -Version 7.0
<#
.SYNOPSIS
  Link a GitHub Project (v2) to the target repo and seed single-select fields from the profile.

.DESCRIPTION
  GraphQL cannot create saved views — see docs/github/corequant-project-views.md (CoreQuant) or runbook.md (Janus).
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
elseif (-not $script:ProfileProjectFields -or $script:ProfileProjectFields.Count -eq 0) {
    Initialize-GitHubRepoProfile
}

$projectTitle = $script:ProfileProjectTitle

$query = @"
query {
  user(login: "$($script:JanusGitHubOwner)") { id }
  repository(owner: "$($script:JanusGitHubOwner)", name: "$($script:JanusGitHubRepo)") { id }
  viewer { login }
}
"@
$meta = Invoke-GhGraphQl -Query $query
if ($meta.errors) {
    throw ($meta.errors | ConvertTo-Json -Depth 5)
}

$ownerId = $meta.data.user.id
$repositoryId = $meta.data.repository.id

$listQuery = @"
query {
  user(login: "$($script:JanusGitHubOwner)") {
    projectsV2(first: 20) {
      nodes { id title number }
    }
  }
}
"@
$list = Invoke-GhGraphQl -Query $listQuery
$project = $list.data.user.projectsV2.nodes | Where-Object { $_.title -eq $projectTitle } | Select-Object -First 1

if (-not $project) {
    $createQuery = @"
mutation {
  createProjectV2(input: {ownerId: "$ownerId", title: "$projectTitle"}) {
    projectV2 { id title number url }
  }
}
"@
    $created = Invoke-GhGraphQl -Query $createQuery
    if ($created.errors) { throw ($created.errors | ConvertTo-Json -Depth 5) }
    $project = $created.data.createProjectV2.projectV2
    Write-Host "[project] created: $($project.title) #$($project.number)"
}
else {
    Write-Host "[project] exists: $($project.title) #$($project.number)"
}

$projectId = $project.id

$linkQuery = @"
mutation {
  linkProjectV2ToRepository(input: {projectId: "$projectId", repositoryId: "$repositoryId"}) {
    repository { nameWithOwner }
  }
}
"@
$link = Invoke-GhGraphQl -Query $linkQuery
if ($link.errors) {
    $msg = $link.errors | ForEach-Object { $_.message }
    if ($msg -notmatch 'already linked') {
        throw ($link.errors | ConvertTo-Json -Depth 5)
    }
    Write-Host '[project] repository already linked.'
}
else {
    Write-Host "[project] linked repo $script:JanusRepoSlug"
}

function Ensure-ProjectSingleSelectField {
    param(
        [string]$FieldName,
        [string[]]$Options
    )
    $fieldsQuery = @"
query {
  node(id: "$projectId") {
    ... on ProjectV2 {
      fields(first: 50) {
        nodes {
          ... on ProjectV2SingleSelectField { id name options { id name } }
          ... on ProjectV2Field { id name }
        }
      }
    }
  }
}
"@
    $fields = Invoke-GhGraphQl -Query $fieldsQuery
    $existing = $fields.data.node.fields.nodes | Where-Object { $_.name -eq $FieldName } | Select-Object -First 1

    $optionObjects = $Options | ForEach-Object {
        $color = switch -Regex ($_) {
            '^Blocked' { 'RED' }
            '^Done' { 'GREEN' }
            '^In Review' { 'YELLOW' }
            '^In Progress' { 'ORANGE' }
            '^Metals' { 'GRAY' }
            default { 'GRAY' }
        }
        "{ name: \"$_\", color: $color, description: \"\" }"
    }
    $optionsLiteral = $optionObjects -join ', '

    if (-not $existing) {
        $mut = @"
mutation {
  createProjectV2Field(input: {
    projectId: "$projectId",
    dataType: SINGLE_SELECT,
    name: "$FieldName",
    singleSelectOptions: [$optionsLiteral]
  }) {
    projectV2Field { ... on ProjectV2SingleSelectField { id name } }
  }
}
"@
        Invoke-GhGraphQl -Query $mut | Out-Null
        Write-Host "[project] field created: $FieldName"
    }
    else {
        Write-Host "[project] field exists: $FieldName"
    }
}

foreach ($field in $script:ProfileProjectFields) {
    Ensure-ProjectSingleSelectField -FieldName $field.Name -Options $field.Options
}

$viewsDoc = if ($script:ProfileName -eq 'CoreQuant') {
    'docs/github/corequant-project-views.md'
} else {
    'docs/github/runbook.md'
}

Write-Host @"

Project v2 base setup complete ($script:ProfileName). Configure saved views in GitHub UI:
  $viewsDoc

Project URL: https://github.com/users/$($script:JanusGitHubOwner)/projects/$($project.number)
"@