using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class SessionCommentAuthor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "commented_at",
                table: "training_sessions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "commented_by_id",
                table: "training_sessions",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_training_sessions_commented_by_id",
                table: "training_sessions",
                column: "commented_by_id");

            migrationBuilder.AddForeignKey(
                name: "fk_training_sessions_users_commented_by_id",
                table: "training_sessions",
                column: "commented_by_id",
                principalTable: "users",
                principalColumn: "user_id",
                onDelete: ReferentialAction.SetNull);

            // Nhận xét đã có trước bản này: từ 27/11 chỉ người giao bài cho lớp của học viên mới nhận xét được, nên điền người viết
            // = người giao (bài giao gần nhất trước lúc bắt đầu phiên), lúc viết = lúc kết thúc phiên
            migrationBuilder.Sql("""
                UPDATE training_sessions s
                SET commented_by_id = pick.assigned_by, commented_at = COALESCE(s.ended_at, s.started_at)
                FROM (
                    SELECT s2.session_id,
                           (SELECT ce.assigned_by
                            FROM class_exercises ce
                            JOIN class_members m ON m.class_id = ce.class_id AND m.user_id = e.user_id
                            WHERE ce.version_id = e.version_id
                            ORDER BY (ce.created_at <= s2.started_at) DESC, ce.created_at DESC
                            LIMIT 1) AS assigned_by
                    FROM training_sessions s2
                    JOIN exercise_enrollments e ON e.enrollment_id = s2.enrollment_id
                    WHERE s2.mode = 'Assigned' AND s2.instructor_comment IS NOT NULL AND s2.instructor_comment <> ''
                ) pick
                WHERE s.session_id = pick.session_id AND pick.assigned_by IS NOT NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_training_sessions_users_commented_by_id",
                table: "training_sessions");

            migrationBuilder.DropIndex(
                name: "ix_training_sessions_commented_by_id",
                table: "training_sessions");

            migrationBuilder.DropColumn(
                name: "commented_at",
                table: "training_sessions");

            migrationBuilder.DropColumn(
                name: "commented_by_id",
                table: "training_sessions");
        }
    }
}
