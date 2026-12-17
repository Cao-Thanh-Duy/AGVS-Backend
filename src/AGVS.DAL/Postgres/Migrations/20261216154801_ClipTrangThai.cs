using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ClipTrangThai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "parts",
                table: "vehicle_models",
                type: "jsonb",
                nullable: false,
                defaultValueSql: "'[]'::jsonb");

            migrationBuilder.AddColumn<string>(
                name: "rig",
                table: "vehicle_components",
                type: "jsonb",
                nullable: true);

            migrationBuilder.InsertData(
                table: "action_types",
                columns: new[] { "action_type_id", "code", "display_order", "min_client_version", "name", "param_schema", "requires_nodes" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8055-000000000009"), "STATE", (short)9, "1.0.32", "Đổi trạng thái bộ phận", "[{\"key\":\"component\",\"label\":\"Bộ phận\",\"type\":\"COMPONENT\",\"required\":true},\n {\"key\":\"target\",\"label\":\"Trạng thái\",\"type\":\"NUMBER\",\"min\":0,\"max\":100,\"unit\":\"%\",\"required\":true,\"defaultValue\":\"100\"}]", false });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "action_types",
                keyColumn: "action_type_id",
                keyValue: new Guid("0199e5a0-0000-7000-8055-000000000009"));

            migrationBuilder.DropColumn(
                name: "parts",
                table: "vehicle_models");

            migrationBuilder.DropColumn(
                name: "rig",
                table: "vehicle_components");
        }
    }
}
