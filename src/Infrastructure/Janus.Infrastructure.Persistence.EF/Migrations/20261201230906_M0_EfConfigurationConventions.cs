using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M0_EfConfigurationConventions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_account_account_ParentAccountId",
                table: "account");

            migrationBuilder.DropForeignKey(
                name: "FK_account_ledger_LedgerId",
                table: "account");

            migrationBuilder.DropForeignKey(
                name: "FK_journal_entry_journal_entry_ReversesEntryId",
                table: "journal_entry");

            migrationBuilder.DropForeignKey(
                name: "FK_journal_entry_ledger_LedgerId",
                table: "journal_entry");

            migrationBuilder.DropForeignKey(
                name: "FK_journal_line_account_AccountId",
                table: "journal_line");

            migrationBuilder.DropForeignKey(
                name: "FK_journal_line_journal_entry_JournalEntryId",
                table: "journal_line");

            migrationBuilder.DropForeignKey(
                name: "FK_journal_line_ledger_LedgerId",
                table: "journal_line");

            migrationBuilder.DropForeignKey(
                name: "FK_ledger_member_ledger_LedgerId",
                table: "ledger_member");

            migrationBuilder.DropForeignKey(
                name: "FK_ledger_member_user_UserId",
                table: "ledger_member");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user",
                table: "user");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ledger_member",
                table: "ledger_member");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ledger",
                table: "ledger");

            migrationBuilder.DropPrimaryKey(
                name: "PK_journal_line",
                table: "journal_line");

            migrationBuilder.DropPrimaryKey(
                name: "PK_journal_entry",
                table: "journal_entry");

            migrationBuilder.DropPrimaryKey(
                name: "PK_change_log",
                table: "change_log");

            migrationBuilder.DropIndex(
                name: "IX_change_log_LedgerId_Seq",
                table: "change_log");

            migrationBuilder.DropPrimaryKey(
                name: "PK_audit_log",
                table: "audit_log");

            migrationBuilder.DropPrimaryKey(
                name: "PK_account",
                table: "account");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "user",
                newName: "phone");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "user",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "user",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "PreferredLocale",
                table: "user",
                newName: "preferred_locale");

            migrationBuilder.RenameColumn(
                name: "DisplayName",
                table: "user",
                newName: "display_name");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "user",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "user",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_user_Phone",
                table: "user",
                newName: "ux_user_phone");

            migrationBuilder.RenameIndex(
                name: "IX_user_Email",
                table: "user",
                newName: "ux_user_email");

            migrationBuilder.RenameColumn(
                name: "Role",
                table: "ledger_member",
                newName: "role");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ledger_member",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "ledger_member",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "ledger_member",
                newName: "modified_by");

            migrationBuilder.RenameColumn(
                name: "LedgerId",
                table: "ledger_member",
                newName: "ledger_id");

            migrationBuilder.RenameColumn(
                name: "DeletedBy",
                table: "ledger_member",
                newName: "deleted_by");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "ledger_member",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "ledger_member",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "ledger_member",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_ledger_member_UserId",
                table: "ledger_member",
                newName: "ix_ledger_member_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_ledger_member_LedgerId_UserId",
                table: "ledger_member",
                newName: "ux_ledger_member_ledger_id_user_id");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "ledger",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ledger",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "ledger",
                newName: "modified_by");

            migrationBuilder.RenameColumn(
                name: "EncryptionMode",
                table: "ledger",
                newName: "encryption_mode");

            migrationBuilder.RenameColumn(
                name: "DeletedBy",
                table: "ledger",
                newName: "deleted_by");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "ledger",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "ledger",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "ledger",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "BaseCurrencyCode",
                table: "ledger",
                newName: "base_currency_code");

            migrationBuilder.RenameColumn(
                name: "Memo",
                table: "journal_line",
                newName: "memo");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "journal_line",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "journal_line",
                newName: "modified_by");

            migrationBuilder.RenameColumn(
                name: "LedgerId",
                table: "journal_line",
                newName: "ledger_id");

            migrationBuilder.RenameColumn(
                name: "JournalEntryId",
                table: "journal_line",
                newName: "journal_entry_id");

            migrationBuilder.RenameColumn(
                name: "FunctionalAmount",
                table: "journal_line",
                newName: "functional_amount");

            migrationBuilder.RenameColumn(
                name: "ExchangeRate",
                table: "journal_line",
                newName: "exchange_rate");

            migrationBuilder.RenameColumn(
                name: "DeletedBy",
                table: "journal_line",
                newName: "deleted_by");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "journal_line",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "CurrencyCode",
                table: "journal_line",
                newName: "currency_code");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "journal_line",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "journal_line",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "AccountId",
                table: "journal_line",
                newName: "account_id");

            migrationBuilder.RenameIndex(
                name: "IX_journal_line_LedgerId_AccountId",
                table: "journal_line",
                newName: "ix_journal_line_ledger_id_account_id");

            migrationBuilder.RenameIndex(
                name: "IX_journal_line_JournalEntryId",
                table: "journal_line",
                newName: "ix_journal_line_journal_entry_id");

            migrationBuilder.RenameIndex(
                name: "IX_journal_line_AccountId",
                table: "journal_line",
                newName: "ix_journal_line_account_id");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "journal_entry",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Memo",
                table: "journal_entry",
                newName: "memo");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "journal_entry",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ReversesEntryId",
                table: "journal_entry",
                newName: "reverses_entry_id");

            migrationBuilder.RenameColumn(
                name: "PostedAt",
                table: "journal_entry",
                newName: "posted_at");

            migrationBuilder.RenameColumn(
                name: "OccurredOn",
                table: "journal_entry",
                newName: "occurred_on");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "journal_entry",
                newName: "modified_by");

            migrationBuilder.RenameColumn(
                name: "LedgerId",
                table: "journal_entry",
                newName: "ledger_id");

            migrationBuilder.RenameColumn(
                name: "DeletedBy",
                table: "journal_entry",
                newName: "deleted_by");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "journal_entry",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "journal_entry",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "journal_entry",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_journal_entry_ReversesEntryId",
                table: "journal_entry",
                newName: "ix_journal_entry_reverses_entry_id");

            migrationBuilder.RenameIndex(
                name: "IX_journal_entry_LedgerId",
                table: "journal_entry",
                newName: "ix_journal_entry_ledger_id");

            migrationBuilder.RenameColumn(
                name: "Operation",
                table: "change_log",
                newName: "operation");

            migrationBuilder.RenameColumn(
                name: "Seq",
                table: "change_log",
                newName: "seq");

            migrationBuilder.RenameColumn(
                name: "OccurredAt",
                table: "change_log",
                newName: "occurred_at");

            migrationBuilder.RenameColumn(
                name: "EntityType",
                table: "change_log",
                newName: "entity_type");

            migrationBuilder.RenameColumn(
                name: "EntityId",
                table: "change_log",
                newName: "entity_id");

            migrationBuilder.RenameColumn(
                name: "AuditLogId",
                table: "change_log",
                newName: "audit_log_id");

            migrationBuilder.RenameColumn(
                name: "LedgerId",
                table: "change_log",
                newName: "ledger_id");

            migrationBuilder.RenameColumn(
                name: "Action",
                table: "audit_log",
                newName: "action");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "audit_log",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Version",
                table: "audit_log",
                newName: "row_version");

            migrationBuilder.RenameColumn(
                name: "PayloadJson",
                table: "audit_log",
                newName: "payload_json");

            migrationBuilder.RenameColumn(
                name: "OccurredAt",
                table: "audit_log",
                newName: "occurred_at");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "audit_log",
                newName: "modified_by");

            migrationBuilder.RenameColumn(
                name: "ModifiedAt",
                table: "audit_log",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "LedgerId",
                table: "audit_log",
                newName: "ledger_id");

            migrationBuilder.RenameColumn(
                name: "EntityType",
                table: "audit_log",
                newName: "entity_type");

            migrationBuilder.RenameColumn(
                name: "EntityId",
                table: "audit_log",
                newName: "entity_id");

            migrationBuilder.RenameColumn(
                name: "DeletedBy",
                table: "audit_log",
                newName: "deleted_by");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "audit_log",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "audit_log",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "audit_log",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "CorrelationId",
                table: "audit_log",
                newName: "correlation_id");

            migrationBuilder.RenameColumn(
                name: "ActorUserId",
                table: "audit_log",
                newName: "actor_user_id");

            migrationBuilder.RenameIndex(
                name: "IX_audit_log_LedgerId_OccurredAt",
                table: "audit_log",
                newName: "ix_audit_log_ledger_id_occurred_at");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "account",
                newName: "type");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "account",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Code",
                table: "account",
                newName: "code");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "account",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "ParentAccountId",
                table: "account",
                newName: "parent_account_id");

            migrationBuilder.RenameColumn(
                name: "ModifiedBy",
                table: "account",
                newName: "modified_by");

            migrationBuilder.RenameColumn(
                name: "LedgerId",
                table: "account",
                newName: "ledger_id");

            migrationBuilder.RenameColumn(
                name: "IsSystem",
                table: "account",
                newName: "is_system");

            migrationBuilder.RenameColumn(
                name: "DeletedBy",
                table: "account",
                newName: "deleted_by");

            migrationBuilder.RenameColumn(
                name: "DeletedAt",
                table: "account",
                newName: "deleted_at");

            migrationBuilder.RenameColumn(
                name: "CurrencyCode",
                table: "account",
                newName: "currency_code");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "account",
                newName: "created_by");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "account",
                newName: "created_at");

            migrationBuilder.RenameIndex(
                name: "IX_account_ParentAccountId",
                table: "account",
                newName: "ix_account_parent_account_id");

            migrationBuilder.RenameIndex(
                name: "IX_account_LedgerId_Code",
                table: "account",
                newName: "ux_account_ledger_id_code");

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "user",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<string>(
                name: "display_name",
                table: "user",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "ledger_member",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "user_id",
                table: "ledger_member",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "ledger_member",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "ledger",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "ledger",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "journal_line",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "journal_line",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "journal_entry_id",
                table: "journal_line",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "account_id",
                table: "journal_line",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "journal_entry",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "reverses_entry_id",
                table: "journal_entry",
                type: "binary(16)",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "journal_entry",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "change_id",
                table: "change_log",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "entity_id",
                table: "change_log",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "audit_log_id",
                table: "change_log",
                type: "binary(16)",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "change_log",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "audit_log",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "audit_log",
                type: "bigint unsigned",
                nullable: false,
                oldClrType: typeof(uint),
                oldType: "int unsigned");

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "audit_log",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "entity_id",
                table: "audit_log",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "actor_user_id",
                table: "audit_log",
                type: "binary(16)",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "account",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<byte[]>(
                name: "id",
                table: "account",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "parent_account_id",
                table: "account",
                type: "binary(16)",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "account",
                type: "binary(16)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "char(36)")
                .OldAnnotation("Relational:Collation", "ascii_general_ci");

            migrationBuilder.AddPrimaryKey(
                name: "pk_user",
                table: "user",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_ledger_member",
                table: "ledger_member",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_ledger",
                table: "ledger",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_journal_line",
                table: "journal_line",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_journal_entry",
                table: "journal_entry",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_change_log",
                table: "change_log",
                columns: new[] { "ledger_id", "seq" });

            migrationBuilder.AddPrimaryKey(
                name: "pk_audit_log",
                table: "audit_log",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_account",
                table: "account",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_account_ledger_id",
                table: "account",
                column: "ledger_id",
                principalTable: "ledger",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_account_parent_account_id",
                table: "account",
                column: "parent_account_id",
                principalTable: "account",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_audit_log_ledger_id",
                table: "audit_log",
                column: "ledger_id",
                principalTable: "ledger",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_journal_entry_ledger_id",
                table: "journal_entry",
                column: "ledger_id",
                principalTable: "ledger",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_journal_entry_reverses_entry_id",
                table: "journal_entry",
                column: "reverses_entry_id",
                principalTable: "journal_entry",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_journal_line_account_id",
                table: "journal_line",
                column: "account_id",
                principalTable: "account",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_journal_line_journal_entry_id",
                table: "journal_line",
                column: "journal_entry_id",
                principalTable: "journal_entry",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_journal_line_ledger_id",
                table: "journal_line",
                column: "ledger_id",
                principalTable: "ledger",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ledger_member_ledger_id",
                table: "ledger_member",
                column: "ledger_id",
                principalTable: "ledger",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_ledger_member_user_id",
                table: "ledger_member",
                column: "user_id",
                principalTable: "user",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_account_ledger_id",
                table: "account");

            migrationBuilder.DropForeignKey(
                name: "fk_account_parent_account_id",
                table: "account");

            migrationBuilder.DropForeignKey(
                name: "fk_audit_log_ledger_id",
                table: "audit_log");

            migrationBuilder.DropForeignKey(
                name: "fk_journal_entry_ledger_id",
                table: "journal_entry");

            migrationBuilder.DropForeignKey(
                name: "fk_journal_entry_reverses_entry_id",
                table: "journal_entry");

            migrationBuilder.DropForeignKey(
                name: "fk_journal_line_account_id",
                table: "journal_line");

            migrationBuilder.DropForeignKey(
                name: "fk_journal_line_journal_entry_id",
                table: "journal_line");

            migrationBuilder.DropForeignKey(
                name: "fk_journal_line_ledger_id",
                table: "journal_line");

            migrationBuilder.DropForeignKey(
                name: "fk_ledger_member_ledger_id",
                table: "ledger_member");

            migrationBuilder.DropForeignKey(
                name: "fk_ledger_member_user_id",
                table: "ledger_member");

            migrationBuilder.DropPrimaryKey(
                name: "pk_user",
                table: "user");

            migrationBuilder.DropPrimaryKey(
                name: "pk_ledger_member",
                table: "ledger_member");

            migrationBuilder.DropPrimaryKey(
                name: "pk_ledger",
                table: "ledger");

            migrationBuilder.DropPrimaryKey(
                name: "pk_journal_line",
                table: "journal_line");

            migrationBuilder.DropPrimaryKey(
                name: "pk_journal_entry",
                table: "journal_entry");

            migrationBuilder.DropPrimaryKey(
                name: "pk_change_log",
                table: "change_log");

            migrationBuilder.DropPrimaryKey(
                name: "pk_audit_log",
                table: "audit_log");

            migrationBuilder.DropPrimaryKey(
                name: "pk_account",
                table: "account");

            migrationBuilder.RenameColumn(
                name: "phone",
                table: "user",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "user",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "user",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "preferred_locale",
                table: "user",
                newName: "PreferredLocale");

            migrationBuilder.RenameColumn(
                name: "display_name",
                table: "user",
                newName: "DisplayName");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "user",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "user",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "ux_user_phone",
                table: "user",
                newName: "IX_user_Phone");

            migrationBuilder.RenameIndex(
                name: "ux_user_email",
                table: "user",
                newName: "IX_user_Email");

            migrationBuilder.RenameColumn(
                name: "role",
                table: "ledger_member",
                newName: "Role");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "ledger_member",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "ledger_member",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "modified_by",
                table: "ledger_member",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "ledger_id",
                table: "ledger_member",
                newName: "LedgerId");

            migrationBuilder.RenameColumn(
                name: "deleted_by",
                table: "ledger_member",
                newName: "DeletedBy");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "ledger_member",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "created_by",
                table: "ledger_member",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "ledger_member",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "ux_ledger_member_ledger_id_user_id",
                table: "ledger_member",
                newName: "IX_ledger_member_LedgerId_UserId");

            migrationBuilder.RenameIndex(
                name: "ix_ledger_member_user_id",
                table: "ledger_member",
                newName: "IX_ledger_member_UserId");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "ledger",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "ledger",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "modified_by",
                table: "ledger",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "encryption_mode",
                table: "ledger",
                newName: "EncryptionMode");

            migrationBuilder.RenameColumn(
                name: "deleted_by",
                table: "ledger",
                newName: "DeletedBy");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "ledger",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "created_by",
                table: "ledger",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "ledger",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "base_currency_code",
                table: "ledger",
                newName: "BaseCurrencyCode");

            migrationBuilder.RenameColumn(
                name: "memo",
                table: "journal_line",
                newName: "Memo");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "journal_line",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "modified_by",
                table: "journal_line",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "ledger_id",
                table: "journal_line",
                newName: "LedgerId");

            migrationBuilder.RenameColumn(
                name: "journal_entry_id",
                table: "journal_line",
                newName: "JournalEntryId");

            migrationBuilder.RenameColumn(
                name: "functional_amount",
                table: "journal_line",
                newName: "FunctionalAmount");

            migrationBuilder.RenameColumn(
                name: "exchange_rate",
                table: "journal_line",
                newName: "ExchangeRate");

            migrationBuilder.RenameColumn(
                name: "deleted_by",
                table: "journal_line",
                newName: "DeletedBy");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "journal_line",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "currency_code",
                table: "journal_line",
                newName: "CurrencyCode");

            migrationBuilder.RenameColumn(
                name: "created_by",
                table: "journal_line",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "journal_line",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "account_id",
                table: "journal_line",
                newName: "AccountId");

            migrationBuilder.RenameIndex(
                name: "ix_journal_line_ledger_id_account_id",
                table: "journal_line",
                newName: "IX_journal_line_LedgerId_AccountId");

            migrationBuilder.RenameIndex(
                name: "ix_journal_line_journal_entry_id",
                table: "journal_line",
                newName: "IX_journal_line_JournalEntryId");

            migrationBuilder.RenameIndex(
                name: "ix_journal_line_account_id",
                table: "journal_line",
                newName: "IX_journal_line_AccountId");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "journal_entry",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "memo",
                table: "journal_entry",
                newName: "Memo");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "journal_entry",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "reverses_entry_id",
                table: "journal_entry",
                newName: "ReversesEntryId");

            migrationBuilder.RenameColumn(
                name: "posted_at",
                table: "journal_entry",
                newName: "PostedAt");

            migrationBuilder.RenameColumn(
                name: "occurred_on",
                table: "journal_entry",
                newName: "OccurredOn");

            migrationBuilder.RenameColumn(
                name: "modified_by",
                table: "journal_entry",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "ledger_id",
                table: "journal_entry",
                newName: "LedgerId");

            migrationBuilder.RenameColumn(
                name: "deleted_by",
                table: "journal_entry",
                newName: "DeletedBy");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "journal_entry",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "created_by",
                table: "journal_entry",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "journal_entry",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "ix_journal_entry_reverses_entry_id",
                table: "journal_entry",
                newName: "IX_journal_entry_ReversesEntryId");

            migrationBuilder.RenameIndex(
                name: "ix_journal_entry_ledger_id",
                table: "journal_entry",
                newName: "IX_journal_entry_LedgerId");

            migrationBuilder.RenameColumn(
                name: "operation",
                table: "change_log",
                newName: "Operation");

            migrationBuilder.RenameColumn(
                name: "seq",
                table: "change_log",
                newName: "Seq");

            migrationBuilder.RenameColumn(
                name: "occurred_at",
                table: "change_log",
                newName: "OccurredAt");

            migrationBuilder.RenameColumn(
                name: "entity_type",
                table: "change_log",
                newName: "EntityType");

            migrationBuilder.RenameColumn(
                name: "entity_id",
                table: "change_log",
                newName: "EntityId");

            migrationBuilder.RenameColumn(
                name: "audit_log_id",
                table: "change_log",
                newName: "AuditLogId");

            migrationBuilder.RenameColumn(
                name: "ledger_id",
                table: "change_log",
                newName: "LedgerId");

            migrationBuilder.RenameColumn(
                name: "action",
                table: "audit_log",
                newName: "Action");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "audit_log",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                table: "audit_log",
                newName: "ModifiedAt");

            migrationBuilder.RenameColumn(
                name: "row_version",
                table: "audit_log",
                newName: "Version");

            migrationBuilder.RenameColumn(
                name: "payload_json",
                table: "audit_log",
                newName: "PayloadJson");

            migrationBuilder.RenameColumn(
                name: "occurred_at",
                table: "audit_log",
                newName: "OccurredAt");

            migrationBuilder.RenameColumn(
                name: "modified_by",
                table: "audit_log",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "ledger_id",
                table: "audit_log",
                newName: "LedgerId");

            migrationBuilder.RenameColumn(
                name: "entity_type",
                table: "audit_log",
                newName: "EntityType");

            migrationBuilder.RenameColumn(
                name: "entity_id",
                table: "audit_log",
                newName: "EntityId");

            migrationBuilder.RenameColumn(
                name: "deleted_by",
                table: "audit_log",
                newName: "DeletedBy");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "audit_log",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "created_by",
                table: "audit_log",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "audit_log",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "correlation_id",
                table: "audit_log",
                newName: "CorrelationId");

            migrationBuilder.RenameColumn(
                name: "actor_user_id",
                table: "audit_log",
                newName: "ActorUserId");

            migrationBuilder.RenameIndex(
                name: "ix_audit_log_ledger_id_occurred_at",
                table: "audit_log",
                newName: "IX_audit_log_LedgerId_OccurredAt");

            migrationBuilder.RenameColumn(
                name: "type",
                table: "account",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "account",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "code",
                table: "account",
                newName: "Code");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "account",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "parent_account_id",
                table: "account",
                newName: "ParentAccountId");

            migrationBuilder.RenameColumn(
                name: "modified_by",
                table: "account",
                newName: "ModifiedBy");

            migrationBuilder.RenameColumn(
                name: "ledger_id",
                table: "account",
                newName: "LedgerId");

            migrationBuilder.RenameColumn(
                name: "is_system",
                table: "account",
                newName: "IsSystem");

            migrationBuilder.RenameColumn(
                name: "deleted_by",
                table: "account",
                newName: "DeletedBy");

            migrationBuilder.RenameColumn(
                name: "deleted_at",
                table: "account",
                newName: "DeletedAt");

            migrationBuilder.RenameColumn(
                name: "currency_code",
                table: "account",
                newName: "CurrencyCode");

            migrationBuilder.RenameColumn(
                name: "created_by",
                table: "account",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "account",
                newName: "CreatedAt");

            migrationBuilder.RenameIndex(
                name: "ux_account_ledger_id_code",
                table: "account",
                newName: "IX_account_LedgerId_Code");

            migrationBuilder.RenameIndex(
                name: "ix_account_parent_account_id",
                table: "account",
                newName: "IX_account_ParentAccountId");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "user",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<string>(
                name: "DisplayName",
                table: "user",
                type: "varchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "ledger_member",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "ledger_member",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "LedgerId",
                table: "ledger_member",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ledger",
                type: "varchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "ledger",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "journal_line",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "LedgerId",
                table: "journal_line",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "JournalEntryId",
                table: "journal_line",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "AccountId",
                table: "journal_line",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "journal_entry",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "ReversesEntryId",
                table: "journal_entry",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "LedgerId",
                table: "journal_entry",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "change_id",
                table: "change_log",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "EntityId",
                table: "change_log",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "AuditLogId",
                table: "change_log",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "LedgerId",
                table: "change_log",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "audit_log",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<uint>(
                name: "Version",
                table: "audit_log",
                type: "int unsigned",
                nullable: false,
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned");

            migrationBuilder.AlterColumn<Guid>(
                name: "LedgerId",
                table: "audit_log",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "EntityId",
                table: "audit_log",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "ActorUserId",
                table: "audit_log",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "account",
                type: "varchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "account",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AlterColumn<Guid>(
                name: "ParentAccountId",
                table: "account",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "LedgerId",
                table: "account",
                type: "char(36)",
                nullable: false,
                collation: "ascii_general_ci",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_user",
                table: "user",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ledger_member",
                table: "ledger_member",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ledger",
                table: "ledger",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_journal_line",
                table: "journal_line",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_journal_entry",
                table: "journal_entry",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_change_log",
                table: "change_log",
                columns: new[] { "LedgerId", "Seq" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_audit_log",
                table: "audit_log",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_account",
                table: "account",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_change_log_LedgerId_Seq",
                table: "change_log",
                columns: new[] { "LedgerId", "Seq" });

            migrationBuilder.AddForeignKey(
                name: "FK_account_account_ParentAccountId",
                table: "account",
                column: "ParentAccountId",
                principalTable: "account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_account_ledger_LedgerId",
                table: "account",
                column: "LedgerId",
                principalTable: "ledger",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_journal_entry_journal_entry_ReversesEntryId",
                table: "journal_entry",
                column: "ReversesEntryId",
                principalTable: "journal_entry",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_journal_entry_ledger_LedgerId",
                table: "journal_entry",
                column: "LedgerId",
                principalTable: "ledger",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_journal_line_account_AccountId",
                table: "journal_line",
                column: "AccountId",
                principalTable: "account",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_journal_line_journal_entry_JournalEntryId",
                table: "journal_line",
                column: "JournalEntryId",
                principalTable: "journal_entry",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_journal_line_ledger_LedgerId",
                table: "journal_line",
                column: "LedgerId",
                principalTable: "ledger",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ledger_member_ledger_LedgerId",
                table: "ledger_member",
                column: "LedgerId",
                principalTable: "ledger",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ledger_member_user_UserId",
                table: "ledger_member",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
