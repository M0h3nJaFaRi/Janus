using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M4_NetWorthMultiBasis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "commodity_quote",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true, comment: "Optional ledger override; null is platform-wide."),
                    kind = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    quote_currency_code = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    price_per_gram = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    effective_on = table.Column<DateOnly>(type: "date", nullable: false),
                    source = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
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
                    table.PrimaryKey("pk_commodity_quote", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "exchange_rate",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true, comment: "Optional ledger override; null is platform-wide."),
                    base_currency_code = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false, comment: "1 base = rate quote.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    quote_currency_code = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false, comment: "Quote currency.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    rate = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false, comment: "Units of quote per one unit of base."),
                    effective_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false, comment: "UTC instant from which this rate applies (inclusive)."),
                    source = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Rate source (ref: ExchangeRateSource)."),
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
                    table.PrimaryKey("pk_exchange_rate", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "inflation_index_point",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true, comment: "Optional ledger scope; null is platform series."),
                    effective_on = table.Column<DateOnly>(type: "date", nullable: false),
                    index_value = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    source = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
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
                    table.PrimaryKey("pk_inflation_index_point", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_commodity_quote_lookup",
                table: "commodity_quote",
                columns: new[] { "ledger_id", "kind", "effective_on" });

            migrationBuilder.CreateIndex(
                name: "ix_exchange_rate_lookup",
                table: "exchange_rate",
                columns: new[] { "ledger_id", "base_currency_code", "quote_currency_code", "effective_at" });

            migrationBuilder.CreateIndex(
                name: "ix_inflation_index_point_lookup",
                table: "inflation_index_point",
                columns: new[] { "ledger_id", "effective_on" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "commodity_quote");

            migrationBuilder.DropTable(
                name: "exchange_rate");

            migrationBuilder.DropTable(
                name: "inflation_index_point");
        }
    }
}
