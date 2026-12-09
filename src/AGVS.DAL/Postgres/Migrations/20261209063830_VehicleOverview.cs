using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class VehicleOverview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "overview",
                table: "vehicles",
                type: "jsonb",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000004"),
                column: "overview",
                value: null);

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000016"),
                column: "overview",
                value: null);

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000101"),
                column: "overview",
                value: null);

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000102"),
                column: "overview",
                value: null);

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000103"),
                column: "overview",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "overview",
                table: "vehicles");
        }
    }
}
