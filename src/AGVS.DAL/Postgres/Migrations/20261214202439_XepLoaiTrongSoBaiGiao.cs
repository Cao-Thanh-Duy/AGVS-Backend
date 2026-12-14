using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class XepLoaiTrongSoBaiGiao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<short>(
                name: "weight",
                table: "class_exercises",
                type: "smallint",
                nullable: false,
                defaultValue: (short)1);

            migrationBuilder.InsertData(
                table: "score_rules",
                columns: new[] { "score_rule_id", "critical", "default_value", "group_key", "max_value", "min_value", "rule_key", "updated_at" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8004-000000000028"), false, (short)90, null, (short)100, (short)0, "LEVEL_EXCELLENT_SCORE", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000029"), false, (short)80, null, (short)300, (short)10, "LEVEL_EXCELLENT_TIME", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000030"), false, (short)80, null, (short)100, (short)0, "LEVEL_GOOD_SCORE", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000031"), false, (short)100, null, (short)300, (short)10, "LEVEL_GOOD_TIME", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000032"), false, (short)120, null, (short)300, (short)10, "LEVEL_AVERAGE_TIME", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.AddCheckConstraint(
                name: "ck_class_exercises_weight",
                table: "class_exercises",
                sql: "weight BETWEEN 1 AND 10");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_class_exercises_weight",
                table: "class_exercises");

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000028"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000029"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000030"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000031"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000032"));

            migrationBuilder.DropColumn(
                name: "weight",
                table: "class_exercises");
        }
    }
}
