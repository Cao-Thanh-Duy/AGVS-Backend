using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class XepLoaiTachThoiGian : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000029"),
                column: "rule_key",
                value: "LEVEL_FAST_TIME");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000031"),
                column: "rule_key",
                value: "LEVEL_ON_TIME");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000032"),
                columns: new[] { "default_value", "max_value", "min_value", "rule_key" },
                values: new object[] { (short)80, (short)100, (short)0, "LEVEL_SUMMARY_EXCELLENT" });

            migrationBuilder.InsertData(
                table: "score_rules",
                columns: new[] { "score_rule_id", "critical", "default_value", "group_key", "max_value", "min_value", "rule_key", "updated_at" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8004-000000000033"), false, (short)65, null, (short)100, (short)0, "LEVEL_SUMMARY_GOOD", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000034"), false, (short)50, null, (short)100, (short)0, "LEVEL_SUMMARY_AVERAGE", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000033"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000034"));

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000029"),
                column: "rule_key",
                value: "LEVEL_EXCELLENT_TIME");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000031"),
                column: "rule_key",
                value: "LEVEL_GOOD_TIME");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000032"),
                columns: new[] { "default_value", "max_value", "min_value", "rule_key" },
                values: new object[] { (short)120, (short)300, (short)10, "LEVEL_AVERAGE_TIME" });
        }
    }
}
