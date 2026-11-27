using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ManualPdfPerEdition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_syllabi_code",
                table: "syllabi");

            migrationBuilder.DropColumn(
                name: "image_path",
                table: "manual_pages");

            migrationBuilder.DropColumn(
                name: "sha256",
                table: "manual_pages");

            migrationBuilder.AddColumn<string>(
                name: "pdf_path",
                table: "manual_editions",
                type: "character varying(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "ix_syllabi_code_issue_revision",
                table: "syllabi",
                columns: new[] { "code", "issue", "revision" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_syllabi_code_issue_revision",
                table: "syllabi");

            migrationBuilder.DropColumn(
                name: "pdf_path",
                table: "manual_editions");

            migrationBuilder.AddColumn<string>(
                name: "image_path",
                table: "manual_pages",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "sha256",
                table: "manual_pages",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "ix_syllabi_code",
                table: "syllabi",
                column: "code",
                unique: true);
        }
    }
}
