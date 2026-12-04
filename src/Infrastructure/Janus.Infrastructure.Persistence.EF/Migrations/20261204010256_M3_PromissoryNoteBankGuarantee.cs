using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M3_PromissoryNoteBankGuarantee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "obligation_bank_guarantee",
                columns: table => new
                {
                    obligation_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Shared PK/FK to obligation."),
                    amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    beneficiary_name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    issuing_bank_name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    expires_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    collateral_memo = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    closed_on = table.Column<DateOnly>(type: "DATE", nullable: true),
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
                    table.PrimaryKey("pk_obligation_bank_guarantee", x => x.obligation_id);
                    table.ForeignKey(
                        name: "fk_obligation_bank_guarantee_obligation_id",
                        column: x => x.obligation_id,
                        principalTable: "obligation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "obligation_promissory_note",
                columns: table => new
                {
                    obligation_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Shared PK/FK to obligation."),
                    due_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    counterparty_name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    serial_number = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    payable_status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: true),
                    receivable_status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: true),
                    settled_on = table.Column<DateOnly>(type: "DATE", nullable: true),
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
                    table.PrimaryKey("pk_obligation_promissory_note", x => x.obligation_id);
                    table.ForeignKey(
                        name: "fk_obligation_promissory_note_obligation_id",
                        column: x => x.obligation_id,
                        principalTable: "obligation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_obligation_bank_guarantee_ledger_expires_on",
                table: "obligation_bank_guarantee",
                columns: new[] { "ledger_id", "expires_on" });

            migrationBuilder.CreateIndex(
                name: "ix_obligation_bank_guarantee_ledger_id",
                table: "obligation_bank_guarantee",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ix_obligation_promissory_note_ledger_due_on",
                table: "obligation_promissory_note",
                columns: new[] { "ledger_id", "due_on" });

            migrationBuilder.CreateIndex(
                name: "ix_obligation_promissory_note_ledger_id",
                table: "obligation_promissory_note",
                column: "ledger_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "obligation_bank_guarantee");

            migrationBuilder.DropTable(
                name: "obligation_promissory_note");
        }
    }
}
