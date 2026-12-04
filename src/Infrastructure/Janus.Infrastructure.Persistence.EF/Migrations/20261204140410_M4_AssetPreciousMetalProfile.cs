using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M4_AssetPreciousMetalProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "asset_precious_metal_profile",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    asset_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    weight_grams = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    purity_karat = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false, comment: "Karat scale (0,24]; fine weight uses karat/24."),
                    making_charge_amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false, comment: "Ojrat capitalized into cost."),
                    tax_amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    coin_denomination = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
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
                    table.PrimaryKey("pk_asset_precious_metal_profile", x => x.id);
                    table.ForeignKey(
                        name: "fk_asset_precious_metal_profile_asset_id",
                        column: x => x.asset_id,
                        principalTable: "asset",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ux_asset_precious_metal_profile_asset_id",
                table: "asset_precious_metal_profile",
                column: "asset_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "asset_precious_metal_profile");
        }
    }
}
