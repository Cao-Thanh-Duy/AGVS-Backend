using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class SeedReferenceCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "maps",
                columns: new[] { "map_id", "code", "name", "routes", "speed_zones", "stands", "start_points" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8002-000000000001"), "TSN-APRON", "Sân đỗ Tân Sơn Nhất (khu vực tập)", "[{\"code\":\"SVC-T1\",\"name\":\"Đường công vụ bãi xe – vị trí đỗ\"},\n {\"code\":\"SVC-T1-RETURN\",\"name\":\"Đường công vụ chiều về\"},\n {\"code\":\"ULD-LOADER-A320\",\"name\":\"Tiếp cận xe nâng ULD\"},\n {\"code\":\"BELT-LOADER-A320\",\"name\":\"Tiếp cận băng chuyền\"},\n {\"code\":\"GPU-A320\",\"name\":\"Đưa GPU vào ô cạnh mũi tàu bay\"},\n {\"code\":\"DOLLY-BAY\",\"name\":\"Lùi dolly vào ô thẳng / 90°\"},\n {\"code\":\"CHECK-COURSE\",\"name\":\"Bãi tập tiến, lùi, vào cua\"},\n {\"code\":\"TOWBAR-APPROACH\",\"name\":\"Tiếp cận càng mũi A320\"},\n {\"code\":\"PB-01\",\"name\":\"Tuyến đẩy lùi PB-01\"},\n {\"code\":\"TOW-FWD-01\",\"name\":\"Kéo tiến đến vị trí mới\"}]", "[{\"vehicle\":\"F4D\",\"zone\":\"SERVICE_ROAD\",\"limitKmh\":20,\"source\":\"M-095 §5.1 b)\"},\n {\"vehicle\":\"F4D\",\"zone\":\"NEAR_AIRCRAFT\",\"limitKmh\":5,\"source\":\"M-095 §5.2.2\"},\n {\"vehicle\":\"F16D\",\"zone\":\"UNLADEN\",\"limitKmh\":25,\"source\":\"M-096 §2.5.4\"},\n {\"vehicle\":\"F16D\",\"zone\":\"TOWBAR_APPROACH\",\"limitKmh\":5,\"source\":\"M-096 §8.2.2\"},\n {\"vehicle\":\"F16D\",\"zone\":\"PUSHBACK\",\"limitKmh\":5,\"source\":\"M-096 §8.4\"}]", "[{\"code\":\"STAND-12\",\"aircraft\":\"A320\"}]", "[{\"code\":\"PARKING-AREA\",\"name\":\"Bãi đỗ xe mặt đất\"},\n {\"code\":\"RED-LINE\",\"name\":\"Ngoài vạch đỏ khu phục vụ\"},\n {\"code\":\"WAITING-POINT\",\"name\":\"Điểm chờ cách tàu bay 7,5 m\"},\n {\"code\":\"STAND-12-NOSE\",\"name\":\"Trước càng mũi A320 vị trí 12\"}]" });

            migrationBuilder.InsertData(
                table: "score_rules",
                columns: new[] { "score_rule_id", "critical", "default_value", "max_value", "min_value", "rule_key", "updated_at" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8004-000000000001"), true, (short)100, (short)100, (short)100, "COLLISION_CRITICAL", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000002"), false, (short)20, (short)50, (short)10, "COLLISION", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000003"), false, (short)10, (short)30, (short)5, "OVERSPEED", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000004"), false, (short)10, (short)30, (short)5, "OFF_ROUTE", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000005"), false, (short)10, (short)30, (short)5, "STEP_MISSING", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000006"), false, (short)10, (short)30, (short)5, "STEP_ORDER", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000007"), false, (short)10, (short)30, (short)5, "STOP_POSITION", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000008"), false, (short)5, (short)20, (short)0, "LIGHTS", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000009"), false, (short)5, (short)20, (short)0, "PARKING_BRAKE", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000010"), false, (short)10, (short)30, (short)5, "CHAIN_UNSTABLE", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000011"), false, (short)10, (short)30, (short)5, "TOW_ANGLE", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000012"), false, (short)20, (short)50, (short)10, "SIGNAL_IGNORED", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000013"), false, (short)20, (short)50, (short)10, "DEFECT_NOT_REPORTED", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000014"), false, (short)20, (short)50, (short)10, "EMERGENCY_TIMEOUT", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000015"), false, (short)10, (short)30, (short)0, "TIME_LIMIT", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000016"), false, (short)80, (short)100, (short)50, "PASS_THRESHOLD", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000017"), false, (short)15, (short)120, (short)1, "TIME_LIMIT_MIN", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                    { new Guid("0199e5a0-0000-7000-8004-000000000018"), false, (short)2, (short)5, (short)1, "OVERSPEED_TOLERANCE_SEC", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
                });

            migrationBuilder.InsertData(
                table: "syllabi",
                columns: new[] { "syllabus_id", "code", "issue", "issue_date", "revision", "title" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8001-000000000095"), "VJC-VJAA-M-095", "02", new DateOnly(2023, 10, 30), "00", "Huấn luyện ban đầu: Điều khiển xe đầu kéo" },
                    { new Guid("0199e5a0-0000-7000-8001-000000000096"), "VJC-VJAA-M-096", "03", new DateOnly(2026, 3, 13), "00", "Huấn luyện ban đầu: Điều khiển xe kéo đẩy tàu bay dùng cần kéo đẩy" }
                });

            migrationBuilder.InsertData(
                table: "weather_presets",
                columns: new[] { "preset_id", "intensity", "name", "status", "surface_friction", "visibility_m", "weather" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8003-000000000001"), null, "Trời quang", "Active", 1.00m, 10000, "Clear" },
                    { new Guid("0199e5a0-0000-7000-8003-000000000002"), "Light", "Mưa nhẹ", "Active", 0.80m, 2000, "Rain" },
                    { new Guid("0199e5a0-0000-7000-8003-000000000003"), "Heavy", "Mưa to", "Active", 0.55m, 400, "Rain" },
                    { new Guid("0199e5a0-0000-7000-8003-000000000004"), "Light", "Sương mù nhẹ", "Active", 0.95m, 800, "Fog" },
                    { new Guid("0199e5a0-0000-7000-8003-000000000005"), "Heavy", "Sương mù dày", "Active", 0.90m, 150, "Fog" }
                });

            migrationBuilder.InsertData(
                table: "scenarios",
                columns: new[] { "scenario_id", "apron_traffic", "code", "completion_tolerances", "description", "exercise_group", "fault_options", "manual_pages", "manual_section", "map_id", "name", "status", "syllabus_id", "updated_at", "vehicle_id" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8005-000000000001"), "[]", "S01-F4D-KiemTraXe", null, "Nhận biết bộ phận và đèn báo, kiểm tra khi tắt máy, tìm và báo lỗi cài sẵn (rò rỉ, hư hỏng).", "VehicleCheck", "[]", null, "4.1, 4.3, 4.4", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Kiểm tra xe trước khi vận hành", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000002"), "[]", "S02-F4D-KhoiDong", null, "Số N, phanh tay; vặn khoá 1/4 vòng, chờ đèn sấy; START không quá 30 giây, nghỉ 20 giây trước khi thử lại; đọc đèn báo và đồng hồ.", "BasicDriving", "[{\"code\":\"WARNING_LIGHT\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":15}]", null, "3.1", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Khởi động động cơ", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000003"), "[]", "S03-F4D-TienLuiLai", null, "Dùng số D, L, R, phanh tay và phanh chân, thử phanh, qua khúc cua, lùi thẳng theo vạch, không kéo rơ-moóc.", "BasicDriving", "[{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10},{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "3.2, 3.3", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Chạy tiến, lùi và đánh lái", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000004"), "[]", "S04-F4D-DungDoTatMay", null, "Phanh nhẹ, về N, cài phanh tay, đỗ trong ô, tắt máy, chèn bánh.", "BasicDriving", "[{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10}]", null, "3.4", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Dừng, đỗ xe và tắt máy", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000005"), "[]", "S05-F4D-DollyXeNangULD", null, "Kéo dolly từ ngoài vạch đỏ vào khu phục vụ, tiếp cận xe nâng ULD (tiến hoặc lùi) không quá 5 km/h theo tín hiệu, dừng đúng điểm.", "TrailerTransport", "[{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5},{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10},{\"code\":\"WARNING_LIGHT\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":15}]", null, "5.2", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Đưa dolly đến xe nâng ULD", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000006"), "[]", "S06-F4D-XeHangBangChuyen", null, "Chỉ tiếp cận khi băng chuyền đã vào vị trí, không quá 5 km/h theo tín hiệu; dừng cách 10–15 cm; rời đi không quá 5 km/h.", "TrailerTransport", "[{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10},{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "5.2.2", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Đưa xe hàng đến băng chuyền", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000007"), "[]", "S07-F4D-RoMoocGPU", null, "Tiếp cận từ phía sau khi tàu bay đã dừng, chèn bánh, tắt động cơ và đèn chống va chạm; đặt GPU vào ô cạnh mũi tàu bay.", "TrailerTransport", "[{\"code\":\"GROUND_CONTROL_STOP\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5},{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "5.2.4", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Đưa rơ-moóc GPU đến tàu bay", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000008"), "[]", "S08-F4D-LuiDollyVaoO", null, "Lùi một dolly vào ô thẳng hoặc ô 90° không gập góc, không chạm thiết bị bên cạnh.", "TrailerTransport", "[{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "8.2.1", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Lùi dolly vào ô đỗ", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000009"), "[]", "S09-F4D-NoiThaoRoMooc", null, "Nối hoặc tháo dolly, xe hàng, rơ-moóc GPU đúng thứ tự; cố định xe và rơ-moóc bằng phanh tay, chèn bánh trước khi rời ghế.", "TrailerTransport", "[]", null, "5.1, 5.2.2, 5.2.4", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Nối và tháo rơ-moóc", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000010"), "[]", "S10-F4D-KeoDuongCongVu", null, "Kéo rơ-moóc giữa bãi đỗ và vị trí đỗ tàu bay đúng làn, không quá 20 km/h, vào cua đủ rộng, nhường tàu bay đang lăn ở giao cắt.", "TrailerTransport", "[{\"code\":\"WARNING_LIGHT\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":15},{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10},{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "5.1, 8.2.1", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Kéo rơ-moóc trên đường công vụ", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000011"), "[]", "S01-F16D-KiemTraXeVaCan", null, "Nhận biết bộ phận và màn hình; kiểm tra xe, thuỷ lực và towbar (chốt cắt, chốt dự phòng, bánh) khi tắt máy; chọn đúng towbar cho A320.", "VehicleCheck", "[]", null, "7, 12.6", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Kiểm tra xe và cần kéo", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000012"), "[]", "S02-F16D-KhoiDong", null, "Bật cầu dao ắc quy, phanh tay, số N; ON rồi START không quá 30 giây; hâm nóng máy, kiểm tra đèn báo và đồng hồ trước khi chạy.", "BasicDriving", "[{\"code\":\"WARNING_LIGHT\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":15}]", null, "2.5.1", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Khởi động động cơ", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000013"), "[]", "S03-F16D-TienLuiCheDoLai", null, "Chạy tiến, lùi đúng thứ tự; chỉ đổi chế độ lái khi xe dừng; không quá 25 km/h khi không tải.", "BasicDriving", "[{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10},{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "2.5.2 – 2.5.4", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Chạy tiến, lùi và chọn chế độ lái", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000014"), "[]", "S04-F16D-DungDoTatMay", null, "Dừng nhẹ, về N, phanh tay, tắt máy, ngắt cầu dao, chèn bánh.", "BasicDriving", "[{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10}]", null, "2.5.5", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Dừng, đỗ xe và tắt máy", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000015"), "[]", "S05-F16D-ChayKemCan", null, "Chạy xe có lắp towbar giữa bãi đỗ và điểm chờ cách tàu bay 7,5 m, thử phanh trước khu phục vụ.", "TowbarConnection", "[{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10},{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "8.2.2", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Chạy kèm cần kéo đến và rời tàu bay", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000016"), "[]", "S06-F16D-TiepCanNoiCan", null, "Tiếp cận càng mũi (tiến hoặc lùi) dưới 5 km/h theo tín hiệu tai nghe, thẳng vòng kéo, nối khi đã cài phanh tay.", "TowbarConnection", "[{\"code\":\"TOWBAR_DISCONNECTED\",\"trigger\":{\"type\":\"STEP\",\"value\":2},\"maxReactionSec\":5},{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "8.2.2, 8.3", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Tiếp cận và nối cần với tàu bay", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000017"), "[]", "S07-F16D-PushbackA320", null, "Chờ \"brakes released, OK for pushback\", đẩy không quá 5 km/h theo tuyến PB-01 trong giới hạn góc càng mũi theo tín hiệu, dừng và cài phanh tay.", "Pushback", "[{\"code\":\"SHEAR_PIN_SHEARED\",\"trigger\":{\"type\":\"STEP\",\"value\":2},\"maxReactionSec\":5},{\"code\":\"HEADSET_LOST\",\"trigger\":{\"type\":\"STEP\",\"value\":2},\"maxReactionSec\":5},{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5}]", null, "8.4", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Đẩy lùi tàu bay A320 theo tuyến", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000018"), "[]", "S08-F16D-KeoTienA320", null, "Kéo tàu bay tiến từ vị trí đỗ đến vị trí mới, lái hai bánh, tốc độ giới hạn, dừng đúng vạch, cài phanh tay.", "Pushback", "[{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5},{\"code\":\"SHEAR_PIN_SHEARED\",\"trigger\":{\"type\":\"STEP\",\"value\":2},\"maxReactionSec\":5}]", null, "8.6", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Kéo tiến tàu bay A320 đến vị trí mới", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000019"), "[]", "S09-F16D-LapThaoCan", null, "Lắp towbar vào móc sau xe, khoá và thử; hoặc tháo khỏi xe trước rồi khỏi tàu bay.", "TowbarConnection", "[]", null, "12.5.1, 8.4.1", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Lắp và tháo cần kéo", "Active", new Guid("0199e5a0-0000-7000-8001-000000000096"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000016") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000001"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000002"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000003"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000004"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000005"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000006"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000007"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000008"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000009"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000010"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000011"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000012"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000013"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000014"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000015"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000016"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000017"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000018"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000019"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000001"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000002"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000003"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000004"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000005"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000006"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000007"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000008"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000009"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000010"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000011"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000012"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000013"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000014"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000015"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000016"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000017"));

            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000018"));

            migrationBuilder.DeleteData(
                table: "weather_presets",
                keyColumn: "preset_id",
                keyValue: new Guid("0199e5a0-0000-7000-8003-000000000001"));

            migrationBuilder.DeleteData(
                table: "weather_presets",
                keyColumn: "preset_id",
                keyValue: new Guid("0199e5a0-0000-7000-8003-000000000002"));

            migrationBuilder.DeleteData(
                table: "weather_presets",
                keyColumn: "preset_id",
                keyValue: new Guid("0199e5a0-0000-7000-8003-000000000003"));

            migrationBuilder.DeleteData(
                table: "weather_presets",
                keyColumn: "preset_id",
                keyValue: new Guid("0199e5a0-0000-7000-8003-000000000004"));

            migrationBuilder.DeleteData(
                table: "weather_presets",
                keyColumn: "preset_id",
                keyValue: new Guid("0199e5a0-0000-7000-8003-000000000005"));

            migrationBuilder.DeleteData(
                table: "maps",
                keyColumn: "map_id",
                keyValue: new Guid("0199e5a0-0000-7000-8002-000000000001"));

            migrationBuilder.DeleteData(
                table: "syllabi",
                keyColumn: "syllabus_id",
                keyValue: new Guid("0199e5a0-0000-7000-8001-000000000095"));

            migrationBuilder.DeleteData(
                table: "syllabi",
                keyColumn: "syllabus_id",
                keyValue: new Guid("0199e5a0-0000-7000-8001-000000000096"));
        }
    }
}
