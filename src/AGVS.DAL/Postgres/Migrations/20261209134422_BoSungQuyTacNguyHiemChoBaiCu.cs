using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <summary>
    /// Duy 09/12: migration 7 loại lỗi Nguy hiểm (<see cref="ScoreRulesLoaiLoiNguyHiem"/>, contract.45) chỉ thêm mục bắt buộc vào
    /// <c>scenarios.rule_options</c>; bài soạn trước đó thiếu quy tắc nên Unity / Web báo "Thiếu quy tắc bắt buộc …" dù đã Sẵn sàng giao.
    /// Bổ sung quy tắc còn thiếu vào mọi giai đoạn của mọi phiên bản (mẫu RuleTemplates, điểm trừ theo kịch bản hoặc mặc định score_rules,
    /// mức Nguy hiểm). Chạy lại không thêm trùng.
    /// </summary>
    public partial class BoSungQuyTacNguyHiemChoBaiCu : Migration
    {
        private const string Source = "contract.45";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // khớp RuleTemplates (BLL): sự kiện, cách phát hiện (SNAKE_CASE_UPPER như ExerciseService lưu), lời nhắc
            migrationBuilder.Sql($$"""
                WITH templates(rule_key, trigger_event, detection_method, feedback) AS (
                    VALUES
                    ('TOW_ANGLE_LIMIT', 'TOW_ANGLE_LIMIT_EXCEEDED', 'THRESHOLD', 'Gãy cần kéo hoặc góc càng mũi vượt giới hạn — bài kết thúc.'),
                    ('CHAIN_JACKKNIFE', 'CHAIN_JACKKNIFE', 'THRESHOLD', 'Đoàn moóc / dolly gập góc, gãy móc — bài kết thúc.'),
                    ('UNDER_AIRCRAFT', 'UNDER_AIRCRAFT', 'ZONE', 'Đi dưới thân, cánh hoặc động cơ tàu bay — bài kết thúc.'),
                    ('HITCH_PIN_MISSING', 'HITCH_PIN_MISSING', 'STEP', 'Cho xe chạy khi chốt chặn móc kéo chưa cài — bài kết thúc.'),
                    ('STOP_POSITION_FAIL', 'STOP_POSITION_FAILED', 'POSITION', 'Đỗ sai chỗ chỉ định quá thời gian cho phép — bài kết thúc.'),
                    ('LEAVE_SEAT_RUNNING', 'LEAVE_SEAT_ENGINE_RUNNING', 'STEP', 'Rời ghế lái khi máy còn nổ — bài kết thúc.'),
                    ('UNSAFE_OPERATION', 'UNSAFE_OPERATION', 'STEP', 'Thao tác nguy hiểm sai quy trình an toàn — bài kết thúc.')
                ),
                missing AS (
                    SELECT st.stage_id, sr.score_rule_id, t.trigger_event, t.detection_method, t.feedback,
                           COALESCE((opt->>'penalty')::numeric::smallint, sr.default_value) AS penalty,
                           ROW_NUMBER() OVER (PARTITION BY st.stage_id ORDER BY t.rule_key) AS n
                    FROM exercise_stages st
                    JOIN scenarios sc ON sc.scenario_id = st.scenario_id
                    CROSS JOIN LATERAL jsonb_array_elements(sc.rule_options) opt
                    JOIN templates t ON t.rule_key = opt->>'ruleKey'
                    JOIN score_rules sr ON sr.rule_key = t.rule_key
                    WHERE opt->>'requirement' = 'REQUIRED'
                      AND NOT EXISTS (SELECT 1 FROM evaluation_rules er WHERE er.stage_id = st.stage_id AND er.score_rule_id = sr.score_rule_id)
                )
                INSERT INTO evaluation_rules (rule_id, stage_id, score_rule_id, rule_order, kind, trigger_event, detection_method,
                                              parameters, severity, penalty, feedback_message, source)
                SELECT gen_random_uuid(), m.stage_id, m.score_rule_id,
                       COALESCE((SELECT MAX(er.rule_order) FROM evaluation_rules er WHERE er.stage_id = m.stage_id), 0) + m.n,
                       'Mistake', m.trigger_event, m.detection_method, '{}'::jsonb, 'Critical', m.penalty, m.feedback, '{{Source}}'
                FROM missing m;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($"DELETE FROM evaluation_rules WHERE source = '{Source}';");
        }
    }
}
