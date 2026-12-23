using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M6_ExpenseShare : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ledger_expense_settlement",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    settled_on = table.Column<DateOnly>(type: "date", nullable: false),
                    memo = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    from_counterparty_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    to_counterparty_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false, comment: "Record creation date and time in UTC."),
                    created_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who created the record."),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Last record modification date and time in UTC."),
                    modified_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who last modified the record."),
                    deleted_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Record soft deletion date and time in UTC."),
                    deleted_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who deleted the record."),
                    row_version = table.Column<ulong>(type: "bigint unsigned", nullable: false, comment: "Record version used for optimistic concurrency control."),
                    amount = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    currency_code = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_expense_settlement", x => x.id);
                    table.ForeignKey(
                        name: "fk_ledger_expense_settlement_from_counterparty_id",
                        column: x => x.from_counterparty_id,
                        principalTable: "ledger_counterparty",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ledger_expense_settlement_ledger_id",
                        column: x => x.ledger_id,
                        principalTable: "ledger",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ledger_expense_settlement_to_counterparty_id",
                        column: x => x.to_counterparty_id,
                        principalTable: "ledger_counterparty",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ledger_expense_share",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    title = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    expense_on = table.Column<DateOnly>(type: "date", nullable: false),
                    is_settled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    paid_by_counterparty_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false, comment: "Record creation date and time in UTC."),
                    created_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who created the record."),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Last record modification date and time in UTC."),
                    modified_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who last modified the record."),
                    deleted_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Record soft deletion date and time in UTC."),
                    deleted_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who deleted the record."),
                    row_version = table.Column<ulong>(type: "bigint unsigned", nullable: false, comment: "Record version used for optimistic concurrency control."),
                    total_amount = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    currency_code = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ledger_expense_share", x => x.id);
                    table.ForeignKey(
                        name: "fk_ledger_expense_share_ledger_id",
                        column: x => x.ledger_id,
                        principalTable: "ledger",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ledger_expense_share_paid_by_counterparty_id",
                        column: x => x.paid_by_counterparty_id,
                        principalTable: "ledger_counterparty",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "expense_share_participant",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    share_numerator = table.Column<int>(type: "int", nullable: false),
                    share_denominator = table.Column<int>(type: "int", nullable: false),
                    expense_share_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    counterparty_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false, comment: "Record creation date and time in UTC."),
                    created_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who created the record."),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Last record modification date and time in UTC."),
                    modified_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who last modified the record."),
                    deleted_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "Record soft deletion date and time in UTC."),
                    deleted_by = table.Column<ulong>(type: "bigint unsigned", nullable: true, comment: "Identifier of the user who deleted the record."),
                    row_version = table.Column<ulong>(type: "bigint unsigned", nullable: false, comment: "Record version used for optimistic concurrency control."),
                    owed_amount = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    currency_code = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_expense_share_participant", x => x.id);
                    table.ForeignKey(
                        name: "fk_expense_share_participant_counterparty_id",
                        column: x => x.counterparty_id,
                        principalTable: "ledger_counterparty",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_expense_share_participant_expense_share_id",
                        column: x => x.expense_share_id,
                        principalTable: "ledger_expense_share",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_expense_share_participant_counterparty_id",
                table: "expense_share_participant",
                column: "counterparty_id");

            migrationBuilder.CreateIndex(
                name: "ix_expense_share_participant_expense_share_id",
                table: "expense_share_participant",
                column: "expense_share_id");

            migrationBuilder.CreateIndex(
                name: "ux_expense_share_participant_share_counterparty",
                table: "expense_share_participant",
                columns: new[] { "expense_share_id", "counterparty_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ledger_expense_settlement_from_counterparty_id",
                table: "ledger_expense_settlement",
                column: "from_counterparty_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_expense_settlement_ledger_id",
                table: "ledger_expense_settlement",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "IX_ledger_expense_settlement_to_counterparty_id",
                table: "ledger_expense_settlement",
                column: "to_counterparty_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_expense_share_ledger_id",
                table: "ledger_expense_share",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_expense_share_ledger_settled",
                table: "ledger_expense_share",
                columns: new[] { "ledger_id", "is_settled" });

            migrationBuilder.CreateIndex(
                name: "IX_ledger_expense_share_paid_by_counterparty_id",
                table: "ledger_expense_share",
                column: "paid_by_counterparty_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "expense_share_participant");

            migrationBuilder.DropTable(
                name: "ledger_expense_settlement");

            migrationBuilder.DropTable(
                name: "ledger_expense_share");
        }
    }
}
