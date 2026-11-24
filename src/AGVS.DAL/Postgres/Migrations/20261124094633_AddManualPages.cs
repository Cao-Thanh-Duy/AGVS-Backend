using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddManualPages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "manual_editions",
                columns: table => new
                {
                    edition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    syllabus_id = table.Column<Guid>(type: "uuid", nullable: false),
                    issue = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    revision = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: true),
                    page_count = table.Column<short>(type: "smallint", nullable: false),
                    source_sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    uploaded_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_manual_editions", x => x.edition_id);
                    table.ForeignKey(
                        name: "fk_manual_editions_syllabi_syllabus_id",
                        column: x => x.syllabus_id,
                        principalTable: "syllabi",
                        principalColumn: "syllabus_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_manual_editions_users_uploaded_by_id",
                        column: x => x.uploaded_by_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "manual_pages",
                columns: table => new
                {
                    page_id = table.Column<Guid>(type: "uuid", nullable: false),
                    edition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    page_index = table.Column<short>(type: "smallint", nullable: false),
                    page_label = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    image_path = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    width = table.Column<short>(type: "smallint", nullable: false),
                    height = table.Column<short>(type: "smallint", nullable: false),
                    sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    label_box = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_manual_pages", x => x.page_id);
                    table.ForeignKey(
                        name: "fk_manual_pages_manual_editions_edition_id",
                        column: x => x.edition_id,
                        principalTable: "manual_editions",
                        principalColumn: "edition_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "manual_quotes",
                columns: table => new
                {
                    quote_id = table.Column<Guid>(type: "uuid", nullable: false),
                    edition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ref_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    section_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    quote = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    boxes = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'[]'::jsonb")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_manual_quotes", x => x.quote_id);
                    table.ForeignKey(
                        name: "fk_manual_quotes_manual_editions_edition_id",
                        column: x => x.edition_id,
                        principalTable: "manual_editions",
                        principalColumn: "edition_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "manual_sections",
                columns: table => new
                {
                    section_id = table.Column<Guid>(type: "uuid", nullable: false),
                    edition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    parent_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    level = table.Column<short>(type: "smallint", nullable: false),
                    start_page_index = table.Column<short>(type: "smallint", nullable: false),
                    start_page_label = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    end_page_index = table.Column<short>(type: "smallint", nullable: false),
                    title_box = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_manual_sections", x => x.section_id);
                    table.ForeignKey(
                        name: "fk_manual_sections_manual_editions_edition_id",
                        column: x => x.edition_id,
                        principalTable: "manual_editions",
                        principalColumn: "edition_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_manual_editions_syllabus_id_issue_revision",
                table: "manual_editions",
                columns: new[] { "syllabus_id", "issue", "revision" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_manual_editions_uploaded_by_id",
                table: "manual_editions",
                column: "uploaded_by_id");

            migrationBuilder.CreateIndex(
                name: "ix_manual_pages_edition_id_page_index",
                table: "manual_pages",
                columns: new[] { "edition_id", "page_index" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_manual_quotes_edition_id_ref_key",
                table: "manual_quotes",
                columns: new[] { "edition_id", "ref_key" });

            migrationBuilder.CreateIndex(
                name: "ix_manual_sections_edition_id_code",
                table: "manual_sections",
                columns: new[] { "edition_id", "code" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "manual_pages");

            migrationBuilder.DropTable(
                name: "manual_quotes");

            migrationBuilder.DropTable(
                name: "manual_sections");

            migrationBuilder.DropTable(
                name: "manual_editions");
        }
    }
}
