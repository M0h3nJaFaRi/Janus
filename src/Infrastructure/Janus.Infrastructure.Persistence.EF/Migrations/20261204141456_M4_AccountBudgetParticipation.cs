using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M4_AccountBudgetParticipation : Migration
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
                .Annotation("Relational:ColumnOrder", 14)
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
                .Annotation("Relational:ColumnOrder", 18)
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
                .Annotation("Relational:ColumnOrder", 11)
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
                .Annotation("Relational:ColumnOrder", 15)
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
                .Annotation("Relational:ColumnOrder", 10)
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
                .Annotation("Relational:ColumnOrder", 17)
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
                .Annotation("Relational:ColumnOrder", 16)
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
                .Annotation("Relational:ColumnOrder", 13)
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
                .Annotation("Relational:ColumnOrder", 12)
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AddColumn<byte>(
                name: "budget_participation",
                table: "account",
                type: "tinyint unsigned",
                nullable: true,
                comment: "LED-11 on/off budget for asset accounts (ref: BudgetParticipation).")
                .Annotation("Relational:ColumnOrder", 9);

            // LED-11 backfill: liquid asset -> on-budget (0); other assets -> off-budget (1).
            migrationBuilder.Sql(
                """
                UPDATE account
                SET budget_participation = CASE
                    WHEN liquid_kind IS NOT NULL THEN 0
                    ELSE 1
                END
                WHERE type = 0;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "budget_participation",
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
                .Annotation("Relational:ColumnOrder", 13)
                .OldAnnotation("Relational:ColumnOrder", 14);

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
                .OldAnnotation("Relational:ColumnOrder", 18);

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
                .OldAnnotation("Relational:ColumnOrder", 11);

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
                .OldAnnotation("Relational:ColumnOrder", 15);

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
                .OldAnnotation("Relational:ColumnOrder", 10);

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
                .OldAnnotation("Relational:ColumnOrder", 17);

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
                .OldAnnotation("Relational:ColumnOrder", 16);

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
                .OldAnnotation("Relational:ColumnOrder", 13);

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
                .OldAnnotation("Relational:ColumnOrder", 12);
        }
    }
}
