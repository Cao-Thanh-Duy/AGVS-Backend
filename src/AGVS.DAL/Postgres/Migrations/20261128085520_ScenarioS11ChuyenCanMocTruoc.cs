using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioS11ChuyenCanMocTruoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "scenarios",
                columns: new[] { "scenario_id", "apron_traffic", "code", "completion_tolerances", "description", "exercise_group", "fault_options", "manual_pages", "manual_section", "map_id", "name", "rule_options", "state_variants", "status", "syllabus_id", "updated_at", "vehicle_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8005-000000000021"), "[]", "S11-F16D-ChuyenCanMocTruoc", null, "Dừng trước vạch 7,5 m, N, phanh tay: người hỗ trợ tách cần khỏi móc đuôi, đưa ra trước xe, bơm nâng vòng kéo ngang chốt, lắp vào móc trước, khoá, lắc thử; xe đứng yên tới khi nhận OK.", "TowbarConnection", "[{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "8.4.2, 8.3.2", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Chuyển cần kéo sang móc trước", "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]", "[{\"branch\":\"\",\"start\":{\"position\":\"F16D_STAND20_WAIT75\",\"positionNote\":\"Trước vạch 7,5 m stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":294,\"z\":316,\"yaw\":180,\"positionTolerance\":4.5,\"yawTolerance\":15}},\"end\":{\"position\":\"F16D_STAND20_WAIT75\",\"positionNote\":\"Trước vạch 7,5 m stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_FRONT_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":294,\"z\":316,\"yaw\":180,\"positionTolerance\":4.5,\"yawTolerance\":15}}}]", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") });

            migrationBuilder.InsertData(
                table: "scenario_objectives",
                columns: new[] { "objective_id", "objective_order", "objective_type", "parameters", "scenario_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8006-000000000211"), (short)1, "HITCH_TOWBAR", "{\"routeCode\":\"TOWBAR-APPROACH\",\"startPointCode\":\"WAITING-POINT\"}", new Guid("0199e5a0-0000-7000-8005-000000000021") });

            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8007-000000002101"), "m01-hold", null, "Xác nhận xe đã giữ trước khi chuyển cần", true, "M-096 §8.4.2 a; §8.2.2 b mục 2", new Guid("0199e5a0-0000-7000-8006-000000000211"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002102"), "m02-unhitch-rear", null, "Mở khoá, rút chốt móc đuôi, tách vòng kéo", true, "M-096 §12.5.1; §8.4.2 a – d", new Guid("0199e5a0-0000-7000-8006-000000000211"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002103"), "m03-carry", null, "Đưa cần vòng ra phía trước xe", true, "M-096 §8.3.2", new Guid("0199e5a0-0000-7000-8006-000000000211"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002104"), "m04-pump", null, "Mở chốt móc trước, bơm nâng vòng kéo ngang chốt", true, "M-096 §12.5.1; §8.4.2 b – c", new Guid("0199e5a0-0000-7000-8006-000000000211"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002105"), "m05-insert", null, "Đưa vòng kéo vào móc trước", true, "M-096 §12.5.1; §8.4.2 d", new Guid("0199e5a0-0000-7000-8006-000000000211"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002106"), "m06-lock", null, "Đóng chốt, cài khoá, lắc thử", true, "M-096 §12.5.1, tr.12-8; §8.4.2 e", new Guid("0199e5a0-0000-7000-8006-000000000211"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002107"), "m07-ready", null, "Nhận OK, sẵn sàng tiếp cận tàu bay", true, "M-096 §8.4.2 f; §8.3.2", new Guid("0199e5a0-0000-7000-8006-000000000211"), (short)7 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002101"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002102"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002103"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002104"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002105"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002106"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002107"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000211"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000021"));
        }
    }
}
