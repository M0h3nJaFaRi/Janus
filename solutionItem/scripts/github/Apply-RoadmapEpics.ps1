#Requires -Version 7.0
<#
.SYNOPSIS
  Create M0–M7 roadmap epic issues (idempotent by title) and add them to Janus Roadmap project #3.
#>
[CmdletBinding()]
param(
    [switch]$WhatIf
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$here = $PSScriptRoot
. (Join-Path $here 'GitHub-Janus.Common.ps1')
Initialize-GitHubRepoProfile

$gh = Assert-GhAuthenticated
$backlogPath = 'docs/product/janus-m0-m7-task-backlog.md'

$epics = @(
    @{
        Title = '[M0] Foundation & Platform'
        MilestoneTitle = 'M1 — Foundation & Platform'
        Labels = @('type:feat', 'area:platform', 'area:infrastructure')
        BacklogSection = 'M0 — Foundation & Platform'
        Prompt = 'prompts/M0-foundations.md'
        FeatureIds = 'IDN-01..03, LED-07..09 (backend), PLT-01, PLT-02, PLT-06 primitives, E2EE/attachment reserved'
        Tasks = @(
            'M0-T1 Resolve PROJECT_RULES P1–P7 with owner (ADR or reject)'
            'M0-T2 ADR: money, ID (UUIDv7), multi-currency posting, EF provider, scheduler'
            'M0-T3 Schema: identity/workspace + ledger core + audit/change_log'
            'M0-T4 Double-entry engine + invariants + property tests'
            'M0-T5 Multi-currency + rates + Jalali/rial-toman (LED-09)'
            'M0-T6 Minimal ledger/member API + idempotency + ProblemDetails'
            'M0-T7 Scheduler: integrity verification job'
            'M0-T8 CI + architecture tests + persistence integration (P3/P5)'
            'M0-T9 docker-compose MySQL/Redis + run README'
        )
        Acceptance = @(
            'Property-based tests prove every posted entry balances.'
            'Cross-tenant access is impossible (two-ledger tests).'
            'Soft-deleted rows never leak through queries.'
            '100% of mutating operations create audit and change-log rows.'
            'Migrations apply from scratch and are reversible in dev.'
            'README explains how to run, test, and add a module.'
        )
    }
    @{
        Title = '[M1] Simple Ledger'
        MilestoneTitle = 'M2 — Core Ledger'
        Labels = @('type:feat', 'area:ledger', 'area:ingestion', 'area:reporting')
        BacklogSection = 'M1 — Simple ledger (جایگزین اکسل)'
        Prompt = 'prompts/M1-simple-ledger.md'
        FeatureIds = 'LED-01..06, ING-01, RPT-01, RPT-02, RPT-08, PLT-04, PLT-10, CLT-01, CLT-02'
        Tasks = @(
            'M1-T1 Spec + sample Jalali/multi-currency data'
            'M1-T2 Accounts + income/expense/transfer transactions (LED-01..03)'
            'M1-T3 Category, tags, split (LED-04..06)'
            'M1-T4 Excel/CSV idempotent import (ING-01)'
            'M1-T5 Expense/income reports (RPT-01, RPT-02)'
            'M1-T6 Export Excel/PDF + backup (RPT-08, PLT-04)'
            'M1-T7 i18n fa/en in API (PLT-10)'
            'M1-T8 Client contract CLT-01/02 (API only)'
            'M1-T9 Import performance test (50k rows)'
        )
        Acceptance = @(
            'Account balances equal sum of journal lines.'
            'Re-importing the same file creates zero duplicates.'
            '50,000-row import within documented time budget.'
            'Reports match golden datasets (Jalali + multi-currency).'
            'Full export round-trip recreates the ledger.'
        )
    }
    @{
        Title = '[M2] Budgeting'
        MilestoneTitle = 'M4 — Budgeting & Planning'
        Labels = @('type:feat', 'area:budgeting', 'area:reporting')
        BacklogSection = 'M2 — Budgeting'
        Prompt = 'prompts/M2-budgeting.md'
        FeatureIds = 'BUD-01..09, LED-10, LED-12, PLT-03, RPT-03'
        Tasks = @(
            'M2-T1 ADR allocation/rollover'
            'M2-T2 Jalali BudgetPeriod + allocation'
            'M2-T3 Envelope, goals, sinking, round-up (BUD-02..09)'
            'M2-T4 Recurring transactions + generation job (LED-10)'
            'M2-T5 Credit card/BNPL (LED-12)'
            'M2-T6 Month lock (PLT-03)'
            'M2-T7 RPT-03 period comparison'
            'M2-T8 Concurrent posting tests under lock'
        )
        Acceptance = @(
            'Allocation results deterministic per documented examples.'
            'Recurring generation produces no duplicates on repeated runs.'
            'Lock enforcement tested including concurrent postings.'
            'Jalali boundary tests pass.'
        )
    }
    @{
        Title = '[M3] Obligations & Cash Flow'
        MilestoneTitle = 'M3 — Obligations'
        Labels = @('type:feat', 'area:obligations')
        BacklogSection = 'M3 — Obligations & cash flow (تمایز)'
        Prompt = 'prompts/M3-obligations-cashflow.md'
        FeatureIds = 'OBL-01..14, PLT-07'
        Tasks = @(
            'M3-T1 ADR obligation hierarchy + forecast assumptions'
            'M3-T2 Installments (OBL-01, OBL-14)'
            'M3-T3 Outgoing/incoming cheques + state machines (OBL-02, OBL-03)'
            'M3-T4 Promissory notes, guarantees (OBL-04, OBL-05)'
            'M3-T5 Chequebook + series (OBL-06, OBL-13)'
            'M3-T6 Bills, subscriptions, insurance (OBL-07..09)'
            'M3-T7 Multi-stage reminders + outbox (OBL-10, PLT-07)'
            'M3-T8 Ra''s-giri (OBL-12) + vector tests'
            'M3-T9 Cash-flow forecast engine (OBL-11) + golden scenarios'
            'M3-T10 Full Obligations API/OpenAPI'
        )
        Acceptance = @(
            'Allowed/forbidden transitions covered by tests.'
            'Ledger postings and state changes atomic (fault injection).'
            'Forecast golden scenarios pass.'
            'Reminders fire exactly once per offset under retries.'
            'Ra''s-giri matches provided vectors.'
        )
    }
    @{
        Title = '[M4] Assets & Net Worth'
        MilestoneTitle = 'M5 — Assets & Projects'
        Labels = @('type:feat', 'area:assets', 'area:reporting')
        BacklogSection = 'M4 — Assets & net worth'
        Prompt = 'prompts/M4-assets-networth.md'
        FeatureIds = 'AST-01..09, LED-11, RPT-04..07, RPT-09'
        Tasks = @(
            'M4-T1 ADR lots/FIFO + valuation As-of'
            'M4-T2 Asset register and P&L (AST-01..03)'
            'M4-T3 Portfolio FIFO (AST-04)'
            'M4-T4 Depreciation, deposit yield (AST-05, AST-06)'
            'M4-T5 Multi-basis net worth (AST-07, AST-08)'
            'M4-T6 Gold/coin (AST-09)'
            'M4-T7 LED-11 on/off budget'
            'M4-T8 Balance sheet, trends, tax reports (RPT-04..07, RPT-09)'
            'M4-T9 Golden dataset + spreadsheet parity'
        )
        Acceptance = @(
            'FIFO realized-gain vectors pass (partial disposals, fees).'
            'As-of reports stable under later/backdated edits.'
            'Net worth matches spreadsheet on golden dataset.'
            'Multi-basis conversion respects historical rates and fallbacks.'
        )
    }
    @{
        Title = '[M5] Ingestion & Automation'
        MilestoneTitle = $null
        Labels = @('type:feat', 'area:ingestion', 'area:platform')
        BacklogSection = 'M5 — Ingestion & automation'
        Prompt = 'prompts/M5-ingestion-automation.md'
        FeatureIds = 'ING-02..06, LED-14..16, PLT-05, PLT-06'
        Tasks = @(
            'M5-T1 ADR rules engine + sync conflict'
            'M5-T2 SMS pattern library (ING-02)'
            'M5-T3 Rules engine dry-run (ING-03)'
            'M5-T4 Periodic detection + reconcile + anomaly (ING-04..06)'
            'M5-T5 Payee normalize, bulk edit/undo, search (LED-14..16)'
            'M5-T6 API/webhook (PLT-05)'
            'M5-T7 Offline sync (PLT-06)'
        )
        Acceptance = @(
            'Bundled SMS templates pass sample-message tests.'
            'Rules dry-run writes nothing; real runs idempotent.'
            'Undo restores exact prior state (property tests).'
            'Sync round-trip meets documented conflict policy.'
            'Webhook retries never duplicate side effects (delivery ID).'
        )
    }
    @{
        Title = '[M6] Collaboration & Planning'
        MilestoneTitle = 'M6 — Reporting & Collaboration'
        Labels = @('type:feat', 'area:collaboration', 'area:planning', 'area:projects')
        BacklogSection = 'M6 — Collaboration & planning'
        Prompt = 'prompts/M6-collaboration-planning.md'
        FeatureIds = 'CPT-01..04, PRJ-01, PLN-01..06, BUD-10, BUD-11, RPT-10, RPT-11, IDN-03'
        Tasks = @(
            'M6-T1 ADR permission matrix'
            'M6-T2 Counterparties & loans (CPT-01)'
            'M6-T3 Shared ledger + roles (CPT-02, CPT-03, IDN-03)'
            'M6-T4 Expense splitting (CPT-04)'
            'M6-T5 Project/trip (PRJ-01)'
            'M6-T6 Planning engine read-only (PLN-01..06)'
            'M6-T7 BUD-10, BUD-11'
            'M6-T8 RPT-10 health score, RPT-11 auto summary'
            'M6-T9 Exhaustive permission + formula tests'
        )
        Acceptance = @(
            'Permission matrix verified by exhaustive tests.'
            'Formulas match documented examples.'
            'What-if runs leave DB unchanged (row counts, change-log).'
            'Settle-up produces at most participants minus one transfers.'
        )
    }
    @{
        Title = '[M7] Advanced'
        MilestoneTitle = 'M7 — Production Readiness'
        Labels = @('type:feat', 'area:assets', 'area:reporting', 'area:platform')
        BacklogSection = 'M7 — Advanced (ترک‌های جدا)'
        Prompt = 'prompts/M7-advanced.md'
        FeatureIds = 'AST-10..13, LED-13, RPT-12, PLT-08; PLT-09 E2EE, ING-07 OCR, DOC-01 (design/blocked)'
        Tasks = @(
            'M7-T1 XIRR and benchmarks (AST-10)'
            'M7-T2 Allocation/rebalancing (AST-11)'
            'M7-T3 Portfolio income (AST-12)'
            'M7-T4 Retirement simulation (AST-13)'
            'M7-T5 Custom fields (LED-13)'
            'M7-T6 Report builder (RPT-12)'
            'M7-T7 Educational content API (PLT-08)'
            'M7-T8 ADR-only for E2EE/OCR/DOC'
        )
        Acceptance = @(
            'ADRs for each irreversible choice in scope tracks.'
            'Tests and OpenAPI updated for implemented tracks (M7-A/B).'
            'Double-entry invariant intact across advanced features.'
            'Blocked tracks (E2EE/OCR/DOC) documented without premature implementation.'
        )
    }
)

function Format-EpicBody {
    param($Epic)
    $taskLines = ($Epic.Tasks | ForEach-Object { "- [ ] $_" }) -join "`n"
    $acceptLines = ($Epic.Acceptance | ForEach-Object { "- $_" }) -join "`n"
    @"
## Backlog

See [$backlogPath](https://github.com/$($script:JanusRepoSlug)/blob/development/$backlogPath) — section **$($Epic.BacklogSection)**.

## Stage prompt

[$($Epic.Prompt)](https://github.com/$($script:JanusRepoSlug)/blob/development/$($Epic.Prompt))

## Feature IDs

$($Epic.FeatureIds)

## Tasks

$taskLines

## Acceptance criteria (summary)

$acceptLines

---
Epic for Janus roadmap delivery; break down into child issues or check off tasks here.
"@
}

function Get-ExistingEpicIssue {
    param([string]$Title)
    $token = ($Title -replace '\[', '' -replace '\]', '')
    $json = & $gh issue list --repo $script:JanusRepoSlug --search "in:title $token" --state all --limit 50 --json number,title,url
    return $json | ConvertFrom-Json | Where-Object { $_.title -eq $Title } | Select-Object -First 1
}

$created = @()
foreach ($epic in $epics) {
    $existing = Get-ExistingEpicIssue -Title $epic.Title
    if ($existing) {
        Write-Host "[epic] exists #$($existing.number): $($epic.Title)"
        $created += [pscustomobject]@{ Number = $existing.number; Title = $epic.Title; Url = $existing.url }
        continue
    }

    $body = Format-EpicBody -Epic $epic
    $bodyFile = Join-Path $env:TEMP "janus-epic-body-$(New-Guid).md"
    [System.IO.File]::WriteAllText($bodyFile, $body)

    if ($WhatIf) {
        Write-Host "[epic] would create: $($epic.Title)"
        continue
    }

    $args = @('issue', 'create', '--repo', $script:JanusRepoSlug, '--title', $epic.Title, '--body-file', $bodyFile)
    foreach ($label in $epic.Labels) { $args += @('--label', $label) }
    if ($epic.MilestoneTitle) { $args += @('--milestone', $epic.MilestoneTitle) }
    $issueUrl = (& $gh @args | Where-Object { $_ -match 'issues/' }).Trim()
    if (-not $issueUrl) { throw "issue create failed for $($epic.Title)" }

    $num = ($issueUrl -replace '.*/issues/', '')
    $created += [pscustomobject]@{ Number = [int]$num; Title = $epic.Title; Url = $issueUrl.Trim() }
    Write-Host "[epic] created #$num`: $($epic.Title)"
    Remove-Item -LiteralPath $bodyFile -ErrorAction SilentlyContinue
}

if (-not $WhatIf) {
    foreach ($item in $created) {
        $null = & $gh project item-add 3 --owner $script:JanusGitHubOwner --url $item.Url 2>&1
        if ($LASTEXITCODE -eq 0) {
            Write-Host "[project] added #$($item.Number) to Janus Roadmap #3"
        }
        else {
            Write-Warning "[project] could not add #$($item.Number); add manually: $($item.Url)"
        }
    }
}

$created | Format-Table -AutoSize
return $created