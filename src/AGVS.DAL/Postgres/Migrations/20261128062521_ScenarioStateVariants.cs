using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioStateVariants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "state_variants",
                table: "scenarios",
                type: "jsonb",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "branch",
                table: "exercise_stages",
                type: "character varying(48)",
                maxLength: 48,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000302"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "reverse", "Vào R, nhả phanh tay, lùi thẳng ra khỏi ô giữa hai hàng cọc tới khung trắng, ≤ 5 km/h", "M-095 §3.3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000303"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "park", "Phanh dừng hẳn, về N, cài phanh tay", "M-095 §3.4" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000304"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "start", "Đạp phanh, vào D, nhả phanh tay, từ từ tăng ga" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000305"),
                column: "instruction",
                value: "Quay đầu sang trái theo làn cua: giảm ga, đánh lái đều, ≤ 5 km/h");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000306"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "brake-test", "Chạy thẳng, thử phanh: dừng êm đúng vạch", "M-095 §3.4; SRS Table 26" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000307"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "low-gear", "Xe đứng yên, giữ phanh: thử số L rồi về D", "M-095 §3.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000308"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "curve-2", "Quay đầu lần nữa theo làn cua, về làn trước ô 3, ≤ 5 km/h", "M-095 ch.7 lưu ý khi di chuyển 3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000309"),
                column: "instruction",
                value: "Chạy về khung trắng trước ô 3, đầu xe hướng vào ô; về N, cài phanh tay");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000001"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"ON_FOOT\",\"engineRunning\":false,\"powered\":false,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":true,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"ON_FOOT\",\"engineRunning\":false,\"powered\":false,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":true,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000002"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_WORKSHOP\",\"positionNote\":\"Cabin F4D trong nhà xưởng\",\"player\":\"IN_CAB\",\"engineRunning\":false,\"powered\":false,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":null},\"end\":{\"position\":\"F4D_WORKSHOP\",\"positionNote\":\"Cabin F4D trong nhà xưởng\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":null}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000003"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_GSEA_ROW_20M\",\"positionNote\":\"Khung trắng cách mép ô 3 GSE-A 20 m, đầu xe hướng vào ô\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":126,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000004"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_GSEA_ROW_20M\",\"positionNote\":\"Cách mép ô 3 GSE-A 20 m\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":126,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"ON_FOOT\",\"engineRunning\":false,\"powered\":false,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":true,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000005"),
                column: "state_variants",
                value: "[{\"branch\":\"TIẾN · dolly rỗng\",\"start\":{\"position\":\"F4D_STAND20_ERA_WAIT\",\"positionNote\":\"Điểm chờ ngoài vạch đỏ stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":305.02,\"z\":256,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_ULD_LOADER\",\"positionNote\":\"Cạnh sàn sau xe nâng ULD, hầm hàng sau\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":305.02,\"z\":271.5,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}},{\"branch\":\"TIẾN · có ULD\",\"start\":{\"position\":\"F4D_STAND20_ERA_WAIT\",\"positionNote\":\"Điểm chờ ngoài vạch đỏ stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_ULD\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":305.02,\"z\":256,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_ULD_LOADER\",\"positionNote\":\"Cạnh sàn sau xe nâng ULD, hầm hàng sau\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_ULD\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":305.02,\"z\":271.5,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}},{\"branch\":\"LÙI · dolly rỗng\",\"start\":{\"position\":\"F4D_STAND20_ERA_WAIT\",\"positionNote\":\"Điểm chờ ngoài vạch đỏ stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":305.02,\"z\":256,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_ULD_LOADER\",\"positionNote\":\"Cạnh sàn sau xe nâng ULD, hầm hàng sau\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":305.02,\"z\":271.5,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}},{\"branch\":\"LÙI · có ULD\",\"start\":{\"position\":\"F4D_STAND20_ERA_WAIT\",\"positionNote\":\"Điểm chờ ngoài vạch đỏ stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_ULD\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":305.02,\"z\":256,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_ULD_LOADER\",\"positionNote\":\"Cạnh sàn sau xe nâng ULD, hầm hàng sau\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_ULD\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":305.02,\"z\":271.5,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000006"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_STAND20_BELT_WAIT\",\"positionNote\":\"Ngoài vạch đỏ phía mũi stand 20, bên phải\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"CARGO_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":303.5,\"z\":310,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_EXIT_BAY\",\"positionNote\":\"Ô chờ khung trắng ngoài vạch đỏ phía đông\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"CARGO_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":321,\"z\":288,\"yaw\":90,\"positionTolerance\":1,\"yawTolerance\":10}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000007"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_STAND20_GPU_APPROACH\",\"positionNote\":\"Ngoài đầu cánh phải, sau tàu bay stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"GPU_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":317.5,\"z\":250.03,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_GPU_BAY\",\"positionNote\":\"GPU trong ô cạnh mũi A320\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"GPU_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"TRAILER\",\"x\":298.5,\"z\":298.03,\"yaw\":null,\"positionTolerance\":0.5,\"yawTolerance\":5}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000008"),
                column: "state_variants",
                value: "[{\"branch\":\"ô thẳng\",\"start\":{\"position\":\"F4D_EAST_PRACTICE\",\"positionNote\":\"Bãi tập phía đông GSE-B\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":100,\"z\":136,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_EAST_BAY_STRAIGHT\",\"positionNote\":\"Dolly nằm trọn trong ô thẳng\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"TRAILER\",\"x\":100,\"z\":119.47,\"yaw\":0,\"positionTolerance\":1,\"yawTolerance\":10}}},{\"branch\":\"ô 90°\",\"start\":{\"position\":\"F4D_EAST_PRACTICE\",\"positionNote\":\"Bãi tập phía đông GSE-B\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":100,\"z\":136,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_EAST_BAY_90\",\"positionNote\":\"Dolly nằm trọn trong ô 90°\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"TRAILER\",\"x\":103.6,\"z\":125.67,\"yaw\":270,\"positionTolerance\":1,\"yawTolerance\":10}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000009"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_EAST_COUPLE\",\"positionNote\":\"Bãi tập phía đông, trước dolly ULD đang đỗ\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":100,\"z\":140,\"yaw\":0,\"positionTolerance\":3.5,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_EAST_COUPLE\",\"positionNote\":\"Tách khỏi dolly 2 m, dolly đỗ lại\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":100,\"z\":140,\"yaw\":0,\"positionTolerance\":3.5,\"yawTolerance\":5}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000010"),
                column: "state_variants",
                value: "[{\"branch\":\"ĐI · dolly rỗng\",\"start\":{\"position\":\"F4D_GSE_MARSHAL\",\"positionNote\":\"Ô tập kết bãi GSE\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":47.5,\"z\":118,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_ERA_WAIT\",\"positionNote\":\"Điểm chờ ngoài vạch đỏ stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":305.02,\"z\":256,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}},{\"branch\":\"ĐI · có ULD\",\"start\":{\"position\":\"F4D_GSE_MARSHAL\",\"positionNote\":\"Ô tập kết bãi GSE\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_ULD\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":47.5,\"z\":118,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_ERA_WAIT\",\"positionNote\":\"Điểm chờ ngoài vạch đỏ stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_ULD\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":305.02,\"z\":256,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}},{\"branch\":\"VỀ\",\"start\":{\"position\":\"F4D_STAND20_ERA_WAIT_OUT\",\"positionNote\":\"Điểm chờ ngoài vạch đỏ stand 20, hướng ra đường công vụ\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":304.8,\"z\":254,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_GSE_MARSHAL_IN\",\"positionNote\":\"Ô tập kết bãi GSE (kéo về)\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_EMPTY\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":42.5,\"z\":118,\"yaw\":180,\"positionTolerance\":1,\"yawTolerance\":10}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000011"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F16D_GSE1_SP02\",\"positionNote\":\"Ô xuất phát SP-GSE-02, bãi GSE-1\",\"player\":\"ON_FOOT\",\"engineRunning\":false,\"powered\":false,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":true,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":7.75,\"z\":101,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F16D_GSE1_SP02\",\"positionNote\":\"Ô xuất phát SP-GSE-02, bãi GSE-1\",\"player\":\"ON_FOOT\",\"engineRunning\":false,\"powered\":false,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":true,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":7.75,\"z\":101,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000012"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F16D_GSE1_SP02\",\"positionNote\":\"Ô xuất phát SP-GSE-02, bãi GSE-1\",\"player\":\"ON_FOOT\",\"engineRunning\":false,\"powered\":false,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":true,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":7.75,\"z\":101,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F16D_GSE1_SP02\",\"positionNote\":\"Ô xuất phát SP-GSE-02, bãi GSE-1\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":7.75,\"z\":101,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000013"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F16D_GSE1_SP02\",\"positionNote\":\"Ô xuất phát SP-GSE-02, bãi GSE-1\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":7.75,\"z\":101,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F16D_GSE1_LANE_FINISH\",\"positionNote\":\"Đích làn tập, cách dãy ô GSE-B 20 m (điểm bàn giao S04)\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":97,\"z\":130,\"yaw\":180,\"positionTolerance\":5,\"yawTolerance\":20}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000014"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F16D_GSE1_LANE_FINISH\",\"positionNote\":\"Điểm bàn giao S03\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":97,\"z\":130,\"yaw\":180,\"positionTolerance\":5,\"yawTolerance\":20}},\"end\":{\"position\":\"F16D_GSEB_BAY\",\"positionNote\":\"Ô đỗ cạnh ô 16 dãy GSE-B\",\"player\":\"ON_FOOT\",\"engineRunning\":false,\"powered\":false,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":true,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":95,\"z\":106,\"yaw\":180,\"positionTolerance\":2.5,\"yawTolerance\":8}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000015"),
                column: "state_variants",
                value: "[{\"branch\":\"ĐI\",\"start\":{\"position\":\"F16D_GSE1_GATE\",\"positionNote\":\"Cổng bãi GSE-1\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":47,\"z\":145,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F16D_STAND20_WAIT75\",\"positionNote\":\"Chỗ chờ trước vạch 7,5 m stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":294,\"z\":316,\"yaw\":180,\"positionTolerance\":4.5,\"yawTolerance\":15}}},{\"branch\":\"VỀ\",\"start\":{\"position\":\"F16D_PB01_VISIBLE\",\"positionNote\":\"Điểm tổ bay nhìn thấy (cuối PB-01)\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":368.03,\"z\":188,\"yaw\":270,\"positionTolerance\":4,\"yawTolerance\":15}},\"end\":{\"position\":\"F16D_GSE1_GATE_IN\",\"positionNote\":\"Cổng bãi GSE-1, làn vào\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":43,\"z\":146,\"yaw\":180,\"positionTolerance\":3,\"yawTolerance\":15}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000016"),
                column: "state_variants",
                value: "[{\"branch\":\"TIẾN vào (để đẩy lùi)\",\"start\":{\"position\":\"F16D_STAND20_WAIT75\",\"positionNote\":\"Trước vạch 7,5 m stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_FRONT_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":294,\"z\":316,\"yaw\":180,\"positionTolerance\":4.5,\"yawTolerance\":15}},\"end\":{\"position\":\"F16D_STAND20_NOSE\",\"positionNote\":\"Đã nối càng mũi A320 stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"AIRCRAFT_FRONT_HITCH\",\"chocked\":false,\"towbarWheelsUp\":true,\"spot\":{\"reference\":\"AIRCRAFT\",\"x\":294,\"z\":300,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}},{\"branch\":\"LÙI vào (để kéo tiến)\",\"start\":{\"position\":\"F16D_STAND20_WAIT75\",\"positionNote\":\"Trước vạch 7,5 m stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":294,\"z\":316,\"yaw\":180,\"positionTolerance\":4.5,\"yawTolerance\":15}},\"end\":{\"position\":\"F16D_STAND20_NOSE\",\"positionNote\":\"Đã nối càng mũi A320 stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"AIRCRAFT_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":true,\"spot\":{\"reference\":\"AIRCRAFT\",\"x\":294,\"z\":300,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000017"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F16D_STAND20_NOSE\",\"positionNote\":\"Đã nối càng mũi A320 stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"AIRCRAFT_FRONT_HITCH\",\"chocked\":false,\"towbarWheelsUp\":true,\"spot\":{\"reference\":\"AIRCRAFT\",\"x\":294,\"z\":300,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F16D_PB01_END\",\"positionNote\":\"Bánh mũi trong vòng mốc dừng cuối PB-01\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"AIRCRAFT_FRONT_HITCH\",\"chocked\":false,\"towbarWheelsUp\":true,\"spot\":{\"reference\":\"AIRCRAFT\",\"x\":385,\"z\":180,\"yaw\":270,\"positionTolerance\":1,\"yawTolerance\":10}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000018"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F16D_STAND30_NOSE\",\"positionNote\":\"Đã nối càng mũi A320 stand 30 (móc sau)\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"AIRCRAFT_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":true,\"spot\":{\"reference\":\"AIRCRAFT\",\"x\":222,\"z\":100,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F16D_TW01_END\",\"positionNote\":\"Bánh mũi trong vòng mốc dừng cuối TW-01\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"AIRCRAFT_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":true,\"spot\":{\"reference\":\"AIRCRAFT\",\"x\":277,\"z\":40,\"yaw\":90,\"positionTolerance\":1,\"yawTolerance\":10}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000019"),
                column: "state_variants",
                value: "[{\"branch\":\"LẮP\",\"start\":{\"position\":\"F16D_PB01_FITSPOT\",\"positionNote\":\"Nền trống cạnh cuối PB-01 (cách vạch 25 m), cần trên bánh đỡ\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_ON_GROUND\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":385,\"z\":205,\"yaw\":270,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F16D_PB01_FITSPOT\",\"positionNote\":\"Nền trống cạnh cuối PB-01\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":385,\"z\":205,\"yaw\":270,\"positionTolerance\":0.6,\"yawTolerance\":5}}},{\"branch\":\"THÁO\",\"start\":{\"position\":\"F16D_PB01_END\",\"positionNote\":\"Cuối PB-01, đã nối A320\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"AIRCRAFT_FRONT_HITCH\",\"chocked\":false,\"towbarWheelsUp\":true,\"spot\":{\"reference\":\"AIRCRAFT\",\"x\":385,\"z\":180,\"yaw\":270,\"positionTolerance\":1,\"yawTolerance\":10}},\"end\":{\"position\":\"F16D_PB01_VISIBLE\",\"positionNote\":\"Điểm tổ bay nhìn thấy\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":368.03,\"z\":188,\"yaw\":270,\"positionTolerance\":4,\"yawTolerance\":15}}}]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "state_variants",
                table: "scenarios");

            migrationBuilder.DropColumn(
                name: "branch",
                table: "exercise_stages");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000302"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "start", "Đạp phanh, vào D, nhả phanh tay, từ từ tăng ga", "M-095 §3.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000303"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "brake-test", "Chạy thẳng 30 m, thử phanh: dừng êm đúng vạch", "M-095 §3.4; SRS Table 26" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000304"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "low-gear", "Xe đứng yên, giữ phanh: thử số L rồi về D" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000305"),
                column: "instruction",
                value: "Qua khúc cua phải: giảm ga, đánh lái đều, ≤ 5 km/h");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000306"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "to-reverse", "Chạy hết làn cọc, dừng hẳn rồi mới vào số R", "M-095 §3.3; ch.7 lưu ý khi di chuyển 5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000307"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "reverse", "Lùi thẳng giữa hai hàng cọc, ≤ 5 km/h", "M-095 §3.3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000308"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "park", "Phanh dừng hẳn, về N, cài phanh tay", "M-095 §3.4" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000309"),
                column: "instruction",
                value: "Chạy về đích, đầu xe hướng vào bãi; về N, cài phanh tay");
        }
    }
}
