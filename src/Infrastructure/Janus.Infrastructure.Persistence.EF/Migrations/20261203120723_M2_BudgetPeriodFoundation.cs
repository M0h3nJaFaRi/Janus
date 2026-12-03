using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M2_BudgetPeriodFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "budget_ledger_settings",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key; equals ledger id."),
                    calendar_kind = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Budget period calendar (ref: BudgetPeriodCalendarKind)."),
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
                    table.PrimaryKey("pk_budget_ledger_settings", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "budget_period",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    calendar_kind = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Period calendar kind."),
                    jalali_year = table.Column<int>(type: "INT", nullable: false, comment: "Jalali year when calendar is Jalali."),
                    jalali_month = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Jalali month 1-12."),
                    start_on = table.Column<DateOnly>(type: "DATE", nullable: false, comment: "Inclusive period start."),
                    end_on = table.Column<DateOnly>(type: "DATE", nullable: false, comment: "Inclusive period end."),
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
                    table.PrimaryKey("pk_budget_period", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "budget_category_allocation",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    planned_amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false, comment: "Planned cap in currency."),
                    currency_code = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false, comment: "ISO 4217 for planned amount.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    rollover_policy = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Rollover policy for next period."),
                    rollover_carry_in = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false, comment: "Carry applied at period start."),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Owning ledger."),
                    budget_period_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Parent budget period."),
                    category_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Transaction category."),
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
                    table.PrimaryKey("pk_budget_category_allocation", x => x.id);
                    table.ForeignKey(
                        name: "fk_budget_category_allocation_budget_period_id",
                        column: x => x.budget_period_id,
                        principalTable: "budget_period",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_budget_category_allocation_budget_period_id",
                table: "budget_category_allocation",
                column: "budget_period_id");

            migrationBuilder.CreateIndex(
                name: "ux_budget_category_allocation_period_category",
                table: "budget_category_allocation",
                columns: new[] { "ledger_id", "budget_period_id", "category_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_budget_ledger_settings_ledger_id",
                table: "budget_ledger_settings",
                column: "ledger_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_budget_period_ledger_jalali",
                table: "budget_period",
                columns: new[] { "ledger_id", "calendar_kind", "jalali_year", "jalali_month" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "budget_category_allocation");

            migrationBuilder.DropTable(
                name: "budget_ledger_settings");

            migrationBuilder.DropTable(
                name: "budget_period");
        }
    }
}
