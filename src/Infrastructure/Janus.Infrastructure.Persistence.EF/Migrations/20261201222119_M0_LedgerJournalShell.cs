using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M0_LedgerJournalShell : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "account",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LedgerId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Code = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Type = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    CurrencyCode = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsSystem = table.Column<ulong>(type: "bit(1)", nullable: false),
                    ParentAccountId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    CreatedBy = table.Column<ulong>(type: "bigint unsigned", nullable: true),
                    ModifiedBy = table.Column<ulong>(type: "bigint unsigned", nullable: true),
                    DeletedBy = table.Column<ulong>(type: "bigint unsigned", nullable: true),
                    row_version = table.Column<ulong>(type: "bigint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_account", x => x.Id);
                    table.ForeignKey(
                        name: "FK_account_account_ParentAccountId",
                        column: x => x.ParentAccountId,
                        principalTable: "account",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_account_ledger_LedgerId",
                        column: x => x.LedgerId,
                        principalTable: "ledger",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "journal_entry",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LedgerId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Status = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    OccurredOn = table.Column<DateOnly>(type: "date", nullable: false),
                    PostedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    Memo = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ReversesEntryId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    CreatedBy = table.Column<ulong>(type: "bigint unsigned", nullable: true),
                    ModifiedBy = table.Column<ulong>(type: "bigint unsigned", nullable: true),
                    DeletedBy = table.Column<ulong>(type: "bigint unsigned", nullable: true),
                    row_version = table.Column<ulong>(type: "bigint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_journal_entry", x => x.Id);
                    table.ForeignKey(
                        name: "FK_journal_entry_journal_entry_ReversesEntryId",
                        column: x => x.ReversesEntryId,
                        principalTable: "journal_entry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_journal_entry_ledger_LedgerId",
                        column: x => x.LedgerId,
                        principalTable: "ledger",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "journal_line",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    LedgerId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    JournalEntryId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AccountId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    amount = table.Column<decimal>(type: "decimal(28,8)", nullable: false),
                    CurrencyCode = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FunctionalAmount = table.Column<decimal>(type: "decimal(28,8)", nullable: true),
                    ExchangeRate = table.Column<decimal>(type: "decimal(28,8)", nullable: true),
                    Memo = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    CreatedBy = table.Column<ulong>(type: "bigint unsigned", nullable: true),
                    ModifiedBy = table.Column<ulong>(type: "bigint unsigned", nullable: true),
                    DeletedBy = table.Column<ulong>(type: "bigint unsigned", nullable: true),
                    row_version = table.Column<ulong>(type: "bigint unsigned", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_journal_line", x => x.Id);
                    table.ForeignKey(
                        name: "FK_journal_line_account_AccountId",
                        column: x => x.AccountId,
                        principalTable: "account",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_journal_line_journal_entry_JournalEntryId",
                        column: x => x.JournalEntryId,
                        principalTable: "journal_entry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_journal_line_ledger_LedgerId",
                        column: x => x.LedgerId,
                        principalTable: "ledger",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_account_LedgerId_Code",
                table: "account",
                columns: new[] { "LedgerId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_account_ParentAccountId",
                table: "account",
                column: "ParentAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_journal_entry_LedgerId",
                table: "journal_entry",
                column: "LedgerId");

            migrationBuilder.CreateIndex(
                name: "IX_journal_entry_ReversesEntryId",
                table: "journal_entry",
                column: "ReversesEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_journal_line_AccountId",
                table: "journal_line",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_journal_line_JournalEntryId",
                table: "journal_line",
                column: "JournalEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_journal_line_LedgerId_AccountId",
                table: "journal_line",
                columns: new[] { "LedgerId", "AccountId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "journal_line");

            migrationBuilder.DropTable(
                name: "account");

            migrationBuilder.DropTable(
                name: "journal_entry");
        }
    }
}
