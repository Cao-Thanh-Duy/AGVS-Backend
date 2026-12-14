using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScoringWeights : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "group_key",
                table: "score_rules",
                type: "character varying(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "group_weights",
                table: "exercise_versions",
                type: "jsonb",
                nullable: false,
                defaultValue: "{}");

            migrationBuilder.AddColumn<short>(
                name: "weight",
                table: "exercise_stages",
                type: "smallint",
                nullable: false,
                defaultValue: (short)1);

            migrationBuilder.CreateTable(
                name: "scoring_weights",
                columns: table => new
                {
                    scoring_weight_id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    label = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    value = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false),
                    min_value = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false),
                    max_value = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false),
                    display_order = table.Column<short>(type: "smallint", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_scoring_weights", x => x.scoring_weight_id);
                    table.CheckConstraint("ck_scoring_weights_range", "min_value <= value AND value <= max_value");
                });

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000001"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000002"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000003"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000004"),
                column: "group_key",
                value: "DRIVING");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000005"),
                column: "group_key",
                value: "PROCEDURE");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000006"),
                column: "group_key",
                value: "PROCEDURE");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000007"),
                column: "group_key",
                value: "DRIVING");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000008"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000009"),
                column: "group_key",
                value: "PROCEDURE");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000010"),
                column: "group_key",
                value: "DRIVING");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000011"),
                column: "group_key",
                value: "DRIVING");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000012"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000013"),
                column: "group_key",
                value: "PROCEDURE");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000014"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000015"),
                column: "group_key",
                value: "TIME");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000016"),
                column: "group_key",
                value: null);

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000017"),
                column: "group_key",
                value: null);

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000018"),
                column: "group_key",
                value: null);

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000019"),
                column: "group_key",
                value: "TIME");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000020"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000021"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000022"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000023"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000024"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000025"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000026"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.UpdateData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000027"),
                column: "group_key",
                value: "SAFETY");

            migrationBuilder.InsertData(
                table: "scoring_weights",
                columns: new[] { "scoring_weight_id", "display_order", "key", "label", "max_value", "min_value", "updated_at", "value" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8017-000000000001"), (short)1, "SAFETY", "An toàn", 2m, 0.5m, new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1m },
                    { new Guid("0199e5a0-0000-7000-8017-000000000002"), (short)2, "PROCEDURE", "Quy trình", 2m, 0.5m, new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1m },
                    { new Guid("0199e5a0-0000-7000-8017-000000000003"), (short)3, "DRIVING", "Kỹ năng lái", 2m, 0.5m, new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1m },
                    { new Guid("0199e5a0-0000-7000-8017-000000000004"), (short)4, "TIME", "Thời gian", 2m, 0.5m, new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1m },
                    { new Guid("0199e5a0-0000-7000-8017-000000000005"), (short)5, "STAGE", "Trọng số giai đoạn", 5m, 1m, new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1m }
                });

            migrationBuilder.CreateIndex(
                name: "ix_scoring_weights_key",
                table: "scoring_weights",
                column: "key",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "scoring_weights");

            migrationBuilder.DropColumn(
                name: "group_key",
                table: "score_rules");

            migrationBuilder.DropColumn(
                name: "group_weights",
                table: "exercise_versions");

            migrationBuilder.DropColumn(
                name: "weight",
                table: "exercise_stages");
        }
    }
}
