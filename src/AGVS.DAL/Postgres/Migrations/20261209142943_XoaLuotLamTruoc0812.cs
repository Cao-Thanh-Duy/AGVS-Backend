using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <summary>
    /// Duy 09/12: lượt làm trước 08/12 chấm theo luật cũ (chưa có "lỗi Nguy hiểm thì cả bài 0 điểm" — BE-SCORE #219, điểm trừ cũ)
    /// nên phiếu kết quả lệch với code hiện tại (vd. 92 điểm mà có lỗi Nguy hiểm). Xoá mọi phiên tập bắt đầu trước 08/12 (giờ Việt Nam)
    /// của mọi chế độ; telemetry, giai đoạn, bước, vi phạm xoá theo FK cascade. Rồi tính lại enrollment từ các lượt còn lại (như
    /// SessionService.Aggregate): số lượt, điểm cao nhất, lượt cuối, trạng thái đạt, ngày đạt, nộp muộn. Không khôi phục được (Down rỗng).
    /// </summary>
    public partial class XoaLuotLamTruoc0812 : Migration
    {
        private const string Cutoff = "2026-12-08T00:00:00+07:00";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($"DELETE FROM training_sessions WHERE started_at < '{Cutoff}'::timestamptz;");

            // enrollment theo lượt còn lại; lượt đang làm (InProgress) không tính
            migrationBuilder.Sql("""
                WITH agg AS (
                    SELECT e.enrollment_id,
                           COUNT(s.session_id) FILTER (WHERE s.outcome <> 'InProgress') AS attempts,
                           MAX(s.score) FILTER (WHERE s.outcome <> 'InProgress') AS best,
                           MAX(s.ended_at) FILTER (WHERE s.outcome <> 'InProgress') AS last_at,
                           BOOL_OR(s.outcome = 'Completed') AS completed,
                           MIN(s.ended_at) FILTER (WHERE s.outcome = 'Passed') AS passed_at,
                           (ARRAY_AGG(s.late ORDER BY s.ended_at) FILTER (WHERE s.outcome = 'Passed'))[1] AS passed_late,
                           (ARRAY_AGG(s.late ORDER BY s.ended_at DESC) FILTER (WHERE s.outcome <> 'InProgress'))[1] AS last_late
                    FROM exercise_enrollments e
                    LEFT JOIN training_sessions s ON s.enrollment_id = e.enrollment_id
                    GROUP BY e.enrollment_id
                )
                UPDATE exercise_enrollments e
                SET attempt_count = agg.attempts,
                    best_score = agg.best,
                    last_attempt_at = agg.last_at,
                    passed_at = CASE WHEN e.enrollment_type = 'Learn' THEN NULL ELSE agg.passed_at END,
                    status = CASE
                        WHEN e.enrollment_type = 'Learn' THEN CASE WHEN COALESCE(agg.completed, FALSE) THEN 'Completed' ELSE 'NotStarted' END
                        WHEN agg.passed_at IS NOT NULL THEN 'Passed'
                        WHEN agg.attempts > 0 THEN 'NotPassed'
                        ELSE 'NotStarted' END,
                    late = COALESCE(CASE WHEN agg.passed_at IS NOT NULL THEN agg.passed_late ELSE agg.last_late END, FALSE)
                FROM agg
                WHERE agg.enrollment_id = e.enrollment_id;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // phiên đã xoá không khôi phục được
        }
    }
}
