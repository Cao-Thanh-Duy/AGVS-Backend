using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <summary>
    /// 7 loại lỗi Nguy hiểm riêng (Duy 09/12, contract.45): score_rules 21 – 27 critical 100 / 100 / 100 và mục bắt buộc trong
    /// <c>scenarios.rule_options</c>. Không dùng UpdateData của EF cho rule_options: ghi đè cả cột làm mất điểm trừ riêng theo kịch bản
    /// (BE-PENALTY) — chỉ nối thêm mục còn thiếu.
    /// </summary>
    public partial class ScoreRulesLoaiLoiNguyHiem : Migration
    {
        // Loại lỗi Nguy hiểm riêng bắt buộc theo kịch bản (khớp ReferenceData.ScenarioRules)
        private static readonly (string Code, string[] Keys)[] Added =
        [
            ("S01-F4D-KiemTraXe", [Unsafe]),
            ("S03-F4D-TienLuiLai", [StopFail, Seat]),
            ("S04-F4D-DungDoTatMay", [StopFail, Seat]),
            ("S05-F4D-DollyXeNangULD", [Jack, Under, StopFail]),
            ("S06-F4D-XeHangBangChuyen", [Jack, Under, StopFail, Seat]),
            ("S07-F4D-RoMoocGPU", [Jack, Under, StopFail, Seat, Unsafe]),
            ("S08-F4D-LuiDollyVaoO", [Jack, Seat]),
            ("S09-F4D-NoiThaoRoMooc", [Jack, Pin, Seat]),
            ("S10-F4D-KeoDuongCongVu", [Jack, Under, StopFail, Seat]),
            ("S11-F4D-KhoiDongTaiBai", [Seat]),
            ("S12-F4D-NoiDollyRaTapKet", [Jack, Pin, Seat]),
            ("S13-F4D-RoiXeNangVeDiemCho", [Jack, Under, Seat, Unsafe]),
            ("S14-F4D-TraDollyVeBai", [Jack, Pin, Seat]),
            ("S15-F4D-NoiMoocHangRaBangChuyen", [Jack, Under, Pin, Seat]),
            ("S16-F4D-TraMoocHangVeBai", [Jack, Under, Pin, Seat]),
            ("S17-F4D-NoiGpuRaTauBay", [Jack, Under, Pin, Seat]),
            ("S18-F4D-ThaoGpuVeBai", [Jack, Under, Pin, Seat]),
            ("S01-F16D-KiemTraXeVaCan", [Unsafe]),
            ("S02-F16D-KhoiDong", [Seat, Unsafe]),
            ("S03-F16D-TienLuiCheDoLai", [StopFail, Seat]),
            ("S04-F16D-DungDoTatMay", [StopFail, Seat, Unsafe]),
            ("S05-F16D-ChayKemCan", [TowLimit, StopFail, Unsafe]),
            ("S06-F16D-TiepCanNoiCan", [TowLimit, Unsafe]),
            ("S07-F16D-PushbackA320", [TowLimit, StopFail, Unsafe]),
            ("S08-F16D-KeoTienA320", [TowLimit, StopFail, Unsafe]),
            ("S09-F16D-LapThaoCan", [TowLimit, Unsafe]),
            ("S10-F16D-LapCanTaiBai", [TowLimit, Unsafe]),
            ("S11-F16D-ChuyenCanMocTruoc", [TowLimit, Unsafe]),
            ("S12-F16D-CatCanVeBai", [TowLimit, Unsafe]),
            ("S13-F16D-ThaoCanSauKeoTien", [TowLimit, Unsafe]),
        ];

        private const string TowLimit = "TOW_ANGLE_LIMIT", Jack = "CHAIN_JACKKNIFE", Under = "UNDER_AIRCRAFT", Pin = "HITCH_PIN_MISSING",
            StopFail = "STOP_POSITION_FAIL", Seat = "LEAVE_SEAT_RUNNING", Unsafe = "UNSAFE_OPERATION";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "score_rules",
                columns: new[] { "score_rule_id", "critical", "default_value", "max_value", "min_value", "rule_key", "updated_at" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8004-000000000021"), true, (short)100, (short)100, (short)100, "TOW_ANGLE_LIMIT", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000022"), true, (short)100, (short)100, (short)100, "CHAIN_JACKKNIFE", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000023"), true, (short)100, (short)100, (short)100, "UNDER_AIRCRAFT", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000024"), true, (short)100, (short)100, (short)100, "HITCH_PIN_MISSING", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000025"), true, (short)100, (short)100, (short)100, "STOP_POSITION_FAIL", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000026"), true, (short)100, (short)100, (short)100, "LEAVE_SEAT_RUNNING", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000027"), true, (short)100, (short)100, (short)100, "UNSAFE_OPERATION", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            foreach (var (code, keys) in Added)
                foreach (var key in keys)
                    migrationBuilder.Sql($$"""
                        UPDATE scenarios
                        SET rule_options = rule_options || '[{"ruleKey":"{{key}}","requirement":"REQUIRED","condition":null}]'::jsonb
                        WHERE code = '{{code}}' AND NOT rule_options @> '[{"ruleKey":"{{key}}"}]'::jsonb;
                        """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var (code, keys) in Added)
                foreach (var key in keys)
                    migrationBuilder.Sql($$"""
                        UPDATE scenarios
                        SET rule_options = COALESCE((SELECT jsonb_agg(e) FROM jsonb_array_elements(rule_options) e WHERE e->>'ruleKey' <> '{{key}}'), '[]'::jsonb)
                        WHERE code = '{{code}}';
                        """);

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000021"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000022"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000023"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000024"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000025"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000026"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000027"));
        }
    }
}
