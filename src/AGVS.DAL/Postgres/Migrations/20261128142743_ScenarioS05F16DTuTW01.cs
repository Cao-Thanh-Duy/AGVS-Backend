using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioS05F16DTuTW01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000015"),
                column: "state_variants",
                value: "[{\"branch\":\"ĐI\",\"start\":{\"position\":\"F16D_GSE1_GATE\",\"positionNote\":\"Cổng bãi GSE-1\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":47,\"z\":145,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F16D_STAND20_WAIT75\",\"positionNote\":\"Chỗ chờ trước vạch 7,5 m stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":294,\"z\":316,\"yaw\":180,\"positionTolerance\":4.5,\"yawTolerance\":15}}},{\"branch\":\"VỀ\",\"start\":{\"position\":\"F16D_PB01_VISIBLE\",\"positionNote\":\"Điểm tổ bay nhìn thấy (cuối PB-01)\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":368.03,\"z\":188,\"yaw\":270,\"positionTolerance\":4,\"yawTolerance\":15}},\"end\":{\"position\":\"F16D_GSE1_GATE_IN\",\"positionNote\":\"Cổng bãi GSE-1, làn vào\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":43,\"z\":146,\"yaw\":180,\"positionTolerance\":3,\"yawTolerance\":15}}},{\"branch\":\"Từ TW-01\",\"start\":{\"position\":\"F16D_TW01_VISIBLE\",\"positionNote\":\"Điểm tổ bay nhìn thấy cuối TW-01\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":297,\"z\":32,\"yaw\":90,\"positionTolerance\":4,\"yawTolerance\":15}},\"end\":{\"position\":\"F16D_GSE1_GATE_IN\",\"positionNote\":\"Cổng bãi GSE-1, làn vào\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":43,\"z\":146,\"yaw\":180,\"positionTolerance\":3,\"yawTolerance\":15}}}]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000015"),
                column: "state_variants",
                value: "[{\"branch\":\"ĐI\",\"start\":{\"position\":\"F16D_GSE1_GATE\",\"positionNote\":\"Cổng bãi GSE-1\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":47,\"z\":145,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F16D_STAND20_WAIT75\",\"positionNote\":\"Chỗ chờ trước vạch 7,5 m stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":294,\"z\":316,\"yaw\":180,\"positionTolerance\":4.5,\"yawTolerance\":15}}},{\"branch\":\"VỀ\",\"start\":{\"position\":\"F16D_PB01_VISIBLE\",\"positionNote\":\"Điểm tổ bay nhìn thấy (cuối PB-01)\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":368.03,\"z\":188,\"yaw\":270,\"positionTolerance\":4,\"yawTolerance\":15}},\"end\":{\"position\":\"F16D_GSE1_GATE_IN\",\"positionNote\":\"Cổng bãi GSE-1, làn vào\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":43,\"z\":146,\"yaw\":180,\"positionTolerance\":3,\"yawTolerance\":15}}}]");
        }
    }
}
