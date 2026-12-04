using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M4_AssetDepreciationDepositInterest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "asset_deposit_interest_accrual",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    asset_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    period_start_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    period_end_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    principal_basis = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    interest_amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    currency_code = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    ledger_transaction_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true),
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
                    table.PrimaryKey("pk_asset_deposit_interest_accrual", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "asset_deposit_interest_plan",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    asset_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    annual_nominal_rate = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    accrual_day_of_month = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    income_account_id = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    accrues_from = table.Column<DateOnly>(type: "DATE", nullable: false),
                    is_active = table.Column<ulong>(type: "BIT(1)", nullable: false),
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
                    table.PrimaryKey("pk_asset_deposit_interest_plan", x => x.id);
                    table.ForeignKey(
                        name: "fk_asset_deposit_interest_plan_asset_id",
                        column: x => x.asset_id,
                        principalTable: "asset",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "asset_depreciation_schedule",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    asset_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    method = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    depreciable_basis = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    salvage_value = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    life_months = table.Column<int>(type: "INT", nullable: false),
                    declining_balance_multiplier = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    start_on = table.Column<DateOnly>(type: "DATE", nullable: false),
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
                    table.PrimaryKey("pk_asset_depreciation_schedule", x => x.id);
                    table.ForeignKey(
                        name: "fk_asset_depreciation_schedule_asset_id",
                        column: x => x.asset_id,
                        principalTable: "asset",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "asset_depreciation_period",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    schedule_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    period_index = table.Column<int>(type: "INT", nullable: false),
                    period_end_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    opening_book_value = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    depreciation_amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    closing_book_value = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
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
                    table.PrimaryKey("pk_asset_depreciation_period", x => x.id);
                    table.ForeignKey(
                        name: "fk_asset_depreciation_period_schedule_id",
                        column: x => x.schedule_id,
                        principalTable: "asset_depreciation_schedule",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_asset_deposit_interest_accrual_ledger_id",
                table: "asset_deposit_interest_accrual",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ix_asset_deposit_interest_accrual_status_period_end",
                table: "asset_deposit_interest_accrual",
                columns: new[] { "status", "period_end_on" });

            migrationBuilder.CreateIndex(
                name: "ux_asset_deposit_interest_accrual_asset_period_end",
                table: "asset_deposit_interest_accrual",
                columns: new[] { "asset_id", "period_end_on" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_asset_deposit_interest_plan_ledger_active",
                table: "asset_deposit_interest_plan",
                columns: new[] { "ledger_id", "is_active" });

            migrationBuilder.CreateIndex(
                name: "ux_asset_deposit_interest_plan_asset_id",
                table: "asset_deposit_interest_plan",
                column: "asset_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_asset_depreciation_period_schedule_index",
                table: "asset_depreciation_period",
                columns: new[] { "schedule_id", "period_index" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_asset_depreciation_schedule_ledger_id",
                table: "asset_depreciation_schedule",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ux_asset_depreciation_schedule_asset_id",
                table: "asset_depreciation_schedule",
                column: "asset_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "asset_deposit_interest_accrual");

            migrationBuilder.DropTable(
                name: "asset_deposit_interest_plan");

            migrationBuilder.DropTable(
                name: "asset_depreciation_period");

            migrationBuilder.DropTable(
                name: "asset_depreciation_schedule");
        }
    }
}
