using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M2_RecurringScheduler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ledger_recurring_occurrence",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    scheduled_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Occurrence status (ref: LedgerRecurringOccurrenceStatus)."),
                    ledger_transaction_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true),
                    amount_override = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: true),
                    occurred_on_override = table.Column<DateOnly>(type: "DATE", nullable: true),
                    memo_override = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    rule_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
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
                    table.PrimaryKey("pk_ledger_recurring_occurrence", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ledger_recurring_rule",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Rule status (ref: LedgerRecurringRuleStatus)."),
                    transaction_kind = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Posted transaction kind (ref: LedgerTransactionKind)."),
                    amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    currency_code = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    primary_account_id = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    counter_account_id = table.Column<ulong>(type: "bigint unsigned", nullable: false),
                    memo = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    category_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true),
                    exchange_rate = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: true),
                    schedule_start_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    schedule_end_on = table.Column<DateOnly>(type: "DATE", nullable: true),
                    frequency = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false, comment: "Recurrence frequency (ref: LedgerRecurringFrequency)."),
                    interval_units = table.Column<ushort>(type: "SMALLINT UNSIGNED", nullable: false),
                    day_of_week = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: true),
                    day_of_month = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: true),
                    month_of_year = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: true),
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
                    table.PrimaryKey("pk_ledger_recurring_rule", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_recurring_occurrence_ledger_id",
                table: "ledger_recurring_occurrence",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_recurring_occurrence_rule",
                table: "ledger_recurring_occurrence",
                columns: new[] { "ledger_id", "rule_id" });

            migrationBuilder.CreateIndex(
                name: "ix_ledger_recurring_occurrence_status_date",
                table: "ledger_recurring_occurrence",
                columns: new[] { "status", "scheduled_on" });

            migrationBuilder.CreateIndex(
                name: "ux_ledger_recurring_occurrence_rule_date",
                table: "ledger_recurring_occurrence",
                columns: new[] { "ledger_id", "rule_id", "scheduled_on" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ledger_recurring_rule_ledger_id",
                table: "ledger_recurring_rule",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_recurring_rule_status",
                table: "ledger_recurring_rule",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ux_ledger_recurring_rule_ledger_name",
                table: "ledger_recurring_rule",
                columns: new[] { "ledger_id", "name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ledger_recurring_occurrence");

            migrationBuilder.DropTable(
                name: "ledger_recurring_rule");
        }
    }
}
