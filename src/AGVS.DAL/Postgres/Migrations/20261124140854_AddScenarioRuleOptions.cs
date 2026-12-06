using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AddScenarioRuleOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "rule_options",
                table: "scenarios",
                type: "jsonb",
                nullable: false,
                defaultValue: "[]"); // jsonb không nhận chuỗi rỗng

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000001"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"DEFECT_NOT_REPORTED\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000002"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000003"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000004"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000005"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"SIGNAL_IGNORED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000006"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"SIGNAL_IGNORED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000007"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"SIGNAL_IGNORED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000008"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000009"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000010"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000011"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"DEFECT_NOT_REPORTED\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"OPTIONAL\",\"condition\":null}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000012"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000013"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000014"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000015"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"TOW_ANGLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"SIGNAL_IGNORED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000016"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000017"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"TOW_ANGLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000018"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"TOW_ANGLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000019"),
                column: "rule_options",
                value: "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"}]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "rule_options",
                table: "scenarios");
        }
    }
}
