using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M2_EnvelopeCategoryProgress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "budget_envelope",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false, comment: "Envelope display name.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    sort_order = table.Column<int>(type: "INT", nullable: false, comment: "Sort order in UI."),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Owning ledger."),
                    category_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true, comment: "Optional linked category."),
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
                    table.PrimaryKey("pk_budget_envelope", x => x.id);
                    table.ForeignKey(
                        name: "fk_budget_envelope_category_id",
                        column: x => x.category_id,
                        principalTable: "transaction_category",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "budget_envelope_funding",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    assigned_amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false, comment: "Cash assigned to envelope for the period."),
                    currency_code = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false, comment: "ISO 4217 for assigned amount.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Owning ledger."),
                    budget_period_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Budget period."),
                    budget_envelope_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Envelope."),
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
                    table.PrimaryKey("pk_budget_envelope_funding", x => x.id);
                    table.ForeignKey(
                        name: "fk_budget_envelope_funding_budget_envelope_id",
                        column: x => x.budget_envelope_id,
                        principalTable: "budget_envelope",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_budget_envelope_funding_budget_period_id",
                        column: x => x.budget_period_id,
                        principalTable: "budget_period",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_budget_envelope_category_id",
                table: "budget_envelope",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_budget_envelope_ledger_id",
                table: "budget_envelope",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ux_budget_envelope_ledger_name",
                table: "budget_envelope",
                columns: new[] { "ledger_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_budget_envelope_funding_budget_envelope_id",
                table: "budget_envelope_funding",
                column: "budget_envelope_id");

            migrationBuilder.CreateIndex(
                name: "ix_budget_envelope_funding_budget_period_id",
                table: "budget_envelope_funding",
                column: "budget_period_id");

            migrationBuilder.CreateIndex(
                name: "ux_budget_envelope_funding_period_envelope",
                table: "budget_envelope_funding",
                columns: new[] { "ledger_id", "budget_period_id", "budget_envelope_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "budget_envelope_funding");

            migrationBuilder.DropTable(
                name: "budget_envelope");
        }
    }
}
