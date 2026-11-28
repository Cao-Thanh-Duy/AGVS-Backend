using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioS11F4DKhoiDongTaiBai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "scenarios",
                columns: new[] { "scenario_id", "apron_traffic", "code", "completion_tolerances", "description", "exercise_group", "fault_options", "manual_pages", "manual_section", "map_id", "name", "rule_options", "state_variants", "status", "syllabus_id", "updated_at", "vehicle_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8005-000000000023"), "[]", "S11-F4D-KhoiDongTaiBai", null, "Sau kiểm tra xe ở ô 3 GSE-A: thu 2 chèn bánh cất vào giỏ, lên ghế lái, số N, phanh tay; bật nguồn, chìa ON chờ đèn xông tắt, START không quá 30 giây; kiểm tra đèn báo.", "BasicDriving", "[{\"code\":\"WARNING_LIGHT\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":15}]", null, "3.1, 5.2.2", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Thu chèn, lên xe, khởi động tại bãi", "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]", "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"ON_FOOT\",\"engineRunning\":false,\"powered\":false,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":true,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") });

            migrationBuilder.InsertData(
                table: "scenario_objectives",
                columns: new[] { "objective_id", "objective_order", "objective_type", "parameters", "scenario_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8006-000000000231"), (short)1, "COMPLETE_STEPS", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\"}", new Guid("0199e5a0-0000-7000-8005-000000000023") });

            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8007-000000002301"), "chock-off", null, "Thu 2 chèn bánh, cất vào giỏ chèn trên đèn sau trái", true, "M-095 §5.2.2; §5.1 v)", new Guid("0199e5a0-0000-7000-8006-000000000231"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002302"), "board", null, "Lên ghế lái, kiểm tra cần số ở N và phanh tay đã cài", true, "M-095 §3.1, tr. 3-1", new Guid("0199e5a0-0000-7000-8006-000000000231"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002303"), "main-switch", null, "Bật công tắc nguồn chính", true, "M-095 §3.1, tr. 3-1", new Guid("0199e5a0-0000-7000-8006-000000000231"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002304"), "key-on", null, "Xoay chìa khoá sang ON, chờ đèn xông tắt", true, "M-095 §3.1, tr. 3-1", new Guid("0199e5a0-0000-7000-8006-000000000231"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002305"), "start", null, "Giữ chìa ở START đến khi máy nổ (không quá 30 giây), thả về ON", true, "M-095 §3.1, tr. 3-1 – 3-2", new Guid("0199e5a0-0000-7000-8006-000000000231"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002306"), "check", null, "Kiểm tra đèn báo và đồng hồ: đèn nhớt, sạc đã tắt", true, "M-095 §2.4 (tr. 2-8 – 2-10); §3.1", new Guid("0199e5a0-0000-7000-8006-000000000231"), (short)6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002301"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002302"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002303"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002304"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002305"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002306"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000231"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000023"));
        }
    }
}
