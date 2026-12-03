using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M2_CreditBnplMonthLock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "account",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 13)
                .OldAnnotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "account",
                type: "bigint unsigned",
                nullable: false,
                comment: "Record version used for optimistic concurrency control.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Record version used for optimistic concurrency control.")
                .Annotation("Relational:ColumnOrder", 17)
                .OldAnnotation("Relational:ColumnOrder", 16);

            migrationBuilder.AlterColumn<ulong>(
                name: "parent_id",
                table: "account",
                type: "BIGINT UNSIGNED",
                nullable: true,
                comment: "Foreign Key Parent Account",
                oldClrType: typeof(ulong),
                oldType: "BIGINT UNSIGNED",
                oldNullable: true,
                oldComment: "Foreign Key Parent Account")
                .Annotation("Relational:ColumnOrder", 10)
                .OldAnnotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "account",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who last modified the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who last modified the record.")
                .Annotation("Relational:ColumnOrder", 14)
                .OldAnnotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "account",
                type: "BINARY(16)",
                nullable: false,
                comment: "Foreign Key Ledger Table",
                oldClrType: typeof(byte[]),
                oldType: "BINARY(16)",
                oldComment: "Foreign Key Ledger Table")
                .Annotation("Relational:ColumnOrder", 9)
                .OldAnnotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "account",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who deleted the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who deleted the record.")
                .Annotation("Relational:ColumnOrder", 16)
                .OldAnnotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "account",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 15)
                .OldAnnotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "account",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who created the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who created the record.")
                .Annotation("Relational:ColumnOrder", 12)
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "account",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 11)
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AddColumn<byte>(
                name: "liability_kind",
                table: "account",
                type: "tinyint unsigned",
                nullable: true,
                comment: "LED-12 classification when liability account is credit/BNPL.")
                .Annotation("Relational:ColumnOrder", 8);

            migrationBuilder.CreateTable(
                name: "budget_month_lock",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    budget_period_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Budget period under lock."),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Open vs locked (ref: BudgetMonthLockStatus)."),
                    locked_at_utc = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Last lock timestamp UTC."),
                    unlocked_at_utc = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Last unlock timestamp UTC."),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Owning ledger."),
                    created_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false, comment: "Record creation date and time in UTC."),
                    created_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who created the record."),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Last record modification date and time in UTC."),
                    modified_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who last modified the record."),
                    deleted_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Record soft deletion date and time in UTC."),
                    deleted_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who deleted the record."),
                    row_version = table.Column<ulong>(type: "bigint unsigned", nullable: false, comment: "Record version used for optimistic concurrency control.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_budget_month_lock", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "budget_month_unlock_audit",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    budget_month_lock_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Parent lock row."),
                    budget_period_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Unlocked budget period."),
                    reason = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: false, comment: "Operator justification.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    unlocked_at_utc = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false, comment: "Unlock effective time UTC."),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Owning ledger."),
                    created_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false, comment: "Record creation date and time in UTC."),
                    created_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who created the record."),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Last record modification date and time in UTC."),
                    modified_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who last modified the record."),
                    deleted_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Record soft deletion date and time in UTC."),
                    deleted_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who deleted the record."),
                    row_version = table.Column<ulong>(type: "bigint unsigned", nullable: false, comment: "Record version used for optimistic concurrency control.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_budget_month_unlock_audit", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ledger_liability_profile",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    account_id = table.Column<ulong>(type: "BIGINT UNSIGNED", nullable: false, comment: "Linked liability account."),
                    kind = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Credit card vs BNPL (ref: LiabilityAccountKind)."),
                    payment_reserve_envelope_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true, comment: "Envelope receiving automatic payment reserve."),
                    fees_interest_category_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true, comment: "Category for fees and interest splits."),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Owning ledger."),
                    created_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false, comment: "Record creation date and time in UTC."),
                    created_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who created the record."),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Last record modification date and time in UTC."),
                    modified_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who last modified the record."),
                    deleted_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Record soft deletion date and time in UTC."),
                    deleted_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who deleted the record."),
                    row_version = table.Column<ulong>(type: "bigint unsigned", nullable: false, comment: "Record version used for optimistic concurrency control.")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_liability_profile", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ux_budget_month_lock_ledger_period",
                table: "budget_month_lock",
                columns: new[] { "ledger_id", "budget_period_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_budget_month_unlock_audit_ledger_period",
                table: "budget_month_unlock_audit",
                columns: new[] { "ledger_id", "budget_period_id" });

            migrationBuilder.CreateIndex(
                name: "ux_ledger_liability_profile_ledger_account",
                table: "ledger_liability_profile",
                columns: new[] { "ledger_id", "account_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "budget_month_lock");

            migrationBuilder.DropTable(
                name: "budget_month_unlock_audit");

            migrationBuilder.DropTable(
                name: "ledger_liability_profile");

            migrationBuilder.DropColumn(
                name: "liability_kind",
                table: "account");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "account",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 12)
                .OldAnnotation("Relational:ColumnOrder", 13);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "account",
                type: "bigint unsigned",
                nullable: false,
                comment: "Record version used for optimistic concurrency control.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Record version used for optimistic concurrency control.")
                .Annotation("Relational:ColumnOrder", 16)
                .OldAnnotation("Relational:ColumnOrder", 17);

            migrationBuilder.AlterColumn<ulong>(
                name: "parent_id",
                table: "account",
                type: "BIGINT UNSIGNED",
                nullable: true,
                comment: "Foreign Key Parent Account",
                oldClrType: typeof(ulong),
                oldType: "BIGINT UNSIGNED",
                oldNullable: true,
                oldComment: "Foreign Key Parent Account")
                .Annotation("Relational:ColumnOrder", 9)
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "account",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who last modified the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who last modified the record.")
                .Annotation("Relational:ColumnOrder", 13)
                .OldAnnotation("Relational:ColumnOrder", 14);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "account",
                type: "BINARY(16)",
                nullable: false,
                comment: "Foreign Key Ledger Table",
                oldClrType: typeof(byte[]),
                oldType: "BINARY(16)",
                oldComment: "Foreign Key Ledger Table")
                .Annotation("Relational:ColumnOrder", 8)
                .OldAnnotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "account",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who deleted the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who deleted the record.")
                .Annotation("Relational:ColumnOrder", 15)
                .OldAnnotation("Relational:ColumnOrder", 16);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "account",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 14)
                .OldAnnotation("Relational:ColumnOrder", 15);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "account",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who created the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who created the record.")
                .Annotation("Relational:ColumnOrder", 11)
                .OldAnnotation("Relational:ColumnOrder", 12);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "account",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 10)
                .OldAnnotation("Relational:ColumnOrder", 11);
        }
    }
}
