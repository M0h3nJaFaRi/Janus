using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M3_UtilityBillSubscriptionInsurance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "obligation_insurance_policy",
                columns: table => new
                {
                    obligation_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Shared PK/FK to obligation."),
                    insurer_name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    policy_number = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    coverage_ends_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    premium_due_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    premium_amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    paid_on = table.Column<DateOnly>(type: "DATE", nullable: true),
                    closed_on = table.Column<DateOnly>(type: "DATE", nullable: true),
                    journal_entry_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true),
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
                    table.PrimaryKey("pk_obligation_insurance_policy", x => x.obligation_id);
                    table.ForeignKey(
                        name: "fk_obligation_insurance_policy_obligation_id",
                        column: x => x.obligation_id,
                        principalTable: "obligation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "obligation_subscription",
                columns: table => new
                {
                    obligation_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Shared PK/FK to obligation."),
                    provider_name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    billing_interval_days = table.Column<ushort>(type: "smallint unsigned", nullable: false),
                    due_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    paid_on = table.Column<DateOnly>(type: "DATE", nullable: true),
                    journal_entry_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true),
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
                    table.PrimaryKey("pk_obligation_subscription", x => x.obligation_id);
                    table.ForeignKey(
                        name: "fk_obligation_subscription_obligation_id",
                        column: x => x.obligation_id,
                        principalTable: "obligation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "obligation_utility_bill",
                columns: table => new
                {
                    obligation_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Shared PK/FK to obligation."),
                    provider_name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    bill_id = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    payment_id = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    due_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    paid_on = table.Column<DateOnly>(type: "DATE", nullable: true),
                    journal_entry_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true),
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
                    table.PrimaryKey("pk_obligation_utility_bill", x => x.obligation_id);
                    table.ForeignKey(
                        name: "fk_obligation_utility_bill_obligation_id",
                        column: x => x.obligation_id,
                        principalTable: "obligation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_obligation_insurance_policy_ledger_id",
                table: "obligation_insurance_policy",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ix_obligation_insurance_policy_ledger_premium_due_on",
                table: "obligation_insurance_policy",
                columns: new[] { "ledger_id", "premium_due_on" });

            migrationBuilder.CreateIndex(
                name: "ix_obligation_subscription_ledger_due_on",
                table: "obligation_subscription",
                columns: new[] { "ledger_id", "due_on" });

            migrationBuilder.CreateIndex(
                name: "ix_obligation_subscription_ledger_id",
                table: "obligation_subscription",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ix_obligation_utility_bill_ledger_due_on",
                table: "obligation_utility_bill",
                columns: new[] { "ledger_id", "due_on" });

            migrationBuilder.CreateIndex(
                name: "ix_obligation_utility_bill_ledger_id",
                table: "obligation_utility_bill",
                column: "ledger_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "obligation_insurance_policy");

            migrationBuilder.DropTable(
                name: "obligation_subscription");

            migrationBuilder.DropTable(
                name: "obligation_utility_bill");
        }
    }
}
