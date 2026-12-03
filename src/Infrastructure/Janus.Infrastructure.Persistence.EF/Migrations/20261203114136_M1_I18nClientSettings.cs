using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M1_I18nClientSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "user",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 9)
                .OldAnnotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "user",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 10)
                .OldAnnotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "user",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 8)
                .OldAnnotation("Relational:ColumnOrder", 6);

            migrationBuilder.AddColumn<byte>(
                name: "app_lock_mode",
                table: "user",
                type: "tinyint unsigned",
                nullable: false,
                defaultValue: (byte)0,
                comment: "CLT-01 app lock mode preference (no secrets).")
                .Annotation("Relational:ColumnOrder", 6);

            migrationBuilder.AddColumn<ulong>(
                name: "hide_amounts_enabled",
                table: "user",
                type: "bit(1)",
                nullable: false,
                defaultValue: 0ul,
                comment: "CLT-02 hide amounts in client UI.")
                .Annotation("Relational:ColumnOrder", 7);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "app_lock_mode",
                table: "user");

            migrationBuilder.DropColumn(
                name: "hide_amounts_enabled",
                table: "user");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "user",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 7)
                .OldAnnotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "user",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 8)
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "user",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 6)
                .OldAnnotation("Relational:ColumnOrder", 8);
        }
    }
}
