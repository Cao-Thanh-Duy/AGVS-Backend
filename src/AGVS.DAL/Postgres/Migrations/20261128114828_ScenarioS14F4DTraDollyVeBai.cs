using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioS14F4DTraDollyVeBai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "scenarios",
                columns: new[] { "scenario_id", "apron_traffic", "code", "completion_tolerances", "description", "exercise_group", "fault_options", "manual_pages", "manual_section", "map_id", "name", "rule_options", "state_variants", "status", "syllabus_id", "updated_at", "vehicle_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8005-000000000026"), "[]", "S14-F4D-TraDollyVeBai", null, "Từ ô tập kết bãi GSE kéo dolly rỗng vào ô để dolly; N, phanh tay, tắt máy, chèn bánh, cài phanh tay và chèn bánh dolly, tháo vòng càng; lên xe tiến tách, chạy về khung trắng trước ô 3 GSE-A, N, phanh tay.", "TrailerTransport", "[{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5},{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10}]", null, "3.2, 5.1, 5.2.4", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Trả dolly về bãi, tới điểm đỗ", "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]", "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_GSE_MARSHAL_IN\",\"positionNote\":\"Ô tập kết bãi GSE (kéo về)\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":42.5,\"z\":118,\"yaw\":180,\"positionTolerance\":1,\"yawTolerance\":10}},\"end\":{\"position\":\"F4D_GSEA_ROW_20M\",\"positionNote\":\"Cách mép ô 3 GSE-A 20 m\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":126,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") });

            migrationBuilder.InsertData(
                table: "scenario_objectives",
                columns: new[] { "objective_id", "objective_order", "objective_type", "parameters", "scenario_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8006-000000000261"), (short)1, "COMPLETE_STEPS", "{\"routeCode\":\"DOLLY-BAY\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":2,\"maxSpeedKmh\":5}", new Guid("0199e5a0-0000-7000-8005-000000000026") });

            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8007-000000002601"), "tow", null, "Kéo dolly vào ô để dolly (vòng cam), dừng, N + phanh tay", true, "M-095 §3.2; §8.2.1", new Guid("0199e5a0-0000-7000-8006-000000000261"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002602"), "secure", null, "THÁO · N, phanh tay, tắt máy; xuống xe, chèn bánh", true, "M-095 §5.1 j), m); ch.7 mục 3", new Guid("0199e5a0-0000-7000-8006-000000000261"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002603"), "dolly-secure", null, "Cài phanh tay dolly, chèn bánh dolly", true, "M-095 §5.2.4; Phụ lục 1 §1.3.5", new Guid("0199e5a0-0000-7000-8006-000000000261"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002604"), "unhitch", null, "Rút chốt, nhấc vòng càng khỏi móc, cắm chốt lại", true, "M-095 §3.5; Phụ lục 3 §3.5", new Guid("0199e5a0-0000-7000-8006-000000000261"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002605"), "pull-away", null, "Cất chèn bánh, lên xe, tiến tách ~2 m, N + phanh tay", true, "M-095 §3.2; §3.4", new Guid("0199e5a0-0000-7000-8006-000000000261"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002606"), "finish", null, "Chạy về khung trắng cách ô 3 GSE-A 20 m, đầu xe hướng vào ô, N + phanh tay", true, "M-095 §3.2; §3.4", new Guid("0199e5a0-0000-7000-8006-000000000261"), (short)6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002601"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002602"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002603"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002604"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002605"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002606"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000261"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000026"));
        }
    }
}
