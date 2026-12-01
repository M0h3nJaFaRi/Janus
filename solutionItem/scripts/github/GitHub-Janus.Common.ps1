#Requires -Version 7.0
# Shared helpers for Janus GitHub automation (labels, milestones, rulesets, environments, projects).

Set-StrictMode -Version Latest

$script:JanusGitHubOwner = 'M0h3nJaFaRi'
$script:JanusGitHubRepo = 'Janus'
$script:JanusRepoSlug = "$script:JanusGitHubOwner/$script:JanusGitHubRepo"
$script:JanusStatusCheckContext = 'build and test'

$script:ProfileName = 'Janus'
$script:ProfileProjectTitle = 'Janus Roadmap'
$script:ProfileLabels = @()
$script:ProfileMilestones = @()
$script:ProfileProjectFields = @()

function Initialize-GitHubRepoProfile {
    param(
        [ValidateSet('Janus', 'CoreQuant')]
        [string]$Profile = $(if ($env:JANUS_GITHUB_PROFILE) { $env:JANUS_GITHUB_PROFILE } else { 'Janus' })
    )

    $profileFile = Join-Path $PSScriptRoot "profiles/$Profile.ps1"
    if (-not (Test-Path -LiteralPath $profileFile)) {
        throw "Unknown profile '$Profile'. Expected Janus or CoreQuant."
    }

    . $profileFile

    if ($Profile -eq 'CoreQuant') {
        $script:JanusGitHubRepo = 'CoreQuant'
    }
    else {
        $script:JanusGitHubRepo = 'Janus'
    }
    $script:JanusRepoSlug = "$script:JanusGitHubOwner/$script:JanusGitHubRepo"

    Write-Host "[profile] $script:ProfileName -> $script:JanusRepoSlug" -ForegroundColor Cyan
}

function Get-GhExecutable {
    $gh = Get-Command gh -ErrorAction SilentlyContinue
    if (-not $gh) {
        throw @"
GitHub CLI (gh) was not found on PATH.
Install: https://cli.github.com/
Then authenticate with repo admin scope:
  gh auth login -h github.com -p https -s repo,admin:repo_hook,project,workflow
"@
    }
    return $gh.Source
}

function Assert-GhAuthenticated {
    $gh = Get-GhExecutable
    $null = & $gh auth status 2>&1
    if ($LASTEXITCODE -ne 0) {
        throw @"
gh is not authenticated. Run:
  gh auth login -h github.com -p https -s repo,admin:repo_hook,project,workflow
Verify:
  gh auth status
"@
    }
    return $gh
}

function Invoke-GhRest {
    param(
        [Parameter(Mandatory)][string]$Method,
        [Parameter(Mandatory)][string]$Endpoint,
        [string]$InputPath,
        [hashtable]$Fields
    )
    $gh = Assert-GhAuthenticated
    $args = @('api', '-X', $Method, $Endpoint)
    if ($InputPath) {
        $args += '--input'
        $args += $InputPath
    }
    if ($Fields) {
        foreach ($kv in $Fields.GetEnumerator()) {
            $args += '-f'
            $args += "$($kv.Key)=$($kv.Value)"
        }
    }
    $raw = & $gh @args 2>&1
    if ($LASTEXITCODE -ne 0) {
        throw "gh api failed ($Method $Endpoint): $raw"
    }
    if ([string]::IsNullOrWhiteSpace($raw)) {
        return $null
    }
  return $raw | ConvertFrom-Json
}

function Invoke-GhGraphQl {
    param([Parameter(Mandatory)][string]$Query)
    $gh = Assert-GhAuthenticated
    $bodyPath = Join-Path $env:TEMP "janus-graphql-$(New-Guid).json"
    try {
        @{ query = $Query } | ConvertTo-Json -Compress | Set-Content -Path $bodyPath -Encoding utf8NoBOM
        $raw = & $gh api graphql --input $bodyPath 2>&1
        if ($LASTEXITCODE -ne 0) {
            throw "gh api graphql failed: $raw"
        }
        return $raw | ConvertFrom-Json
    }
    finally {
        Remove-Item -Force $bodyPath -ErrorAction SilentlyContinue
    }
}

function Get-RepoLabels {
    $all = [System.Collections.Generic.List[object]]::new()
    $page = 1
    while ($true) {
        $batch = Invoke-GhRest -Method GET -Endpoint "repos/$script:JanusRepoSlug/labels?per_page=100&page=$page"
        if (-not $batch -or $batch.Count -eq 0) { break }
        foreach ($item in $batch) { $all.Add($item) }
        if ($batch.Count -lt 100) { break }
        $page++
    }
    return $all
}

function Ensure-RepoLabel {
    param(
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)][string]$Color,
        [string]$Description = ''
    )
    $color = $Color.TrimStart('#').ToLowerInvariant()
    if ($color.Length -ne 6) {
        throw "Label '$Name': color must be 6 hex digits (no #)."
    }
    $existing = Get-RepoLabels | Where-Object { $_.name -eq $Name } | Select-Object -First 1
    if (-not $existing) {
        $path = Join-Path $env:TEMP "janus-label-$(New-Guid).json"
        try {
            @{ name = $Name; color = $color; description = $Description } | ConvertTo-Json | Set-Content $path -Encoding utf8NoBOM
            Invoke-GhRest -Method POST -Endpoint "repos/$script:JanusRepoSlug/labels" -InputPath $path | Out-Null
            Write-Host "[label] created: $Name"
            return 'created'
        }
        finally {
            Remove-Item -Force $path -ErrorAction SilentlyContinue
        }
    }
    if ($existing.color -ne $color -or ($existing.description ?? '') -ne $Description) {
        Invoke-GhRest -Method PATCH -Endpoint "repos/$script:JanusRepoSlug/labels/$([uri]::EscapeDataString($Name))" -Fields @{
            color = $color
            description = $Description
        } | Out-Null
        Write-Host "[label] updated: $Name"
        return 'updated'
    }
    Write-Host "[label] ok: $Name"
    return 'unchanged'
}

function Get-RepoMilestones {
    $all = [System.Collections.Generic.List[object]]::new()
    foreach ($state in @('open', 'closed')) {
        $page = 1
        while ($true) {
            $batch = Invoke-GhRest -Method GET -Endpoint "repos/$script:JanusRepoSlug/milestones?state=$state&per_page=100&page=$page"
            if (-not $batch -or $batch.Count -eq 0) { break }
            foreach ($item in $batch) { $all.Add($item) }
            if ($batch.Count -lt 100) { break }
            $page++
        }
    }
    return $all
}

function Ensure-RepoMilestone {
    param(
        [Parameter(Mandatory)][string]$Title,
        [string]$Description = '',
        [string]$DueOn
    )
    $existing = Get-RepoMilestones | Where-Object { $_.title -eq $Title } | Select-Object -First 1
    $path = Join-Path $env:TEMP "janus-milestone-$(New-Guid).json"
    try {
        $body = @{
            title = $Title
            description = $Description
            state = 'open'
        }
        if ($DueOn) {
            $body['due_on'] = $DueOn
        }
        $body | ConvertTo-Json | Set-Content $path -Encoding utf8NoBOM
        if (-not $existing) {
            Invoke-GhRest -Method POST -Endpoint "repos/$script:JanusRepoSlug/milestones" -InputPath $path | Out-Null
            Write-Host "[milestone] created: $Title"
            return 'created'
        }
        Invoke-GhRest -Method PATCH -Endpoint "repos/$script:JanusRepoSlug/milestones/$($existing.number)" -InputPath $path | Out-Null
        Write-Host "[milestone] updated: $Title"
        return 'updated'
    }
    finally {
        Remove-Item -Force $path -ErrorAction SilentlyContinue
    }
}

function Get-RepoRulesets {
    return Invoke-GhRest -Method GET -Endpoint "repos/$script:JanusRepoSlug/rulesets"
}

function Ensure-RepoRuleset {
    param(
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)][hashtable]$Body
    )
    $Body['name'] = $Name
    $existing = Get-RepoRulesets | Where-Object { $_.name -eq $Name } | Select-Object -First 1
    $path = Join-Path $env:TEMP "janus-ruleset-$(New-Guid).json"
    try {
        $Body | ConvertTo-Json -Depth 12 | Set-Content $path -Encoding utf8NoBOM
        if ($existing) {
            Invoke-GhRest -Method PUT -Endpoint "repos/$script:JanusRepoSlug/rulesets/$($existing.id)" -InputPath $path | Out-Null
            Write-Host "[ruleset] updated: $Name (id=$($existing.id))"
            return $existing.id
        }
        $created = Invoke-GhRest -Method POST -Endpoint "repos/$script:JanusRepoSlug/rulesets" -InputPath $path
        Write-Host "[ruleset] created: $Name (id=$($created.id))"
        return $created.id
    }
    finally {
        Remove-Item -Force $path -ErrorAction SilentlyContinue
    }
}

function Enable-RepoAutoMerge {
    Write-Host "Enabling allow_auto_merge on $script:JanusRepoSlug ..."
    Invoke-GhRest -Method PATCH -Endpoint "repos/$script:JanusRepoSlug" -Fields @{ allow_auto_merge = 'true' } | Out-Null
}