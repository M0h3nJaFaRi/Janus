using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M7_LedgerCustomFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ledger_custom_field_definition",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false, comment: "Display name unique per ledger.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    value_type = table.Column<byte>(type: "tinyint unsigned", nullable: false, comment: "Typed storage discriminator."),
                    applies_to = table.Column<byte>(type: "tinyint unsigned", nullable: false, comment: "Target entity kind."),
                    select_options_json = table.Column<string>(type: "varchar(2048)", nullable: false, comment: "JSON array of SingleSelect option keys.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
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
                    table.PrimaryKey("pk_ledger_custom_field_definition", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ledger_custom_field_value",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    value_text = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true, comment: "Text value.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    value_number = table.Column<decimal>(type: "decimal(28,8)", nullable: true, comment: "Numeric value."),
                    value_boolean = table.Column<ulong>(type: "bit(1)", nullable: true, comment: "Boolean value."),
                    value_date = table.Column<DateOnly>(type: "date", nullable: true, comment: "Date value."),
                    value_option_key = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true, comment: "SingleSelect option key.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Owning ledger."),
                    definition_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Field definition."),
                    ledger_transaction_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Transaction receiving the value."),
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
                    table.PrimaryKey("pk_ledger_custom_field_value", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ux_ledger_custom_field_definition_ledger_id_name",
                table: "ledger_custom_field_definition",
                columns: new[] { "ledger_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ledger_custom_field_value_ledger_id_transaction_id",
                table: "ledger_custom_field_value",
                columns: new[] { "ledger_id", "ledger_transaction_id" });

            migrationBuilder.CreateIndex(
                name: "ux_ledger_custom_field_value_ledger_definition_transaction",
                table: "ledger_custom_field_value",
                columns: new[] { "ledger_id", "definition_id", "ledger_transaction_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ledger_custom_field_definition");

            migrationBuilder.DropTable(
                name: "ledger_custom_field_value");
        }
    }
}
