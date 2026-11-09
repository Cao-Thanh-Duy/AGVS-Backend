using System;
using System.Collections.Generic;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AlignPhysicalErdV7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_exercises_scenarios_scenario_id",
                table: "exercises");

            migrationBuilder.DropForeignKey(
                name: "fk_exercises_users_created_by_id",
                table: "exercises");

            migrationBuilder.DropIndex(
                name: "ix_exercises_created_by_id",
                table: "exercises");

            // Bảng exercises cũ (bài 1 kịch bản) chưa có API ghi; scenarios chỉ có 4 dòng mẫu → làm sạch trước khi đổi cấu trúc
            migrationBuilder.Sql("DELETE FROM exercises;");
            migrationBuilder.Sql("DELETE FROM scenarios;");

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000101"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000102"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000201"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000901"));

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "updated_at",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "created_at",
                table: "scenarios");

            migrationBuilder.DropColumn(
                name: "is_challenge",
                table: "scenarios");

            migrationBuilder.DropColumn(
                name: "created_by_id",
                table: "exercises");

            migrationBuilder.DropColumn(
                name: "time_of_day",
                table: "exercises");

            migrationBuilder.DropColumn(
                name: "title",
                table: "exercises");

            migrationBuilder.RenameColumn(
                name: "kind",
                table: "vehicles",
                newName: "category");

            migrationBuilder.RenameColumn(
                name: "description",
                table: "vehicles",
                newName: "guidelines");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "exercises",
                newName: "exercise_id");

            migrationBuilder.RenameColumn(
                name: "weather",
                table: "exercises",
                newName: "code");

            migrationBuilder.RenameColumn(
                name: "scenario_id",
                table: "exercises",
                newName: "owner_id");

            migrationBuilder.RenameIndex(
                name: "ix_exercises_scenario_id",
                table: "exercises",
                newName: "ix_exercises_owner_id");

            migrationBuilder.RenameColumn(
                name: "notes",
                table: "client_releases",
                newName: "release_notes");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "vehicles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64);

            migrationBuilder.AddColumn<string>(
                name: "manufacturer",
                table: "vehicles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "model_asset_key",
                table: "vehicles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "specifications",
                table: "vehicles",
                type: "jsonb",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "vehicles",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "Active");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "scenarios",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "scenarios",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "scenarios",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "code",
                table: "scenarios",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(48)",
                oldMaxLength: 48);

            migrationBuilder.AddColumn<string>(
                name: "apron_traffic",
                table: "scenarios",
                type: "jsonb",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "completion_tolerances",
                table: "scenarios",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "exercise_group",
                table: "scenarios",
                type: "character varying(24)",
                maxLength: 24,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "fault_options",
                table: "scenarios",
                type: "jsonb",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "manual_pages",
                table: "scenarios",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "manual_section",
                table: "scenarios",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "map_id",
                table: "scenarios",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "scenarios",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "syllabus_id",
                table: "scenarios",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "exercises",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)),
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "current_version_id",
                table: "exercises",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_predefined",
                table: "exercises",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "exercises",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "purpose",
                table: "exercises",
                type: "character varying(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "exercises",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "file_name",
                table: "client_releases",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(160)",
                oldMaxLength: 160);

            migrationBuilder.AlterColumn<string>(
                name: "download_url",
                table: "client_releases",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(512)",
                oldMaxLength: 512);

            migrationBuilder.AlterColumn<string>(
                name: "app",
                table: "client_releases",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);

            migrationBuilder.Sql("ALTER TABLE client_releases ALTER COLUMN release_notes TYPE text USING array_to_string(release_notes, E'\n');");

            migrationBuilder.AddColumn<Guid>(
                name: "published_by",
                table: "client_releases",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql(@"UPDATE client_releases SET published_by = (
                SELECT u.user_id FROM users u JOIN roles r ON r.role_id = u.role_id
                WHERE r.code = 'ADMIN' ORDER BY u.created_at LIMIT 1);");
            migrationBuilder.Sql("DELETE FROM client_releases WHERE published_by IS NULL;");
            migrationBuilder.Sql("ALTER TABLE client_releases ALTER COLUMN published_by SET NOT NULL;");

            migrationBuilder.CreateTable(
                name: "audit_logs",
                columns: table => new
                {
                    audit_log_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    action = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    target_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    target_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    detail = table.Column<string>(type: "jsonb", nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_audit_logs", x => x.audit_log_id);
                    table.ForeignKey(
                        name: "fk_audit_logs_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "class_members",
                columns: table => new
                {
                    class_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    added_by = table.Column<Guid>(type: "uuid", nullable: false),
                    joined_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_class_members", x => new { x.class_id, x.user_id });
                    table.ForeignKey(
                        name: "fk_class_members_classes_class_id",
                        column: x => x.class_id,
                        principalTable: "classes",
                        principalColumn: "class_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_class_members_users_added_by_id",
                        column: x => x.added_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_class_members_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "exercise_versions",
                columns: table => new
                {
                    version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    exercise_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<short>(type: "smallint", nullable: false),
                    reviewed_by = table.Column<Guid>(type: "uuid", nullable: true),
                    retired_by = table.Column<Guid>(type: "uuid", nullable: true),
                    learning_objective = table.Column<string>(type: "text", nullable: false),
                    reference_procedure = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    time_of_day = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    time_limit_min = table.Column<short>(type: "smallint", nullable: false),
                    speed_limit_kmh = table.Column<decimal>(type: "numeric(4,1)", precision: 4, scale: 1, nullable: false),
                    pass_threshold = table.Column<short>(type: "smallint", nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    submitted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    reviewed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    return_reason = table.Column<string>(type: "text", nullable: true),
                    retired_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_exercise_versions", x => x.version_id);
                    table.ForeignKey(
                        name: "fk_exercise_versions_exercises_exercise_id",
                        column: x => x.exercise_id,
                        principalTable: "exercises",
                        principalColumn: "exercise_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_exercise_versions_users_retired_by_id",
                        column: x => x.retired_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_exercise_versions_users_reviewed_by_id",
                        column: x => x.reviewed_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "maps",
                columns: table => new
                {
                    map_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    routes = table.Column<string>(type: "jsonb", nullable: false),
                    stands = table.Column<string>(type: "jsonb", nullable: false),
                    start_points = table.Column<string>(type: "jsonb", nullable: false),
                    speed_zones = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_maps", x => x.map_id);
                });

            migrationBuilder.CreateTable(
                name: "scenario_objectives",
                columns: table => new
                {
                    objective_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scenario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    objective_order = table.Column<short>(type: "smallint", nullable: false),
                    objective_type = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    parameters = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_scenario_objectives", x => x.objective_id);
                    table.ForeignKey(
                        name: "fk_scenario_objectives_scenarios_scenario_id",
                        column: x => x.scenario_id,
                        principalTable: "scenarios",
                        principalColumn: "scenario_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "score_rules",
                columns: table => new
                {
                    score_rule_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rule_key = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    default_value = table.Column<short>(type: "smallint", nullable: false),
                    min_value = table.Column<short>(type: "smallint", nullable: false),
                    max_value = table.Column<short>(type: "smallint", nullable: false),
                    critical = table.Column<bool>(type: "boolean", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_score_rules", x => x.score_rule_id);
                    table.CheckConstraint("ck_score_rules_range", "min_value <= default_value AND default_value <= max_value");
                });

            migrationBuilder.CreateTable(
                name: "syllabi",
                columns: table => new
                {
                    syllabus_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    issue = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    revision = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_syllabi", x => x.syllabus_id);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_components",
                columns: table => new
                {
                    component_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    zone = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    function = table.Column<string>(type: "text", nullable: false),
                    operation = table.Column<string>(type: "text", nullable: true),
                    inspection = table.Column<string>(type: "text", nullable: true),
                    safety_note = table.Column<string>(type: "text", nullable: true),
                    highlight_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    display_order = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_components", x => x.component_id);
                    table.ForeignKey(
                        name: "fk_vehicle_components_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalTable: "vehicles",
                        principalColumn: "vehicle_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "weather_presets",
                columns: table => new
                {
                    preset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    weather = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    intensity = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    visibility_m = table.Column<int>(type: "integer", nullable: false),
                    surface_friction = table.Column<decimal>(type: "numeric(3,2)", precision: 3, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_weather_presets", x => x.preset_id);
                    table.CheckConstraint("ck_weather_presets_friction", "surface_friction BETWEEN 0.30 AND 1.00");
                    table.CheckConstraint("ck_weather_presets_visibility", "visibility_m BETWEEN 50 AND 10000");
                });

            migrationBuilder.CreateTable(
                name: "class_exercises",
                columns: table => new
                {
                    class_exercise_id = table.Column<Guid>(type: "uuid", nullable: false),
                    class_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assigned_by = table.Column<Guid>(type: "uuid", nullable: false),
                    due_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_class_exercises", x => x.class_exercise_id);
                    table.ForeignKey(
                        name: "fk_class_exercises_classes_class_id",
                        column: x => x.class_id,
                        principalTable: "classes",
                        principalColumn: "class_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_class_exercises_exercise_versions_version_id",
                        column: x => x.version_id,
                        principalTable: "exercise_versions",
                        principalColumn: "version_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_class_exercises_users_assigned_by_id",
                        column: x => x.assigned_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "exercise_enrollments",
                columns: table => new
                {
                    enrollment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    enrollment_type = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    status = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    best_score = table.Column<short>(type: "smallint", nullable: true),
                    passed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    late = table.Column<bool>(type: "boolean", nullable: false),
                    last_attempt_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_exercise_enrollments", x => x.enrollment_id);
                    table.ForeignKey(
                        name: "fk_exercise_enrollments_exercise_versions_version_id",
                        column: x => x.version_id,
                        principalTable: "exercise_versions",
                        principalColumn: "version_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_exercise_enrollments_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "scenario_steps",
                columns: table => new
                {
                    step_id = table.Column<Guid>(type: "uuid", nullable: false),
                    objective_id = table.Column<Guid>(type: "uuid", nullable: false),
                    step_order = table.Column<short>(type: "smallint", nullable: false),
                    instruction = table.Column<string>(type: "text", nullable: false),
                    manual_reference = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    highlight_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    mandatory = table.Column<bool>(type: "boolean", nullable: false),
                    check_key = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_scenario_steps", x => x.step_id);
                    table.ForeignKey(
                        name: "fk_scenario_steps_scenario_objectives_objective_id",
                        column: x => x.objective_id,
                        principalTable: "scenario_objectives",
                        principalColumn: "objective_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "exercise_stages",
                columns: table => new
                {
                    stage_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_id = table.Column<Guid>(type: "uuid", nullable: false),
                    stage_number = table.Column<short>(type: "smallint", nullable: false),
                    scenario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    start_weather_preset_id = table.Column<Guid>(type: "uuid", nullable: false),
                    change_weather_preset_id = table.Column<Guid>(type: "uuid", nullable: true),
                    start_point_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    start_condition = table.Column<string>(type: "jsonb", nullable: true),
                    route_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    end_point_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    required_step_orders = table.Column<short[]>(type: "smallint[]", nullable: false),
                    fault_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    fault_trigger = table.Column<string>(type: "jsonb", nullable: true),
                    weather_change_trigger = table.Column<string>(type: "jsonb", nullable: true),
                    completion_conditions = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_exercise_stages", x => x.stage_id);
                    table.ForeignKey(
                        name: "fk_exercise_stages_exercise_versions_version_id",
                        column: x => x.version_id,
                        principalTable: "exercise_versions",
                        principalColumn: "version_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_exercise_stages_scenarios_scenario_id",
                        column: x => x.scenario_id,
                        principalTable: "scenarios",
                        principalColumn: "scenario_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_exercise_stages_weather_presets_change_weather_preset_id",
                        column: x => x.change_weather_preset_id,
                        principalTable: "weather_presets",
                        principalColumn: "preset_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_exercise_stages_weather_presets_start_weather_preset_id",
                        column: x => x.start_weather_preset_id,
                        principalTable: "weather_presets",
                        principalColumn: "preset_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "training_sessions",
                columns: table => new
                {
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    enrollment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    weather_preset_id = table.Column<Guid>(type: "uuid", nullable: true),
                    mode = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ended_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    last_heartbeat_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    time_of_day = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    outcome = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    end_reason = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    score = table.Column<short>(type: "smallint", nullable: true),
                    reaction_time_sec = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                    late = table.Column<bool>(type: "boolean", nullable: false),
                    instructor_comment = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    client_version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    started_offline = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_training_sessions", x => x.session_id);
                    table.ForeignKey(
                        name: "fk_training_sessions_exercise_enrollments_enrollment_id",
                        column: x => x.enrollment_id,
                        principalTable: "exercise_enrollments",
                        principalColumn: "enrollment_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_training_sessions_weather_presets_weather_preset_id",
                        column: x => x.weather_preset_id,
                        principalTable: "weather_presets",
                        principalColumn: "preset_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "evaluation_rules",
                columns: table => new
                {
                    rule_id = table.Column<Guid>(type: "uuid", nullable: false),
                    stage_id = table.Column<Guid>(type: "uuid", nullable: false),
                    score_rule_id = table.Column<Guid>(type: "uuid", nullable: true),
                    rule_order = table.Column<short>(type: "smallint", nullable: false),
                    kind = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    trigger_event = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    detection_method = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    parameters = table.Column<string>(type: "jsonb", nullable: false),
                    severity = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    penalty = table.Column<short>(type: "smallint", nullable: false),
                    feedback_message = table.Column<string>(type: "text", nullable: false),
                    source = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_evaluation_rules", x => x.rule_id);
                    table.CheckConstraint("ck_evaluation_rules_mistake_score_rule", "kind <> 'Mistake' OR score_rule_id IS NOT NULL");
                    table.ForeignKey(
                        name: "fk_evaluation_rules_exercise_stages_stage_id",
                        column: x => x.stage_id,
                        principalTable: "exercise_stages",
                        principalColumn: "stage_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_evaluation_rules_score_rules_score_rule_id",
                        column: x => x.score_rule_id,
                        principalTable: "score_rules",
                        principalColumn: "score_rule_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "session_stages",
                columns: table => new
                {
                    session_stage_id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    stage_number = table.Column<short>(type: "smallint", nullable: false),
                    scenario_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fault_injected = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    fault_triggered_at_sec = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: true),
                    weather_preset_id = table.Column<Guid>(type: "uuid", nullable: true),
                    weather_changed_at_sec = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: true),
                    score = table.Column<short>(type: "smallint", nullable: true),
                    outcome = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_session_stages", x => x.session_stage_id);
                    table.ForeignKey(
                        name: "fk_session_stages_scenarios_scenario_id",
                        column: x => x.scenario_id,
                        principalTable: "scenarios",
                        principalColumn: "scenario_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_session_stages_training_sessions_session_id",
                        column: x => x.session_id,
                        principalTable: "training_sessions",
                        principalColumn: "session_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_session_stages_weather_presets_weather_preset_id",
                        column: x => x.weather_preset_id,
                        principalTable: "weather_presets",
                        principalColumn: "preset_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "session_telemetry",
                columns: table => new
                {
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sequence = table.Column<int>(type: "integer", nullable: false),
                    samples = table.Column<string>(type: "jsonb", nullable: false),
                    sample_count = table.Column<short>(type: "smallint", nullable: false),
                    received_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_session_telemetry", x => new { x.session_id, x.sequence });
                    table.ForeignKey(
                        name: "fk_session_telemetry_training_sessions_session_id",
                        column: x => x.session_id,
                        principalTable: "training_sessions",
                        principalColumn: "session_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "session_step_progress",
                columns: table => new
                {
                    progress_id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_stage_id = table.Column<Guid>(type: "uuid", nullable: false),
                    step_id = table.Column<Guid>(type: "uuid", nullable: false),
                    state = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    performed_at_sec = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_session_step_progress", x => x.progress_id);
                    table.ForeignKey(
                        name: "fk_session_step_progress_scenario_steps_step_id",
                        column: x => x.step_id,
                        principalTable: "scenario_steps",
                        principalColumn: "step_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_session_step_progress_session_stages_session_stage_id",
                        column: x => x.session_stage_id,
                        principalTable: "session_stages",
                        principalColumn: "session_stage_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "violation_events",
                columns: table => new
                {
                    violation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_stage_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rule_id = table.Column<Guid>(type: "uuid", nullable: true),
                    at_sec = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: false),
                    x = table.Column<decimal>(type: "numeric(9,2)", precision: 9, scale: 2, nullable: true),
                    z = table.Column<decimal>(type: "numeric(9,2)", precision: 9, scale: 2, nullable: true),
                    mistake_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    severity = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    penalty = table.Column<short>(type: "smallint", nullable: false),
                    detail = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_violation_events", x => x.violation_id);
                    table.ForeignKey(
                        name: "fk_violation_events_evaluation_rules_rule_id",
                        column: x => x.rule_id,
                        principalTable: "evaluation_rules",
                        principalColumn: "rule_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_violation_events_session_stages_session_stage_id",
                        column: x => x.session_stage_id,
                        principalTable: "session_stages",
                        principalColumn: "session_stage_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000004"),
                columns: new[] { "guidelines", "manufacturer", "model_asset_key", "specifications", "status" },
                values: new object[] { "Xe đầu kéo dolly hành lý, hàng hoá, rơ-moóc GPU. Giáo trình M-095.", "BLISS-FOX", "F4D", "[]", "Active" });

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000016"),
                columns: new[] { "guidelines", "manufacturer", "model_asset_key", "specifications", "status" },
                values: new object[] { "Xe kéo đẩy tàu bay dùng towbar (A320, A321). Giáo trình M-096.", "BLISS-FOX", "F16D", "[]", "Active" });

            migrationBuilder.CreateIndex(
                name: "ix_scenarios_map_id",
                table: "scenarios",
                column: "map_id");

            migrationBuilder.CreateIndex(
                name: "ix_scenarios_syllabus_id",
                table: "scenarios",
                column: "syllabus_id");

            migrationBuilder.CreateIndex(
                name: "ix_exercises_code",
                table: "exercises",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_exercises_current_version_id",
                table: "exercises",
                column: "current_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_client_releases_published_by_id",
                table: "client_releases",
                column: "published_by");

            migrationBuilder.CreateIndex(
                name: "ix_audit_logs_occurred_at_user_id_action",
                table: "audit_logs",
                columns: new[] { "occurred_at", "user_id", "action" });

            migrationBuilder.CreateIndex(
                name: "ix_audit_logs_user_id",
                table: "audit_logs",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_class_exercises_assigned_by_id",
                table: "class_exercises",
                column: "assigned_by");

            migrationBuilder.CreateIndex(
                name: "ix_class_exercises_class_id_version_id",
                table: "class_exercises",
                columns: new[] { "class_id", "version_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_class_exercises_version_id",
                table: "class_exercises",
                column: "version_id");

            migrationBuilder.CreateIndex(
                name: "ix_class_members_added_by_id",
                table: "class_members",
                column: "added_by");

            migrationBuilder.CreateIndex(
                name: "ix_class_members_user_id",
                table: "class_members",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_evaluation_rules_score_rule_id",
                table: "evaluation_rules",
                column: "score_rule_id");

            migrationBuilder.CreateIndex(
                name: "ix_evaluation_rules_stage_id",
                table: "evaluation_rules",
                column: "stage_id");

            migrationBuilder.CreateIndex(
                name: "ix_exercise_enrollments_user_id_version_id_enrollment_type",
                table: "exercise_enrollments",
                columns: new[] { "user_id", "version_id", "enrollment_type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_exercise_enrollments_version_id",
                table: "exercise_enrollments",
                column: "version_id");

            migrationBuilder.CreateIndex(
                name: "ix_exercise_stages_change_weather_preset_id",
                table: "exercise_stages",
                column: "change_weather_preset_id");

            migrationBuilder.CreateIndex(
                name: "ix_exercise_stages_scenario_id",
                table: "exercise_stages",
                column: "scenario_id");

            migrationBuilder.CreateIndex(
                name: "ix_exercise_stages_start_weather_preset_id",
                table: "exercise_stages",
                column: "start_weather_preset_id");

            migrationBuilder.CreateIndex(
                name: "ix_exercise_stages_version_id_stage_number",
                table: "exercise_stages",
                columns: new[] { "version_id", "stage_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_exercise_versions_exercise_id_version_number",
                table: "exercise_versions",
                columns: new[] { "exercise_id", "version_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_exercise_versions_retired_by_id",
                table: "exercise_versions",
                column: "retired_by");

            migrationBuilder.CreateIndex(
                name: "ix_exercise_versions_reviewed_by_id",
                table: "exercise_versions",
                column: "reviewed_by");

            migrationBuilder.CreateIndex(
                name: "ix_exercise_versions_status",
                table: "exercise_versions",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_maps_code",
                table: "maps",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_scenario_objectives_scenario_id_objective_order",
                table: "scenario_objectives",
                columns: new[] { "scenario_id", "objective_order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_scenario_steps_objective_id",
                table: "scenario_steps",
                column: "objective_id");

            migrationBuilder.CreateIndex(
                name: "ix_score_rules_rule_key",
                table: "score_rules",
                column: "rule_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_session_stages_scenario_id",
                table: "session_stages",
                column: "scenario_id");

            migrationBuilder.CreateIndex(
                name: "ix_session_stages_session_id_stage_number",
                table: "session_stages",
                columns: new[] { "session_id", "stage_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_session_stages_weather_preset_id",
                table: "session_stages",
                column: "weather_preset_id");

            migrationBuilder.CreateIndex(
                name: "ix_session_step_progress_session_stage_id_step_id",
                table: "session_step_progress",
                columns: new[] { "session_stage_id", "step_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_session_step_progress_step_id",
                table: "session_step_progress",
                column: "step_id");

            migrationBuilder.CreateIndex(
                name: "ix_syllabi_code",
                table: "syllabi",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_training_sessions_enrollment_id_started_at",
                table: "training_sessions",
                columns: new[] { "enrollment_id", "started_at" });

            migrationBuilder.CreateIndex(
                name: "ix_training_sessions_in_progress",
                table: "training_sessions",
                column: "outcome",
                filter: "outcome = 'InProgress'");

            migrationBuilder.CreateIndex(
                name: "ix_training_sessions_started_at",
                table: "training_sessions",
                column: "started_at");

            migrationBuilder.CreateIndex(
                name: "ix_training_sessions_weather_preset_id",
                table: "training_sessions",
                column: "weather_preset_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_components_vehicle_id_highlight_key",
                table: "vehicle_components",
                columns: new[] { "vehicle_id", "highlight_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_violation_events_rule_id",
                table: "violation_events",
                column: "rule_id");

            migrationBuilder.CreateIndex(
                name: "ix_violation_events_session_stage_id",
                table: "violation_events",
                column: "session_stage_id");

            migrationBuilder.CreateIndex(
                name: "ix_weather_presets_name",
                table: "weather_presets",
                column: "name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_client_releases_users_published_by_id",
                table: "client_releases",
                column: "published_by",
                principalTable: "users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_exercises_exercise_versions_current_version_id",
                table: "exercises",
                column: "current_version_id",
                principalTable: "exercise_versions",
                principalColumn: "version_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_exercises_users_owner_id",
                table: "exercises",
                column: "owner_id",
                principalTable: "users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_scenarios_maps_map_id",
                table: "scenarios",
                column: "map_id",
                principalTable: "maps",
                principalColumn: "map_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_scenarios_syllabi_syllabus_id",
                table: "scenarios",
                column: "syllabus_id",
                principalTable: "syllabi",
                principalColumn: "syllabus_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_client_releases_users_published_by_id",
                table: "client_releases");

            migrationBuilder.DropForeignKey(
                name: "fk_exercises_exercise_versions_current_version_id",
                table: "exercises");

            migrationBuilder.DropForeignKey(
                name: "fk_exercises_users_owner_id",
                table: "exercises");

            migrationBuilder.DropForeignKey(
                name: "fk_scenarios_maps_map_id",
                table: "scenarios");

            migrationBuilder.DropForeignKey(
                name: "fk_scenarios_syllabi_syllabus_id",
                table: "scenarios");

            migrationBuilder.DropTable(
                name: "audit_logs");

            migrationBuilder.DropTable(
                name: "class_exercises");

            migrationBuilder.DropTable(
                name: "class_members");

            migrationBuilder.DropTable(
                name: "maps");

            migrationBuilder.DropTable(
                name: "session_step_progress");

            migrationBuilder.DropTable(
                name: "session_telemetry");

            migrationBuilder.DropTable(
                name: "syllabi");

            migrationBuilder.DropTable(
                name: "vehicle_components");

            migrationBuilder.DropTable(
                name: "violation_events");

            migrationBuilder.DropTable(
                name: "scenario_steps");

            migrationBuilder.DropTable(
                name: "evaluation_rules");

            migrationBuilder.DropTable(
                name: "session_stages");

            migrationBuilder.DropTable(
                name: "scenario_objectives");

            migrationBuilder.DropTable(
                name: "exercise_stages");

            migrationBuilder.DropTable(
                name: "score_rules");

            migrationBuilder.DropTable(
                name: "training_sessions");

            migrationBuilder.DropTable(
                name: "exercise_enrollments");

            migrationBuilder.DropTable(
                name: "weather_presets");

            migrationBuilder.DropTable(
                name: "exercise_versions");

            migrationBuilder.DropIndex(
                name: "ix_scenarios_map_id",
                table: "scenarios");

            migrationBuilder.DropIndex(
                name: "ix_scenarios_syllabus_id",
                table: "scenarios");

            migrationBuilder.DropIndex(
                name: "ix_exercises_code",
                table: "exercises");

            migrationBuilder.DropIndex(
                name: "ix_exercises_current_version_id",
                table: "exercises");

            migrationBuilder.DropIndex(
                name: "ix_client_releases_published_by_id",
                table: "client_releases");

            migrationBuilder.DropColumn(
                name: "manufacturer",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "model_asset_key",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "specifications",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "status",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "apron_traffic",
                table: "scenarios");

            migrationBuilder.DropColumn(
                name: "completion_tolerances",
                table: "scenarios");

            migrationBuilder.DropColumn(
                name: "exercise_group",
                table: "scenarios");

            migrationBuilder.DropColumn(
                name: "fault_options",
                table: "scenarios");

            migrationBuilder.DropColumn(
                name: "manual_pages",
                table: "scenarios");

            migrationBuilder.DropColumn(
                name: "manual_section",
                table: "scenarios");

            migrationBuilder.DropColumn(
                name: "map_id",
                table: "scenarios");

            migrationBuilder.DropColumn(
                name: "status",
                table: "scenarios");

            migrationBuilder.DropColumn(
                name: "syllabus_id",
                table: "scenarios");

            migrationBuilder.DropColumn(
                name: "current_version_id",
                table: "exercises");

            migrationBuilder.DropColumn(
                name: "is_predefined",
                table: "exercises");

            migrationBuilder.DropColumn(
                name: "name",
                table: "exercises");

            migrationBuilder.DropColumn(
                name: "purpose",
                table: "exercises");

            migrationBuilder.DropColumn(
                name: "status",
                table: "exercises");

            migrationBuilder.DropColumn(
                name: "published_by",
                table: "client_releases");

            migrationBuilder.RenameColumn(
                name: "guidelines",
                table: "vehicles",
                newName: "description");

            migrationBuilder.RenameColumn(
                name: "category",
                table: "vehicles",
                newName: "kind");

            migrationBuilder.RenameColumn(
                name: "exercise_id",
                table: "exercises",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "owner_id",
                table: "exercises",
                newName: "scenario_id");

            migrationBuilder.RenameColumn(
                name: "code",
                table: "exercises",
                newName: "weather");

            migrationBuilder.RenameIndex(
                name: "ix_exercises_owner_id",
                table: "exercises",
                newName: "ix_exercises_scenario_id");

            migrationBuilder.RenameColumn(
                name: "release_notes",
                table: "client_releases",
                newName: "notes");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "vehicles",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "vehicles",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at",
                table: "vehicles",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "scenarios",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "scenarios",
                type: "character varying(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "scenarios",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "code",
                table: "scenarios",
                type: "character varying(48)",
                maxLength: 48,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at",
                table: "scenarios",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<bool>(
                name: "is_challenge",
                table: "scenarios",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "updated_at",
                table: "exercises",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<Guid>(
                name: "created_by_id",
                table: "exercises",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "time_of_day",
                table: "exercises",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "title",
                table: "exercises",
                type: "character varying(160)",
                maxLength: 160,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "file_name",
                table: "client_releases",
                type: "character varying(160)",
                maxLength: 160,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "download_url",
                table: "client_releases",
                type: "character varying(512)",
                maxLength: 512,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "app",
                table: "client_releases",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16);

            migrationBuilder.AlterColumn<List<string>>(
                name: "notes",
                table: "client_releases",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.InsertData(
                table: "scenarios",
                columns: new[] { "scenario_id", "code", "created_at", "description", "is_challenge", "name", "updated_at", "vehicle_id" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8000-000000000101"), "F16D-PUSHBACK-A320-STAND12", new DateTimeOffset(new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Nối towbar, xác nhận với tổ lái, đẩy lùi ra đường lăn A, tháo towbar.", false, "Đẩy lùi A320 khỏi vị trí 12", null, new Guid("0199e5a0-0000-7000-8000-000000000016") },
                    { new Guid("0199e5a0-0000-7000-8000-000000000102"), "F16D-TOWBAR-CONNECT", new DateTimeOffset(new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tiếp cận càng mũi, nối towbar đúng vị trí, kiểm tra chốt, tháo theo thứ tự.", false, "Nối và tháo towbar", null, new Guid("0199e5a0-0000-7000-8000-000000000016") },
                    { new Guid("0199e5a0-0000-7000-8000-000000000201"), "F4D-DOLLY-TRAIN-T1", new DateTimeOffset(new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Kéo 3 dolly hành lý, giữ tốc độ theo khu vực, dừng đúng vị trí.", false, "Kéo đoàn dolly ra nhà ga T1", null, new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8000-000000000901"), "F16D-CHALLENGE-NIGHT-RAIN", new DateTimeOffset(new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Không có gợi ý trên màn hình, mặt đường trơn.", true, "Thử thách: đẩy lùi đêm mưa", null, new Guid("0199e5a0-0000-7000-8000-000000000016") }
                });

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000004"),
                columns: new[] { "created_at", "description", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Xe đầu kéo dolly hành lý, hàng hoá.", null });

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000016"),
                columns: new[] { "created_at", "description", "updated_at" },
                values: new object[] { new DateTimeOffset(new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Xe kéo đẩy tàu bay dùng towbar (A320, A321).", null });

            migrationBuilder.CreateIndex(
                name: "ix_exercises_created_by_id",
                table: "exercises",
                column: "created_by_id");

            migrationBuilder.AddForeignKey(
                name: "fk_exercises_scenarios_scenario_id",
                table: "exercises",
                column: "scenario_id",
                principalTable: "scenarios",
                principalColumn: "scenario_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_exercises_users_created_by_id",
                table: "exercises",
                column: "created_by_id",
                principalTable: "users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
