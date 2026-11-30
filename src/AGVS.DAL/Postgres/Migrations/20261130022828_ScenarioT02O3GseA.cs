using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioT02O3GseA : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000002"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"IN_CAB\",\"engineRunning\":false,\"powered\":false,\"parkingBrake\":false,\"gear\":\"D\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000002"),
                column: "state_variants",
                value: "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_WORKSHOP\",\"positionNote\":\"Cabin F4D trong nhà xưởng\",\"player\":\"IN_CAB\",\"engineRunning\":false,\"powered\":false,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":null},\"end\":{\"position\":\"F4D_WORKSHOP\",\"positionNote\":\"Cabin F4D trong nhà xưởng\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":null}}]");
        }
    }
}
