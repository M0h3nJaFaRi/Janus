using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M3_RemindersNotificationOutbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "notification_outbox",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    delivery_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    channel = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    template_code = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    payload_json = table.Column<string>(type: "varchar(4000)", maxLength: 4000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    attempt_count = table.Column<int>(type: "INT", nullable: false),
                    next_attempt_at_utc = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                    last_error = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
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
                    table.PrimaryKey("pk_notification_outbox", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "obligation_reminder_schedule",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    obligation_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    is_enabled = table.Column<bool>(type: "TINYINT(1)", nullable: false),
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
                    table.PrimaryKey("pk_obligation_reminder_schedule", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "obligation_reminder_trigger",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    schedule_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    obligation_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    stage_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    due_anchor_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    due_on = table.Column<DateOnly>(type: "DATE", nullable: false),
                    days_before_due = table.Column<int>(type: "INT", nullable: false),
                    channel = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    fire_at_utc = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                    dedup_key = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    status = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    notification_outbox_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true),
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
                    table.PrimaryKey("pk_obligation_reminder_trigger", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "obligation_reminder_stage",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    days_before_due = table.Column<int>(type: "INT", nullable: false),
                    channel = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    local_fire_time = table.Column<TimeOnly>(type: "TIME", nullable: false),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    schedule_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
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
                    table.PrimaryKey("pk_obligation_reminder_stage", x => x.id);
                    table.ForeignKey(
                        name: "fk_obligation_reminder_stage_schedule_id",
                        column: x => x.schedule_id,
                        principalTable: "obligation_reminder_schedule",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_notification_outbox_ledger_id",
                table: "notification_outbox",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ix_notification_outbox_status_next_attempt",
                table: "notification_outbox",
                columns: new[] { "status", "next_attempt_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ux_notification_outbox_delivery_id",
                table: "notification_outbox",
                column: "delivery_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_obligation_reminder_schedule_enabled",
                table: "obligation_reminder_schedule",
                column: "is_enabled");

            migrationBuilder.CreateIndex(
                name: "ix_obligation_reminder_schedule_ledger_id",
                table: "obligation_reminder_schedule",
                column: "ledger_id");

            migrationBuilder.CreateIndex(
                name: "ux_obligation_reminder_schedule_obligation",
                table: "obligation_reminder_schedule",
                columns: new[] { "ledger_id", "obligation_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_obligation_reminder_stage_schedule_id",
                table: "obligation_reminder_stage",
                column: "schedule_id");

            migrationBuilder.CreateIndex(
                name: "ux_obligation_reminder_stage_offset_channel",
                table: "obligation_reminder_stage",
                columns: new[] { "schedule_id", "days_before_due", "channel" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_obligation_reminder_trigger_schedule",
                table: "obligation_reminder_trigger",
                columns: new[] { "ledger_id", "schedule_id" });

            migrationBuilder.CreateIndex(
                name: "ix_obligation_reminder_trigger_status_fire",
                table: "obligation_reminder_trigger",
                columns: new[] { "status", "fire_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ux_obligation_reminder_trigger_dedup_key",
                table: "obligation_reminder_trigger",
                column: "dedup_key",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "notification_outbox");

            migrationBuilder.DropTable(
                name: "obligation_reminder_stage");

            migrationBuilder.DropTable(
                name: "obligation_reminder_trigger");

            migrationBuilder.DropTable(
                name: "obligation_reminder_schedule");
        }
    }
}
