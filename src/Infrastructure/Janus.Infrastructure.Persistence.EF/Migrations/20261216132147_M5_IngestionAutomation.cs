using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M5_IngestionAutomation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ingestion_anomaly_flag",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    kind = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Anomaly kind (ref: AnomalyFlagKind)."),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Flag status (ref: AnomalyFlagStatus)."),
                    target_transaction_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    related_transaction_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true),
                    category_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true),
                    reason_json = table.Column<string>(type: "json", nullable: false),
                    detected_at_utc = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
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
                    table.PrimaryKey("pk_ingestion_anomaly_flag", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ingestion_recurring_suggestion",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    pattern_key = table.Column<string>(type: "varchar(750)", maxLength: 750, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Suggestion status (ref: RecurringSuggestionStatus)."),
                    kind = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Posted transaction kind (ref: LedgerTransactionKind)."),
                    primary_account_id = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    counter_account_id = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    memo = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    typical_amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    currency_code = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cadence_days = table.Column<int>(type: "INT", nullable: false),
                    occurrence_count = table.Column<int>(type: "INT", nullable: false),
                    last_occurred_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    next_predicted_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    amount_tolerance_ratio = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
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
                    table.PrimaryKey("pk_ingestion_recurring_suggestion", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "reconciliation_session",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    liquid_account_id = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    statement_ending_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    statement_ending_balance = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    currency_code = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Session status (ref: ReconciliationSessionStatus)."),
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
                    table.PrimaryKey("pk_reconciliation_session", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "reconciliation_session_line",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    ledger_transaction_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    is_cleared = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    cleared_on = table.Column<DateOnly>(type: "DATE", nullable: true),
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
                    table.PrimaryKey("pk_reconciliation_session_line", x => x.id);
                    table.ForeignKey(
                        name: "fk_reconciliation_session_line_session_id",
                        column: x => x.session_id,
                        principalTable: "reconciliation_session",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_ingestion_anomaly_flag_ledger_duplicate_lookup",
                table: "ingestion_anomaly_flag",
                columns: new[] { "ledger_id", "target_transaction_id", "related_transaction_id", "kind", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_ingestion_anomaly_flag_ledger_status_detected",
                table: "ingestion_anomaly_flag",
                columns: new[] { "ledger_id", "status", "detected_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ix_ingestion_anomaly_flag_ledger_target_kind_status",
                table: "ingestion_anomaly_flag",
                columns: new[] { "ledger_id", "target_transaction_id", "kind", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_ingestion_recurring_suggestion_ledger_status_next",
                table: "ingestion_recurring_suggestion",
                columns: new[] { "ledger_id", "status", "next_predicted_on" });

            migrationBuilder.CreateIndex(
                name: "ux_ingestion_recurring_suggestion_ledger_pattern",
                table: "ingestion_recurring_suggestion",
                columns: new[] { "ledger_id", "pattern_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_session_ledger_account_ending_on",
                table: "reconciliation_session",
                columns: new[] { "ledger_id", "liquid_account_id", "statement_ending_on" });

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_session_ledger_status",
                table: "reconciliation_session",
                columns: new[] { "ledger_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_reconciliation_session_line_ledger_session",
                table: "reconciliation_session_line",
                columns: new[] { "ledger_id", "session_id" });

            migrationBuilder.CreateIndex(
                name: "ux_reconciliation_session_line_session_transaction",
                table: "reconciliation_session_line",
                columns: new[] { "session_id", "ledger_transaction_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ingestion_anomaly_flag");

            migrationBuilder.DropTable(
                name: "ingestion_recurring_suggestion");

            migrationBuilder.DropTable(
                name: "reconciliation_session_line");

            migrationBuilder.DropTable(
                name: "reconciliation_session");
        }
    }
}
