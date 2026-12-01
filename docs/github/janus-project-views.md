# Janus — Project v2 saved views

Project: **[Janus Roadmap](https://github.com/users/M0h3nJaFaRi/projects/3)** (linked to [M0h3nJaFaRi/Janus](https://github.com/M0h3nJaFaRi/Janus)).

Custom fields: **Status** (built-in), **Area** (module), **Host**, **Layer**, **Priority**. Create these views in the GitHub UI (same pattern as CoreQuant).

## 1. Board — Status

| Setting | Value |
|---------|--------|
| Layout | **Board** |
| Group by | **Status** |
| Fields | Title, Assignees, Area, Milestone, Labels |

## 2. Roadmap — milestones M1–M7

| Setting | Value |
|---------|--------|
| Layout | **Roadmap** |
| Group by | **Milestone** |
| Filter | `is:open` |

## 3. Table — by module (Area)

| Setting | Value |
|---------|--------|
| Layout | **Table** |
| Group by | **Area** |
| Sort | Priority → Title |

## 4. Board — Host ownership

| Setting | Value |
|---------|--------|
| Layout | **Board** |
| Group by | **Host** |

## 5. Layer swimlane

| Setting | Value |
|---------|--------|
| Layout | **Table** |
| Group by | **Layer** |
| Filter | `milestone:"M1 — Foundation & Platform"` (optional for platform work) |

## 6. PR inbox

| Setting | Value |
|---------|--------|
| Layout | **Table** |
| Filter | `is:pr is:open repo:M0h3nJaFaRi/Janus` |

## Label ↔ field triage

| Label | Project field |
|-------|----------------|
| `area:ledger` | Area = Ledger |
| `host: api` | Host = Api |
| `area: domain` | Layer = Domain |
| `priority:p1-high` | Priority = P1 High |
| `status:in-progress` | Status = In Progress |

Milestones: [M1](https://github.com/M0h3nJaFaRi/Janus/milestone/1) … [M7](https://github.com/M0h3nJaFaRi/Janus/milestone/7).