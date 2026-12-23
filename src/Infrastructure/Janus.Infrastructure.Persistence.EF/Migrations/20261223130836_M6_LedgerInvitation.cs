using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M6_LedgerInvitation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ledger_invitation",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "binary(16)", nullable: false, comment: "Primary key (invite token)."),
                    invitee_email = table.Column<string>(type: "varchar(320)", maxLength: 320, nullable: false, comment: "Normalized invitee email.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    role = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    status = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    expires_at_utc = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false, comment: "Invitation expiry (UTC)."),
                    accepted_at_utc = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true, comment: "When the invitation was accepted."),
                    accepted_by_user_id = table.Column<byte[]>(type: "binary(16)", nullable: true, comment: "User that accepted the invite."),
                    ledger_id = table.Column<byte[]>(type: "binary(16)", nullable: false),
                    invited_by_user_id = table.Column<byte[]>(type: "binary(16)", nullable: false),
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
                    table.PrimaryKey("pk_ledger_invitation", x => x.id);
                    table.ForeignKey(
                        name: "fk_ledger_invitation_accepted_by_user_id",
                        column: x => x.accepted_by_user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ledger_invitation_invited_by_user_id",
                        column: x => x.invited_by_user_id,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ledger_invitation_ledger_id",
                        column: x => x.ledger_id,
                        principalTable: "ledger",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_ledger_invitation_accepted_by_user_id",
                table: "ledger_invitation",
                column: "accepted_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_ledger_invitation_invited_by_user_id",
                table: "ledger_invitation",
                column: "invited_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_invitation_invitee_email_status",
                table: "ledger_invitation",
                columns: new[] { "invitee_email", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_ledger_invitation_ledger_email_status",
                table: "ledger_invitation",
                columns: new[] { "ledger_id", "invitee_email", "status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ledger_invitation");
        }
    }
}
