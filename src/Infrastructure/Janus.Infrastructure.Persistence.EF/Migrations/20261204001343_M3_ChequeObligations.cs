using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M3_ChequeObligations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "obligation_cheque",
                columns: table => new
                {
                    obligation_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Shared PK/FK to obligation."),
                    kind = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    due_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false),
                    sayad_id = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    bank_name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    cheque_number = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    issued_status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: true),
                    received_status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: true),
                    cleared_on = table.Column<DateOnly>(type: "DATE", nullable: true),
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
                    table.PrimaryKey("pk_obligation_cheque", x => x.obligation_id);
                    table.ForeignKey(
                        name: "fk_obligation_cheque_obligation_id",
                        column: x => x.obligation_id,
                        principalTable: "obligation",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_obligation_cheque_ledger_due_on",
                table: "obligation_cheque",
                columns: new[] { "ledger_id", "due_on" });

            migrationBuilder.CreateIndex(
                name: "ix_obligation_cheque_ledger_id",
                table: "obligation_cheque",
                column: "ledger_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "obligation_cheque");
        }
    }
}
