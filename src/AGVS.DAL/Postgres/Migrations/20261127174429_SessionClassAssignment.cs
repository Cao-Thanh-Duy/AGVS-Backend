using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class SessionClassAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "class_exercise_id",
                table: "training_sessions",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_training_sessions_class_exercise_id",
                table: "training_sessions",
                column: "class_exercise_id");

            migrationBuilder.AddForeignKey(
                name: "fk_training_sessions_class_exercises_class_exercise_id",
                table: "training_sessions",
                column: "class_exercise_id",
                principalTable: "class_exercises",
                principalColumn: "class_exercise_id",
                onDelete: ReferentialAction.Restrict);

            // Phiên bài giao đã có: gắn bài giao gần nhất trước lúc bắt đầu phiên của lớp có học viên (cách tính lớp trước đây),
            // không có thì bài giao sớm nhất. Học viên ở nhiều lớp giao cùng lúc thì phiên cũ chỉ thuộc một lớp.
            migrationBuilder.Sql("""
                UPDATE training_sessions s
                SET class_exercise_id = pick.class_exercise_id
                FROM (
                    SELECT s2.session_id,
                           (SELECT ce.class_exercise_id
                            FROM class_exercises ce
                            JOIN class_members m ON m.class_id = ce.class_id AND m.user_id = e.user_id
                            WHERE ce.version_id = e.version_id
                            ORDER BY (ce.created_at <= s2.started_at) DESC, ce.created_at DESC
                            LIMIT 1) AS class_exercise_id
                    FROM training_sessions s2
                    JOIN exercise_enrollments e ON e.enrollment_id = s2.enrollment_id
                    WHERE s2.mode = 'Assigned'
                ) pick
                WHERE s.session_id = pick.session_id AND pick.class_exercise_id IS NOT NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_training_sessions_class_exercises_class_exercise_id",
                table: "training_sessions");

            migrationBuilder.DropIndex(
                name: "ix_training_sessions_class_exercise_id",
                table: "training_sessions");

            migrationBuilder.DropColumn(
                name: "class_exercise_id",
                table: "training_sessions");
        }
    }
}
