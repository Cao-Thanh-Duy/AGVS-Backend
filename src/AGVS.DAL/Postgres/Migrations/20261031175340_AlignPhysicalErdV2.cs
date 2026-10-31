using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class AlignPhysicalErdV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_classes_users_instructor_id",
                table: "classes");

            migrationBuilder.DropPrimaryKey(
                name: "pk_releases",
                table: "releases");

            migrationBuilder.RenameTable(
                name: "releases",
                newName: "client_releases");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "vehicles",
                newName: "vehicle_id");

            migrationBuilder.RenameColumn(
                name: "role",
                table: "users",
                newName: "role_id");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "users",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "scenarios",
                newName: "scenario_id");

            migrationBuilder.RenameColumn(
                name: "code",
                table: "classes",
                newName: "class_code");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "classes",
                newName: "class_id");

            migrationBuilder.RenameIndex(
                name: "ix_classes_code",
                table: "classes",
                newName: "ix_classes_class_code");

            migrationBuilder.RenameColumn(
                name: "released_at",
                table: "client_releases",
                newName: "published_at");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "client_releases",
                newName: "release_id");

            migrationBuilder.RenameIndex(
                name: "ix_releases_app_version",
                table: "client_releases",
                newName: "ix_client_releases_app_version");

            migrationBuilder.RenameIndex(
                name: "ix_releases_app_released_at",
                table: "client_releases",
                newName: "ix_client_releases_app_published_at");

            migrationBuilder.AlterColumn<string>(
                name: "username",
                table: "users",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "full_name",
                table: "users",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(128)",
                oldMaxLength: 128);

            migrationBuilder.Sql("ALTER TABLE users ALTER COLUMN role_id TYPE character varying(36)");

            migrationBuilder.Sql("UPDATE users SET role_id = CASE role_id WHEN 'Admin' THEN '0197a000-0000-7000-8000-000000000001' WHEN 'TrainingManager' THEN '0197a000-0000-7000-8000-000000000002' WHEN 'Instructor' THEN '0197a000-0000-7000-8000-000000000003' WHEN 'Trainee' THEN '0197a000-0000-7000-8000-000000000004' END");

            migrationBuilder.AlterColumn<Guid>(
                name: "role_id",
                table: "users",
                type: "uuid",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "users",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "Active");

            migrationBuilder.Sql("UPDATE users SET status = CASE WHEN is_active THEN 'Active' ELSE 'Inactive' END");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "users");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "classes",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<Guid>(
                name: "instructor_id",
                table: "classes",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "class_code",
                table: "classes",
                type: "character(6)",
                fixedLength: true,
                maxLength: 6,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "classes",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "joining_open",
                table: "classes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "classes",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "Active");

            migrationBuilder.AddColumn<string>(
                name: "signature",
                table: "client_releases",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "client_releases",
                type: "character varying(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "Published");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "withdrawn_at",
                table: "client_releases",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "pk_client_releases",
                table: "client_releases",
                column: "release_id");

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    role_id = table.Column<Guid>(type: "uuid", maxLength: 32, nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_roles", x => x.role_id);
                });

            migrationBuilder.InsertData(
                        table: "roles",
                        columns: new[] { "role_id", "code", "name" },
                        values: new object[,]
                        {
                    { new Guid("0197a000-0000-7000-8000-000000000001"), "ADMIN", "Administrator" },
                    { new Guid("0197a000-0000-7000-8000-000000000002"), "TRAINING_MANAGER", "Training Manager" },
                    { new Guid("0197a000-0000-7000-8000-000000000003"), "INSTRUCTOR", "Instructor" },
                    { new Guid("0197a000-0000-7000-8000-000000000004"), "TRAINEE", "Trainee" }
                        });

            migrationBuilder.CreateIndex(
                name: "ix_users_role_id",
                table: "users",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_roles_code",
                table: "roles",
                column: "code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_classes_users_instructor_id",
                table: "classes",
                column: "instructor_id",
                principalTable: "users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_users_roles_role_id",
                table: "users",
                column: "role_id",
                principalTable: "roles",
                principalColumn: "role_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_classes_users_instructor_id",
                table: "classes");

            migrationBuilder.DropForeignKey(
                name: "fk_users_roles_role_id",
                table: "users");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropIndex(
                name: "ix_users_role_id",
                table: "users");

            migrationBuilder.DropPrimaryKey(
                name: "pk_client_releases",
                table: "client_releases");

            migrationBuilder.DropColumn(
                name: "status",
                table: "users");

            migrationBuilder.DropColumn(
                name: "description",
                table: "classes");

            migrationBuilder.DropColumn(
                name: "joining_open",
                table: "classes");

            migrationBuilder.DropColumn(
                name: "status",
                table: "classes");

            migrationBuilder.DropColumn(
                name: "signature",
                table: "client_releases");

            migrationBuilder.DropColumn(
                name: "status",
                table: "client_releases");

            migrationBuilder.DropColumn(
                name: "withdrawn_at",
                table: "client_releases");

            migrationBuilder.RenameTable(
                name: "client_releases",
                newName: "releases");

            migrationBuilder.RenameColumn(
                name: "vehicle_id",
                table: "vehicles",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "role_id",
                table: "users",
                newName: "role");

            migrationBuilder.RenameColumn(
                name: "user_id",
                table: "users",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "scenario_id",
                table: "scenarios",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "class_code",
                table: "classes",
                newName: "code");

            migrationBuilder.RenameColumn(
                name: "class_id",
                table: "classes",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "ix_classes_class_code",
                table: "classes",
                newName: "ix_classes_code");

            migrationBuilder.RenameColumn(
                name: "published_at",
                table: "releases",
                newName: "released_at");

            migrationBuilder.RenameColumn(
                name: "release_id",
                table: "releases",
                newName: "id");

            migrationBuilder.RenameIndex(
                name: "ix_client_releases_app_version",
                table: "releases",
                newName: "ix_releases_app_version");

            migrationBuilder.RenameIndex(
                name: "ix_client_releases_app_published_at",
                table: "releases",
                newName: "ix_releases_app_released_at");

            migrationBuilder.AlterColumn<string>(
                name: "username",
                table: "users",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32);

            migrationBuilder.AlterColumn<string>(
                name: "full_name",
                table: "users",
                type: "character varying(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "users",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldMaxLength: 32);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "users",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "classes",
                type: "character varying(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<Guid>(
                name: "instructor_id",
                table: "classes",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "code",
                table: "classes",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character(6)",
                oldFixedLength: true,
                oldMaxLength: 6);

            migrationBuilder.AddPrimaryKey(
                name: "pk_releases",
                table: "releases",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_classes_users_instructor_id",
                table: "classes",
                column: "instructor_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
