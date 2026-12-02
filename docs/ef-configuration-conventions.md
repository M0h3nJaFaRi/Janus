# Janus — EF Core configuration conventions (MySQL 8)

Authoritative for every entity configuration under `Janus.Infrastructure.Persistence.EF/DbContexts/Configurations/`.  
Cross-cutting persistence rules also appear in [`PROJECT_RULES.md`](../PROJECT_RULES.md) §7; ADRs [0002](./adr/0002-uuidv7-identifier-strategy.md), [0004](./adr/0004-ef-core-mysql-provider.md).

## 1. Placement and pattern

- One configuration class per aggregate/table, `internal sealed`, under `DbContexts/Configurations/`.
- Types deriving from `Entity<TKey>` implement **`JanusConfiguration<TEntity, TKey>`** and override the pipeline hooks (`ConfigurePrimaryKey`, `ConfigureNormalColumns`, `ConfigureForeignKeys`, `ConfigureRelationships`, `ConfigureAudit` when needed, `ConfigureIndexes`, `ConfigureIgnoredProperties`).
- **`change_log`** is not an `Entity<TKey>`; its configuration is explicit `IEntityTypeConfiguration<ChangeLog>` using the same column/constraint style.
- **No shared naming or mapping helpers** in `Persistence/` — every column, type, comment, order, index, and FK name is set in the configuration file.
- **`JanusDbContext` does not apply global renames** after configurations; the model must be complete from configurations alone.

Reference implementation: **`AccountConfiguration`** (`JanusConfiguration<Account, ulong>`).

## 2. Tables and columns

| Rule | Detail |
|------|--------|
| Table names | Singular `snake_case` (`ledger`, `journal_entry`). Set with `ToTable` / `GetTableName()`. |
| Column names | Explicit `HasColumnName` on every mapped property (typically `snake_case` or `nameof(Property).ToLowerInvariant()`). |
| Column order | Use `ColumnOrder` from `JanusConfiguration` and `HasColumnOrder` where stable DDL order matters. |
| Comments | `HasComment` on columns for generated/maintained schema documentation. |
| Primary keys | `Guid` → `binary(16)` with inline `HasConversion(g => g.ToByteArray(), b => new Guid(b))`. High-write surrogates (e.g. `account`) → `bigint unsigned` with `ValueGeneratedOnAdd()`. Constraint: `pk_{entity_lowercase}`. |
| Money | `decimal(28,8)` per amount column + `currency_code` `char(3)`. |
| Timestamps | UTC `datetime(6)`. Business dates: `date`. |
| Enums | `tinyint unsigned` (or wider unsigned int when required). |
| Actor ids | `created_by`, `modified_by`, `deleted_by` as `bigint unsigned` when mapped. |
| Concurrency | `row_version` as `bigint unsigned`, `IsConcurrencyToken()`, mapped in base `ConfigureAudit`. |
| Charset | `utf8mb4` at table level (migrations). |

## 3. String lengths (literal in config)

| Kind | Max length | Examples |
|------|------------|----------|
| Persian / user-facing text | **500** | `memo`, `display_name`, ledger `name` |
| English-only technical text | **750** | Long English descriptions when added |
| Fixed codes | Domain-specific | `email` 320, `phone` 20, ISO currency `char(3)`, `preferred_locale` `char(5)` |
| Account (reference) | Name **128**, code **64** | Per `AccountConfiguration` |

## 4. Constraints and indexes

| Object | Pattern | Example |
|--------|---------|---------|
| Primary key | `pk_{entity_lowercase}` | `pk_account`, `pk_ledger` |
| Foreign key | `fk_{entity_lowercase}_{column}` | `fk_account_ledger_id` |
| Unique index | `ux_{entity_lowercase}_{col1}_{col2}` | `ux_account_ledger_id_code` |
| Non-unique index | `ix_{entity_lowercase}_{col1}_{col2}` | `ix_journal_line_journal_entry_id` |

Account-style naming may use `$"fk_{nameof(Account).ToLowerInvariant()}_ledger_id"` — equivalent to the table above.

Rules:

- Always set `DeleteBehavior` explicitly on relationships.
- Add an index only when driven by a query or constraint.
- Partial unique filters (nullable email/phone) use **snake_case** SQL (`email IS NOT NULL`).

## 5. Auditing

- Default auditable block comes from **`JanusConfiguration.ConfigureAudit`** (UTC timestamps, snowflake actors, soft delete, `row_version`).
- **`User`** overrides audit: only `created_at`, `updated_at`, `deleted_at` are mapped until identity snowflake wiring lands; other audit properties are ignored.

## 6. Migrations

- Never edit applied migrations; add a forward migration when naming, types, or indexes change.
- Migrations must remain re-runnable on MySQL (non-transactional DDL).
- Snapshot and configurations must stay aligned after `dotnet ef migrations add`.

## 7. Checklist for new configurations

1. Inherit `JanusConfiguration<TEntity, TKey>` (unless not an `Entity`, e.g. `ChangeLog`).
2. `ConfigurePrimaryKey` → `pk_*`, types, `ValueGeneratedOnAdd` when auto-increment.
3. Every property → `HasColumnName`, `HasColumnType`, `HasComment`, `HasColumnOrder` as appropriate.
4. `Guid` → `binary(16)` + inline byte conversion.
5. Relationships → explicit `HasConstraintName` + `OnDelete`.
6. Indexes → explicit `ux_` / `ix_` names.
7. Build, architecture tests, and `JanusDbContextQueryFilterTests`.