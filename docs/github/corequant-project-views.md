# CoreQuant — Project v2 saved views

Project: **CoreQuant Roadmap** (linked to [M0h3nJaFaRi/CoreQuant](https://github.com/M0h3nJaFaRi/CoreQuant)).

After `Apply-Project.ps1 -Profile CoreQuant`, custom fields exist: **Status**, **Market**, **Host**, **Layer**. Create these views in the GitHub UI (API cannot save layouts reliably).

## 1. Board — Status

| Setting | Value |
|---------|--------|
| Layout | **Board** |
| Group by | **Status** |
| Fields shown | Title, Assignees, Market, Milestone, Labels |
| Filter (optional) | `is:open` |

## 2. Table — Metal V1 backlog

| Setting | Value |
|---------|--------|
| Layout | **Table** |
| Filter | `milestone:"v1.0.0"` |
| Sort | Market → Priority (via labels `priority: *`) |
| Fields | Market, Host, Layer, Milestone, Status, Labels |

Use for issues #2–#20 and open Metal scope work.

## 3. Roadmap — milestones

| Setting | Value |
|---------|--------|
| Layout | **Roadmap** |
| Group by | **Milestone** |
| Filter | `is:open` |

Maps **v1.0.0** → **v2.0** horizon from `Apply-Milestones.ps1` (CoreQuant profile).

## 4. Markets swimlane

| Setting | Value |
|---------|--------|
| Layout | **Board** |
| Group by | **Market** |
| Filter | `label:market: metals` or `is:open` |

## 5. Host ownership

| Setting | Value |
|---------|--------|
| Layout | **Table** |
| Group by | **Host** |
| Filter | `is:open` |

## 6. PR inbox

| Setting | Value |
|---------|--------|
| Layout | **Table** |
| Filter | `is:pr is:open repo:M0h3nJaFaRi/CoreQuant` |
| Sort | Updated (desc) |

## Label ↔ field mapping (triage)

| GitHub label | Project field value |
|--------------|---------------------|
| `status: needs-triage` | Todo |
| `status: in-progress` | In Progress |
| `status: needs-review` | In Review |
| `status: blocked` | Blocked |
| `market: metals` | Market = Metals |
| `host: scheduler` | Host = Scheduler |
| `area: domain` | Layer = Domain |

## Apply metadata (CLI)

```powershell
gh auth login -h github.com -p https -s repo,project
cd D:\Sources\Personal\Accounting\Back\Janus
./solutionItem/scripts/github/Apply-CoreQuant-GitHubOperations.ps1
```

Or from Janus repo with env:

```powershell
$env:JANUS_GITHUB_PROFILE = 'CoreQuant'
./solutionItem/scripts/github/Apply-GitHubRepoOperations.ps1 -Profile CoreQuant -SkipEnvironments
```