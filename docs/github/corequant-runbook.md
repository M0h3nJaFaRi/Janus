# CoreQuant — GitHub labels, milestones, project

Target repository: **[M0h3nJaFaRi/CoreQuant](https://github.com/M0h3nJaFaRi/CoreQuant)**  
Scripts live in this (Janus) repo under `solutionItem/scripts/github/` and target CoreQuant via the **CoreQuant** profile.

## Quick apply

```powershell
# 1) One-time CLI auth (browser login on github.com alone is not enough for gh)
& "C:\Program Files\GitHub CLI\gh.exe" auth login -h github.com -p https -s repo,project,workflow

# 2) From Janus repo root
cd D:\Sources\Personal\Accounting\Back\Janus
./solutionItem/scripts/github/Apply-CoreQuant-GitHubOperations.ps1
```

## What gets configured

### Labels

- **Layers:** `area: api`, `application`, `domain`, `database`, … (existing CoreQuant style)
- **Markets:** `market: core|news|forex|crypto|stocks|metals|commodity|indices` (aligns with README DbContexts)
- **Hosts:** `host: api|worker|consumer|scheduler`
- **Type / priority / status** — same vocabulary as the live CoreQuant repo

### Milestones

| Milestone | Intent |
|-----------|--------|
| **v1.0.0** | Metal E2E + production path (existing issues) |
| **v1.1 — Market expansion** | Forex, Crypto, Stocks |
| **v1.2 — Commodity & Indices** | Next bounded contexts |
| **v2.0 — News & platform scale** | News DB + full eight-market plane |

Optional due dates: `COREQUANT_MILESTONE_DUE_V1`, `_V11`, `_V12`, `_V2` (ISO-8601 UTC).

### Project v2

- Title: **CoreQuant Roadmap**
- Fields: **Status**, **Market**, **Host**, **Layer**
- **Views:** manual — [corequant-project-views.md](./corequant-project-views.md)

## Janus vs CoreQuant profiles

| Profile | Repo | Orchestrator |
|---------|------|----------------|
| Janus (default) | M0h3nJaFaRi/Janus | `Apply-GitHubRepoOperations.ps1` |
| CoreQuant | M0h3nJaFaRi/CoreQuant | `Apply-CoreQuant-GitHubOperations.ps1` |

Profile data: `solutionItem/scripts/github/profiles/Janus.ps1` and `CoreQuant.ps1`.