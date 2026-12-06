using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AssignmentOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "allow_late",
                table: "class_exercises",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<short>(
                name: "max_attempts",
                table: "class_exercises",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "scoring_method",
                table: "class_exercises",
                type: "character varying(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "Best");

            migrationBuilder.AddCheckConstraint(
                name: "ck_class_exercises_max_attempts",
                table: "class_exercises",
                sql: "max_attempts IS NULL OR max_attempts BETWEEN 1 AND 20");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_class_exercises_max_attempts",
                table: "class_exercises");

            migrationBuilder.DropColumn(
                name: "allow_late",
                table: "class_exercises");

            migrationBuilder.DropColumn(
                name: "max_attempts",
                table: "class_exercises");

            migrationBuilder.DropColumn(
                name: "scoring_method",
                table: "class_exercises");
        }
    }
}
