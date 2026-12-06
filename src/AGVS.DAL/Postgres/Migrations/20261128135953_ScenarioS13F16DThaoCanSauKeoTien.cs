using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioS13F16DThaoCanSauKeoTien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "scenarios",
                columns: new[] { "scenario_id", "apron_traffic", "code", "completion_tolerances", "description", "exercise_group", "fault_options", "manual_pages", "manual_section", "map_id", "name", "rule_options", "state_variants", "status", "syllabus_id", "updated_at", "vehicle_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8005-000000000027"), "[]", "S13-F16D-ThaoCanSauKeoTien", null, "Kéo tiến xong ở cuối TW-01: chờ đủ ba hiệu lệnh, người hỗ trợ bơm hạ bánh cần rồi tách cần khỏi móc sau; tiến xe ra điểm tổ bay nhìn thấy, dừng, N, phanh tay; rút cần khỏi càng mũi, đưa về móc đuôi xe, khoá, lắc thử, bàn giao.", "TowbarConnection", "[{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "8.4.1, 8.5.3", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Tháo cần sau kéo tiến", "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]", "[{\"branch\":\"\",\"start\":{\"position\":\"F16D_TW01_END\",\"positionNote\":\"Bánh mũi trong vòng mốc dừng cuối TW-01\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"AIRCRAFT_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":true,\"spot\":{\"reference\":\"AIRCRAFT\",\"x\":277,\"z\":40,\"yaw\":90,\"positionTolerance\":1,\"yawTolerance\":10}},\"end\":{\"position\":\"F16D_TW01_VISIBLE\",\"positionNote\":\"Điểm tổ bay nhìn thấy cuối TW-01\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":297,\"z\":32,\"yaw\":90,\"positionTolerance\":4,\"yawTolerance\":15}}}]", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") });

            migrationBuilder.InsertData(
                table: "scenario_objectives",
                columns: new[] { "objective_id", "objective_order", "objective_type", "parameters", "scenario_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8006-000000000271"), (short)1, "COMPLETE_STEPS", "{\"routeCode\":\"TOW-FWD-01\",\"startPointCode\":\"TOW-FWD-01\",\"targetCode\":\"TOW-FWD-01\",\"toleranceM\":4,\"maxSpeedKmh\":5}", new Guid("0199e5a0-0000-7000-8005-000000000027") });

            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8007-000000002701"), "t01-permit", null, "Xác nhận đã dừng và được phép tháo", true, "M-096 §8.5.3 bước 20–26; SRS §3.12.5", new Guid("0199e5a0-0000-7000-8006-000000000271"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002702"), "t02-detach-tug", null, "Bơm hạ bánh cần, tháo cần khỏi móc sau", true, "M-096 §12.5.1; §8.4.1 a", new Guid("0199e5a0-0000-7000-8006-000000000271"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002703"), "t03-move", null, "Tiến xe ra điểm tổ bay nhìn thấy", true, "M-096 §8.5.3 bước 27", new Guid("0199e5a0-0000-7000-8006-000000000271"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002704"), "t04-unlock", null, "Mở khoá đầu nối càng mũi, đỡ cần bằng bánh", true, "M-096 §8.4.1 b–c; §12.5.2", new Guid("0199e5a0-0000-7000-8006-000000000271"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002705"), "t05-withdraw", null, "Rút cần khỏi càng mũi", true, "M-096 §8.4.1 d; §12.5.2", new Guid("0199e5a0-0000-7000-8006-000000000271"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002706"), "t06-stow", null, "Đưa cần về móc đuôi xe", true, "M-096 §8.4.2 a–d; §8.5.3 bước 28", new Guid("0199e5a0-0000-7000-8006-000000000271"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002707"), "t07-lock", null, "Khoá móc đuôi và lắc thử", true, "M-096 §8.4.2 e–f; §12.5.1", new Guid("0199e5a0-0000-7000-8006-000000000271"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002708"), "t08-handover", null, "Xác nhận trả lái tàu bay và bàn giao", true, "M-096 §8.5.3 bước 29–31", new Guid("0199e5a0-0000-7000-8006-000000000271"), (short)8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002701"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002702"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002703"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002704"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002705"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002706"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002707"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002708"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000271"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000027"));
        }
    }
}
