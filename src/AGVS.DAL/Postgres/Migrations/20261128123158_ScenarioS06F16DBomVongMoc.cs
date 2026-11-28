using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioS06F16DBomVongMoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8007-000000001608"), "pump-eye", null, "Chờ người hỗ trợ bơm nâng vòng móc ngang chốt móc trước", true, "M-096 §8.3.2 a – b", new Guid("0199e5a0-0000-7000-8006-000000000161"), (short)8 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001608"));
        }
    }
}
