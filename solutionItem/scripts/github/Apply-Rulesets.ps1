#Requires -Version 7.0
<#
.SYNOPSIS
  Apply repository rulesets for branches (development, stage, production) and semver release tags.

.DESCRIPTION
  Aligns with CI status context "build and test" and Janus branching model.
  Enables allow_auto_merge. Re-run safe (upsert by ruleset name).

  Legacy branch protection from Apply-BranchProtection.ps1 may still exist; prefer this
  ruleset-based model. If both are active, verify in Settings → Rules → Rulesets.
#>
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$here = $PSScriptRoot
. (Join-Path $here 'GitHub-Janus.Common.ps1')

Enable-RepoAutoMerge

$prBase = @{
    require_code_owner_review = $false
    require_last_push_approval = $false
}

$checkRule = @{
    type = 'required_status_checks'
    parameters = @{
        strict_required_status_checks_policy = $true
        required_status_checks = @(
            @{ context = $script:JanusStatusCheckContext }
        )
    }
}

Ensure-RepoRuleset -Name 'Janus: branch development' -Body @{
    target = 'branch'
    enforcement = 'active'
    conditions = @{
        ref_name = @{
            include = @('refs/heads/development')
            exclude = @()
        }
    }
    rules = @(
        @{
            type = 'pull_request'
            parameters = $prBase + @{
                required_approving_review_count = 0
                dismiss_stale_reviews_on_push = $false
                required_review_thread_resolution = $true
            }
        }
        $checkRule
        @{ type = 'deletion'; parameters = @{} }
        @{ type = 'non_fast_forward'; parameters = @{} }
    )
    bypass_actors = @()
}

Ensure-RepoRuleset -Name 'Janus: branch stage' -Body @{
    target = 'branch'
    enforcement = 'active'
    conditions = @{
        ref_name = @{
            include = @('refs/heads/stage')
            exclude = @()
        }
    }
    rules = @(
        @{
            type = 'pull_request'
            parameters = $prBase + @{
                required_approving_review_count = 0
                dismiss_stale_reviews_on_push = $true
                required_review_thread_resolution = $true
            }
        }
        $checkRule
        @{ type = 'required_linear_history'; parameters = @{} }
        @{ type = 'deletion'; parameters = @{} }
        @{ type = 'non_fast_forward'; parameters = @{} }
    )
    bypass_actors = @()
}

Ensure-RepoRuleset -Name 'Janus: branch production' -Body @{
    target = 'branch'
    enforcement = 'active'
    conditions = @{
        ref_name = @{
            include = @('refs/heads/production')
            exclude = @()
        }
    }
    rules = @(
        @{
            type = 'pull_request'
            parameters = $prBase + @{
                required_approving_review_count = 1
                dismiss_stale_reviews_on_push = $true
                required_review_thread_resolution = $true
            }
        }
        $checkRule
        @{ type = 'required_linear_history'; parameters = @{} }
        @{ type = 'deletion'; parameters = @{} }
        @{ type = 'non_fast_forward'; parameters = @{} }
        @{
            type = 'update'
            parameters = @{
                update_allows_fetch_and_merge = $false
            }
        }
    )
    bypass_actors = @()
}

# Semver release tags on production line (vMAJOR.MINOR.PATCH)
Ensure-RepoRuleset -Name 'Janus: tag semver releases' -Body @{
    target = 'tag'
    enforcement = 'active'
    conditions = @{
        ref_name = @{
            include = @('refs/tags/v*.*.*')
            exclude = @()
        }
    }
    rules = @(
        @{ type = 'deletion'; parameters = @{} }
        @{
            type = 'update'
            parameters = @{
                update_allows_fetch_and_merge = $false
            }
        }
    )
    bypass_actors = @()
}

Write-Host "Rulesets done. Verify: https://github.com/$script:JanusRepoSlug/settings/rules"