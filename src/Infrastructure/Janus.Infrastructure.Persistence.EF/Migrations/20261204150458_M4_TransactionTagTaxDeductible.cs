using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M4_TransactionTagTaxDeductible : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "transaction_tag",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 7)
                .OldAnnotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "transaction_tag",
                type: "bigint unsigned",
                nullable: false,
                comment: "Record version used for optimistic concurrency control.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Record version used for optimistic concurrency control.")
                .Annotation("Relational:ColumnOrder", 11)
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "transaction_tag",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who last modified the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who last modified the record.")
                .Annotation("Relational:ColumnOrder", 8)
                .OldAnnotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "transaction_tag",
                type: "BINARY(16)",
                nullable: false,
                comment: "Owning ledger.",
                oldClrType: typeof(byte[]),
                oldType: "BINARY(16)",
                oldComment: "Owning ledger.")
                .Annotation("Relational:ColumnOrder", 4)
                .OldAnnotation("Relational:ColumnOrder", 3);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "transaction_tag",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who deleted the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who deleted the record.")
                .Annotation("Relational:ColumnOrder", 10)
                .OldAnnotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "transaction_tag",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 9)
                .OldAnnotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "transaction_tag",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who created the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who created the record.")
                .Annotation("Relational:ColumnOrder", 6)
                .OldAnnotation("Relational:ColumnOrder", 5);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "transaction_tag",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 5)
                .OldAnnotation("Relational:ColumnOrder", 4);

            migrationBuilder.AddColumn<ulong>(
                name: "is_tax_deductible",
                table: "transaction_tag",
                type: "bit(1)",
                nullable: false,
                defaultValue: 0ul,
                comment: "RPT-07: include linked expenses on tax-deductible report.")
                .Annotation("Relational:ColumnOrder", 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_tax_deductible",
                table: "transaction_tag");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "transaction_tag",
                type: "datetime(6)",
                nullable: true,
                comment: "Last record modification date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Last record modification date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 6)
                .OldAnnotation("Relational:ColumnOrder", 7);

            migrationBuilder.AlterColumn<ulong>(
                name: "row_version",
                table: "transaction_tag",
                type: "bigint unsigned",
                nullable: false,
                comment: "Record version used for optimistic concurrency control.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldComment: "Record version used for optimistic concurrency control.")
                .Annotation("Relational:ColumnOrder", 10)
                .OldAnnotation("Relational:ColumnOrder", 11);

            migrationBuilder.AlterColumn<ulong>(
                name: "modified_by",
                table: "transaction_tag",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who last modified the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who last modified the record.")
                .Annotation("Relational:ColumnOrder", 7)
                .OldAnnotation("Relational:ColumnOrder", 8);

            migrationBuilder.AlterColumn<byte[]>(
                name: "ledger_id",
                table: "transaction_tag",
                type: "BINARY(16)",
                nullable: false,
                comment: "Owning ledger.",
                oldClrType: typeof(byte[]),
                oldType: "BINARY(16)",
                oldComment: "Owning ledger.")
                .Annotation("Relational:ColumnOrder", 3)
                .OldAnnotation("Relational:ColumnOrder", 4);

            migrationBuilder.AlterColumn<ulong>(
                name: "deleted_by",
                table: "transaction_tag",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who deleted the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who deleted the record.")
                .Annotation("Relational:ColumnOrder", 9)
                .OldAnnotation("Relational:ColumnOrder", 10);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "deleted_at",
                table: "transaction_tag",
                type: "datetime(6)",
                nullable: true,
                comment: "Record soft deletion date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldNullable: true,
                oldComment: "Record soft deletion date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 8)
                .OldAnnotation("Relational:ColumnOrder", 9);

            migrationBuilder.AlterColumn<ulong>(
                name: "created_by",
                table: "transaction_tag",
                type: "bigint unsigned",
                nullable: true,
                comment: "Identifier of the user who created the record.",
                oldClrType: typeof(ulong),
                oldType: "bigint unsigned",
                oldNullable: true,
                oldComment: "Identifier of the user who created the record.")
                .Annotation("Relational:ColumnOrder", 5)
                .OldAnnotation("Relational:ColumnOrder", 6);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "created_at",
                table: "transaction_tag",
                type: "datetime(6)",
                nullable: false,
                comment: "Record creation date and time in UTC.",
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetime(6)",
                oldComment: "Record creation date and time in UTC.")
                .Annotation("Relational:ColumnOrder", 4)
                .OldAnnotation("Relational:ColumnOrder", 5);
        }
    }
}
