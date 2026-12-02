# Janus — EF Core configuration conventions (MySQL 8)

Authoritative for every `IEntityTypeConfiguration<T>` under `Janus.Infrastructure.Persistence.EF/DbContexts/Configurations/`.  
Cross-cutting persistence rules also appear in [`PROJECT_RULES.md`](../PROJECT_RULES.md) §7; ADRs [0002](./adr/0002-uuidv7-identifier-strategy.md), [0004](./adr/0004-ef-core-mysql-provider.md).

## 1. Placement

- One configuration class per aggregate/table, `internal sealed`, sibling under `DbContexts/Configurations/`.
- Shared helpers live in `Persistence/` (`EntityTypeBuilderJanusExtensions`, `JanusColumnLengths`, `JanusDbNaming`).
- After all configurations are applied, `JanusDbContext` calls `ApplyJanusRelationalNaming` for default snake_case columns and EF-generated `PK_` / `FK_` / `IX_` renames unless a name is already set explicitly.

## 2. Tables and columns

| Rule | Detail |
|------|--------|
| Table names | Singular `snake_case` (`ledger`, `journal_entry`). Set with `ToTable`. |
| Column names | `snake_case`. Use explicit `HasColumnName` only when CLR name differs (`ModifiedAt` → `updated_at`, `Version` → `row_version`, `SignedAmount` → `amount`). |
| Primary keys | UUIDv7 as `binary(16)` via `.AsUuidBinary()` / `.AsNullableUuidBinary()` (ADR 0002). Name: `pk_{table}`. Janus business entities use opaque GUID PKs, not MySQL `AUTO_INCREMENT`. |
| Surrogate numeric keys | Use `bigint unsigned` (or `int unsigned` when appropriate) only when the domain assigns monotonic values (e.g. `change_log.seq`). No auto-increment on business entities. |
| Money | `decimal(28,8)` per amount column + `currency_code` `char(3)`. |
| Timestamps | UTC `datetime(6)` via `.AsUtcDateTime()` / `.AsUtcDateTimeNullable()`. Business dates: `date`. |
| Enums | Persisted as `tinyint unsigned` via `.AsUnsignedEnumColumn()` (or `smallint unsigned` / `int unsigned` when member count requires it per PROJECT_RULES §13). |
| Actor ids | `created_by`, `modified_by`, `deleted_by` as `bigint unsigned` (snowflake user ids). |
| Concurrency | `row_version` as `bigint unsigned`, `IsConcurrencyToken()`. |
| Charset | `utf8mb4` at table level (migrations). |

## 3. String lengths

| Kind | Max length | Examples |
|------|------------|----------|
| Persian / user-facing text | **500** | `memo`, `display_name`, ledger/account `name` |
| English-only technical text | **750** | Long English descriptions when added |
| Fixed codes | Domain-specific | `email` 320, `phone` 20, ISO currency `char(3)`, `preferred_locale` `char(5)` |

Use constants from `JanusColumnLengths` instead of magic numbers.

## 4. Constraints and indexes

| Object | Pattern | Example |
|--------|---------|---------|
| Primary key | `pk_{table}` | `pk_ledger` |
| Foreign key | `fk_{table}_{column}` | `fk_ledger_member_ledger_id` |
| Unique index | `ux_{table}_{col1}_{col2}` | `ux_account_ledger_id_code` |
| Non-unique index | `ix_{table}_{col1}_{col2}` | `ix_journal_line_journal_entry_id` |

Rules:

- Always set `DeleteBehavior` explicitly on relationships (`Restrict` for ledger-scoped references; `Cascade` only for owned children such as journal lines).
- Add an index only when driven by a query or constraint (unique membership, sync cursor lookup, line fetch by entry). Do not duplicate a primary key with a redundant index.

Partial filters (nullable unique columns) must use **snake_case** column names in SQL (`email IS NOT NULL`).

## 5. Standard auditable block

For types deriving from `Entity<Guid>` on ledger-scoped tables, call `LedgerConfiguration.ConfigureAuditableColumns(builder)` and map identifiers with `.AsUuidBinary()`.

`user` is a special case: audit actor columns and `row_version` are ignored until identity snowflake wiring lands (see `UserConfiguration`).

## 6. Migrations

- Never edit applied migrations; add a forward migration when naming, types, or indexes change.
- Migrations must remain re-runnable on MySQL (non-transactional DDL).
- Snapshot and configurations must stay aligned after `dotnet ef migrations add`.

## 7. Checklist for new configurations

1. `ToTable("{snake_case}")` and `HasKey` → `pk_{table}`.
2. All `Guid` columns → `.AsUuidBinary()` / nullable variant.
3. Enums → unsigned column type.
4. Strings → `JanusColumnLengths` or documented fixed caps.
5. Relationships → `HasConstraintName` + `OnDelete`.
6. Indexes → named `ux_` / `ix_` with a one-line justification in the PR when non-obvious.
7. Run architecture tests, build, and persistence unit tests (`JanusDbContextQueryFilterTests`).