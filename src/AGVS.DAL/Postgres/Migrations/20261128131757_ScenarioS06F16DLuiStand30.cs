using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioS06F16DLuiStand30 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000016"),
                column: "state_variants",
                value: "[{\"branch\":\"TIẾN vào (để đẩy lùi)\",\"start\":{\"position\":\"F16D_STAND20_WAIT75\",\"positionNote\":\"Trước vạch 7,5 m stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_FRONT_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":294,\"z\":316,\"yaw\":180,\"positionTolerance\":4.5,\"yawTolerance\":15}},\"end\":{\"position\":\"F16D_STAND20_NOSE\",\"positionNote\":\"Đã nối càng mũi A320 stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"AIRCRAFT_FRONT_HITCH\",\"chocked\":false,\"towbarWheelsUp\":true,\"spot\":{\"reference\":\"AIRCRAFT\",\"x\":294,\"z\":300,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}},{\"branch\":\"LÙI vào (để kéo tiến)\",\"start\":{\"position\":\"F16D_STAND30_WAIT22\",\"positionNote\":\"Trước mũi A320 stand 30 (stand xa)\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":222,\"z\":80.06,\"yaw\":180,\"positionTolerance\":1,\"yawTolerance\":10}},\"end\":{\"position\":\"F16D_STAND30_NOSE\",\"positionNote\":\"Đã nối càng mũi A320 stand 30 (móc sau)\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"AIRCRAFT_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":true,\"spot\":{\"reference\":\"AIRCRAFT\",\"x\":222,\"z\":100,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000016"),
                column: "state_variants",
                value: "[{\"branch\":\"TIẾN vào (để đẩy lùi)\",\"start\":{\"position\":\"F16D_STAND20_WAIT75\",\"positionNote\":\"Trước vạch 7,5 m stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_FRONT_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":294,\"z\":316,\"yaw\":180,\"positionTolerance\":4.5,\"yawTolerance\":15}},\"end\":{\"position\":\"F16D_STAND20_NOSE\",\"positionNote\":\"Đã nối càng mũi A320 stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"AIRCRAFT_FRONT_HITCH\",\"chocked\":false,\"towbarWheelsUp\":true,\"spot\":{\"reference\":\"AIRCRAFT\",\"x\":294,\"z\":300,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}},{\"branch\":\"LÙI vào (để kéo tiến)\",\"start\":{\"position\":\"F16D_STAND20_WAIT75\",\"positionNote\":\"Trước vạch 7,5 m stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"TOWBAR_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":294,\"z\":316,\"yaw\":180,\"positionTolerance\":4.5,\"yawTolerance\":15}},\"end\":{\"position\":\"F16D_STAND20_NOSE\",\"positionNote\":\"Đã nối càng mũi A320 stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"AIRCRAFT_REAR_HITCH\",\"chocked\":false,\"towbarWheelsUp\":true,\"spot\":{\"reference\":\"AIRCRAFT\",\"x\":294,\"z\":300,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]");
        }
    }
}
