using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScoreRuleOutOfBounds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "score_rules",
                columns: new[] { "score_rule_id", "critical", "default_value", "max_value", "min_value", "rule_key", "updated_at" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8004-000000000020"), true, (short)100, (short)100, (short)100, "OUT_OF_BOUNDS", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000020"));
        }
    }
}
