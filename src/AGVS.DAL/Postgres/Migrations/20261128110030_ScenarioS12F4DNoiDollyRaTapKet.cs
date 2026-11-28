using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioS12F4DNoiDollyRaTapKet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "scenarios",
                columns: new[] { "scenario_id", "apron_traffic", "code", "completion_tolerances", "description", "exercise_group", "fault_options", "manual_pages", "manual_section", "map_id", "name", "rule_options", "state_variants", "status", "syllabus_id", "updated_at", "vehicle_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8005-000000000024"), "[]", "S12-F4D-NoiDollyRaTapKet", null, "Từ ô 3 GSE-A lùi ra nối dolly đỗ sau ô (rỗng hoặc có ULD): tắt máy, chèn bánh, cắm chốt móc, kiểm tra chốt ULD, nhả phanh tay dolly; lên xe nổ máy, kéo dolly tới ô tập kết bãi GSE, dừng, N, phanh tay.", "TrailerTransport", "[{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "3.2, 5.1, 5.2.2", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Nối dolly, kéo ra điểm tập kết", "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]", "[{\"branch\":\"dolly rỗng\",\"start\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_GSE_MARSHAL\",\"positionNote\":\"Ô tập kết bãi GSE\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":47.5,\"z\":118,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}},{\"branch\":\"có ULD\",\"start\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_GSE_MARSHAL\",\"positionNote\":\"Ô tập kết bãi GSE\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_ULD\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":47.5,\"z\":118,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") });

            migrationBuilder.InsertData(
                table: "scenario_objectives",
                columns: new[] { "objective_id", "objective_order", "objective_type", "parameters", "scenario_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8006-000000000241"), (short)1, "HITCH_DOLLY", "{\"routeCode\":\"DOLLY-BAY\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":2,\"maxSpeedKmh\":5}", new Guid("0199e5a0-0000-7000-8005-000000000024") });

            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8007-000000002401"), "reverse", null, "NỐI · Quan sát gương, về R, nhả phanh tay", true, "M-095 §3.3; ch.7 mục 5", new Guid("0199e5a0-0000-7000-8006-000000000241"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002402"), "approach", null, "Lùi chậm tới càng, dừng khi móc sát vòng càng", true, "M-095 §5.1 b); §8.2.1", new Guid("0199e5a0-0000-7000-8006-000000000241"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002403"), "leave-cab", null, "N, phanh tay, tắt máy; xuống xe, chèn bánh xe", true, "M-095 §5.1 m); ch.7 mục 3; §5.2.2", new Guid("0199e5a0-0000-7000-8006-000000000241"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002404"), "hitch", null, "Rút chốt, đặt vòng càng vào móc, cắm chốt", true, "M-095 §3.5; Phụ lục 3 §3.5", new Guid("0199e5a0-0000-7000-8006-000000000241"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002405"), "uld", null, "Kiểm tra chốt khoá ULD trên dolly", true, "M-095 §5.2.2; Phụ lục 3 §3.3", new Guid("0199e5a0-0000-7000-8006-000000000241"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002406"), "dolly-brake-off", null, "Nhả phanh tay dolly", true, "M-095 Phụ lục 1 §1.3.5; Phụ lục 3 §3.6", new Guid("0199e5a0-0000-7000-8006-000000000241"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002407"), "board", null, "Cất chèn bánh, lên xe, nổ máy, N + phanh tay", true, "M-095 §3.1", new Guid("0199e5a0-0000-7000-8006-000000000241"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002408"), "tow", null, "Kéo dolly tới ô tập kết bãi GSE (vòng cam), dừng, N + phanh tay", true, "M-095 §3.2; §5.2.2", new Guid("0199e5a0-0000-7000-8006-000000000241"), (short)8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002401"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002402"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002403"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002404"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002405"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002406"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002407"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002408"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000241"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000024"));
        }
    }
}
