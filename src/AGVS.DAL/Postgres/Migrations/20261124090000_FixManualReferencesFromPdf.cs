using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <summary>
    /// Sửa tham chiếu giáo trình theo bản PDF đang dùng: M-095 Ban hành 02 / Sửa đổi 01 (20/05/2025);
    /// M-096 03/00 có đẩy lùi ở §8.5 (§8.4 là ngắt kết nối); nguồn vùng tốc độ trỏ đúng mục có con số.
    /// </summary>
    public partial class FixManualReferencesFromPdf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "syllabi",
                keyColumn: "syllabus_id",
                keyValue: new Guid("0199e5a0-0000-7000-8001-000000000095"),
                column: "revision",
                value: "01");

            migrationBuilder.UpdateData(
                table: "syllabi",
                keyColumn: "syllabus_id",
                keyValue: new Guid("0199e5a0-0000-7000-8001-000000000095"),
                column: "issue_date",
                value: new DateOnly(2025, 5, 20));

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000017"),
                column: "manual_section",
                value: "8.5");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000803"),
                column: "manual_reference",
                value: "M-095 §3.3");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000904"),
                column: "manual_reference",
                value: "M-095 Phụ lục 3 §3.5");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000910"),
                column: "manual_reference",
                value: "M-095 Phụ lục 3 §3.5");

            // chỉ đổi nguồn của vùng còn giữ nguồn cũ: Training Manager có thể đã sửa giới hạn / nguồn ở W-06
            migrationBuilder.Sql("""
                UPDATE maps m
                SET speed_zones = (
                    SELECT jsonb_agg(CASE
                        WHEN z->>'vehicle' = 'F4D' AND z->>'zone' = 'SERVICE_ROAD' AND z->>'source' = 'M-095 §5.1 b)'
                            THEN jsonb_set(z, '{source}', to_jsonb('M-095 §5.2.2 b) (tr. 5-10)'::text))
                        WHEN z->>'vehicle' = 'F4D' AND z->>'zone' = 'NEAR_AIRCRAFT' AND z->>'source' = 'M-095 §5.2.2'
                            THEN jsonb_set(z, '{source}', to_jsonb('M-095 §5.2.2 b) (tr. 5-8)'::text))
                        WHEN z->>'vehicle' = 'F16D' AND z->>'zone' = 'UNLADEN' AND z->>'source' = 'M-096 §2.5.4'
                            THEN jsonb_set(z, '{source}', to_jsonb('M-096 §8.1.2 b)'::text))
                        WHEN z->>'vehicle' = 'F16D' AND z->>'zone' = 'TOWBAR_APPROACH' AND z->>'source' = 'M-096 §8.2.2'
                            THEN jsonb_set(z, '{source}', to_jsonb('M-096 §8.3.2'::text))
                        WHEN z->>'vehicle' = 'F16D' AND z->>'zone' = 'PUSHBACK' AND z->>'source' = 'M-096 §8.4'
                            THEN jsonb_set(z, '{source}', to_jsonb('M-096 §8.2.2 (tr. 8-8)'::text))
                        ELSE z END ORDER BY e.ord)
                    FROM jsonb_array_elements(m.speed_zones) WITH ORDINALITY AS e(z, ord))
                WHERE m.map_id = '0199e5a0-0000-7000-8002-000000000001' AND jsonb_typeof(m.speed_zones) = 'array'
                    AND jsonb_array_length(m.speed_zones) > 0;
                """);

            // bài đã tạo có stage S07-F16D (bài học, bài luyện tập seed) chép mục giáo trình của kịch bản vào quy trình tham chiếu (nhiều stage nối bằng "; ") và nguồn quy tắc
            migrationBuilder.Sql("""
                UPDATE exercise_versions
                SET reference_procedure = regexp_replace(reference_procedure, 'VJC-VJAA-M-096 mục 8\.4(?=;|$)', 'VJC-VJAA-M-096 mục 8.5', 'g')
                WHERE reference_procedure ~ 'VJC-VJAA-M-096 mục 8\.4(;|$)';
                UPDATE evaluation_rules SET source = 'VJC-VJAA-M-096 mục 8.5' WHERE source = 'VJC-VJAA-M-096 mục 8.4';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "syllabi",
                keyColumn: "syllabus_id",
                keyValue: new Guid("0199e5a0-0000-7000-8001-000000000095"),
                column: "revision",
                value: "00");

            migrationBuilder.UpdateData(
                table: "syllabi",
                keyColumn: "syllabus_id",
                keyValue: new Guid("0199e5a0-0000-7000-8001-000000000095"),
                column: "issue_date",
                value: new DateOnly(2023, 10, 30));

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000017"),
                column: "manual_section",
                value: "8.4");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000803"),
                column: "manual_reference",
                value: "M-095 §3.6");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000904"),
                column: "manual_reference",
                value: "M-095 §3.5; Phụ lục 3 §3.5");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000910"),
                column: "manual_reference",
                value: "M-095 §3.5; Phụ lục 3 §3.5");

            // chỉ đổi nguồn của vùng còn giữ nguồn cũ: Training Manager có thể đã sửa giới hạn / nguồn ở W-06
            migrationBuilder.Sql("""
                UPDATE maps m
                SET speed_zones = (
                    SELECT jsonb_agg(CASE
                        WHEN z->>'vehicle' = 'F4D' AND z->>'zone' = 'SERVICE_ROAD' AND z->>'source' = 'M-095 §5.2.2 b) (tr. 5-10)'
                            THEN jsonb_set(z, '{source}', to_jsonb('M-095 §5.1 b)'::text))
                        WHEN z->>'vehicle' = 'F4D' AND z->>'zone' = 'NEAR_AIRCRAFT' AND z->>'source' = 'M-095 §5.2.2 b) (tr. 5-8)'
                            THEN jsonb_set(z, '{source}', to_jsonb('M-095 §5.2.2'::text))
                        WHEN z->>'vehicle' = 'F16D' AND z->>'zone' = 'UNLADEN' AND z->>'source' = 'M-096 §8.1.2 b)'
                            THEN jsonb_set(z, '{source}', to_jsonb('M-096 §2.5.4'::text))
                        WHEN z->>'vehicle' = 'F16D' AND z->>'zone' = 'TOWBAR_APPROACH' AND z->>'source' = 'M-096 §8.3.2'
                            THEN jsonb_set(z, '{source}', to_jsonb('M-096 §8.2.2'::text))
                        WHEN z->>'vehicle' = 'F16D' AND z->>'zone' = 'PUSHBACK' AND z->>'source' = 'M-096 §8.2.2 (tr. 8-8)'
                            THEN jsonb_set(z, '{source}', to_jsonb('M-096 §8.4'::text))
                        ELSE z END ORDER BY e.ord)
                    FROM jsonb_array_elements(m.speed_zones) WITH ORDINALITY AS e(z, ord))
                WHERE m.map_id = '0199e5a0-0000-7000-8002-000000000001' AND jsonb_typeof(m.speed_zones) = 'array'
                    AND jsonb_array_length(m.speed_zones) > 0;
                """);

            // bài đã tạo có stage S07-F16D (bài học, bài luyện tập seed) chép mục giáo trình của kịch bản vào quy trình tham chiếu (nhiều stage nối bằng "; ") và nguồn quy tắc
            migrationBuilder.Sql("""
                UPDATE exercise_versions
                SET reference_procedure = regexp_replace(reference_procedure, 'VJC-VJAA-M-096 mục 8\.5(?=;|$)', 'VJC-VJAA-M-096 mục 8.4', 'g')
                WHERE reference_procedure ~ 'VJC-VJAA-M-096 mục 8\.5(;|$)';
                UPDATE evaluation_rules SET source = 'VJC-VJAA-M-096 mục 8.4' WHERE source = 'VJC-VJAA-M-096 mục 8.5';
                """);
        }
    }
}
