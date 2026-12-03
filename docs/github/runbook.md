# Janus — GitHub operations runbook

Repository: [M0h3nJaFaRi/Janus](https://github.com/M0h3nJaFaRi/Janus)

## Branch model

| Branch | Role | Ruleset (script) |
|--------|------|------------------|
| `development` | Default integration; feature branches (`feat/*`, `cursor/*`) merge here | `Janus: branch development` |
| `stage` | Pre-production | `Janus: branch stage` |
| `production` | Release line; semver tags `v*.*.*` | `Janus: branch production` + tag ruleset |

CI status check name: **`build and test`** (must match `.github/workflows/ci.yml` job `name` when that workflow is on the branch).

## Prerequisites

1. Install [GitHub CLI](https://cli.github.com/) (PowerShell 7+).
2. Authenticate with admin scopes:

```powershell
gh auth login -h github.com -p https -s repo,admin:repo_hook,project,workflow
gh auth status
```

3. From repo root:

```powershell
cd D:\Sources\Personal\Accounting\Back\Janus
./solutionItem/scripts/github/Apply-GitHubRepoOperations.ps1
```

### Orchestrator flags

| Flag | Effect |
|------|--------|
| `-SkipProject` | Skip Project v2 GraphQL (no `project` scope) |
| `-SkipEnvironments` | Skip deployment environments |
| `-IncludeLegacyBranchProtection` | Also run legacy `Apply-BranchProtection.ps1` |

Run individual scripts in `solutionItem/scripts/github/` in this order if not using the orchestrator:

1. `Apply-Labels.ps1`
2. `Apply-Milestones.ps1`
3. `Apply-Environments.ps1`
4. `Apply-Rulesets.ps1`
5. `Apply-Project.ps1`

Optional: `Apply-BranchProtection.ps1` only if you still need legacy REST protection alongside rulesets (avoid duplicate policies unless intentional).

## What the scripts configure

### Labels (29)

- **Area:** `area:ledger`, `area:obligations`, `area:budgeting`, `area:assets`, `area:projects`, `area:identity`, `area:collaboration`, `area:ingestion`, `area:reporting`, `area:planning`, `area:platform`, `area:infrastructure`
- **Type:** `type:feat`, `type:fix`, `type:chore`, `type:docs`, `type:test`, `type:infra`
- **Priority:** `priority:p0-critical` … `priority:p3-low`
- **Status:** `status:ready`, `status:in-progress`, `status:in-review`, `status:blocked`, `good first issue`

Re-run updates colors/descriptions without duplicates.

### Milestones (7)

`M1 — Foundation & Platform` through `M7 — Production Readiness`. Due dates are **TBD** unless you set:

```powershell
$env:JANUS_MILESTONE_DUE_M1 = '2026-06-30T23:59:59Z'
```

### Rulesets (4)

| Name | Target | Summary |
|------|--------|---------|
| `Janus: branch development` | `development` | PR + `build and test`, conversation resolution, no force-push |
| `Janus: branch stage` | `stage` | Stricter: linear history, dismiss stale reviews |
| `Janus: branch production` | `production` | 1 approval, linear history, update restrictions |
| `Janus: tag semver releases` | tags `v*.*.*` | Protect release tags |

Also sets **`allow_auto_merge`** on the repository.

### Environments (3)

| Environment | Deployment branches | Reviewers |
|-------------|---------------------|-----------|
| `development` | Unrestricted (document deploy from `development` / feature branches) | None |
| `stage` | Custom policy: branch `stage` | Optional: `$env:JANUS_ENV_STAGE_REVIEWERS` = comma-separated **numeric user IDs** (`gh api user -q .id`) |
| `production` | Protected branches only (`production`) | Optional: `$env:JANUS_ENV_PRODUCTION_REVIEWERS`; 5-minute wait timer |

**Secrets (placeholders only — set in UI, never in repo):**

- `DATABASE_URL`, `REDIS_URL`, `JWT_SIGNING_KEY`, environment-specific `APP_SETTINGS_URL`

```powershell
gh secret set DATABASE_URL --env production
```

### GitHub Project v2

- Title: **Janus Roadmap**, linked to this repo
- Custom fields: **Status** (Todo → Blocked), **Area** (module list)

#### Saved views (manual UI — API limited)

Create under the project:

| View | Layout | Configuration |
|------|--------|----------------|
| Board by Status | Board | Group by **Status** |
| Table by Area | Table | Sort **Area**, then Title; show Milestone, Labels |
| Roadmap by Milestone | Roadmap | Group by **Milestone** / iteration |
| PRs inbox | Table | Filter: `is:pr is:open repo:M0h3nJaFaRi/Janus` |

Map issue **Status** labels (`status:*`) to the project **Status** field when triaging.

### Release tags

- Policy: annotated tags `vMAJOR.MINOR.PATCH` from `production` only
- Ruleset `Janus: tag semver releases` limits destructive changes on matching tags

## Manual gaps (no full API)

- Project v2 **saved views** (board columns, roadmap grouping) — UI steps above
- Environment **required reviewers** until user IDs are supplied
- Org-level insights / fork settings
- Dependabot / security advisories policies (optional follow-up)
- Merging `feat/ci-and-branch-protection` if CI workflow is not yet on `development`

## Verification checklist

- [Settings → Rules](https://github.com/M0h3nJaFaRi/Janus/settings/rules) — four rulesets active
- [Settings → Environments](https://github.com/M0h3nJaFaRi/Janus/settings/environments)
- [Labels](https://github.com/M0h3nJaFaRi/Janus/labels) and [Milestones](https://github.com/M0h3nJaFaRi/Janus/milestones)
- User projects: **Janus Roadmap** linked to repo

## Per-PR metadata

After opening a pull request, apply **milestone**, **labels**, and **Janus Roadmap** project fields in one step (PowerShell 7, repo root):

```powershell
$env:GH_CONFIG_DIR = "$env:APPDATA\GitHub CLI"

./solutionItem/scripts/github/Set-PullRequestMetadata.ps1 `
  -PullNumber <N> `
  -Milestone 'M2 — Core Ledger' `
  -Labels @(
    'type:feat',
    'area:ledger',
    'area:ingestion',
    'priority:p1-high',
    'status:in-review'
  ) `
  -ProjectStatus 'In Review' `
  -ProjectArea 'Ledger'
```

| Parameter | Role |
|-----------|------|
| `-PullNumber` | PR number (required) |
| `-Milestone` | Exact milestone title (see list above) |
| `-Labels` | Labels added with `gh issue edit --add-label` (safe if already present) |
| `-ProjectStatus` | Single-select **Status** on Janus Roadmap (`Todo`, `In Progress`, `In Review`, `Done`, `Blocked`) |
| `-ProjectArea` | Single-select **Area** (`Ledger`, `Ingestion`, … — see `profiles/Janus.ps1`) |
| `-WhatIf` | Print planned changes without calling GitHub |

**M1 batch B2 (category import)** — typical values:

- Milestone: `M2 — Core Ledger`
- Labels: `type:feat`, `area:ledger`, `area:ingestion`, `priority:p1-high`, `status:in-review`
- Project: Status `In Review`, Area `Ledger`

If the live project **Status** field lacks `In Review` / `Blocked`, the script maps `In Review` → `In Progress` and logs a warning; re-run `Apply-Project.ps1` to align options with `profiles/Janus.ps1`.

Run from **PowerShell 7** (`pwsh`), not Windows PowerShell 5.1. Label/milestone conventions: Project store `docs/github-pr-metadata.md` (Cursor Context).

## Related

- `solutionItem/scripts/github/Set-PullRequestMetadata.ps1` — per-PR milestone, labels, project fields
- `solutionItem/scripts/github/Apply-BranchProtection.ps1` — legacy development/stage protection
- Deployment paths: `solutionItem/deployment/{development,stage,production}/`