using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M1_ReportExportIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_ledger_transaction_category_split_ledger_id_category_id",
                table: "ledger_transaction_category_split",
                columns: new[] { "ledger_id", "category_id" });

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transaction_ledger_id_kind_occurred_on",
                table: "ledger_transaction",
                columns: new[] { "ledger_id", "kind", "occurred_on" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_ledger_transaction_category_split_ledger_id_category_id",
                table: "ledger_transaction_category_split");

            migrationBuilder.DropIndex(
                name: "ix_ledger_transaction_ledger_id_kind_occurred_on",
                table: "ledger_transaction");
        }
    }
}
