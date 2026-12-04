using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M4_AssetFifoDisposals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "asset_disposal",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    disposed_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    quantity = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    gross_proceeds = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    disposal_fees = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    currency_code = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    total_realized_gain_loss = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    asset_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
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
                    table.PrimaryKey("pk_asset_disposal", x => x.id);
                    table.ForeignKey(
                        name: "fk_asset_disposal_asset_id",
                        column: x => x.asset_id,
                        principalTable: "asset",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "asset_disposal_lot_allocation",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    quantity = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    allocated_cost_basis = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    allocated_proceeds = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    realized_gain_loss = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    currency_code = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    disposal_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    lot_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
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
                    table.PrimaryKey("pk_asset_disposal_lot_allocation", x => x.id);
                    table.ForeignKey(
                        name: "fk_asset_disposal_lot_allocation_disposal_id",
                        column: x => x.disposal_id,
                        principalTable: "asset_disposal",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_asset_disposal_asset_disposed_on",
                table: "asset_disposal",
                columns: new[] { "asset_id", "disposed_on" });

            migrationBuilder.CreateIndex(
                name: "ix_asset_disposal_ledger_disposed_on",
                table: "asset_disposal",
                columns: new[] { "ledger_id", "disposed_on" });

            migrationBuilder.CreateIndex(
                name: "ix_asset_disposal_lot_allocation_lot_id",
                table: "asset_disposal_lot_allocation",
                column: "lot_id");

            migrationBuilder.CreateIndex(
                name: "ux_asset_disposal_lot_allocation_disposal_lot",
                table: "asset_disposal_lot_allocation",
                columns: new[] { "disposal_id", "lot_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "asset_disposal_lot_allocation");

            migrationBuilder.DropTable(
                name: "asset_disposal");
        }
    }
}
