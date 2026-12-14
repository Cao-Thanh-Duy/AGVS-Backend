using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class VehicleAuthoring : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "code",
                table: "vehicles",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(16)",
                oldMaxLength: 16);

            migrationBuilder.AddColumn<Guid>(
                name: "current_model_id",
                table: "vehicles",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "model_source",
                table: "vehicles",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "type_id",
                table: "vehicles",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "nodes",
                table: "vehicle_components",
                type: "jsonb",
                nullable: false,
                defaultValueSql: "'[]'::jsonb");

            migrationBuilder.AddColumn<Guid>(
                name: "parent_id",
                table: "vehicle_components",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "action_types",
                columns: table => new
                {
                    action_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    requires_nodes = table.Column<bool>(type: "boolean", nullable: false),
                    param_schema = table.Column<string>(type: "jsonb", nullable: false),
                    min_client_version = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    display_order = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_action_types", x => x.action_type_id);
                });

            migrationBuilder.CreateTable(
                name: "component_actions",
                columns: table => new
                {
                    action_id = table.Column<Guid>(type: "uuid", nullable: false),
                    component_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    source = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    data_note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    display_order = table.Column<short>(type: "smallint", nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_component_actions", x => x.action_id);
                    table.ForeignKey(
                        name: "fk_component_actions_vehicle_components_component_id",
                        column: x => x.component_id,
                        principalTable: "vehicle_components",
                        principalColumn: "component_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_models",
                columns: table => new
                {
                    model_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    file_path = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    size_bytes = table.Column<long>(type: "bigint", nullable: false),
                    triangle_count = table.Column<int>(type: "integer", nullable: false),
                    nodes = table.Column<string>(type: "jsonb", nullable: false),
                    clips = table.Column<string>(type: "jsonb", nullable: false),
                    bounds = table.Column<string>(type: "jsonb", nullable: false),
                    warnings = table.Column<string>(type: "jsonb", nullable: false),
                    thumbnail_path = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    thumbnail_sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    uploaded_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_models", x => x.model_id);
                    table.ForeignKey(
                        name: "fk_vehicle_models_users_uploaded_by_id",
                        column: x => x.uploaded_by_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_vehicle_models_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalTable: "vehicles",
                        principalColumn: "vehicle_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "vehicle_types",
                columns: table => new
                {
                    vehicle_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    type_group = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    display_order = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_types", x => x.vehicle_type_id);
                });

            migrationBuilder.CreateTable(
                name: "action_steps",
                columns: table => new
                {
                    action_step_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action_id = table.Column<Guid>(type: "uuid", nullable: false),
                    step_order = table.Column<short>(type: "smallint", nullable: false),
                    caption = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    source = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    camera = table.Column<string>(type: "jsonb", nullable: true),
                    hold_sec = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    min_duration_sec = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_action_steps", x => x.action_step_id);
                    table.ForeignKey(
                        name: "fk_action_steps_component_actions_action_id",
                        column: x => x.action_id,
                        principalTable: "component_actions",
                        principalColumn: "action_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "step_motions",
                columns: table => new
                {
                    motion_id = table.Column<Guid>(type: "uuid", nullable: false),
                    step_id = table.Column<Guid>(type: "uuid", nullable: false),
                    motion_order = table.Column<short>(type: "smallint", nullable: false),
                    action_type_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nodes = table.Column<string>(type: "jsonb", nullable: false),
                    @params = table.Column<string>(name: "params", type: "jsonb", nullable: false),
                    delay_sec = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    duration_sec = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: false),
                    role = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_step_motions", x => x.motion_id);
                    table.ForeignKey(
                        name: "fk_step_motions_action_steps_step_id",
                        column: x => x.step_id,
                        principalTable: "action_steps",
                        principalColumn: "action_step_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_step_motions_action_types_action_type_id",
                        column: x => x.action_type_id,
                        principalTable: "action_types",
                        principalColumn: "action_type_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "action_types",
                columns: new[] { "action_type_id", "code", "display_order", "min_client_version", "name", "param_schema", "requires_nodes" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8055-000000000001"), "ROTATE", (short)1, null, "Xoay", "[{\"key\":\"axis\",\"label\":\"Trục xoay\",\"type\":\"VECTOR3\",\"required\":true},\n {\"key\":\"pivot\",\"label\":\"Tâm xoay (để trống = tâm của mảnh)\",\"type\":\"VECTOR3\"},\n {\"key\":\"fromDeg\",\"label\":\"Từ góc\",\"type\":\"NUMBER\",\"min\":-3600,\"max\":3600,\"unit\":\"độ\",\"defaultValue\":\"0\"},\n {\"key\":\"toDeg\",\"label\":\"Tới góc\",\"type\":\"NUMBER\",\"required\":true,\"min\":-3600,\"max\":3600,\"unit\":\"độ\"},\n {\"key\":\"ease\",\"label\":\"Nhịp chuyển động\",\"type\":\"CHOICE\",\"options\":[{\"value\":\"SMOOTH\",\"label\":\"Êm đầu và cuối\"},{\"value\":\"LINEAR\",\"label\":\"Đều\"}],\"defaultValue\":\"SMOOTH\"},\n {\"key\":\"arrow\",\"label\":\"Hiện mũi tên chỉ hướng\",\"type\":\"BOOLEAN\",\"defaultValue\":\"true\"}]", true },
                    { new Guid("0199e5a0-0000-7000-8055-000000000002"), "TRANSLATE", (short)2, null, "Trượt", "[{\"key\":\"axis\",\"label\":\"Hướng trượt\",\"type\":\"VECTOR3\",\"required\":true},\n {\"key\":\"fromM\",\"label\":\"Từ vị trí\",\"type\":\"NUMBER\",\"min\":-50,\"max\":50,\"unit\":\"m\",\"defaultValue\":\"0\"},\n {\"key\":\"toM\",\"label\":\"Tới vị trí\",\"type\":\"NUMBER\",\"required\":true,\"min\":-50,\"max\":50,\"unit\":\"m\"},\n {\"key\":\"ease\",\"label\":\"Nhịp chuyển động\",\"type\":\"CHOICE\",\"options\":[{\"value\":\"SMOOTH\",\"label\":\"Êm đầu và cuối\"},{\"value\":\"LINEAR\",\"label\":\"Đều\"}],\"defaultValue\":\"SMOOTH\"},\n {\"key\":\"arrow\",\"label\":\"Hiện mũi tên chỉ hướng\",\"type\":\"BOOLEAN\",\"defaultValue\":\"true\"}]", true },
                    { new Guid("0199e5a0-0000-7000-8055-000000000003"), "SPIN", (short)3, null, "Quay liên tục", "[{\"key\":\"axis\",\"label\":\"Trục quay\",\"type\":\"VECTOR3\",\"required\":true},\n {\"key\":\"pivot\",\"label\":\"Tâm quay (để trống = tâm của mảnh)\",\"type\":\"VECTOR3\"},\n {\"key\":\"degPerSec\",\"label\":\"Tốc độ quay\",\"type\":\"NUMBER\",\"required\":true,\"min\":-3600,\"max\":3600,\"unit\":\"độ/giây\"},\n {\"key\":\"arrow\",\"label\":\"Hiện mũi tên chỉ hướng\",\"type\":\"BOOLEAN\",\"defaultValue\":\"true\"}]", true },
                    { new Guid("0199e5a0-0000-7000-8055-000000000004"), "LIGHT", (short)4, null, "Đèn", "[{\"key\":\"mode\",\"label\":\"Trạng thái\",\"type\":\"CHOICE\",\"required\":true,\"options\":[{\"value\":\"ON\",\"label\":\"Bật\"},{\"value\":\"OFF\",\"label\":\"Tắt\"},{\"value\":\"BLINK\",\"label\":\"Nháy\"},{\"value\":\"STROBE\",\"label\":\"Chớp\"}]},\n {\"key\":\"color\",\"label\":\"Màu (để trống = màu của mảnh)\",\"type\":\"COLOR\"},\n {\"key\":\"blinkHz\",\"label\":\"Số lần nháy mỗi giây\",\"type\":\"NUMBER\",\"min\":0.2,\"max\":10,\"unit\":\"lần/giây\",\"defaultValue\":\"1.5\"}]", true },
                    { new Guid("0199e5a0-0000-7000-8055-000000000005"), "SHAKE", (short)5, null, "Rung", "[{\"key\":\"amplitudeM\",\"label\":\"Biên độ\",\"type\":\"NUMBER\",\"required\":true,\"min\":0.0001,\"max\":0.2,\"unit\":\"m\"},\n {\"key\":\"frequencyHz\",\"label\":\"Tần số\",\"type\":\"NUMBER\",\"min\":0.5,\"max\":30,\"unit\":\"Hz\",\"defaultValue\":\"12\"}]", false },
                    { new Guid("0199e5a0-0000-7000-8055-000000000006"), "HIGHLIGHT", (short)6, null, "Tô sáng", "[]", true },
                    { new Guid("0199e5a0-0000-7000-8055-000000000007"), "LABEL", (short)7, null, "Nhãn chữ", "[{\"key\":\"text\",\"label\":\"Nội dung nhãn\",\"type\":\"TEXT\",\"required\":true,\"max\":60},\n {\"key\":\"offset\",\"label\":\"Dời khỏi mảnh (m)\",\"type\":\"VECTOR3\"}]", true },
                    { new Guid("0199e5a0-0000-7000-8055-000000000008"), "CLIP", (short)8, null, "Animation có sẵn trong model", "[{\"key\":\"clip\",\"label\":\"Animation\",\"type\":\"CLIP\",\"required\":true},\n {\"key\":\"speed\",\"label\":\"Tốc độ\",\"type\":\"NUMBER\",\"min\":0.1,\"max\":5,\"unit\":\"lần\",\"defaultValue\":\"1\"},\n {\"key\":\"reverse\",\"label\":\"Chạy ngược\",\"type\":\"BOOLEAN\",\"defaultValue\":\"false\"}]", false }
                });

            migrationBuilder.InsertData(
                table: "vehicle_types",
                columns: new[] { "vehicle_type_id", "code", "display_order", "type_group", "name" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8054-000000000001"), "TOWBAR_TUG", (short)1, "Vehicle", "Xe kéo đẩy tàu bay" },
                    { new Guid("0199e5a0-0000-7000-8054-000000000002"), "BAGGAGE_TRACTOR", (short)2, "Vehicle", "Xe đầu kéo" },
                    { new Guid("0199e5a0-0000-7000-8054-000000000003"), "TOWBAR", (short)3, "Equipment", "Cần kéo đẩy" },
                    { new Guid("0199e5a0-0000-7000-8054-000000000004"), "DOLLY", (short)4, "Equipment", "Dolly" },
                    { new Guid("0199e5a0-0000-7000-8054-000000000005"), "CART", (short)5, "Equipment", "Moóc hàng" },
                    { new Guid("0199e5a0-0000-7000-8054-000000000006"), "SERVICE_VEHICLE", (short)6, "Vehicle", "Xe phục vụ mặt đất" }
                });

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000004"),
                columns: new[] { "current_model_id", "model_source", "type_id" },
                values: new object[] { null, "BuiltIn", new Guid("0199e5a0-0000-7000-8054-000000000002") });

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000016"),
                columns: new[] { "current_model_id", "model_source", "type_id" },
                values: new object[] { null, "BuiltIn", new Guid("0199e5a0-0000-7000-8054-000000000001") });

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000101"),
                columns: new[] { "current_model_id", "model_source", "type_id" },
                values: new object[] { null, "BuiltIn", new Guid("0199e5a0-0000-7000-8054-000000000003") });

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000102"),
                columns: new[] { "current_model_id", "model_source", "type_id" },
                values: new object[] { null, "BuiltIn", new Guid("0199e5a0-0000-7000-8054-000000000003") });

            migrationBuilder.UpdateData(
                table: "vehicles",
                keyColumn: "vehicle_id",
                keyValue: new Guid("0199e5a0-0000-7000-8000-000000000103"),
                columns: new[] { "current_model_id", "model_source", "type_id" },
                values: new object[] { null, "BuiltIn", new Guid("0199e5a0-0000-7000-8054-000000000004") });

            migrationBuilder.CreateIndex(
                name: "ix_vehicles_current_model_id",
                table: "vehicles",
                column: "current_model_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicles_type_id",
                table: "vehicles",
                column: "type_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_components_parent_id",
                table: "vehicle_components",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_action_steps_action_id_step_order",
                table: "action_steps",
                columns: new[] { "action_id", "step_order" });

            migrationBuilder.CreateIndex(
                name: "ix_action_types_code",
                table: "action_types",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_component_actions_component_id",
                table: "component_actions",
                column: "component_id");

            migrationBuilder.CreateIndex(
                name: "ix_step_motions_action_type_id",
                table: "step_motions",
                column: "action_type_id");

            migrationBuilder.CreateIndex(
                name: "ix_step_motions_step_id",
                table: "step_motions",
                column: "step_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_models_uploaded_by_id",
                table: "vehicle_models",
                column: "uploaded_by_id");

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_models_vehicle_id_version",
                table: "vehicle_models",
                columns: new[] { "vehicle_id", "version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_types_code",
                table: "vehicle_types",
                column: "code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_vehicle_components_vehicle_components_parent_id",
                table: "vehicle_components",
                column: "parent_id",
                principalTable: "vehicle_components",
                principalColumn: "component_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_vehicles_vehicle_models_current_model_id",
                table: "vehicles",
                column: "current_model_id",
                principalTable: "vehicle_models",
                principalColumn: "model_id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_vehicles_vehicle_types_type_id",
                table: "vehicles",
                column: "type_id",
                principalTable: "vehicle_types",
                principalColumn: "vehicle_type_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Bản cũ không đọc được loại Custom và không có chỗ cho model GLB: lùi về thì bỏ phương tiện tự thêm
            migrationBuilder.Sql("DELETE FROM vehicles WHERE model_source = 'Uploaded';");

            migrationBuilder.DropForeignKey(
                name: "fk_vehicle_components_vehicle_components_parent_id",
                table: "vehicle_components");

            migrationBuilder.DropForeignKey(
                name: "fk_vehicles_vehicle_models_current_model_id",
                table: "vehicles");

            migrationBuilder.DropForeignKey(
                name: "fk_vehicles_vehicle_types_type_id",
                table: "vehicles");

            migrationBuilder.DropTable(
                name: "step_motions");

            migrationBuilder.DropTable(
                name: "vehicle_models");

            migrationBuilder.DropTable(
                name: "vehicle_types");

            migrationBuilder.DropTable(
                name: "action_steps");

            migrationBuilder.DropTable(
                name: "action_types");

            migrationBuilder.DropTable(
                name: "component_actions");

            migrationBuilder.DropIndex(
                name: "ix_vehicles_current_model_id",
                table: "vehicles");

            migrationBuilder.DropIndex(
                name: "ix_vehicles_type_id",
                table: "vehicles");

            migrationBuilder.DropIndex(
                name: "ix_vehicle_components_parent_id",
                table: "vehicle_components");

            migrationBuilder.DropColumn(
                name: "current_model_id",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "model_source",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "type_id",
                table: "vehicles");

            migrationBuilder.DropColumn(
                name: "nodes",
                table: "vehicle_components");

            migrationBuilder.DropColumn(
                name: "parent_id",
                table: "vehicle_components");

            migrationBuilder.AlterColumn<string>(
                name: "code",
                table: "vehicles",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);
        }
    }
}
