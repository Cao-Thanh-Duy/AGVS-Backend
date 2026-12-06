using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioS12CatCanVeBai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "scenarios",
                columns: new[] { "scenario_id", "apron_traffic", "code", "completion_tolerances", "description", "exercise_group", "fault_options", "manual_pages", "manual_section", "map_id", "name", "rule_options", "state_variants", "status", "syllabus_id", "updated_at", "vehicle_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8005-000000000022"), "[]", "S12-F16D-CatCanVeBai", null, "Về tới cổng bãi GSE-1 kèm cần: dừng, N, phanh tay; người hỗ trợ tách cần để lại chỗ cất; nhận OK rồi chạy không tải ≤ 25 km/h về đích làn tập, dừng, N, phanh tay.", "TowbarConnection", "[{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10},{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "8.4.1, 8.1.2", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Cất cần kéo, chạy về điểm đỗ", "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]", "[{\"branch\":\"\",\"start\":{\"position\":\"F16D_GSE1_GATE_IN\",\"positionNote\":\"Cổng bãi GSE-1, làn vào\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":43,\"z\":146,\"yaw\":180,\"positionTolerance\":3,\"yawTolerance\":15}},\"end\":{\"position\":\"F16D_GSE1_LANE_FINISH\",\"positionNote\":\"Đích làn tập (điểm bàn giao S04)\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":97,\"z\":130,\"yaw\":180,\"positionTolerance\":5,\"yawTolerance\":20}}}]", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") });

            migrationBuilder.InsertData(
                table: "scenario_objectives",
                columns: new[] { "objective_id", "objective_order", "objective_type", "parameters", "scenario_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8006-000000000221"), (short)1, "REACH_ZONE", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":3,\"maxSpeedKmh\":25}", new Guid("0199e5a0-0000-7000-8005-000000000022") });

            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8007-000000002201"), "k01-hold", null, "Xác nhận xe đã giữ trước khi tháo cần", true, "M-096 §8.4.2 a", new Guid("0199e5a0-0000-7000-8006-000000000221"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002202"), "k02-unhitch", null, "Rút chốt móc đuôi, tách cần, để cần ở chỗ cất", true, "M-096 §12.5.1; §8.4.1 a", new Guid("0199e5a0-0000-7000-8006-000000000221"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002203"), "k03-ready", null, "Nhận OK, người hỗ trợ rời đường xe", true, "M-096 §8.4.2 f; SRS Table 27", new Guid("0199e5a0-0000-7000-8006-000000000221"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002204"), "k04-depart", null, "Vào số, nhả phanh tay, chạy không tải ≤ 25 km/h về đích làn tập", true, "M-096 §8.1.2 b; §2.5.2", new Guid("0199e5a0-0000-7000-8006-000000000221"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002205"), "k05-finish", null, "Tới đích làn tập: dừng hẳn, N, phanh tay ON", true, "M-096 §2.5.5; SRS Table 27", new Guid("0199e5a0-0000-7000-8006-000000000221"), (short)5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002201"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002202"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002203"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002204"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002205"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000221"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000022"));
        }
    }
}
