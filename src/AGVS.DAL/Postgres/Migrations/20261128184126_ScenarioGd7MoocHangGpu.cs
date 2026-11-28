using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioGd7MoocHangGpu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "scenarios",
                columns: new[] { "scenario_id", "apron_traffic", "code", "completion_tolerances", "description", "exercise_group", "fault_options", "manual_pages", "manual_section", "map_id", "name", "rule_options", "state_variants", "status", "syllabus_id", "updated_at", "vehicle_id" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8005-000000000028"), "[]", "S15-F4D-NoiMoocHangRaBangChuyen", null, "Từ ô 3 GSE-A lùi ra nối moóc hàng đỗ sau ô: tắt máy, chèn bánh, cắm chốt móc, nhả phanh tay moóc; lên xe nổ máy, kéo ra đường nối, dừng ở vạch X1 nhường tàu bay lăn, chạy SVC-1 ≤ 20 km/h, vòng ngoài đầu cánh phải tới điểm chờ băng chuyền phía mũi stand 20, N, phanh tay.", "TrailerTransport", "[{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5},{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10}]", null, "3.2, 5.1, 5.2.2", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Nối moóc hàng, kéo tới điểm chờ băng chuyền", "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]", "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_BELT_WAIT\",\"positionNote\":\"Ngoài vạch đỏ phía mũi stand 20, bên phải\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"CARGO_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":303.5,\"z\":310,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000029"), "[]", "S16-F4D-TraMoocHangVeBai", null, "Từ ô chờ phía đông stand 20 kéo moóc hàng vòng ngoài đầu cánh ra SVC-1, dừng ở vạch X1 nhường tàu bay lăn, vào bãi GSE, kéo moóc vào ô để moóc; tắt máy, chèn bánh, cài phanh tay và chèn bánh moóc, tháo vòng càng; lên xe tiến tách, chạy về khung trắng trước ô 3 GSE-A, N, phanh tay.", "TrailerTransport", "[{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5},{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10}]", null, "3.2, 5.1, 5.2.2", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Trả moóc hàng về bãi, tới điểm đỗ", "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]", "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_STAND20_EXIT_BAY\",\"positionNote\":\"Ô chờ khung trắng ngoài vạch đỏ phía đông\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"CARGO_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":321,\"z\":288,\"yaw\":90,\"positionTolerance\":1,\"yawTolerance\":10}},\"end\":{\"position\":\"F4D_GSEA_ROW_20M\",\"positionNote\":\"Cách mép ô 3 GSE-A 20 m\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":126,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000030"), "[]", "S17-F4D-NoiGpuRaTauBay", null, "Từ ô 3 GSE-A lùi ra nối moóc GPU đỗ sau ô: tắt máy, chèn bánh, cắm chốt móc, kiểm tra cáp đã cuốn gọn, nhả phanh tay moóc; lên xe nổ máy, kéo qua X1 nhường tàu bay lăn, chạy SVC-1, rẽ trái tới điểm chờ ngoài đầu cánh phải, sau tàu bay stand 20, N, phanh tay.", "TrailerTransport", "[{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5},{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10}]", null, "3.2, 5.1, 5.2.4", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Nối moóc GPU, kéo tới sau tàu bay", "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_MISSING\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]", "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_GSEA_BAY3\",\"positionNote\":\"Ô 3 dãy GSE-A\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":101,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_STAND20_GPU_APPROACH\",\"positionNote\":\"Ngoài đầu cánh phải, sau tàu bay stand 20\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"GPU_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":317.5,\"z\":250.03,\"yaw\":0,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8005-000000000031"), "[]", "S18-F4D-ThaoGpuVeBai", null, "GPU trong ô cạnh mũi A320: tắt máy, chèn bánh, cài phanh tay và chèn bánh moóc GPU, tháo vòng càng; lên xe tiến tách ~2 m, rẽ phải không cắt qua trước mũi tàu bay, vòng ngoài đầu cánh ra SVC-1, dừng ở vạch X1 nhường tàu bay lăn, về khung trắng trước ô 3 GSE-A, N, phanh tay.", "TrailerTransport", "[{\"code\":\"OBSTACLE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":5},{\"code\":\"BRAKE_FAILURE\",\"trigger\":{\"type\":\"TIME\",\"value\":60},\"maxReactionSec\":10}]", null, "3.2, 5.1, 5.2.4", new Guid("0199e5a0-0000-7000-8002-000000000001"), "Tháo GPU tại tàu bay, chạy về điểm đỗ", "[{\"ruleKey\":\"COLLISION_CRITICAL\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"STEP_ORDER\",\"requirement\":\"REQUIRED\",\"condition\":null},{\"ruleKey\":\"COLLISION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OVERSPEED\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"OFF_ROUTE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"STOP_POSITION\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"PARKING_BRAKE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"CHAIN_UNSTABLE\",\"requirement\":\"OPTIONAL\",\"condition\":null},{\"ruleKey\":\"LIGHTS\",\"requirement\":\"CONDITIONAL\",\"condition\":\"NIGHT_OR_WEATHER\"},{\"ruleKey\":\"EMERGENCY_TIMEOUT\",\"requirement\":\"CONDITIONAL\",\"condition\":\"FAULT\"}]", "[{\"branch\":\"\",\"start\":{\"position\":\"F4D_STAND20_GPU_BAY\",\"positionNote\":\"GPU trong ô cạnh mũi A320\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"GPU_TRAILER\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"TRAILER\",\"x\":298.5,\"z\":298.03,\"yaw\":null,\"positionTolerance\":0.5,\"yawTolerance\":5}},\"end\":{\"position\":\"F4D_GSEA_ROW_20M\",\"positionNote\":\"Cách mép ô 3 GSE-A 20 m\",\"player\":\"IN_CAB\",\"engineRunning\":true,\"powered\":true,\"parkingBrake\":true,\"gear\":\"N\",\"hitch\":\"NONE\",\"chocked\":false,\"towbarWheelsUp\":false,\"spot\":{\"reference\":\"VEHICLE\",\"x\":12.25,\"z\":126,\"yaw\":180,\"positionTolerance\":0.6,\"yawTolerance\":5}}}]", "Active", new Guid("0199e5a0-0000-7000-8001-000000000095"), new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("0199e5a0-0000-7000-8000-000000000004") }
                });

            migrationBuilder.InsertData(
                table: "scenario_objectives",
                columns: new[] { "objective_id", "objective_order", "objective_type", "parameters", "scenario_id" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8006-000000000281"), (short)1, "HITCH_DOLLY", "{\"routeCode\":\"SVC-T1\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"RED-LINE\",\"toleranceM\":2,\"maxSpeedKmh\":20}", new Guid("0199e5a0-0000-7000-8005-000000000028") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000291"), (short)1, "FOLLOW_PATH", "{\"routeCode\":\"SVC-T1-RETURN\",\"startPointCode\":\"RED-LINE\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":2,\"maxSpeedKmh\":20}", new Guid("0199e5a0-0000-7000-8005-000000000029") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000301"), (short)1, "HITCH_DOLLY", "{\"routeCode\":\"SVC-T1\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"RED-LINE\",\"toleranceM\":2,\"maxSpeedKmh\":20}", new Guid("0199e5a0-0000-7000-8005-000000000030") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000311"), (short)1, "FOLLOW_PATH", "{\"routeCode\":\"SVC-T1-RETURN\",\"startPointCode\":\"RED-LINE\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":2,\"maxSpeedKmh\":20}", new Guid("0199e5a0-0000-7000-8005-000000000031") }
                });

            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8007-000000002801"), "reverse", null, "NỐI · Quan sát gương, về R, nhả phanh tay", true, "M-095 §3.3; ch.7 mục 5", new Guid("0199e5a0-0000-7000-8006-000000000281"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002802"), "approach", null, "Lùi chậm tới càng moóc hàng, dừng khi móc sát vòng càng", true, "M-095 §5.1 b); §8.2.1", new Guid("0199e5a0-0000-7000-8006-000000000281"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002803"), "leave-cab", null, "N, phanh tay, tắt máy; xuống xe, chèn bánh xe", true, "M-095 §5.1 m); ch.7 mục 3; §5.2.2", new Guid("0199e5a0-0000-7000-8006-000000000281"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002804"), "hitch", null, "Rút chốt, đặt vòng càng vào móc, cắm chốt", true, "M-095 §3.5; Phụ lục 3 §3.5", new Guid("0199e5a0-0000-7000-8006-000000000281"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002805"), "trailer-brake-off", null, "Kiểm tra hàng trên moóc, nhả phanh tay moóc", true, "M-095 Phụ lục 1 §1.3.5; §5.2.4", new Guid("0199e5a0-0000-7000-8006-000000000281"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002806"), "board", null, "Cất chèn bánh, lên xe, nổ máy, N + phanh tay", true, "M-095 §3.1", new Guid("0199e5a0-0000-7000-8006-000000000281"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002807"), "depart", null, "Vào D, nhả phanh tay, kéo moóc hàng ra khỏi bãi GSE ≤ 10 km/h, vào đường nối", true, "M-095 §3.2; §5.1 f), j); SRS BR-14", new Guid("0199e5a0-0000-7000-8006-000000000281"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002808"), "crossing", null, "Tới X1: dừng đúng vạch dừng, chờ tàu bay lăn qua hẳn", true, "M-095 §5.1 e), f)", new Guid("0199e5a0-0000-7000-8006-000000000281"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002809"), "road", null, "Qua chỗ cắt không dừng, chạy trên SVC-1 ≤ 20 km/h trong làn tới stand 20", true, "M-095 §5.1 e), g); §5.2.2; SRS BR-14", new Guid("0199e5a0-0000-7000-8006-000000000281"), (short)9 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002810"), "arrive", null, "Vòng ngoài đầu cánh phải, tới điểm chờ ngoài vạch đỏ phía mũi stand 20; dừng, N + phanh tay", true, "M-095 §5.2.2; §5.1 h), i)", new Guid("0199e5a0-0000-7000-8006-000000000281"), (short)10 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002901"), "depart", null, "Vào D, nhả phanh tay, rời ô chờ, vòng ngoài đầu cánh ra đường công vụ", true, "M-095 §3.2; §5.1 f), j); SRS BR-14", new Guid("0199e5a0-0000-7000-8006-000000000291"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002902"), "crossing", null, "Tới X1: dừng đúng vạch dừng, chờ tàu bay lăn qua hẳn", true, "M-095 §5.1 e), f)", new Guid("0199e5a0-0000-7000-8006-000000000291"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002903"), "road", null, "Qua chỗ cắt không dừng, vào đường nối về bãi GSE ≤ 10 km/h", true, "M-095 §5.1 e), g); §5.2.2; SRS BR-14", new Guid("0199e5a0-0000-7000-8006-000000000291"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002904"), "drop-tow", null, "Kéo moóc vào ô để moóc ở bãi GSE (vòng cam), dừng, N + phanh tay", true, "M-095 §3.2; §8.2.1", new Guid("0199e5a0-0000-7000-8006-000000000291"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002905"), "secure", null, "THÁO · N, phanh tay, tắt máy; xuống xe, chèn bánh xe", true, "M-095 §5.1 j), m); ch.7 mục 3", new Guid("0199e5a0-0000-7000-8006-000000000291"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002906"), "trailer-secure", null, "Cài phanh tay moóc hàng, chèn bánh moóc hàng", true, "M-095 §5.2.4; Phụ lục 1 §1.3.5", new Guid("0199e5a0-0000-7000-8006-000000000291"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002907"), "unhitch", null, "Rút chốt, nhấc vòng càng khỏi móc, cắm chốt lại", true, "M-095 §3.5; Phụ lục 3 §3.5", new Guid("0199e5a0-0000-7000-8006-000000000291"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002908"), "pull-away", null, "Cất chèn bánh, lên xe, nổ máy, tiến tách ~2 m, N + phanh tay", true, "M-095 §3.2; §3.4", new Guid("0199e5a0-0000-7000-8006-000000000291"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000002909"), "finish", null, "Chạy về khung trắng cách ô 3 GSE-A 20 m, đầu xe hướng vào ô, N + phanh tay", true, "M-095 §3.2; §3.4", new Guid("0199e5a0-0000-7000-8006-000000000291"), (short)9 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003001"), "reverse", null, "NỐI · Quan sát gương, về R, nhả phanh tay", true, "M-095 §3.3; ch.7 mục 5", new Guid("0199e5a0-0000-7000-8006-000000000301"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003002"), "approach", null, "Lùi chậm tới càng moóc GPU, dừng khi móc sát vòng càng", true, "M-095 §5.1 b); §8.2.1", new Guid("0199e5a0-0000-7000-8006-000000000301"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003003"), "leave-cab", null, "N, phanh tay, tắt máy; xuống xe, chèn bánh xe", true, "M-095 §5.1 m); ch.7 mục 3; §5.2.2", new Guid("0199e5a0-0000-7000-8006-000000000301"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003004"), "hitch", null, "Rút chốt, đặt vòng càng vào móc, cắm chốt", true, "M-095 §3.5; Phụ lục 3 §3.5", new Guid("0199e5a0-0000-7000-8006-000000000301"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003005"), "trailer-brake-off", null, "Kiểm tra cáp điện GPU đã cuốn gọn, nhả phanh tay moóc GPU", true, "M-095 Phụ lục 1 §1.3.5; §5.2.4", new Guid("0199e5a0-0000-7000-8006-000000000301"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003006"), "board", null, "Cất chèn bánh, lên xe, nổ máy, N + phanh tay", true, "M-095 §3.1", new Guid("0199e5a0-0000-7000-8006-000000000301"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003007"), "depart", null, "Vào D, nhả phanh tay, kéo moóc GPU ra khỏi bãi GSE ≤ 10 km/h, vào đường nối", true, "M-095 §3.2; §5.1 f), j); SRS BR-14", new Guid("0199e5a0-0000-7000-8006-000000000301"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003008"), "crossing", null, "Tới X1: dừng đúng vạch dừng, chờ tàu bay lăn qua hẳn", true, "M-095 §5.1 e), f)", new Guid("0199e5a0-0000-7000-8006-000000000301"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003009"), "road", null, "Qua chỗ cắt không dừng, chạy trên SVC-1 ≤ 20 km/h trong làn tới stand 20", true, "M-095 §5.1 e), g); §5.2.2; SRS BR-14", new Guid("0199e5a0-0000-7000-8006-000000000301"), (short)9 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003010"), "arrive", null, "Rẽ trái tới điểm chờ ngoài đầu cánh phải, sau tàu bay; dừng, N + phanh tay", true, "M-095 §5.2.4; §5.1 h), i)", new Guid("0199e5a0-0000-7000-8006-000000000301"), (short)10 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003101"), "secure", null, "THÁO · Tắt máy; xuống xe, chèn bánh xe", true, "M-095 §5.1 j), m); ch.7 mục 3", new Guid("0199e5a0-0000-7000-8006-000000000311"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003102"), "trailer-secure", null, "Cài phanh tay moóc GPU, chèn bánh moóc GPU", true, "M-095 §5.2.4; Phụ lục 1 §1.3.5", new Guid("0199e5a0-0000-7000-8006-000000000311"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003103"), "unhitch", null, "Rút chốt, nhấc vòng càng khỏi móc, cắm chốt lại", true, "M-095 §3.5; Phụ lục 3 §3.5", new Guid("0199e5a0-0000-7000-8006-000000000311"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003104"), "pull-away", null, "Cất chèn bánh, lên xe, nổ máy, tiến tách ~2 m, N + phanh tay", true, "M-095 §3.2; §3.4", new Guid("0199e5a0-0000-7000-8006-000000000311"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003105"), "depart", null, "Vào D, rẽ phải ra phía đông (không cắt qua trước mũi tàu bay), vòng ngoài đầu cánh ra đường công vụ", true, "M-095 §3.2; §5.1 f), j); SRS BR-14", new Guid("0199e5a0-0000-7000-8006-000000000311"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003106"), "crossing", null, "Tới X1: dừng đúng vạch dừng, chờ tàu bay lăn qua hẳn", true, "M-095 §5.1 e), f)", new Guid("0199e5a0-0000-7000-8006-000000000311"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003107"), "road", null, "Qua chỗ cắt không dừng, vào đường nối về bãi GSE ≤ 10 km/h", true, "M-095 §5.1 e), g); §5.2.2; SRS BR-14", new Guid("0199e5a0-0000-7000-8006-000000000311"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000003108"), "finish", null, "Chạy về khung trắng cách ô 3 GSE-A 20 m, đầu xe hướng vào ô, N + phanh tay", true, "M-095 §3.2; §3.4", new Guid("0199e5a0-0000-7000-8006-000000000311"), (short)8 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002801"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002802"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002803"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002804"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002805"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002806"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002807"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002808"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002809"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002810"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002901"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002902"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002903"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002904"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002905"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002906"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002907"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002908"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000002909"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003001"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003002"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003003"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003004"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003005"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003006"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003007"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003008"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003009"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003010"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003101"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003102"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003103"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003104"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003105"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003106"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003107"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000003108"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000281"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000291"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000301"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000311"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000028"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000029"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000030"));

            migrationBuilder.DeleteData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000031"));
        }
    }
}
