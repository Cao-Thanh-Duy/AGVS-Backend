using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class GiaoTrinhGanXe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "vehicle_syllabi",
                columns: table => new
                {
                    vehicle_id = table.Column<Guid>(type: "uuid", nullable: false),
                    syllabus_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_vehicle_syllabi", x => new { x.vehicle_id, x.syllabus_id });
                    table.ForeignKey(
                        name: "fk_vehicle_syllabi_syllabi_syllabus_id",
                        column: x => x.syllabus_id,
                        principalTable: "syllabi",
                        principalColumn: "syllabus_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_vehicle_syllabi_vehicles_vehicle_id",
                        column: x => x.vehicle_id,
                        principalTable: "vehicles",
                        principalColumn: "vehicle_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_vehicle_syllabi_syllabus_id",
                table: "vehicle_syllabi",
                column: "syllabus_id");

            // Gán sẵn theo dữ liệu đang có: xe có kịch bản theo bản giáo trình nào thì dùng bản đó; cần kéo theo M-096 (F16D),
            // dolly theo M-095 (F4D) — bản mới nhất của mã đó
            migrationBuilder.Sql("""
                INSERT INTO vehicle_syllabi (vehicle_id, syllabus_id)
                SELECT DISTINCT vehicle_id, syllabus_id FROM scenarios
                ON CONFLICT DO NOTHING;

                INSERT INTO vehicle_syllabi (vehicle_id, syllabus_id)
                SELECT v.vehicle_id, s.syllabus_id
                FROM vehicles v
                JOIN LATERAL (
                    SELECT syllabus_id FROM syllabi
                    WHERE code = CASE WHEN v.category = 'Towbar' THEN 'VJC-VJAA-M-096' ELSE 'VJC-VJAA-M-095' END
                    ORDER BY lpad(issue, 4, '0') DESC, lpad(revision, 4, '0') DESC
                    LIMIT 1
                ) s ON TRUE
                WHERE v.category IN ('Towbar', 'Dolly')
                ON CONFLICT DO NOTHING;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "vehicle_syllabi");
        }
    }
}
