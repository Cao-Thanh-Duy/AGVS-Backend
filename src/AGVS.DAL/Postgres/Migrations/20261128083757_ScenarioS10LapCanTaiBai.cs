using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioS10LapCanTaiBai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "scenarios",
                columns: new[] { "scenario_id", "apron_traffic", "code", "completion_tolerances", "description", "exercise_group", "fault_options", "manual_pages", "manual_section", "map_id", "name", "rule_options", "state_variants", "status", "syllabus_id", "updated_at", "vehicle_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8005-000000000020"), "[]", "S10-F16D-LapCanTaiBai", null, "Sau khởi động ở ô xuất phát: người hỗ trợ lắp cần vào móc sau, khoá, lắc thử; bật đèn xoay chạy kèm cần ≤ 25 km/h ra cổng bãi GSE-1, dừng, N, phanh tay.", "TowbarConnection", "[{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10},{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "8.4.2, 8.2.2", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Lắp cần kéo tại bãi, chạy ra cổng", "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"TOW_ANGLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]", "[{\"branch\":\"\",\"start\":{\"position\":\"F16D_GSE1_SP02\",\"positionNote\":\"Ô xuất phát SP-GSE-02, bãi GSE-1\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":7.75,\"z\":101,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F16D_GSE1_GATE\",\"positionNote\":\"Cổng bãi GSE-1\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":47,\"z\":145,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") });

            migrationBuilder.InsertData(
                table: "scenario_objectives",
                columns: new[] { "objective_id", "objective_order", "objective_type", "parameters", "scenario_id" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8006-000000000201"), (short)1, "REACH_ZONE", "{\"routeCode\":\"SVC-T1\",\"startPointCode\":\"PARKING-AREA\",\"toleranceM\":3,\"maxSpeedKmh\":25}", new Guid("0199e5a0-0000-7000-8005-000000000020") });

            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8007-000000002001"), "l01-check", null, "Xác nhận xe đã giữ và cần đúng loại", true, "M-096 §12.6; §8.4.2; SRS §3.12.5", new Guid("0199e5a0-0000-7000-8006-000000000201"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002002"), "l02-open", null, "Mở chốt đuôi, bơm chỉnh cao vòng kéo", true, "M-096 §12.5.1; §8.4.2 b–c", new Guid("0199e5a0-0000-7000-8006-000000000201"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002003"), "l03-insert", null, "Đưa vòng kéo vào đúng móc sau", true, "M-096 §12.5.1; §8.4.2 d; SRS §3.12.5", new Guid("0199e5a0-0000-7000-8006-000000000201"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002004"), "l04-lock", null, "Đóng chốt và cài khoá giữ", true, "M-096 §12.5.1; §8.4.2 e", new Guid("0199e5a0-0000-7000-8006-000000000201"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002005"), "l05-shake", null, "Lắc nhẹ để thử khoá", true, "M-096 §12.5.1, tr.12-8", new Guid("0199e5a0-0000-7000-8006-000000000201"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002006"), "l06-ready", null, "Nhận OK, sẵn sàng chạy ra cổng", true, "M-096 §8.4.2 f; SRS Table 27", new Guid("0199e5a0-0000-7000-8006-000000000201"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002007"), "y07-depart", null, "Bật đèn xoay, vào số, nhả phanh tay, chạy kèm cần ≤ 25 km/h", true, "M-096 §8.2.2 b mục 1; ch.10", new Guid("0199e5a0-0000-7000-8006-000000000201"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002008"), "y08-gate", null, "Tới cổng bãi GSE-1: dừng hẳn, N, phanh tay ON", true, "M-096 §8.2.2 b mục 1; SRS Table 27", new Guid("0199e5a0-0000-7000-8006-000000000201"), (short)8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002001"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002002"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002003"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002004"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002005"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002006"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002007"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002008"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000201"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000020"));
        }
    }
}
