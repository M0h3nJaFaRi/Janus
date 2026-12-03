using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M0_AccountUlongJanusConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_account_parent_account_id",
                table: "account");

            migrationBuilder.DropIndex(
                name: "ix_account_parent_account_id",
                table: "account");

            migrationBuilder.DropColumn(
                name: "parent_account_id",
                table: "account");

            migrationBuilder.DropForeignKey(
                name: "fk_journal_line_account_id",
                table: "journal_line");

            migrationBuilder.RenameIndex(
                name: "ix_change_log_audit_log_id",
                table: "change_log",
                newName: "IX_change_log_audit_log_id");

            migrationBuilder.RenameIndex(
                name: "ix_audit_log_actor_user_id",
                table: "audit_log",
                newName: "IX_audit_log_actor_user_id");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "user",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<string>(
                name: "preferred_locale",
                table: "user",
                type: "char(5)",
                maxLength: 5,
                nullable: false,
                comment: "BCP 47 locale (e.g. fa-IR).",
                oldClrType: typeof(string),
                oldType: "char(5)",
                oldMaxLength: 5)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 5)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "phone",
                table: "user",
                type: "varchar(20)",
                maxLength: 20,
                nullable: true,
                comment: "E.164 normalized phone.",
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldMaxLength: 20,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 3)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "user",
                type: "varchar(320)",
                maxLength: 320,
                nullable: true,
                comment: "Unique email when the user signs in with email.",
                oldClrType: typeof(string),
                oldType: "varchar(320)",
                oldMaxLength: 320,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 2)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "display_name",
                table: "user",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                comment: "Name shown in the product UI.",
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 4)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "user",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "user",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)")
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "user",
                type: "binary(16)",
                nullable: false,
                comment: "Primary key.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<byte[]>(
                name: "user_id",
                table: "ledger_member",
                type: "binary(16)",
                nullable: false,
                comment: "Platform user that is a member.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "ledger_member",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "ledger_member",
                type: "bigint unsigned",
                nullable: false,
                comment: "Record version used for optimistic concurrency control.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned")
                .Annotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<byte>(
                name: "role",
                table: "ledger_member",
                type: "tinyint unsigned",
                nullable: false,
                comment: "Effective role for authorization within the ledger.",
                oldClrType: typeof(byte),
                oldType: "tinyint unsigned")
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "ledger_member",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who last modified the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "ledger_member",
                type: "binary(16)",
                nullable: false,
                comment: "Ledger this membership belongs to.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "ledger_member",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who deleted the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "ledger_member",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "ledger_member",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who created the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "ledger_member",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)")
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "ledger_member",
                type: "binary(16)",
                nullable: false,
                comment: "Primary key.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "ledger",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "ledger",
                type: "bigint unsigned",
                nullable: false,
                comment: "Record version used for optimistic concurrency control.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned")
                .Annotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "ledger",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                comment: "Ledger display name.",
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 2)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "ledger",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who last modified the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<byte>(
                name: "encryption_mode",
                table: "ledger",
                type: "tinyint unsigned",
                nullable: false,
                comment: "Reserved encryption policy (EncryptionMode).",
                oldClrType: typeof(byte),
                oldType: "tinyint unsigned")
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "ledger",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who deleted the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "ledger",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "ledger",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who created the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "ledger",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)")
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<string>(
                name: "base_currency_code",
                table: "ledger",
                type: "char(3)",
                maxLength: 3,
                nullable: false,
                comment: "ISO 4217 functional currency.",
                oldClrType: typeof(string),
                oldType: "char(3)",
                oldMaxLength: 3)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 3)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "ledger",
                type: "binary(16)",
                nullable: false,
                comment: "Primary key.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "journal_line",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "journal_line",
                type: "bigint unsigned",
                nullable: false,
                comment: "Record version used for optimistic concurrency control.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned")
                .Annotation("Relational:ColumnOrder", 16);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "journal_line",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who last modified the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<string>(
                name: "memo",
                table: "journal_line",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "Optional line memo.",
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 6)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "journal_line",
                type: "binary(16)",
                nullable: false,
                comment: "Ledger tenant key (denormalized for filters).",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<byte[]>(
                name: "journal_entry_id",
                table: "journal_line",
                type: "binary(16)",
                nullable: false,
                comment: "Parent journal entry identifier.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<decimal>(
                name: "functional_amount",
                table: "journal_line",
                type: "decimal(28,8)",
                nullable: true,
                comment: "Amount in ledger base currency when FX applies.",
                oldClrType: typeof(decimal),
                oldType: "decimal(28,8)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<decimal>(
                name: "exchange_rate",
                table: "journal_line",
                type: "decimal(28,8)",
                nullable: true,
                comment: "Applied exchange rate when line currency differs.",
                oldClrType: typeof(decimal),
                oldType: "decimal(28,8)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "journal_line",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who deleted the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "journal_line",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<string>(
                name: "currency_code",
                table: "journal_line",
                type: "char(3)",
                maxLength: 3,
                nullable: false,
                comment: "ISO 4217 code for the line amount.",
                oldClrType: typeof(string),
                oldType: "char(3)",
                oldMaxLength: 3)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 3)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "journal_line",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who created the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "journal_line",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)")
                .Annotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "journal_line",
                type: "decimal(28,8)",
                nullable: false,
                comment: "Signed amount (debit positive).",
                oldClrType: typeof(decimal),
                oldType: "decimal(28,8)")
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<ulong>(
                name: "account_id",
                table: "journal_line",
                type: "bigint unsigned",
                nullable: false,
                comment: "Account this line posts to.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "journal_line",
                type: "binary(16)",
                nullable: false,
                comment: "Primary key.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "journal_entry",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<byte>(
                name: "status",
                table: "journal_entry",
                type: "tinyint unsigned",
                nullable: false,
                comment: "Draft or posted lifecycle.",
                oldClrType: typeof(byte),
                oldType: "tinyint unsigned")
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "journal_entry",
                type: "bigint unsigned",
                nullable: false,
                comment: "Record version used for optimistic concurrency control.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned")
                .Annotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<byte[]>(
                name: "reverses_entry_id",
                table: "journal_entry",
                type: "binary(16)",
                nullable: true,
                comment: "When set, this posted entry reverses the referenced entry.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "posted_at",
                table: "journal_entry",
                type: "datetime(6)",
                nullable: true,
                comment: "UTC instant when the entry was posted; null while draft.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "occurred_on",
                table: "journal_entry",
                type: "date",
                nullable: false,
                comment: "Civil business date of the economic event.",
                oldClrType: typeof(DateOnly),
                oldType: "date")
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "journal_entry",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who last modified the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<string>(
                name: "memo",
                table: "journal_entry",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true,
                comment: "Optional header memo.",
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 5)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "journal_entry",
                type: "binary(16)",
                nullable: false,
                comment: "Ledger that owns this entry.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "journal_entry",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who deleted the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "journal_entry",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "journal_entry",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who created the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "journal_entry",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)")
                .Annotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "journal_entry",
                type: "binary(16)",
                nullable: false,
                comment: "Primary key.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<string>(
                name: "operation",
                table: "change_log",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                comment: "Sync operation verb (upsert or delete).",
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldMaxLength: 20)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 6)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "occurred_at",
                table: "change_log",
                type: "datetime(6)",
                nullable: false,
                comment: "UTC time when the change occurred.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)")
                .Annotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<string>(
                name: "entity_type",
                table: "change_log",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                comment: "Logical type name of the affected entity.",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 4)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<byte[]>(
                name: "entity_id",
                table: "change_log",
                type: "binary(16)",
                nullable: false,
                comment: "Identifier of the affected entity.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<byte[]>(
                name: "change_id",
                table: "change_log",
                type: "binary(16)",
                nullable: false,
                comment: "Unique id for this change event (UUIDv7).",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<byte[]>(
                name: "audit_log_id",
                table: "change_log",
                type: "binary(16)",
                nullable: true,
                comment: "Optional link to a related audit_log row.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<ulong>(
                name: "seq",
                table: "change_log",
                type: "bigint unsigned",
                nullable: false,
                comment: "Monotonic sequence number within ledger.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned")
                .Annotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "change_log",
                type: "binary(16)",
                nullable: false,
                comment: "Ledger whose sequence is advanced.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "audit_log",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "audit_log",
                type: "bigint unsigned",
                nullable: false,
                comment: "Record version used for optimistic concurrency control.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned")
                .Annotation("Relational:ColumnOrder", 16);

            migrationBuilder.AlterColumn<string>(
                name: "payload_json",
                table: "audit_log",
                type: "longtext",
                nullable: false,
                comment: "Redacted JSON snapshot of changed fields.",
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 7)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "occurred_at",
                table: "audit_log",
                type: "datetime(6)",
                nullable: false,
                comment: "UTC time when the change occurred.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)")
                .Annotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "audit_log",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who last modified the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "audit_log",
                type: "binary(16)",
                nullable: false,
                comment: "Ledger context of the change.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<string>(
                name: "entity_type",
                table: "audit_log",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                comment: "Logical type name of the affected entity.",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 2)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<byte[]>(
                name: "entity_id",
                table: "audit_log",
                type: "binary(16)",
                nullable: false,
                comment: "Identifier of the affected entity.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "audit_log",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who deleted the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "audit_log",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "audit_log",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who created the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "audit_log",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)")
                .Annotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<string>(
                name: "correlation_id",
                table: "audit_log",
                type: "varchar(36)",
                maxLength: 36,
                nullable: true,
                comment: "Request or idempotency trace identifier.",
                oldClrType: typeof(string),
                oldType: "varchar(36)",
                oldMaxLength: 36,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 6)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<byte[]>(
                name: "actor_user_id",
                table: "audit_log",
                type: "binary(16)",
                nullable: true,
                comment: "User who performed the action when known.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<string>(
                name: "action",
                table: "audit_log",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                comment: "Verb describing the mutation.",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 4)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "audit_log",
                type: "binary(16)",
                nullable: false,
                comment: "Primary key.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "account",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<byte>(
                name: "type",
                table: "account",
                type: "TINYINT UNSIGNED",
                nullable: false,
                comment: "Account Type Properties (ref: AccountType Enum).",
                oldClrType: typeof(byte),
                oldType: "tinyint unsigned")
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "account",
                type: "bigint unsigned",
                nullable: false,
                comment: "Record version used for optimistic concurrency control.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned")
                .Annotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "account",
                type: "varchar(128)",
                maxLength: 128,
                nullable: false,
                comment: "Account Name Properties.",
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 2)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "account",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who last modified the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "account",
                type: "BINARY(16)",
                nullable: false,
                comment: "Foreign Key Ledger Table",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<ulong>(
                name: "is_system",
                table: "account",
                type: "bit(1)",
                nullable: false,
                comment: "System-managed account when true.",
                oldClrType: typeof(ulong),
                oldType: "bit(1)")
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "account",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who deleted the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "account",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<string>(
                name: "currency_code",
                table: "account",
                type: "char(3)",
                maxLength: 3,
                nullable: false,
                comment: "Functional currency for postings.",
                oldClrType: typeof(string),
                oldType: "char(3)",
                oldMaxLength: 3)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 5)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "account",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who created the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true)
                .Annotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "account",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)")
                .Annotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<string>(
                name: "code",
                table: "account",
                type: "varchar(64)",
                maxLength: 64,
                nullable: true,
                comment: "Account Code Properties.",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .Annotation("Relational:ColumnOrder", 3)
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<ulong>(
                name: "id",
                table: "account",
                type: "BIGINT UNSIGNED",
                nullable: false,
                comment: "Primary key.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)")
                .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddColumn<ulong>(
                name: "parent_id",
                table: "account",
                type: "BIGINT UNSIGNED",
                nullable: true,
                comment: "Foreign Key Parent Account")
                .Annotation("Relational:ColumnOrder", 8);

            migrationBuilder.CreateIndex(
                name: "ix_account_parent_id",
                table: "account",
                column: "parent_id");

            migrationBuilder.AddForeignKey(
                name: "fk_account_parent_id",
                table: "account",
                column: "parent_id",
                principalTable: "account",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_journal_line_account_id",
                table: "journal_line",
                column: "account_id",
                principalTable: "account",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_journal_line_account_id",
                table: "journal_line");

            migrationBuilder.DropForeignKey(
                name: "fk_account_parent_id",
                table: "account");

            migrationBuilder.DropIndex(
                name: "ix_account_parent_id",
                table: "account");

            migrationBuilder.DropColumn(
                name: "parent_id",
                table: "account");

            migrationBuilder.RenameIndex(
                name: "IX_change_log_audit_log_id",
                table: "change_log",
                newName: "ix_change_log_audit_log_id");

            migrationBuilder.RenameIndex(
                name: "IX_audit_log_actor_user_id",
                table: "audit_log",
                newName: "ix_audit_log_actor_user_id");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "user",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<string>(
                name: "preferred_locale",
                table: "user",
                type: "char(5)",
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "char(5)",
                oldMaxLength: 5,
                oldComment: "BCP 47 locale (e.g. fa-IR).")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<string>(
                name: "phone",
                table: "user",
                type: "varchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldMaxLength: 20,
                oldNullable: true,
                oldComment: "E.164 normalized phone.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "user",
                type: "varchar(320)",
                maxLength: 320,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(320)",
                oldMaxLength: 320,
                oldNullable: true,
                oldComment: "Unique email when the user signs in with email.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<string>(
                name: "display_name",
                table: "user",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldComment: "Name shown in the product UI.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "user",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "user",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "user",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Primary key.")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<byte[]>(
                name: "user_id",
                table: "ledger_member",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Platform user that is a member.")
                .OldAnnotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "ledger_member",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "ledger_member",
                type: "bigint unsigned",
                nullable: false,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Record version used for optimistic concurrency control.")
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<byte>(
                name: "role",
                table: "ledger_member",
                type: "tinyint unsigned",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint unsigned",
                oldComment: "Effective role for authorization within the ledger.")
                .OldAnnotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "ledger_member",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who last modified the record.")
                .OldAnnotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "ledger_member",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Ledger this membership belongs to.")
                .OldAnnotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "ledger_member",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who deleted the record.")
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "ledger_member",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "ledger_member",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who created the record.")
                .OldAnnotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "ledger_member",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "ledger_member",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Primary key.")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "ledger",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "ledger",
                type: "bigint unsigned",
                nullable: false,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Record version used for optimistic concurrency control.")
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "ledger",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldComment: "Ledger display name.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "ledger",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who last modified the record.")
                .OldAnnotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<byte>(
                name: "encryption_mode",
                table: "ledger",
                type: "tinyint unsigned",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint unsigned",
                oldComment: "Reserved encryption policy (EncryptionMode).")
                .OldAnnotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "ledger",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who deleted the record.")
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "ledger",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "ledger",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who created the record.")
                .OldAnnotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "ledger",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<string>(
                name: "base_currency_code",
                table: "ledger",
                type: "char(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "char(3)",
                oldMaxLength: 3,
                oldComment: "ISO 4217 functional currency.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "ledger",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Primary key.")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "journal_line",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "journal_line",
                type: "bigint unsigned",
                nullable: false,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Record version used for optimistic concurrency control.")
                .OldAnnotation("Relational:ColumnOrder", 16);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "journal_line",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who last modified the record.")
                .OldAnnotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<string>(
                name: "memo",
                table: "journal_line",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "Optional line memo.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "journal_line",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Ledger tenant key (denormalized for filters).")
                .OldAnnotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<byte[]>(
                name: "journal_entry_id",
                table: "journal_line",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Parent journal entry identifier.")
                .OldAnnotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<decimal>(
                name: "functional_amount",
                table: "journal_line",
                type: "decimal(28,8)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(28,8)",
                oldNullable: true,
                oldComment: "Amount in ledger base currency when FX applies.")
                .OldAnnotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<decimal>(
                name: "exchange_rate",
                table: "journal_line",
                type: "decimal(28,8)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(28,8)",
                oldNullable: true,
                oldComment: "Applied exchange rate when line currency differs.")
                .OldAnnotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "journal_line",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who deleted the record.")
                .OldAnnotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "journal_line",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<string>(
                name: "currency_code",
                table: "journal_line",
                type: "char(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "char(3)",
                oldMaxLength: 3,
                oldComment: "ISO 4217 code for the line amount.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "journal_line",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who created the record.")
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "journal_line",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<decimal>(
                name: "amount",
                table: "journal_line",
                type: "decimal(28,8)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(28,8)",
                oldComment: "Signed amount (debit positive).")
                .OldAnnotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<byte[]>(
                name: "account_id",
                table: "journal_line",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Account this line posts to.")
                .OldAnnotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "journal_line",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Primary key.")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "journal_entry",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<byte>(
                name: "status",
                table: "journal_entry",
                type: "tinyint unsigned",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint unsigned",
                oldComment: "Draft or posted lifecycle.")
                .OldAnnotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "journal_entry",
                type: "bigint unsigned",
                nullable: false,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Record version used for optimistic concurrency control.")
                .OldAnnotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<byte[]>(
                name: "reverses_entry_id",
                table: "journal_entry",
                type: "binary(16)",
                nullable: true,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldNullable: true,
                oldComment: "When set, this posted entry reverses the referenced entry.")
                .OldAnnotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "posted_at",
                table: "journal_entry",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "UTC instant when the entry was posted; null while draft.")
                .OldAnnotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "occurred_on",
                table: "journal_entry",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldComment: "Civil business date of the economic event.")
                .OldAnnotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "journal_entry",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who last modified the record.")
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<string>(
                name: "memo",
                table: "journal_entry",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldNullable: true,
                oldComment: "Optional header memo.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "journal_entry",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Ledger that owns this entry.")
                .OldAnnotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "journal_entry",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who deleted the record.")
                .OldAnnotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "journal_entry",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "journal_entry",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who created the record.")
                .OldAnnotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "journal_entry",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "journal_entry",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Primary key.")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<string>(
                name: "operation",
                table: "change_log",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldMaxLength: 20,
                oldComment: "Sync operation verb (upsert or delete).")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "occurred_at",
                table: "change_log",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "UTC time when the change occurred.")
                .OldAnnotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<string>(
                name: "entity_type",
                table: "change_log",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100,
                oldComment: "Logical type name of the affected entity.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<byte[]>(
                name: "entity_id",
                table: "change_log",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Identifier of the affected entity.")
                .OldAnnotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<byte[]>(
                name: "change_id",
                table: "change_log",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Unique id for this change event (UUIDv7).")
                .OldAnnotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<byte[]>(
                name: "audit_log_id",
                table: "change_log",
                type: "binary(16)",
                nullable: true,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldNullable: true,
                oldComment: "Optional link to a related audit_log row.")
                .OldAnnotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<ulong>(
                name: "seq",
                table: "change_log",
                type: "bigint unsigned",
                nullable: false,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Monotonic sequence number within ledger.")
                .OldAnnotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "change_log",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Ledger whose sequence is advanced.")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "audit_log",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "audit_log",
                type: "bigint unsigned",
                nullable: false,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Record version used for optimistic concurrency control.")
                .OldAnnotation("Relational:ColumnOrder", 16);

            migrationBuilder.AlterColumn<string>(
                name: "payload_json",
                table: "audit_log",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldComment: "Redacted JSON snapshot of changed fields.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "occurred_at",
                table: "audit_log",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "UTC time when the change occurred.")
                .OldAnnotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "audit_log",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who last modified the record.")
                .OldAnnotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "audit_log",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Ledger context of the change.")
                .OldAnnotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<string>(
                name: "entity_type",
                table: "audit_log",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100,
                oldComment: "Logical type name of the affected entity.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<byte[]>(
                name: "entity_id",
                table: "audit_log",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Identifier of the affected entity.")
                .OldAnnotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "audit_log",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who deleted the record.")
                .OldAnnotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "audit_log",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "audit_log",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who created the record.")
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "audit_log",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<string>(
                name: "correlation_id",
                table: "audit_log",
                type: "varchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(36)",
                oldMaxLength: 36,
                oldNullable: true,
                oldComment: "Request or idempotency trace identifier.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<byte[]>(
                name: "actor_user_id",
                table: "audit_log",
                type: "binary(16)",
                nullable: true,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldNullable: true,
                oldComment: "User who performed the action when known.")
                .OldAnnotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<string>(
                name: "action",
                table: "audit_log",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50,
                oldComment: "Verb describing the mutation.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "audit_log",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Primary key.")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "account",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<byte>(
                name: "type",
                table: "account",
                type: "tinyint unsigned",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "TINYINT UNSIGNED",
                oldComment: "Account Type Properties (ref: AccountType Enum).")
                .OldAnnotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "account",
                type: "bigint unsigned",
                nullable: false,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Record version used for optimistic concurrency control.")
                .OldAnnotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "account",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(128)",
                oldMaxLength: 128,
                oldComment: "Account Name Properties.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 2);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "account",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who last modified the record.")
                .OldAnnotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "account",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldType: "BINARY(16)",
                oldComment: "Foreign Key Ledger Table")
                .OldAnnotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<ulong>(
                name: "is_system",
                table: "account",
                type: "bit(1)",
                nullable: false,
                oldClrType: typeof(ulong),
                oldType: "bit(1)",
                oldComment: "System-managed account when true.")
                .OldAnnotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "account",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who deleted the record.")
                .OldAnnotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "account",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<string>(
                name: "currency_code",
                table: "account",
                type: "char(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "char(3)",
                oldMaxLength: 3,
                oldComment: "Functional currency for postings.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "account",
                type: "bigint unsigned",
                nullable: true,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who created the record.")
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "account",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .OldAnnotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<string>(
                name: "code",
                table: "account",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(64)",
                oldMaxLength: 64,
                oldNullable: true,
                oldComment: "Account Code Properties.")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "account",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(ulong),
                oldType: "BIGINT UNSIGNED",
                oldComment: "Primary key.")
                .OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddColumn<byte[]>(
                name: "parent_account_id",
                table: "account",
                type: "binary(16)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_account_parent_account_id",
                table: "account",
                column: "parent_account_id");

            migrationBuilder.AddForeignKey(
                name: "fk_account_parent_account_id",
                table: "account",
                column: "parent_account_id",
                principalTable: "account",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
