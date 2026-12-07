using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioS09F4DNoiThaoTachNhanh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000006"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_STAND20_BELT_WAIT\",\"positionNote\":\"Ngoài vạch đỏ phía mũi stand 20, bên phải\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"CARGO_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":303.76,\"z\":310,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_EXIT_BAY\",\"positionNote\":\"Ô chờ khung trắng ngoài vạch đỏ phía đông\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"CARGO_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":321,\"z\":288,\"yaw\":90,\"positionTolerance\":1,\"yawTolerance\":10}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000009"),
                column: "state_variants",
                value: "[{\"branch\":\"NỐI\",\"start\":{\"position\":\"F4D_EAST_COUPLE\",\"positionNote\":\"Bãi tập phía đông, trước dolly ULD đang đỗ\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":100,\"z\":140,\"yaw\":0,\"positionTolerance\":3.5,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_EAST_COUPLE_B\",\"positionNote\":\"Điểm B, đã nối dolly có ULD\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_ULD\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":100,\"z\":145,\"yaw\":0,\"positionTolerance\":3.5,\"yawTolerance\":5}}},{\"branch\":\"THÁO\",\"start\":{\"position\":\"F4D_EAST_COUPLE_B\",\"positionNote\":\"Điểm B, đang kéo dolly có ULD\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"DOLLY_ULD\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":100,\"z\":145,\"yaw\":0,\"positionTolerance\":3.5,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_EAST_COUPLE_B\",\"positionNote\":\"Tách khỏi dolly 2 m, dolly đỗ lại\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":100,\"z\":145,\"yaw\":0,\"positionTolerance\":3.5,\"yawTolerance\":5}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000028"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_BELT_WAIT\",\"positionNote\":\"Ngoài vạch đỏ phía mũi stand 20, bên phải\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"CARGO_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":303.76,\"z\":310,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000006"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_STAND20_BELT_WAIT\",\"positionNote\":\"Ngoài vạch đỏ phía mũi stand 20, bên phải\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"CARGO_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":303.5,\"z\":310,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_EXIT_BAY\",\"positionNote\":\"Ô chờ khung trắng ngoài vạch đỏ phía đông\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"CARGO_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":321,\"z\":288,\"yaw\":90,\"positionTolerance\":1,\"yawTolerance\":10}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000009"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_EAST_COUPLE\",\"positionNote\":\"Bãi tập phía đông, trước dolly ULD đang đỗ\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":100,\"z\":140,\"yaw\":0,\"positionTolerance\":3.5,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_EAST_COUPLE\",\"positionNote\":\"Tách khỏi dolly 2 m, dolly đỗ lại\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":100,\"z\":140,\"yaw\":0,\"positionTolerance\":3.5,\"yawTolerance\":5}}}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000028"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_BELT_WAIT\",\"positionNote\":\"Ngoài vạch đỏ phía mũi stand 20, bên phải\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"CARGO_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":303.5,\"z\":310,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]");
        }
    }
}
