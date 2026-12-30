using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M6_ProjectsPlanningReports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "ledger_transaction",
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
                table: "ledger_transaction",
                type: "bigint unsigned",
                nullable: false,
                comment: "Record version used for optimistic concurrency control.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Record version used for optimistic concurrency control.")
                .Annotation("Relational:ColumnOrder", 18)
                .OldAnnotation("Relational:ColumnOrder", 17);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "ledger_transaction",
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
                table: "ledger_transaction",
                type: "binary(16)",
                nullable: false,
                comment: "Ledger tenant.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Ledger tenant.")
                .Annotation("Relational:ColumnOrder", 11)
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "ledger_transaction",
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
                table: "ledger_transaction",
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
                table: "ledger_transaction",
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
                table: "ledger_transaction",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 12)
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AddColumn<byte[]>(
                name: "project_id",
                table: "ledger_transaction",
                type: "binary(16)",
                nullable: true)
                .Annotation("Relational:ColumnOrder", 10);

            migrationBuilder.CreateTable(
                name: "ledger_financial_summary",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    period_kind = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    period_start_on = table.Column<DateOnly>(type: "date", nullable: false),
                    period_end_on = table.Column<DateOnly>(type: "date", nullable: false),
                    payload_json = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    generated_at_utc = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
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
                    table.PrimaryKey("pk_ledger_financial_summary", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ledger_project",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    kind = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    currency_code = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    budget_amount = table.Column<decimal>(type: "decimal(28,8)", nullable: true),
                    starts_on = table.Column<DateOnly>(type: "date", nullable: true),
                    ends_on = table.Column<DateOnly>(type: "date", nullable: true),
                    notes = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    is_archived = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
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
                    table.PrimaryKey("pk_ledger_project", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "planning_wishlist_item",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    title = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    priority_order = table.Column<int>(type: "int", nullable: false),
                    target_on = table.Column<DateOnly>(type: "date", nullable: true),
                    is_purchased = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false, comment: "Record creation date and time in UTC."),
                    created_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who created the record."),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Last record modification date and time in UTC."),
                    modified_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who last modified the record."),
                    deleted_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Record soft deletion date and time in UTC."),
                    deleted_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who deleted the record."),
                    row_version = table.Column<ulong>(type: "bigint unsigned", nullable: false, comment: "Record version used for optimistic concurrency control."),
                    target_amount = table.Column<decimal>(type: "decimal(28,8)", nullable: false),
                    currency_code = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_planning_wishlist_item", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transaction_ledger_id_project_id",
                table: "ledger_transaction",
                columns: new[] { "ledger_id", "project_id" });

            migrationBuilder.CreateIndex(
                name: "IX_ledger_transaction_project_id",
                table: "ledger_transaction",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "ux_ledger_financial_summary_period",
                table: "ledger_financial_summary",
                columns: new[] { "ledger_id", "period_kind", "period_start_on" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ledger_project_ledger_id",
                table: "ledger_project",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ix_planning_wishlist_item_ledger_id",
                table: "planning_wishlist_item",
                column: "ledger_id");

            migrationBuilder.AddForeignKey(
                name: "fk_ledger_transaction_project_id",
                table: "ledger_transaction",
                column: "project_id",
                principalTable: "ledger_project",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_ledger_transaction_project_id",
                table: "ledger_transaction");

            migrationBuilder.DropTable(
                name: "ledger_financial_summary");

            migrationBuilder.DropTable(
                name: "ledger_project");

            migrationBuilder.DropTable(
                name: "planning_wishlist_item");

            migrationBuilder.DropIndex(
                name: "ix_ledger_transaction_ledger_id_project_id",
                table: "ledger_transaction");

            migrationBuilder.DropIndex(
                name: "IX_ledger_transaction_project_id",
                table: "ledger_transaction");

            migrationBuilder.DropColumn(
                name: "project_id",
                table: "ledger_transaction");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "ledger_transaction",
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
                table: "ledger_transaction",
                type: "bigint unsigned",
                nullable: false,
                comment: "Record version used for optimistic concurrency control.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Record version used for optimistic concurrency control.")
                .Annotation("Relational:ColumnOrder", 17)
                .OldAnnotation("Relational:ColumnOrder", 18);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "ledger_transaction",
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
                table: "ledger_transaction",
                type: "binary(16)",
                nullable: false,
                comment: "Ledger tenant.",
                oldClrType: typeof(byte[]),
                oldType: "binary(16)",
                oldComment: "Ledger tenant.")
                .Annotation("Relational:ColumnOrder", 10)
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "ledger_transaction",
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
                table: "ledger_transaction",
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
                table: "ledger_transaction",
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
                table: "ledger_transaction",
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
