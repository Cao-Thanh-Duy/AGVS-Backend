using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class StandCodesFromUnityScenes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "maps",
                keyColumn: "map_id",
                keyValue: new Guid("0199e5a0-0000-7000-8002-000000000001"),
                columns: new[] { "stands", "start_points" },
                values: new object[] { "[{\"code\":\"STAND-20\",\"aircraft\":\"A320\"},{\"code\":\"STAND-30\",\"aircraft\":\"A320\"}]", "[{\"code\":\"PARKING-AREA\",\"name\":\"Bãi đỗ xe mặt đất\"},\n {\"code\":\"RED-LINE\",\"name\":\"Ngoài vạch đỏ khu phục vụ\"},\n {\"code\":\"WAITING-POINT\",\"name\":\"Điểm chờ cách tàu bay 7,5 m\"},\n {\"code\":\"STAND-20-NOSE\",\"name\":\"Trước càng mũi A320 vị trí 20\"},\n {\"code\":\"STAND-30-NOSE\",\"name\":\"Trước càng mũi A320 vị trí 30 (kéo tiến)\"}]" });

            migrationBuilder.UpdateData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000161"),
                column: "parameters",
                value: "{\"routeCode\":\"TOWBAR-APPROACH\",\"startPointCode\":\"WAITING-POINT\",\"targetCode\":\"STAND-20-NOSE\",\"maxSpeedKmh\":5}");

            migrationBuilder.UpdateData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000171"),
                column: "parameters",
                value: "{\"routeCode\":\"PB-01\",\"startPointCode\":\"STAND-20-NOSE\",\"targetCode\":\"PB-01\",\"toleranceM\":1,\"maxSpeedKmh\":5}");

            migrationBuilder.UpdateData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000181"),
                column: "parameters",
                value: "{\"routeCode\":\"TOW-FWD-01\",\"startPointCode\":\"STAND-30-NOSE\",\"targetCode\":\"TOW-FWD-01\",\"toleranceM\":1,\"maxSpeedKmh\":5}");

            migrationBuilder.UpdateData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000191"),
                column: "parameters",
                value: "{\"routeCode\":\"PB-01\",\"startPointCode\":\"STAND-20-NOSE\"}");

            // bài đã tạo (10 bài luyện tập seed, bài soạn trên Web) còn mã cũ: cảnh Unity đặt A320 ở stand 20, kéo tiến ở stand 30
            migrationBuilder.Sql("""
                UPDATE exercise_stages es
                SET start_point_code = CASE WHEN s.code LIKE 'S08-F16D%' THEN 'STAND-30-NOSE' ELSE 'STAND-20-NOSE' END
                FROM scenarios s
                WHERE s.scenario_id = es.scenario_id AND es.start_point_code = 'STAND-12-NOSE';
                UPDATE exercise_stages es
                SET end_point_code = CASE WHEN s.code LIKE 'S08-F16D%' THEN 'STAND-30-NOSE' ELSE 'STAND-20-NOSE' END
                FROM scenarios s
                WHERE s.scenario_id = es.scenario_id AND es.end_point_code = 'STAND-12-NOSE';
                UPDATE exercise_stages SET end_point_code = 'STAND-20' WHERE end_point_code = 'STAND-12';
                UPDATE exercise_stages
                SET completion_conditions = replace(completion_conditions::text, 'STAND-12', 'STAND-20')::jsonb
                WHERE completion_conditions::text LIKE '%STAND-12%';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "maps",
                keyColumn: "map_id",
                keyValue: new Guid("0199e5a0-0000-7000-8002-000000000001"),
                columns: new[] { "stands", "start_points" },
                values: new object[] { "[{\"code\":\"STAND-12\",\"aircraft\":\"A320\"}]", "[{\"code\":\"PARKING-AREA\",\"name\":\"Bãi đỗ xe mặt đất\"},\n {\"code\":\"RED-LINE\",\"name\":\"Ngoài vạch đỏ khu phục vụ\"},\n {\"code\":\"WAITING-POINT\",\"name\":\"Điểm chờ cách tàu bay 7,5 m\"},\n {\"code\":\"STAND-12-NOSE\",\"name\":\"Trước càng mũi A320 vị trí 12\"}]" });

            migrationBuilder.UpdateData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000161"),
                column: "parameters",
                value: "{\"routeCode\":\"TOWBAR-APPROACH\",\"startPointCode\":\"WAITING-POINT\",\"targetCode\":\"STAND-12-NOSE\",\"maxSpeedKmh\":5}");

            migrationBuilder.UpdateData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000171"),
                column: "parameters",
                value: "{\"routeCode\":\"PB-01\",\"startPointCode\":\"STAND-12-NOSE\",\"targetCode\":\"PB-01\",\"toleranceM\":1,\"maxSpeedKmh\":5}");

            migrationBuilder.UpdateData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000181"),
                column: "parameters",
                value: "{\"routeCode\":\"TOW-FWD-01\",\"startPointCode\":\"STAND-12-NOSE\",\"targetCode\":\"TOW-FWD-01\",\"toleranceM\":1,\"maxSpeedKmh\":5}");

            migrationBuilder.UpdateData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000191"),
                column: "parameters",
                value: "{\"routeCode\":\"PB-01\",\"startPointCode\":\"STAND-12-NOSE\"}");
        }
    }
}
