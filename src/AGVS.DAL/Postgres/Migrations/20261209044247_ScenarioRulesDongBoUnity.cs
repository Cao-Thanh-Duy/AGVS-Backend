using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <summary>
    /// Đồng bộ quy tắc theo kịch bản với lỗi Unity ghi (Duy 09/12): thêm TOW_ANGLE (gãy cần kéo) cho S06, S09, S11, S12, S13-F16D và
    /// STEP_MISSING (chốt móc chưa cài) cho S16, S18-F4D, đều tuỳ chọn. Không dùng UpdateData của EF: ghi đè cả cột sẽ mất điểm trừ riêng
    /// Training Manager đã đặt (<c>rule_options[].penalty</c>, BE-PENALTY) — chỉ nối thêm mục còn thiếu.
    /// </summary>
    public partial class ScenarioRulesDongBoUnity : Migration
    {
        private static readonly (string Code, string RuleKey)[] Added =
        [
            ("S06-F16D-TiepCanNoiCan", "TOW_ANGLE"),
            ("S09-F16D-LapThaoCan", "TOW_ANGLE"),
            ("S11-F16D-ChuyenCanMocTruoc", "TOW_ANGLE"),
            ("S12-F16D-CatCanVeBai", "TOW_ANGLE"),
            ("S13-F16D-ThaoCanSauKeoTien", "TOW_ANGLE"),
            ("S16-F4D-TraMoocHangVeBai", "STEP_MISSING"),
            ("S18-F4D-ThaoGpuVeBai", "STEP_MISSING"),
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var (code, key) in Added)
                migrationBuilder.Sql($$"""
                    UPDATE scenarios
                    SET rule_options = rule_options || '[{"ruleKey":"{{key}}","requirement":"OPTIONAL","condition":null}]'::jsonb
                    WHERE code = '{{code}}' AND NOT rule_options @> '[{"ruleKey":"{{key}}"}]'::jsonb;
                    """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var (code, key) in Added)
                migrationBuilder.Sql($$"""
                    UPDATE scenarios
                    SET rule_options = COALESCE((SELECT jsonb_agg(e) FROM jsonb_array_elements(rule_options) e WHERE e->>'ruleKey' <> '{{key}}'), '[]'::jsonb)
                    WHERE code = '{{code}}';
                    """);
        }
    }
}
