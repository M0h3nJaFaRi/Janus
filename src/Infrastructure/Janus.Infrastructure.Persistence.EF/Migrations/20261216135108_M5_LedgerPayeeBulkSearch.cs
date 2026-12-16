using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M5_LedgerPayeeBulkSearch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ledger_bulk_edit_session",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    idempotency_id = table.Column<string>(type: "varchar(750)", maxLength: 750, nullable: false, comment: "Client idempotency key for the bulk edit command.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Session status (ref: LedgerBulkEditSessionStatus)."),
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
                    table.PrimaryKey("pk_ledger_bulk_edit_session", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ledger_payee",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    display_name = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false, comment: "Canonical payee label.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    normalized_key = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false, comment: "Normalized lookup key for deduplication.")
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
                    table.PrimaryKey("pk_ledger_payee", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ledger_saved_search_filter",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    name = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false, comment: "User-visible filter name.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    query_spec_json = table.Column<string>(type: "json", nullable: false, comment: "Serialized LedgerTransactionSearchSpec."),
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
                    table.PrimaryKey("pk_ledger_saved_search_filter", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ledger_bulk_edit_change",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    ledger_transaction_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    before_state_json = table.Column<string>(type: "json", nullable: false, comment: "Snapshot before bulk edit (memo, splits, tags)."),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    session_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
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
                    table.PrimaryKey("pk_ledger_bulk_edit_change", x => x.id);
                    table.ForeignKey(
                        name: "fk_ledger_bulk_edit_change_session_id",
                        column: x => x.session_id,
                        principalTable: "ledger_bulk_edit_session",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ledger_payee_alias",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    ledger_payee_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    alias_text = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false, comment: "Raw memo or payee string.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    alias_normalized = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false, comment: "Normalized alias for lookup.")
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
                    table.PrimaryKey("pk_ledger_payee_alias", x => x.id);
                    table.ForeignKey(
                        name: "fk_ledger_payee_alias_ledger_payee_id",
                        column: x => x.ledger_payee_id,
                        principalTable: "ledger_payee",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_bulk_edit_change_ledger_session",
                table: "ledger_bulk_edit_change",
                columns: new[] { "ledger_id", "session_id" });

            migrationBuilder.CreateIndex(
                name: "ux_ledger_bulk_edit_change_session_transaction",
                table: "ledger_bulk_edit_change",
                columns: new[] { "session_id", "ledger_transaction_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_ledger_bulk_edit_session_ledger_id_idempotency_id",
                table: "ledger_bulk_edit_session",
                columns: new[] { "ledger_id", "idempotency_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_ledger_payee_ledger_id_normalized_key",
                table: "ledger_payee",
                columns: new[] { "ledger_id", "normalized_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ledger_payee_alias_ledger_id_ledger_payee_id",
                table: "ledger_payee_alias",
                columns: new[] { "ledger_id", "ledger_payee_id" });

            migrationBuilder.CreateIndex(
                name: "IX_ledger_payee_alias_ledger_payee_id",
                table: "ledger_payee_alias",
                column: "ledger_payee_id");

            migrationBuilder.CreateIndex(
                name: "ux_ledger_payee_alias_ledger_id_alias_normalized",
                table: "ledger_payee_alias",
                columns: new[] { "ledger_id", "alias_normalized" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_ledger_saved_search_filter_ledger_id_name",
                table: "ledger_saved_search_filter",
                columns: new[] { "ledger_id", "name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ledger_bulk_edit_change");

            migrationBuilder.DropTable(
                name: "ledger_payee_alias");

            migrationBuilder.DropTable(
                name: "ledger_saved_search_filter");

            migrationBuilder.DropTable(
                name: "ledger_bulk_edit_session");

            migrationBuilder.DropTable(
                name: "ledger_payee");
        }
    }
}
