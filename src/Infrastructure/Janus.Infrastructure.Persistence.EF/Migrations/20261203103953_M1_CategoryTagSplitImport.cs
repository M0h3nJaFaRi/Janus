using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Janus.Infrastructure.Persistence.EF.Migrations
{
    /// <inheritdoc />
    public partial class M1_CategoryTagSplitImport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "import_profile",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    mapping_json = table.Column<string>(type: "json", nullable: false, comment: "Column mapping JSON."),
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
                    table.PrimaryKey("pk_import_profile", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "import_row_fingerprint",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    content_hash = table.Column<string>(type: "char(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    source_row_number = table.Column<int>(type: "INT", nullable: false),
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
                    table.PrimaryKey("pk_import_row_fingerprint", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "transaction_category",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    name = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false, comment: "Category display name.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    sort_order = table.Column<int>(type: "INT", nullable: false, comment: "Sibling ordering."),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Owning ledger."),
                    parent_id = table.Column<byte[]>(type: "BINARY(16)", nullable: true, comment: "Parent category."),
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
                    table.PrimaryKey("pk_transaction_category", x => x.id);
                    table.ForeignKey(
                        name: "fk_transaction_category_parent_id",
                        column: x => x.parent_id,
                        principalTable: "transaction_category",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "transaction_tag",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    name = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false, comment: "Tag name.")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Owning ledger."),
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
                    table.PrimaryKey("pk_transaction_tag", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ledger_transaction_category_split",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    amount = table.Column<decimal>(type: "DECIMAL(28,8)", nullable: false, comment: "Split amount."),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    ledger_transaction_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    category_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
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
                    table.PrimaryKey("pk_ledger_transaction_category_split", x => x.id);
                    table.ForeignKey(
                        name: "fk_ledger_transaction_category_split_category_id",
                        column: x => x.category_id,
                        principalTable: "transaction_category",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ledger_transaction_category_split_transaction_id",
                        column: x => x.ledger_transaction_id,
                        principalTable: "ledger_transaction",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ledger_transaction_tag_link",
                columns: table => new
                {
                    id = table.Column<byte[]>(type: "BINARY(16)", nullable: false, comment: "Primary key."),
                    ledger_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    ledger_transaction_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
                    tag_id = table.Column<byte[]>(type: "BINARY(16)", nullable: false),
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
                    table.PrimaryKey("pk_ledger_transaction_tag_link", x => x.id);
                    table.ForeignKey(
                        name: "fk_ledger_transaction_tag_link_tag_id",
                        column: x => x.tag_id,
                        principalTable: "transaction_tag",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ledger_transaction_tag_link_transaction_id",
                        column: x => x.ledger_transaction_id,
                        principalTable: "ledger_transaction",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "ux_import_profile_ledger_id_name",
                table: "import_profile",
                columns: new[] { "ledger_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_import_row_fingerprint_ledger_hash",
                table: "import_row_fingerprint",
                columns: new[] { "ledger_id", "content_hash" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ledger_transaction_category_split_category_id",
                table: "ledger_transaction_category_split",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_ledger_transaction_category_split_transaction_id",
                table: "ledger_transaction_category_split",
                column: "ledger_transaction_id");

            migrationBuilder.CreateIndex(
                name: "IX_ledger_transaction_tag_link_tag_id",
                table: "ledger_transaction_tag_link",
                column: "tag_id");

            migrationBuilder.CreateIndex(
                name: "ux_ledger_transaction_tag_link_transaction_tag",
                table: "ledger_transaction_tag_link",
                columns: new[] { "ledger_transaction_id", "tag_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_transaction_category_parent_id",
                table: "transaction_category",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "ux_transaction_category_ledger_id_name",
                table: "transaction_category",
                columns: new[] { "ledger_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_transaction_tag_ledger_id_name",
                table: "transaction_tag",
                columns: new[] { "ledger_id", "name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "import_profile");

            migrationBuilder.DropTable(
                name: "import_row_fingerprint");

            migrationBuilder.DropTable(
                name: "ledger_transaction_category_split");

            migrationBuilder.DropTable(
                name: "ledger_transaction_tag_link");

            migrationBuilder.DropTable(
                name: "transaction_category");

            migrationBuilder.DropTable(
                name: "transaction_tag");
        }
    }
}
