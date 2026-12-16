using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M5_SmsTemplatePack : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sms_template_pack",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    pack_key = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false, comment: "Stable catalog key.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    version_label = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false, comment: "Semantic version label.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    published_at_utc = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false, comment: "UTC publish instant."),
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
                    table.PrimaryKey("pk_sms_template_pack", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "sms_template_pattern",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    bank_code = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    message_kind = table.Column<byte>(type: "TINYINT UNSIGNED", nullable: false),
                    pattern = table.Column<string>(type: "varchar(1024)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    named_groups_json = table.Column<string>(type: "json", nullable: false),
                    sort_order = table.Column<ushort>(type: "smallint unsigned", nullable: false),
                    pack_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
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
                    table.PrimaryKey("pk_sms_template_pattern", x => x.id);
                    table.ForeignKey(
                        name: "fk_sms_template_pattern_pack_id",
                        column: x => x.pack_id,
                        principalTable: "sms_template_pack",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "sms_template_sample",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    sample_message = table.Column<string>(type: "varchar(2048)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    expected_captures_json = table.Column<string>(type: "json", nullable: false),
                    pattern_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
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
                    table.PrimaryKey("pk_sms_template_sample", x => x.id);
                    table.ForeignKey(
                        name: "fk_sms_template_sample_pattern_id",
                        column: x => x.pattern_id,
                        principalTable: "sms_template_pattern",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ix_sms_template_pack_key_published_at",
                table: "sms_template_pack",
                columns: new[] { "pack_key", "published_at_utc" });

            migrationBuilder.CreateIndex(
                name: "ux_sms_template_pack_key_version",
                table: "sms_template_pack",
                columns: new[] { "pack_key", "version_label" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_sms_template_pattern_pack_bank_kind",
                table: "sms_template_pattern",
                columns: new[] { "pack_id", "bank_code", "message_kind", "sort_order" });

            migrationBuilder.CreateIndex(
                name: "ix_sms_template_sample_pattern_id",
                table: "sms_template_sample",
                column: "pattern_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sms_template_sample");

            migrationBuilder.DropTable(
                name: "sms_template_pattern");

            migrationBuilder.DropTable(
                name: "sms_template_pack");
        }
    }
}
