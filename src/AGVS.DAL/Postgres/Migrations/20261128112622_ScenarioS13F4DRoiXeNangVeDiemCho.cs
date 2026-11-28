using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioS13F4DRoiXeNangVeDiemCho : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "scenarios",
                columns: new[] { "scenario_id", "apron_traffic", "code", "completion_tolerances", "description", "exercise_group", "fault_options", "manual_pages", "manual_section", "map_id", "name", "rule_options", "state_variants", "status", "syllabus_id", "updated_at", "vehicle_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8005-000000000025"), "[]", "S13-F4D-RoiXeNangVeDiemCho", null, "Cạnh xe nâng ULD ở stand 20: chờ xe nâng lấy ULD, có tín hiệu thì lùi thẳng qua hết đuôi xe nâng, quay đầu phải không đi dưới cánh, không quá 5 km/h, dừng ở điểm chờ ngoài vạch đỏ, N, phanh tay.", "TrailerTransport", "[{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5},{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10}]", null, "5.1, 5.2.2", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Rời xe nâng ULD về điểm chờ", "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"SIGNAL_IGNORED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]", "[{\"branch\":\"dolly rỗng\",\"start\":{\"position\":\"F4D_STAND20_ULD_LOADER\",\"positionNote\":\"Cạnh sàn sau xe nâng ULD, hầm hàng sau\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":305.02,\"z\":271.5,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_ERA_WAIT_OUT\",\"positionNote\":\"Điểm chờ ngoài vạch đỏ stand 20, hướng ra đường công vụ\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":304.8,\"z\":254,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}},{\"branch\":\"có ULD\",\"start\":{\"position\":\"F4D_STAND20_ULD_LOADER\",\"positionNote\":\"Cạnh sàn sau xe nâng ULD, hầm hàng sau\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_ULD\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":305.02,\"z\":271.5,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_ERA_WAIT_OUT\",\"positionNote\":\"Điểm chờ ngoài vạch đỏ stand 20, hướng ra đường công vụ\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":304.8,\"z\":254,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") });

            migrationBuilder.InsertData(
                table: "scenario_objectives",
                columns: new[] { "objective_id", "objective_order", "objective_type", "parameters", "scenario_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8006-000000000251"), (short)1, "REACH_ZONE", "{\"routeCode\":\"ULD-LOADER-A320\",\"startPointCode\":\"ULD-LOADER-A320\",\"targetCode\":\"RED-LINE\",\"toleranceM\":2,\"maxSpeedKmh\":5}", new Guid("0199e5a0-0000-7000-8005-000000000025") });

            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8007-000000002501"), "unload", null, "Giữ N + phanh tay, chờ xe nâng lấy ULD khỏi dolly", true, "M-095 §5.2.2 b mục 4", new Guid("0199e5a0-0000-7000-8006-000000000251"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002502"), "wait", null, "Chờ nhân viên xi-nhan ra hiệu rời đi", true, "M-095 §5.2.2 b mục 3; §5.1 n)", new Guid("0199e5a0-0000-7000-8006-000000000251"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002503"), "back-out", null, "Về R, lùi thẳng chậm qua hết đuôi xe nâng (vòng cam phía sau), dừng", true, "M-095 §8.2.1; ch.7 mục 5", new Guid("0199e5a0-0000-7000-8006-000000000251"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002504"), "leave", null, "Vào D, quay đầu phải theo vòng cam, ra ngoài vạch đỏ ≤ 5 km/h", true, "M-095 §5.2.2 (5 km/h); ch.7 Nghiêm cấm 2", new Guid("0199e5a0-0000-7000-8006-000000000251"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002505"), "park", null, "Dừng ở điểm chờ ngoài vạch đỏ, đầu xe hướng ra đường công vụ, N + phanh tay", true, "M-095 §5.2.2; §3.4", new Guid("0199e5a0-0000-7000-8006-000000000251"), (short)5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002501"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002502"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002503"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002504"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002505"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000251"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000025"));
        }
    }
}
