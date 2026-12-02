using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M0_EfConfigurationForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_change_log_audit_log_id",
                table: "change_log",
                column: "audit_log_id");

            migrationBuilder.CreateIndex(
                name: "ix_audit_log_actor_user_id",
                table: "audit_log",
                column: "actor_user_id");

            migrationBuilder.AddForeignKey(
                name: "fk_audit_log_actor_user_id",
                table: "audit_log",
                column: "actor_user_id",
                principalTable: "user",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_change_log_audit_log_id",
                table: "change_log",
                column: "audit_log_id",
                principalTable: "audit_log",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_change_log_ledger_id",
                table: "change_log",
                column: "ledger_id",
                principalTable: "ledger",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_audit_log_actor_user_id",
                table: "audit_log");

            migrationBuilder.DropForeignKey(
                name: "fk_change_log_audit_log_id",
                table: "change_log");

            migrationBuilder.DropForeignKey(
                name: "fk_change_log_ledger_id",
                table: "change_log");

            migrationBuilder.DropIndex(
                name: "ix_change_log_audit_log_id",
                table: "change_log");

            migrationBuilder.DropIndex(
                name: "ix_audit_log_actor_user_id",
                table: "audit_log");
        }
    }
}
