using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class SyncScenarioStepsFromUnity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001211"));

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000101"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "walk", "Đi quanh xe: xem gầm xe và khoang động cơ tìm rò rỉ", "M-095 §4.1; §4.3 gạch 1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000102"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "tyres", "Kiểm tra 4 lốp và chèn bánh (thiếu thì đặt chèn)", "M-095 §4.1; §4.3 gạch 2; §5.1 u)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000103"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "extinguisher", "Kiểm tra bình chữa cháy trên xe", "M-095 §4.1; ch.7" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000104"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "coolant", "Kiểm tra nước làm mát ở bình nước phụ (giữa min – max)", "M-095 §4.4" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000105"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "cabin", "Xem gương, kính, gạt mưa; lên xe chỉnh gương trái, phải", "M-095 §4.4; §4.3 gạch 3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000106"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "dash", "Bật khoá điện (không khởi động), đọc đèn báo và đồng hồ nhiên liệu", "M-095 §2.4; §4.3 gạch 4, 5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000107"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "controls", "Thử còi, xi-nhan trái / phải, đèn pha cốt, đèn nhận biết (16), gạt mưa (19)", "M-095 §4.1; §4.3 gạch 6" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000108"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "brakes", "Thử phanh khi máy tắt, làm quen chân ga và cần số (không chuyển số), tắt khoá điện", "M-095 §4.4; §4.3 gạch 7, 8" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000109"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "report", "Báo hư hỏng, kết luận tình trạng xe, xuống xe", "M-095 §5.2.1 mục 4; ch.7" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000201"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "look-gear", "Quan sát cần số", "M-095 §3.1, tr. 3-1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000202"),
                columns: new[] { "check_key", "highlight_key", "instruction", "manual_reference" },
                values: new object[] { "gear-n", "Interior_GearLever", "Đưa cần số về N", "M-095 §3.1, tr. 3-1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000203"),
                columns: new[] { "check_key", "highlight_key", "instruction", "manual_reference" },
                values: new object[] { "parking-brake", "Interior_HandBrake_Lever", "Kéo phanh tay", "M-095 §3.1, tr. 3-1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000204"),
                columns: new[] { "check_key", "highlight_key", "instruction", "manual_reference" },
                values: new object[] { "main-switch", "Dash_MainSwitch", "Bật công tắc nguồn chính", "M-095 §3.1, tr. 3-1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000205"),
                columns: new[] { "check_key", "highlight_key", "instruction", "manual_reference" },
                values: new object[] { "key-on", "Interior_Key", "Xoay chìa khoá ¼ vòng sang ON", "M-095 §3.1, tr. 3-1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000206"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "wait-glow", "Chờ đèn xông tắt", "M-095 §3.1, tr. 3-1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000301"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "check", "Đọc đèn báo và đồng hồ trước khi chạy", "M-095 §2.4; §3.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000302"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "start", "Đạp phanh, vào D, nhả phanh tay, từ từ tăng ga", "M-095 §3.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000303"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "brake-test", "Chạy thẳng 30 m, thử phanh: dừng êm đúng vạch", "M-095 §3.4; SRS Table 26" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000304"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "low-gear", "Xe đứng yên, giữ phanh: thử số L rồi về D", "M-095 §3.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000305"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "curve", "Qua khúc cua phải: giảm ga, đánh lái đều, ≤ 5 km/h", "M-095 ch.7 lưu ý khi di chuyển 3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000306"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "to-reverse", "Chạy hết làn cọc, dừng hẳn rồi mới vào số R", "M-095 §3.3; ch.7 lưu ý khi di chuyển 5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000307"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "reverse", "Lùi thẳng giữa hai hàng cọc, ≤ 5 km/h", "M-095 §3.3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000308"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "park", "Phanh dừng hẳn, về N, cài phanh tay", "M-095 §3.4" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000309"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "return", "Chạy về đích, đầu xe hướng vào bãi; về N, cài phanh tay", "M-095 §3.2, §3.4" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000401"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "start", "Đạp phanh, vào số D, nhả phanh tay, đi chậm vào bãi", "M-095 §3.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000402"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "look", "Quan sát, xác định ô đỗ quy định", "M-095 §5.1 c), y)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000403"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "enter", "Lái thẳng vào giữa ô, không lấn vạch", "M-095 §5.2.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000404"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "stop", "Nhả ga, đạp phanh từ từ cho xe dừng hẳn trong ô", "M-095 §3.4; ch.7" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000405"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "neutral", "Trả cần số về N", "M-095 §3.4" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000406"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "parking-brake", "Gài phanh tay" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000407"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "engine-off", "Xoay khoá điện về tắt máy, rút chìa khoá", "M-095 §3.4" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000408"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "chock", "Xuống xe, đặt chèn bánh", "M-095 §5.2.2; §5.1 v)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000501"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "wait", "Dừng chờ ngoài vạch đỏ đến khi có tín hiệu", "M-095 §5.2.2 b mục 3; §5.1 n)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000502"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "enter", "Về D, nhả phanh tay, vào khu phục vụ ≤ 5 km/h", "M-095 §5.2.2 (5 km/h); §5.1 i); ch.7 Nghiêm cấm 2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000503"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "approach", "Tiến thẳng tới xe nâng hàng theo tín hiệu tay", "M-095 §8.2.1; M-095 §5.2.2 b mục 3; ch.7 mục 5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000504"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "signal-lost", "Mất tín hiệu: dừng ngay, chờ có tín hiệu lại", "M-095 §5.2.2 b mục 3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000505"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "stop", "Dừng đúng điểm trước xe nâng, về N, cài phanh tay" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000601"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "observe", "Chờ ngoài vạch đỏ, quan sát tàu bay và xe băng chuyền", "M-095 §5.2.2 mục 3; §5.1 n)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000602"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "signal", "Nhận tín hiệu, giữ phanh chân, về D, nhả phanh tay", "M-095 §5.2.2 mục 3; §3.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000603"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "approach", "Tiếp cận chậm ≤ 5 km/h, song song thân tàu bay", "M-095 §5.2.2 mục 3; ch.7 Nghiêm cấm 2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000604"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "signal-lost", "Mất tín hiệu: dừng ngay trong 3 giây, chờ", "M-095 §5.2.2 mục 3; SRS 3.12.11" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000605"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "stop", "Dừng hẳn khi cửa moóc cách đầu băng chuyền 10 – 15 cm", "M-095 §5.2.2 mục 3; §3.4" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000606"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "ready", "Về N, cài phanh tay, ra tín hiệu Sẵn sàng", "M-095 §3.4; §5.1 v); M-095 §5.2.2 mục 5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000607"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "loading", "Ngồi yên ở ghế lái trong lúc bốc xếp" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000608"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "leave", "Có tín hiệu rời đi: về D, nhả phanh tay, rời ≤ 5 km/h ra ngoài vạch đỏ", "M-095 §5.2.2 mục 5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000609"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "park", "Dừng hẳn ngoài vạch đỏ, về N, cài phanh tay", "M-095 §3.4; M-095 §5.2.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000701"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "wait", "Chờ tàu bay dừng, chèn bánh, tắt máy, tắt đèn chống va chạm", "M-095 §5.1 n) gạch 1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000702"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "signal", "Nhận tín hiệu tiến: đạp phanh, vào D, nhả phanh tay", "M-095 §5.1 n) gạch 4; §5.2.4" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000703"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "approach", "Tiếp cận từ phía sau, đi vòng ngoài đầu cánh, ≤ 5 km/h", "M-095 §5.2.4; §5.1 b), i); SRS BR-14" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000704"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "hold", "Có tín hiệu dừng: dừng ngay trong 3 giây, chờ tín hiệu lại", "M-095 §5.1 n) gạch 4; SRS 3.12.11" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000705"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "position", "Đánh lái vừa phải, đưa GPU vào ô dọc trục tàu bay", "M-095 §5.2.4; ch.7 lưu ý khi di chuyển 3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000706"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "stop", "Phanh nhẹ, dừng hẳn khi GPU nằm trong ô", "M-095 §3.4; §5.1 b); ch.7" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000707"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "park", "Về N, cài phanh tay, ngồi yên ở ghế lái", "M-095 §3.4; §5.1 v)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000801"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "observe", "Dừng hẳn trước ô, quan sát hai bên và phía sau qua gương" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000802"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "reverse", "Đạp giữ phanh, chuyển R khi xe đã dừng hẳn" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000803"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "release", "Nhả phanh tay" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000804"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "back", "Lùi thật chậm thẳng vào ô", "M-095 §8.2.1; §3.3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000805"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "follow", "Trả lái từ từ cho xe đi theo dolly, giữ góc gập nhỏ" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000806"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "align", "Lệch / gập góc: dừng, D tiến chỉnh rồi R lùi lại (tối đa 2 lần)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000807"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "park", "Dolly nằm trọn trong ô, thẳng hàng: dừng hẳn, về N, cài phanh tay", "M-095 §3.4; §5.2.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000901"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "reverse", "NỐI · Quan sát gương, về R, nhả phanh tay" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000902"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "approach", "Lùi chậm tới càng, dừng khi móc sát vòng càng" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000903"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "leave-cab", "N, phanh tay, tắt máy; xuống xe, chèn bánh xe" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000904"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "hitch", "Rút chốt, đặt vòng càng vào móc, cắm chốt", "M-095 §3.5; Phụ lục 3 §3.5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000905"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "uld", "Kiểm tra chốt khoá ULD trên dolly", "M-095 §5.2.2; Phụ lục 3 §3.3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000906"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "dolly-brake-off", "Nhả phanh tay dolly" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000907"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "board", "Cất chèn bánh, lên xe, nổ máy, N + phanh tay" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000908"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "secure", "THÁO · N, phanh tay, tắt máy; xuống xe, chèn bánh" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000909"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "dolly-secure", "Cài phanh tay dolly, chèn bánh dolly" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000910"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "unhitch", "Rút chốt, nhấc vòng càng khỏi móc, cắm chốt lại" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000911"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "pull-away", "Cất chèn bánh, lên xe, tiến tách ~2 m, N + phanh tay" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001001"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "start", "Kiểm tra đoàn xe; đạp phanh, vào D, nhả phanh tay, tăng ga từ từ", "M-095 §3.2; §5.1 j)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001002"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "leave-yard", "Ra khỏi bãi GSE ≤ 10 km/h, vào đường nối, cua rộng", "M-095 §5.1 f); SRS BR-14" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001003"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "crossing", "Tới X1: dừng đúng vạch dừng, chờ tàu bay lăn qua hẳn", "M-095 §5.1 e), f)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001004"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "road", "Hết tàu bay: qua chỗ cắt không dừng, chạy trên SVC-1 ≤ 20 km/h trong làn", "M-095 §5.1 e), g); §5.2.2; SRS BR-14" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001005"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "approach", "Tới khu phục vụ tàu bay: giảm tốc, không đi dưới thân, cánh tàu bay", "M-095 §5.2.2; §5.1 h), i)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001006"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "stop", "Nhả ga, phanh êm, dừng thẳng đoàn xe ở điểm chờ ngoài vạch đỏ", "M-095 §5.1 g); §5.2.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001007"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "park", "Về N, cài phanh tay, giữ máy nổ, ngồi lại ghế lái" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001101"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "task", "Đọc phiếu nhiệm vụ, xác nhận trạng thái an toàn", "M-096 §2.4.3 – 2.4.4; §2.5.1; §7.4 tr.7-5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001102"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "underbody", "Kiểm tra gầm xe và khoang động cơ", "M-096 §7.1; §7.3 tr.7-1 – 7-2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001103"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "fluids", "Kiểm tra dầu động cơ và nước làm mát khi máy nguội", "M-096 §7.1; §7.4 tr.7-4 – 7-5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001104"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "exterior", "Kiểm tra ngoại thất, 4 lốp và thiết bị an toàn", "M-096 §2.3.2.7; §7.1; §7.3; §7.4 tr.7-3, 7-6" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001105"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "hydraulic", "Kiểm tra mức dầu và đường ống thủy lực", "M-096 §2.3.2.9, §2.3.2.11; §7.1 tr.7-1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001106"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "cabin", "Lên cabin, nhận biết điều khiển, bật điện đọc màn hình (không đề)", "M-096 §2.4.1 – 2.4.12; §2.5.1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001107"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "electric", "Thử còi, đèn, gạt mưa, bàn đạp; trả điện OFF, xuống xe", "M-096 §2.4.1, §2.4.12; §7.3 tr.7-3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001108"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "select-bar", "Đọc nhãn, chọn cần kéo dùng cho A320", "M-096 §12.3.1; §12.4.1; §12.6 tr.12-11" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001109"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "bar-body", "Kiểm tra thân cần và hai đầu nối", "M-096 §12.3.3 – 12.3.5; §12.5.1 – 12.5.2; §12.6" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001110"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "shear-pin", "Kiểm tra chốt cắt và chốt dẫn hướng", "M-096 §12.3.6; §12.5.3; §12.6" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001111"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "spare-pin", "Kiểm tra chốt dự phòng (số lượng, chủng loại)", "M-096 §12.6 tr.12-11" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001112"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "bar-hydraulic", "Kiểm tra thủy lực nâng hạ và 2 bánh cần", "M-096 §12.3.4 tr.12-5; §12.5.2; §12.6" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001113"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "report", "Báo hư hỏng (đối tượng, vị trí, loại)", "M-096 §7.3; §7.4 tr.7-6; §12.6; SRS §3.12.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001114"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "conclude", "Kết luận riêng xe và cần, bàn giao trạng thái", "M-096 §7.1, §7.3 – 7.4, §12.6; SRS §3.12.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001201"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "ready", "Xác nhận xe đã kiểm tra đạt, được phép khởi động", "M-096 ch.10, tr.10-1; SRS BR-13" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001202"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "board", "Thu chèn bánh khi máy còn tắt, lên ghế lái, thắt dây", "SRS §3.11.1; M-096 §2.3.2.2, §7.3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001203"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "brake-gear", "Xác nhận phanh tay ON và cần số N", "M-096 §2.5.1 gạch 1 – 2, tr.2-20" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001204"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "isolator", "Bật công tắc cắt mát (21) sang ON", "M-096 §2.4.12, tr.2-20" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001205"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "key-on", "Xoay khoá điện (17) sang ON, đọc đèn và màn hình", "M-096 §2.5.1 gạch 3, tr.2-20; §2.4.5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001206"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "start", "Đề START không quá 30 giây, thả tay khi máy nổ", "M-096 §2.5.1 gạch 4 và lưu ý, tr.2-20 – 2-21" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001207"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "warm-up", "Để máy chạy không tải hâm nóng, không đạp ga", "M-096 §2.5.1 gạch 5, tr.2-20" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001208"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "gauges", "Kiểm tra đèn báo và đồng hồ sau khi nổ máy", "M-096 §2.5.1; §2.4.5, §2.4.7; ch.10 tr.10-1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001209"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "observe", "Quan sát tiếng máy, rung và khí xả ở không tải", "M-096 §7.1 (khoang động cơ c, e); §7.3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001210"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "handover", "Kết luận sẵn sàng, bàn giao sang bài chạy xe", "M-096 §2.5.1; §2.5.2; trạng thái vào S03" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001301"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "gauges", "Đọc bảng đồng hồ: tốc độ, số, phanh tay, chế độ lái", "M-096 §2.4.2 – 2.4.6; §2.5.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001302"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "mode", "Chọn chế độ lái 2 bánh trước cho đường công vụ", "M-096 §2.5.2; §2.4.6" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001303"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "start", "Đạp giữ phanh, vào số tiến, nhả phanh tay, tăng ga từ từ", "M-096 §2.5.3; §2.5.2 lưu ý" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001304"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "brake-test", "Chạy thẳng tới khoảng 20 km/h, phanh dừng êm đúng vạch thử phanh", "M-096 §8.1.2 b); §2.5.5; SRS Table 26" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001305"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "four-wheel", "Dừng hẳn, chọn 4 bánh, chạy thử ngắn, dừng, trả về 2 bánh trước", "M-096 §2.5.2; §2.4.6; SRS Table 26" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001306"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "curve", "Qua khúc cua phải bằng 2 bánh trước, giữ trong làn", "M-096 §8.1.2 a); §2.5.3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001307"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "crab", "Tránh cọc chắn bằng cua bò, rồi trả về 2 bánh trước", "M-096 §2.5.2 (chướng ngại phía trước); §2.4.6" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001308"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "reverse", "Dừng hẳn ở đầu làn lùi, vào số lùi, lùi thẳng giữa hai hàng cọc", "M-096 §2.5.4; §2.4.3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001309"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "park-reverse", "Lùi hết làn, phanh dừng, về N, cài phanh tay", "M-096 §2.5.5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001310"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "return", "Chạy về đích bằng 2 bánh trước, dừng hướng vào bãi, N, phanh tay", "M-096 §2.5.3; §2.5.5; trạng thái vào S04" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001401"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "confirm", "Xác nhận ô đỗ được giao và đường vào", "M-096 §2.5.2 – 2.5.3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001402"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "start", "Giữ phanh, nhả phanh tay, vào số tiến, tăng ga từ từ", "M-096 §2.5.3, tr.2-21" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001403"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "align", "Tiến chậm, căn xe thẳng giữa ô", "M-096 §2.5.3; ch.10 lưu ý f)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001404"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "stop", "Nhả ga, từ từ phanh chân dừng hẳn trong ô", "M-096 §2.5.5 dòng 1, tr.2-22" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001405"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "neutral", "Giữ phanh chân, trả cần số về N", "M-096 §2.5.5 dòng 2, tr.2-22" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001406"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "parking-brake", "Cài phanh tay ON, rồi mới nhả phanh chân", "M-096 §2.5.5 dòng 3; §2.4.4" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001407"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "key-off", "Tắt khoá điện (17) về OFF, xác nhận máy dừng", "M-096 §2.5.5 dòng 4; §2.4.12" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001408"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "isolator", "Xuống xe, ngắt công tắc cắt mát (21) ở hông phải", "M-096 §2.5.5 dòng cuối; §2.4.12" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001409"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "chocks", "Lấy 2 chèn trên giá, đặt trước và sau bánh sau trái", "SRS Table 26; M-096 ch.10, tr.10-1 – 10-2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001501"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "check-bar", "Xuống xe kiểm tra cần kéo đã khoá chắc vào chốt đuôi" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001502"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "mode", "Khi xe đang dừng, chọn lái 2 bánh trước (không dùng cua bò)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001503"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "depart", "Bật đèn xoay, vào số, nhả phanh tay, đi theo luồng ≤ 25 km/h" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001504"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "crossing", "Tới giao cắt vệt lăn: giảm tốc / dừng nhường tàu bay", "M-096 §8.2.2 b mục 1; M-095 §5.1 e)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001505"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "crosswalk", "Dừng nhường luồng hành khách, không cắt ngang", "M-096 §8.2.2 b mục 1; M-095 §5.1 h)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001506"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "curve", "Vào khúc cua hẹp với góc rộng, cần kéo không quét vật cản", "M-096 §2.2; §9.1; M-095 §5.1 f)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001507"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "brake-test", "Trước vạch 7,5 m: nhích chậm, đạp phanh thử hiệu lực", "M-096 §8.2.2 b mục 2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001601"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "brake-test", "Nhích chậm, thử phanh trước vạch 7,5 m" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001602"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "park-6m", "Tiến vào cách càng mũi ~6 m, về N, phanh tay", "M-096 §8.2.2 b mục 2; ch.10" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001603"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "fit-bar", "Lắp cần vào càng mũi, kiểm tra chốt ngắt lái" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001604"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "board", "Lên xe, cất chèn bánh, chờ cầu hành khách rút" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001605"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "approach", "Tiến rất chậm vào vòng móc (dưới 5 km/h)", "M-096 §8.3.2 b; §8.5.2; §8.6" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001606"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "couple", "Phanh tay ON, báo đã nối, cài chốt kéo", "M-096 §8.3.2 c; §8.3.1 f" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001701"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "check", "Kiểm tra trước khi đẩy", "M-096 §8.5.2; §8.6 bước 1, 3, 4; §2.5.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001702"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "signal", "Chờ tín hiệu, giữ xe đứng yên", "M-096 §8.5.3 bước 2 – 5; SRS BR-15" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001703"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "start", "Nhả phanh tay, vào số tiến, đi chậm", "M-096 §8.5.3 bước 7, 8; SRS BR-14" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001704"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "straight", "Đẩy thẳng theo vạch dẫn", "M-096 §8.5.3 bước 13 – 17; §8.6 lưu ý" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001705"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "curve", "Vào cua: đánh lái nhẹ và đều", "M-096 §8.5.3 bước 15, 16, 18; SRS 3.12.6 (TOW_ANGLE)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001706"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "stop", "Giảm tốc, dừng đúng mốc dừng", "M-096 §8.5.3 bước 19, 20; SRS 3.12.6 (STOP_POSITION)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001707"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "park", "Về số N, cài phanh tay", "M-096 §8.5.3 bước 21" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001708"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "calls", "Báo hiệu lệnh kết thúc cho tổ bay", "M-096 §8.5.3 bước 22 – 26" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001801"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "check", "Kiểm tra trước khi kéo", "M-096 §8.6 bước 1 – 3; §2.5.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001802"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "route", "Xem tuyến kéo và mốc dừng" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001803"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "signal", "Chờ tín hiệu, giữ xe đứng yên", "M-096 §8.6 bước 5 – 7; SRS BR-15" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001804"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "start", "Nhả phanh tay, vào số tiến, đi chậm", "M-096 §8.6 bước 8, 9; SRS BR-14" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001805"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "straight", "Kéo thẳng theo vạch dẫn", "M-096 §8.6 bước 11 – 17 và lưu ý" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001806"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "curve", "Vào cua nhẹ bằng 2 bánh trước", "M-096 §2.5.2; §8.6 bước 9, 15, 18" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001807"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "stop", "Dừng đúng mốc, về N, cài phanh tay", "M-096 §8.6 bước 19 – 21; SRS 3.12.6 (STOP_POSITION)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001808"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "calls", "Báo hiệu lệnh kết thúc cho tổ bay" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001901"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "l01-check", "Xác nhận xe đã giữ và cần đúng loại", "M-096 §12.6; §8.4.2; SRS §3.12.5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001902"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "l02-open", "Mở chốt đuôi, bơm chỉnh cao vòng kéo", "M-096 §12.5.1; §8.4.2 b–c" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001903"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "l03-insert", "Đưa vòng kéo vào đúng móc sau", "M-096 §12.5.1; §8.4.2 d; SRS §3.12.5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001904"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "l04-lock", "Đóng chốt và cài khoá giữ", "M-096 §12.5.1; §8.4.2 e" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001905"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "l05-shake", "Lắc nhẹ để thử khoá", "M-096 §12.5.1, tr.12-8" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001906"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "l06-ready", "Nhận OK, sẵn sàng bàn giao", "M-096 §8.4.2 f; SRS Table 27" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001907"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "t01-permit", "Xác nhận đã dừng và được phép tháo", "M-096 §8.5.3 bước 20–26; SRS §3.12.5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001908"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "t02-detach-tug", "Tháo cần khỏi xe trước", "M-096 §12.5.1; §8.4.1 a; §8.5.3 bước 26" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001909"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "t03-move", "Đưa xe ra điểm tổ bay nhìn thấy", "M-096 §8.5.3 bước 27" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001910"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "t04-unlock", "Mở khoá đầu nối càng mũi, đỡ cần bằng bánh", "M-096 §8.4.1 b–c; §12.5.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001911"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "t05-withdraw", "Rút cần khỏi càng mũi", "M-096 §8.4.1 d; §12.5.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001912"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "t06-stow", "Đưa cần về móc đuôi xe", "M-096 §8.4.2 a–d; §8.5.3 bước 28" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001913"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "t07-lock", "Khoá móc đuôi và lắc thử", "M-096 §8.4.2 e–f; §12.5.1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001914"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "t08-handover", "Xác nhận trả lái tàu bay và bàn giao", "M-096 §8.5.3 bước 29–31" });

            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8007-000000000207"), "start", "Interior_Key", "Xoay chìa sang START, giữ đến khi máy nổ (không quá 30 giây)", true, "M-095 §3.1, tr. 3-1 – 3-2", new Guid("0199e5a0-0000-7000-8006-000000000021"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000208"), "check", null, "Kiểm tra đèn báo và đồng hồ", true, "M-095 §2.4 (tr. 2-8 – 2-10); §3.1", new Guid("0199e5a0-0000-7000-8006-000000000021"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001508"), "arrive", null, "Tới chỗ chờ trước vạch 7,5 m: dừng hẳn, N, phanh tay ON", true, "M-096 §8.2.2 b mục 2; §8.5.3 bước 30", new Guid("0199e5a0-0000-7000-8006-000000000151"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001607"), "lift-wheels", null, "Nâng hết bánh cần kéo", true, "M-096 ch.10; §8.3.1 f", new Guid("0199e5a0-0000-7000-8006-000000000161"), (short)7 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000207"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000208"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001508"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001607"));

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000101"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F4D-01", "Đi quanh xe, quan sát gầm xe và khoang động cơ để tìm vết rò rỉ dầu động cơ, dầu hộp số, nhiên liệu, nước làm mát.", "M-095 §4.1 (khoang động cơ a; hệ thống truyền động a); §4.3 gạc…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000102"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F4D-02", "Kiểm tra tình trạng 4 lốp (rách, phồng, xẹp) và chèn bánh có đủ, đặt đúng chỗ. Thiếu chèn bánh thì lấy chèn bánh đặt vào bánh xe.", "M-095 §4.1 (tình trạng lốp); §4.3 gạch 2; §5.1 u) (vật chèn bán…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000103"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F4D-03", "Kiểm tra bình chữa cháy trên xe có đủ và còn dùng được.", "M-095 §4.1 gạch 1 (thiết bị PCCN); ch.7 (không có đủ thiết bị p…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000104"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F4D-04", "Kiểm tra nước làm mát ở bình nước phụ: F4D dùng bình nhựa màu trắng, mức phải nằm giữa vạch max và min. Thiếu thì châm đến giữa hai vạch, không châm quá vạch Max. Chỉ mở nắp két nước khi máy nguội; nước có màu lạ hoặc váng nhớt thì báo cáo.", "M-095 §4.4 (kiểm tra mức nước làm mát, phần xe F4D)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000105"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F4D-05", "Quan sát ngoài cabin: gương vỡ, kính biến dạng, gạt mưa hỏng. Lên xe, chỉnh gương chiếu hậu trái và phải cho đúng tầm nhìn.", "M-095 §4.4 (tình trạng ngoài của cabin); §4.3 gạch 3" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000106"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F4D-06", "Bật khoá điện, không khởi động máy. Quan sát bảng đèn báo, đọc đồng hồ nhiên liệu (số 14) và đèn gần hết nhiên liệu (số 11).", "M-095 §2.4; §4.3 gạch 4 (phần đèn báo), gạch 5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000107"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F4D-07", "Thử còi, xi-nhan trái và phải, đèn pha / cốt, đèn nhận biết (đèn xoay, công tắc số 16) và gạt mưa (công tắc số 19).", "M-095 §4.1 (đèn chiếu sáng, còi, gạt mưa, đèn nhận biết); §4.3…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000108"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F4D-08", "Kiểm tra phanh khi máy tắt (giữ số N, phanh tay cài): đạp bàn đạp phanh để cảm nhận hành trình tự do (khoảng 1–2 cm); kéo thêm cần phanh tay để cảm nhận độ căng (kéo hết vẫn kéo thêm được là phanh không ăn, căng không kéo được là bó phanh). Làm quen chân ga và vị trí cần số D, L, N, R (không chuyển số). Tắt khoá điện.", "M-095 §4.4 (kiểm tra phanh ngoài khu vực thử; hành trình tự do…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000109"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F4D-09", "Báo hư hỏng tìm được (nút Báo hư hỏng). Hư hỏng khắc phục được thì khắc phục trước (bước 2, 4 hoặc 5). Kết luận tình trạng xe: \"đủ điều kiện\" hoặc \"không hoạt động\" (treo thẻ, báo cáo). Xuống xe.", "M-095 §5.2.1 mục 4 (\"Xe hư hỏng phải được treo thẻ Không hoạt đ…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000201"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F4D-01", "Khi máy còn tắt: thu chèn bánh, cất vào vị trí để chèn trên xe. Lên xe, ngồi vào ghế lái, thắt dây an toàn.", "M-095 §5.1 u) (vật chèn bánh để ở vị trí thuận lợi để sử dụng);…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000202"),
                columns: new[] { "check_key", "highlight_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F4D-02", null, "Kiểm tra cần số ở N và phanh tay đã cài.", "M-095 §3.1 (\"Cần điều khiển số ở vị trí trung gian N\", \"Phanh t…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000203"),
                columns: new[] { "check_key", "highlight_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F4D-03", null, "Ấn chìa khoá vào hết trong khoá điện, xoay ¼ vòng theo chiều kim đồng hồ (ON). Một số đèn tín hiệu sáng; chờ khoảng 5–10 giây đến khi đèn báo hâm nóng động cơ (xông) tắt.", "M-095 §3.1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000204"),
                columns: new[] { "check_key", "highlight_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F4D-04", null, "Xoay tiếp chìa khoá theo chiều kim đồng hồ sang START để khởi động. Máy nổ thì thả tay, chìa khoá tự trả về vị trí ON. Không giữ ở START quá 30 giây.", "M-095 §3.1; §3.1 lưu ý 1" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000205"),
                columns: new[] { "check_key", "highlight_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F4D-05", null, "Nếu máy không nổ: xoay chìa khoá ngược chiều kim đồng hồ về vị trí tắt, chờ ít nhất 20 giây rồi làm lại bước 3 và 4.", "M-095 §3.1 lưu ý 2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000206"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F4D-06", "Kiểm tra đèn báo và đồng hồ sau khi nổ máy: đèn áp suất nhớt (3) và đèn sạc ắc-quy (4) phải tắt; đèn nhiệt độ nước (2), lọc tách nước (12), lọc gió (13) không sáng; đèn phanh tay (10) vẫn sáng vì phanh tay đang cài. Đọc nhiệt độ nước và áp suất nhớt trên màn hình (15), nhiệt độ dầu hộp số (1), mức nhiên liệu (14). 8. Kiểm tra tĩnh khi máy nổ (giữ số N, phanh tay cài): đạp bàn đạp phanh, cảm nhận lực đạp nhẹ hơn lúc máy tắt (trợ lực hoạt động); đánh lái sang hai phía rồi trả về giữa, lực tác động nhẹ. 9. Kết luận. Bình thường: giữ máy nổ, số N, phanh tay cài, ngồi yên ở ghế lái chờ di chuyển. Có đèn cảnh báo sáng (2 hoặc 3) hay tiếng kêu lạ: tắt máy ngay, báo cáo, không vận hành xe.", "M-095 ch.7 mục \"Không được\" gạch 1, 2 (không tiếp tục nổ máy kh…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000301"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F4D-01", "Trước khi chạy, đọc đèn báo và đồng hồ: máy nổ ổn định, không đèn cảnh báo nào sáng, số đang ở N, đèn phanh tay sáng. Nhắc lại thứ tự khởi hành tiến.", "M-095 §2.4 (đèn báo và đồng hồ); §3.2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000302"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F4D-02", "Chạy tiến: đạp giữ phanh chân, chuyển cần số sang D (trên sân bằng phẳng chỉ dùng số D), ấn nút trên đầu cần phanh tay và hạ cần xuống để nhả phanh tay, nhả phanh chân, từ từ tăng ga ra làn tập. Chỉ dùng chân phải cho cả ga và phanh.", "M-095 §3.2 (cách đi tiến; số D trên sân bằng phẳng; lưu ý chỉ d…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000303"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F4D-03", "Chạy thẳng khoảng 30 m rồi thử phanh: nhả ga, đạp phanh chân từ từ cho xe dừng êm đúng vạch dừng. Xe dừng thẳng, không chúi đầu đột ngột.", "M-095 §3.4 (“từ từ đạp phanh chân để xe dừng lại”); M-095 ch.7…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000304"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F4D-04", "Thử số L khi xe còn đứng yên: giữ phanh chân, chuyển D sang L rồi về D. Số L (số tiến thứ hai) chỉ dùng khi kéo hàng nặng hoặc lên, xuống dốc; sân bằng phẳng không dùng L, tốc độ tối đa ở L thấp hơn ở D.", "M-095 §3.2 (số L chỉ dùng khi kéo hàng nặng hoặc lên, xuống dốc)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000305"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F4D-05", "Nhả phanh, chạy tiếp tới khúc cua phải: giảm ga trước khi vào cua, đánh lái đều và liên tục, không phanh gấp trong cua, giữ xe trong làn 4 m, không chạm cọc tiêu. Tốc độ qua cua không quá 5 km/h.", "M-095 ch.7 lưu ý khi di chuyển 3 (không đánh lái, phanh gấp); 5…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000306"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F4D-06", "Ra khỏi cua, dừng hẳn trước đầu làn lùi. Chỉ khi xe đã dừng hẳn mới đổi sang số lùi R; đổi số khi xe còn chạy thì mô phỏng từ chối và báo “Dừng hẳn xe trước khi đổi hướng”.", "M-095 §3.3 (cách đi lùi); M-095 ch.7 lưu ý khi di chuyển 5 (đổi…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000307"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F4D-07", "Lùi thẳng giữa hai hàng cọc: ấn nút đầu cần phanh tay và hạ cần xuống, nhả phanh chân, từ từ tăng ga. Tốc độ lùi không quá 5 km/h (xe bị giới hạn 8 km/h ở số R). Nhìn qua gương và theo vạch, chỉnh lái nhỏ; đèn lùi và còi báo lùi tự bật.", "M-095 §3.3 (đi lùi: số R, nhả phanh tay, nhả phanh chân, từ từ…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000308"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F4D-08", "Lùi hết 20 m, từ từ phanh dừng hẳn. Về số N, kéo cần phanh tay cài lại. Chưa tắt máy (tắt máy là việc của S04-F4D-DungDoTatMay).", "M-095 §3.4 (phanh chân dừng xe, về N, cài phanh tay)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000309"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F4D-09", "Nhả phanh tay, vào số D, chạy tiến chậm về làn quay về, dừng cách dãy ô đỗ khoảng 20 m, đầu xe hướng vào bãi. Về N, cài phanh tay, giữ máy nổ, ngồi lại ghế lái.", "M-095 §3.2 và §3.4; trạng thái kết thúc khớp trạng thái bắt đầu…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000401"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F4D-01", "Đạp giữ phanh chân, chuyển cần số sang D. Ấn nút trên đầu cần phanh tay và hạ cần xuống để nhả phanh tay. Nhả phanh chân, từ từ đạp ga cho xe đi chậm vào bãi (≤ 5 km/h, giá trị thử nghiệm). Chỉ dùng chân phải cho cả ga và phanh. Trời tối, mưa hoặc sương mù: bật đèn cốt và đèn xoay trước khi chạy.", "M-095 §3.2 (cách đi tiến và lưu ý dùng một chân phải); ch.7 lưu…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000402"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F4D-02", "Quan sát phía trước và hai bên qua gương, xác định ô đỗ quy định và khoảng trống với thiết bị đang đỗ hai bên.", "M-095 §5.1 c) (tránh va chạm với phương tiện khác); §5.1 y) (đỗ…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000403"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F4D-03", "Lái xe thẳng vào giữa ô, giữ xe nằm trong vạch, không chạm thiết bị hai bên.", "M-095 §5.2.2 (dừng / đỗ gọn gàng tại vị trí tập kết, ngoài vạch…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000404"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F4D-04", "Nhả ga, từ từ đạp phanh chân để xe dừng hẳn trong ô. Không phanh gấp, không dùng phanh tay để hãm xe.", "M-095 §3.4 (\"Từ từ đạp phanh chân để xe dừng lại\"); ch.7 lưu ý…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000405"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F4D-05", "Trả cần số về N.", "M-095 §3.4 (\"Trả cần số về vị trí trung hoà N\")" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000406"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S04-F4D-06", "Ấn nút trên đầu cần phanh tay và kéo cần lên để gài phanh tay." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000407"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F4D-07", "Tắt đèn cốt và đèn xoay nếu đang bật. Xoay khoá điện về vị trí tắt máy, rút chìa khoá.", "M-095 §3.4 (\"Xoay công tắc khóa điện chính … về vị trí tắt máy\"…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000408"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F4D-08", "Tháo dây an toàn, xuống xe, đặt chèn bánh vào bánh xe.", "M-095 §5.2.2 (\"Đóng chèn, cài phanh tay khi rời khỏi xe\"); §5.1…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000501"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S05-F4D-01", "Dừng chờ ngoài vạch đỏ đến khi nhân viên xi-nhan ra tín hiệu cho phép vào khu vực phục vụ.", "M-095 §5.1 n); §5.2.2 b mục 3 (nhận tín hiệu từ nhân viên xi-nh…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000502"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S05-F4D-02", "Về D, nhả phanh tay, vào khu vực phục vụ với tốc độ ≤ 5 km/h. Không đi dưới thân, cánh hay động cơ tàu bay.", "M-095 §5.2.2 (tốc độ 5 km/h); §5.1 i); ch.7 Nghiêm cấm mục 2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000503"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S05-F4D-03", "Tiếp cận xe nâng hàng theo kiểu đã chọn, theo tín hiệu tay. TIẾN: đi thẳng tới. LÙI: dừng hẳn, quan sát phía sau, về R rồi lùi chậm đưa dolly về phía xe nâng.", "M-095 §8.2.1; §5.2.2 b mục 3; ch.7 mục 5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000504"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S05-F4D-04", "Nếu mất tín hiệu (nhân viên xi-nhan khuất tầm nhìn): dừng ngay, chờ có tín hiệu lại mới đi tiếp.", "M-095 §5.2.2 b mục 3 (dừng tiếp cận khi không quan sát thấy tín…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000505"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S05-F4D-05", "Dừng đúng điểm trước xe nâng hàng theo tín hiệu dừng, về N, cài phanh tay." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000601"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S06-F4D-01", "Chờ ở điểm chờ ngoài vạch đỏ. Quan sát: tàu bay đã dừng hẳn, chèn bánh, động cơ tắt, đèn chống va chạm tắt; xe băng chuyền đã áp vào tàu bay và đứng yên. Trong lúc chờ, nhân viên bốc xếp lấy chèn chóp trên moóc; giữ xe đứng yên đến khi họ ra xa.", "M-095 §5.1 n) (chỉ tiếp cận khi tàu bay đã dừng hẳn, chèn bánh,…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000602"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S06-F4D-02", "Nhận tín hiệu tiếp cận từ nhân viên xi-nhan. Đạp giữ phanh chân, chuyển D, nhả phanh tay.", "M-095 §5.2.2 mục 3 (\"Nhận tín hiệu từ nhân viên xi-nhan và tiếp…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000603"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S06-F4D-03", "Tiếp cận chậm (≤ 5 km/h) theo hướng song song với thân tàu bay, moóc vuông góc với băng chuyền. Luôn quan sát chướng ngại vật; không đi dưới thân, cánh tàu bay.", "M-095 §5.2.2 mục 3 (tốc độ không quá 5 km/h; trolly tiếp cận so…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000604"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S06-F4D-04", "Không thấy tín hiệu, hoặc nhân viên xi-nhan ra tín hiệu dừng: dừng ngay (trong 3 giây), chờ có tín hiệu lại.", "M-095 §5.2.2 mục 3 (\"Dừng tiếp cận khi không quan sát thấy tín…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000605"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S06-F4D-05", "Theo tín hiệu, phanh chân nhẹ để dừng hẳn khi cửa moóc cách đầu băng chuyền 10–15 cm.", "M-095 §5.2.2 mục 3 (\"cửa trolly cách đầu băng 10-15cm\"); §3.4" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000606"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S06-F4D-06", "Về N, cài phanh tay. Ra tín hiệu sẵn sàng cho nhân viên vận hành xe băng chuyền.", "M-095 §3.4; §5.1 v); §5.2.2 mục 5 (\"Sau khi tiếp cận xe băng ch…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000607"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S06-F4D-07", "Ngồi yên ở ghế lái trong lúc bốc xếp (rút gọn trong mô phỏng). Không rời xe khi máy đang nổ." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000608"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S06-F4D-08", "Khi có tín hiệu rời đi: đạp giữ phanh, chuyển D, nhả phanh tay, rời khỏi xe băng chuyền ≤ 5 km/h theo hướng chỉ dẫn, ra điểm chờ ngoài vạch đỏ.", "M-095 §5.2.2 mục 5 (\"Rời khỏi xe băng chuyền với tốc độ không q…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000609"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S06-F4D-09", "Dừng hẳn ngoài vạch đỏ, về N, cài phanh tay.", "M-095 §3.4; §5.2.2 (đỗ ngoài vạch đỏ, không cản trở tàu bay và…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000701"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F4D-01", "Chờ ở điểm chờ ngoài vạch đỏ phía sau tàu bay. Quan sát: tàu bay đã dừng hẳn, đã chèn bánh, động cơ tắt. Đèn chống va chạm còn nháy thì tiếp tục giữ xe đứng yên đến khi tắt hẳn.", "M-095 §5.1 n) gạch 1 (\"Chỉ được phép tiếp cận khi tàu bay đã dừ…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000702"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F4D-02", "Nhận tín hiệu tiếp cận của nhân viên vận hành thiết bị cấp điện. Đạp giữ phanh chân, chuyển D, nhả phanh tay.", "M-095 §5.1 n) gạch 4 (phải có người hướng dẫn khi tiếp cận tàu…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000703"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F4D-03", "Tiếp cận từ phía sau tàu bay theo vạch dẫn, đi vòng bên ngoài đầu cánh, tốc độ ≤ 5 km/h, không tăng tốc hoặc phanh đột ngột. Không đi dưới thân, cánh, động cơ; không cắt qua phía trước mũi tàu bay.", "M-095 §5.2.4 (\"Tiếp cận vị trí phục vụ từ phía sau tàu bay sau…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000704"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F4D-04", "Không thấy tín hiệu, hoặc người hướng dẫn ra tín hiệu dừng: dừng ngay (trong 3 giây), chờ có tín hiệu lại.", "M-095 §5.1 n) gạch 4; SRS 3.12.11 (dừng trong 3 giây)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000705"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F4D-05", "Tạo góc cua hợp lý, đánh lái vừa phải để moóc không gập góc, đưa GPU vào ô: thân GPU dọc theo trục tàu bay, ngoài càng mũi khoảng 3 m, cách trục giữa khoảng 3 m. Xe đầu kéo nằm phía trước GPU, ngoài thân tàu bay.", "M-095 §5.2.4 (\"Tạo 1 góc cua hợp lý để GPU đỗ theo dọc trục giữ…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000706"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F4D-06", "Theo tín hiệu dừng, phanh chân nhẹ để dừng hẳn khi GPU nằm trong ô. Không dùng phanh tay để hãm khi xe chưa dừng.", "M-095 §3.4; §5.1 b); ch.7 lưu ý khi di chuyển 4" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000707"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F4D-07", "Về N, cài phanh tay. Ngồi yên ở ghế lái, báo đã đặt GPU vào vị trí. Tháo moóc và dựng càng GPU làm ở S09-F4D (chế độ THÁO), sau khi tắt máy.", "M-095 §3.4; §5.1 v); ch.7 Nghiêm cấm 3; §5.2.4 (càng moóc điện…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000801"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S08-F4D-01", "Dừng hẳn trước ô. Quan sát hai bên và phía sau qua gương chiếu hậu, xác định ô đỗ và khoảng trống hai bên." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000802"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S08-F4D-02", "Đạp giữ phanh chân, chỉ chuyển cần số sang R khi xe đã dừng hẳn." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000803"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S08-F4D-03", "Nhả phanh tay." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000804"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S08-F4D-04", "Nhả phanh chân, lùi thật chậm (≤ 5 km/h, giá trị minh hoạ). Đánh lái ngược chiều để đưa đuôi dolly về phía ô: muốn dolly lệch sang trái thì đánh lái sang phải và ngược lại.", "M-095 §3.3; §8.2.1 (kéo 01 dolly di chuyển lùi)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000805"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S08-F4D-05", "Khi dolly đã bắt đầu vào hướng ô: trả lái từ từ cho xe đi theo dolly, giữ góc gập nhỏ. Không đánh lái hoặc phanh gấp." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000806"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S08-F4D-06", "Nếu dolly lệch quá hoặc gập góc: dừng hẳn, về D, tiến lên một đoạn cho xe và dolly thẳng lại, dừng hẳn, về R rồi lùi lại. Được chỉnh tối đa 2 lần." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000807"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S08-F4D-07", "Khi dolly đã nằm trọn trong ô và gần thẳng hàng với xe: đạp phanh dừng hẳn, về N, cài phanh tay.", "M-095 §3.4; §5.2.2 (đỗ gọn tại vị trí tập kết, ngoài vạch đỏ)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000901"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S09-F4D-01", "Quan sát phía sau qua gương, chỉ chuyển sang R khi xe đã dừng hẳn, nhả phanh tay." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000902"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S09-F4D-02", "Lùi thật chậm đến càng dolly, dừng hẳn khi móc kéo thẳng hàng và sát vòng càng." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000903"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S09-F4D-03", "Về N, cài phanh tay, tắt máy và rút chìa trước khi rời ghế lái. Xuống xe, đặt chèn bánh cho xe." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000904"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F4D-04", "Xuống xe: rút chốt chặn, đặt vòng càng dolly vào móc kéo, cắm chốt chặn lại và lắc kiểm tra chốt đã vào hết.", "M-095 §3.5 Móc kéo; Phụ lục 3 §3.5" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000905"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F4D-05", "Kiểm tra chốt khoá ULD trên dolly đã nâng (ULD bị giữ chặt).", "M-095 §5.2.2 (kiểm tra thẻ mâm, lưới chằng, chốt dolly); Phụ lụ…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000906"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S09-F4D-06", "Nhả phanh tay dolly (nhấc càng khỏi vị trí phanh)." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000907"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S09-F4D-07", "Cất chèn bánh của xe, lên xe, khởi động lại, giữ xe đứng yên ở N với phanh tay cài. THÁO" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000908"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S09-F4D-08", "Kiểm tra xe đã dừng hẳn, về N, cài phanh tay; tắt máy, rút chìa trước khi rời ghế lái. Xuống xe, đặt chèn bánh cho xe." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000909"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S09-F4D-09", "Cài phanh tay dolly (rơ-moóc GPU thì dựng càng để phanh có hiệu lực) và đặt chèn bánh cho dolly." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000910"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S09-F4D-10", "Rút chốt chặn, nhấc vòng càng ra khỏi móc kéo, cắm chốt chặn lại vào móc." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000911"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S09-F4D-11", "Cất chèn bánh của xe, lên xe, khởi động, về D, nhả phanh tay, tiến chậm khoảng 2 m tách khỏi càng; dừng hẳn, về N, cài phanh tay." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001001"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S10-F4D-01", "Chọn tuyến ĐI hoặc VỀ. Kiểm tra đoàn xe: dolly nối chắc, chốt chặn đã cài, phanh tay dolly đã nhả. Đạp giữ phanh chân, vào số D, nhả phanh tay, nhả phanh chân, tăng ga từ từ. Chỉ dùng số L khi kéo ULD nặng.", "M-095 §3.2; §5.1 j) (kiểm tra chốt cần kéo đã lắp chắc trước kh…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001002"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S10-F4D-02", "Ra khỏi bãi GSE chậm (không quá 10 km/h), đi giữa làn vào đường nối SVC-C1. Vào cua đủ rộng để dolly không cắt vào mép đường hay thiết bị đỗ hai bên; nhìn gương theo dõi dolly.", "M-095 §5.1 f) (giảm tốc khi vào góc cua); SRS BR-14 (vùng tốc đ…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001003"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S10-F4D-03", "Tiến tới chỗ cắt X1 với đường lăn: giảm tốc, dừng đúng vạch dừng (cách tâm chỗ cắt 17 m). Quan sát tàu bay đang lăn trên TL-A, chờ tàu bay đi qua hẳn khỏi điểm giao cắt rồi mới đi tiếp.", "M-095 §5.1 e) (tại giao điểm với đường lăn phải quan sát, dừng…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001004"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S10-F4D-04", "Khi đã hết tàu bay và nhìn hai phía rõ: nhả phanh, tăng ga đều qua chỗ cắt, không dừng giữa chỗ cắt. Sau X1 chạy trên đường công vụ SVC-1 trong làn của mình, không quá 20 km/h.", "M-095 §5.1 e), g) (không dừng, đỗ trên đường công vụ); §5.2.2 (…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001005"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S10-F4D-05", "Chạy tới khu phục vụ tàu bay: khi qua vạch đỏ giảm xuống không quá 5 km/h; không đi dưới thân, cánh, động cơ tàu bay và không cắt ngang luồng hành khách.", "M-095 §5.2.2 (5 km/h trong khu vực phục vụ tàu bay); §5.1 h), i…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001006"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S10-F4D-06", "Tới điểm chờ ngoài vạch đỏ: nhả ga, phanh êm, dừng thẳng đoàn xe trước vạch, không cản đường công vụ.", "M-095 §5.1 g); §5.2.2 (dừng ngoài vạch đỏ, không cản thiết bị k…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001007"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S10-F4D-07", "Về N, ấn nút đầu cần phanh tay và kéo cần lên cài phanh tay. Giữ máy nổ, ngồi lại ghế lái. Tuyến VỀ: làm các bước 5 → 2 theo thứ tự ngược lại (ra khỏi khu phục vụ tàu bay không quá 5 km/h → đường công vụ → chỗ cắt X1 nhường tàu bay → bãi GSE), bước 6 và 7 dừng ở ô tập kết. Ban đêm, mưa, sương mù: bật đèn cốt và đèn xoay trước khi chạy (M-095 ch.7 lưu ý khi di chuyển 1), bài luyện tập đặt điều kiện này ở môi trường của stage." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001101"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-01", "Xác nhận nhiệm vụ và trạng thái an toàn. Đọc phiếu A320; quan sát động cơ tắt, số N, phanh tay ON, chèn bánh và cần chưa nối. Chỉ xác nhận khi đúng trạng thái; giữ các trạng thái này trong suốt bài.", "M-096 §2.4.3–2.4.4; §2.5.1 (N, phanh tay); §7.4, tr.7-5 (xe trê…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001102"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-02", "Kiểm tra gầm xe và khoang động cơ. Quan sát từng vùng dưới gầm, động cơ, hộp số/cầu; tìm rò dầu, nhiên liệu, nước làm mát. Mở khoang khi máy tắt; xem dây cu-roa và cơ cấu dẫn động bằng quan sát. Có bất thường thì báo đúng vị trí ngay.", "M-096 §7.1 (khoang động cơ a,d; truyền động a); §7.3 gạch 1, tr…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001103"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-03", "Kiểm tra chất lỏng khi máy nguội. Rút thước dầu động cơ, lau, cắm lại rồi đọc mức giữa Min–Max; quan sát màu dầu. Kiểm tra nước làm mát khi máy nguội và đóng chặt nắp. Báo thiếu/bất thường; bài này không yêu cầu tự châm hay sửa. Không kiểm tra dầu hộp số theo dải HOT khi máy đang tắt.", "M-096 §7.1 (mức chất lỏng); §7.4, tr.7-4–7-5 (dầu động cơ, nước…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001104"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-04", "Kiểm tra ngoại thất, bánh xe và thiết bị an toàn. Quan sát khung/vỏ, kính, gương, đèn, gạt mưa và bình chữa cháy; kiểm tra cả 4 lốp, đo từng lốp và đối chiếu trị số quy định cho F16D. Xác nhận chèn bánh còn đúng vị trí. Báo lốp hỏng hoặc thiết bị thiếu.", "M-096 §2.3.2.7 (8,27 bar / 120 psi); §7.1; §7.3; §7.4, tr.7-3 v…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001105"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-05", "Kiểm tra hệ thống thủy lực của xe. Đọc thước mức dầu thùng thủy lực; quan sát ống cứng/mềm, các đầu nối và xy lanh để tìm rò rỉ, nứt, hỏng. Kiểm tra phần nhìn được của mạch phanh/lái. Không nới đầu nối hay bật bơm khẩn nguy để thử trong bài này.", "M-096 §2.3.2.9, §2.3.2.11; §7.1 (phanh/lái/thủy lực), tr.7-1." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001106"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-06", "Nhận biết cabin và đọc màn hình khi bật điện. Lên cabin, chỉnh gương; nhận biết ga, phanh, vô lăng, cần số, phanh tay, khóa điện, cắt mát và công tắc bơm khẩn nguy. Giữ N và phanh tay ON; bật cắt mát rồi khóa ON, không START. Đọc mức nhiên liệu, N, phanh tay và chọn các mục giải thích màn hình bên dưới.", "M-096 §2.4.1–2.4.12; §2.5.1 (ON); §7.1; §7.3; §7.4, tr.7-6." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001107"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-07", "Thử thiết bị điện và nhận biết bàn đạp. Thử riêng còi, xi-nhan trái/phải, đèn cốt/pha, đèn nhận biết và gạt mưa; quan sát phản hồi của từng thiết bị, sau đó trả OFF. Nhận biết chân ga; ấn bàn đạp phanh để kiểm tra hành trình tự do, giữ phanh tay cài và số N. Kết thúc: khóa OFF rồi cắt mát OFF; xuống xe.", "M-096 §2.4.1, §2.4.12; §7.1; §7.3, tr.7-3; §7.4, tr.7-4 (hành t…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001108"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-08", "Chọn đúng chủng loại cần kéo. Đọc nhãn/chủng loại tàu bay phục vụ trên từng cần, đối chiếu phiếu A320. Chọn HYDRO TOWA320S20RH1; không suy từ màu sơn hay kích thước. Cần HYDRO TOWUNIV4S20RH1 có danh sách tàu bay thân rộng, không có A320, nên không được chọn cho nhiệm vụ này.", "M-096 §12.3.1, tr.12-3; §12.4.1, tr.12-5; §12.6, tr.12-11 (đúng…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001109"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-09", "Kiểm tra thân cần và hai đầu nối. Quan sát toàn thân, vòng móc phía xe, đầu móc càng mũi và cơ cấu khóa: không nứt, biến dạng, mòn/hỏng rõ ràng; xem chốt móc xe và xích giữ chốt. Kiểm tra khóa của cần khi rời tải; không đưa cần vào móc xe hay càng tàu bay.", "M-096 §2.3.2.3; §12.3.3–12.3.5; §12.5.1–12.5.2; §12.6, tr.12-10…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001110"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-10", "Kiểm tra chốt cắt và chốt dẫn hướng. Mở góc nhìn đầu cần; xác định đúng chốt cắt bảo vệ và chốt dẫn hướng. Kiểm tra chốt có mặt, nguyên vẹn và đúng chủng loại của cần. Đọc giải thích: chốt cắt bảo vệ kết cấu khi quá tải; không thay bằng bu-lông/chốt tùy ý, không rút hay thay chốt trong bài.", "M-096 §12.3.6; §12.5.3 (lắp chốt đúng quy cách); §12.6, tr.12-1…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001111"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-11", "Kiểm tra chốt dự phòng. Quan sát vị trí giữ chốt dự phòng, đếm và đối chiếu số lượng 1 hoặc 2 theo loại cần đã chọn; kiểm tra đúng chủng loại. Client hiển thị số lượng yêu cầu theo cấu hình của chính cần, không tự mặc định mọi cần đều 2 chốt. Thiếu chốt thì báo; chưa được kết luận cần đủ điều kiện.", "M-096 §12.6, tr.12-11: 1 hoặc 2 tùy loại cần, đúng chủng loại t…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001112"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-12", "Kiểm tra thủy lực nâng/hạ và bánh cần. Quan sát mức dầu, đầu xy lanh, dấu rò; kiểm tra bơm tay và cơ cấu nâng/hạ bằng thao tác không tải có kiểm soát, giữ bánh đỡ thân cần khi chưa nối. Kiểm tra 2 bánh và đo áp suất; với TOWA320S20RH1 đối chiếu 7 bar. Không thu bánh khỏi mặt đất khi cần chưa được nối đỡ đúng quy trình.", "M-096 §12.3.4, tr.12-5 (7 bar); §12.5.2, tr.12-8–12-9; §12.6, t…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001113"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-13", "Báo hư hỏng, khắc phục hoặc đổi cần. Chọn Báo hư hỏng với đối tượng, vị trí và loại quan sát được; báo ngay khi phát hiện, không cần chờ bước này. Gương lệch thì chỉnh; thiếu chèn thì đặt lại. Cần thiếu chốt/hỏng thì đánh dấu không sử dụng; dùng nút Đổi cần dự phòng (thao tác bố trí của mô phỏng), đọc nhãn và lặp lại bước 8–12 trên cần mới. Không tự sửa chốt hay rò dầu.", "M-096 §7.3 (gương); §7.4, tr.7-6 (báo bất thường); §12.6; SRS §…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001114"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S01-F16D-14", "Kết luận riêng xe và cần, bàn giao trạng thái. Đối chiếu checklist, kết luận xe và cần: đủ điều kiện trong phạm vi kiểm tra khi tắt máy, hoặc không hoạt động kèm báo cáo. Đóng khoang, trả toàn bộ điện OFF, N, phanh tay ON, chèn bánh còn đặt; cần chưa nối, có bánh đỡ. Xác nhận kết thúc khi học viên đứng cạnh xe. Phân nhánh an toàn: Nếu phát hiện rò nhiên liệu, hỏng phanh/lái hoặc bất thường không cho phép tiếp tục kiểm tra: báo ngay, giữ xe ngừng hoạt động; không cấp điện/thao tác trên phần hỏng. Mục không thể làm an toàn ghi “không thực hiện do hư hỏng”, miễn trừ khỏi lỗi bỏ mục và không đánh dấu đạt. Kết luận đúng là không hoạt động; nhánh dừng an toàn này được tính đã xử lý. Ở chế độ học, đọc tooltip tĩnh để hoàn thành nhận biết. Phần chuyển bài: Tiếng ồn/rung/màu khí xả, thông số khi máy chạy thuộc S02; thử hiệu lực phanh/lái tại khu vực thử thuộc S03 (§7.4, tr.7-4–7-5). Không xác nhận chúng đạt từ bài kiểm tra máy tắt.", "M-096 §7.1, §7.3–7.4, §12.6; SRS §3.12.2. Trạng thái bàn giao l…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001201"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F16D-01", "Xác nhận xe đã kiểm tra và được phép khởi động. Đọc kết quả S01/cấu hình vào bài: xe đủ điều kiện, không còn thẻ không hoạt động. Quan sát xe đứng yên, N, phanh tay cài, chèn bánh; xác nhận vùng quanh xe an toàn và cửa khoang đã đóng. Có hư hỏng chưa xử lý thì báo, không đề máy.", "M-096 ch.10, tr.10-1 (chưa kiểm tra/xe hỏng không được điều khi…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001202"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F16D-02", "Thu chèn khi máy còn tắt, lên ghế lái và thắt dây. Xác nhận N và phanh tay ON rồi mới thu chèn, cất đúng vị trí trên xe. Lên cabin, ngồi vào ghế lái, điều chỉnh ghế/gương và thắt dây; không để việc thu chèn tới sau khi máy nổ. Trình tự này chuẩn bị đúng đầu vào của S03.", "SRS §3.11.1 (dây an toàn); M-096 §2.3.2.2 (ghế/gương), §7.3 (gư…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001203"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F16D-03", "Xác nhận phanh tay ON và cần số N. Kiểm tra vị trí công tắc phanh tay ON và cần số ở trung hòa N. Khi nguồn còn OFF đọc vị trí điều khiển; sau khi cấp điện đối chiếu chỉ thị ở bước 5. Chưa đủ hai điều kiện thì không chuyển sang đề máy.", "M-096 §2.5.1 gạch 1–2, tr.2-20; §2.4.3–2.4.4, §2.4.11." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001204"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F16D-04", "Bật cầu dao ắc-quy / cắt mát. Chuyển công tắc bình ắc-quy (khóa mát) sang ON; giữ khóa điện ở OFF cho tới bước tiếp. Chọn chú giải để biết đây là công tắc cấp nguồn tổng; công tắc bơm điện thủy lực khẩn nguy là thiết bị khác, không dùng thay cắt mát.", "M-096 §2.4.12, tr.2-20 (công tắc 21 và 25); SRS Table 26, dòng…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001205"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F16D-05", "Xoay khóa điện sang ON và đọc chỉ thị trước khi đề. Xoay công tắc điện chính sang ON; quan sát màn hình và các đèn tín hiệu sáng theo cấu hình xe. Xác nhận lại N, phanh tay cài, tốc độ 0 và mức nhiên liệu. Có cảnh báo kỹ thuật thực sự thì báo và không START. Chỉ thị tự kiểm tra khi ON cần phân biệt với lỗi còn tồn tại sau khi nổ máy.", "M-096 §2.5.1 gạch 3, tr.2-20; §2.4.2–2.4.7; §7.4, tr.7-6. Không…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001206"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F16D-06", "Đề START không quá 30 giây, nhả ngay khi máy nổ. Xoay từ ON sang START, theo dõi thời gian đề. Khi động cơ đã nổ (trạng thái và âm thanh xác nhận), thả tay để khóa tự trả về ON. Không đạp ga để hâm nóng, không xoay START lại khi máy đang chạy. Nếu chưa nổ thì kết thúc lần đề chậm nhất ở 30 giây rồi sang bước 7.", "M-096 §2.5.1 gạch 4–5 và lưu ý 1, tr.2-20. Bảo vệ mô phỏng ngắt…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001207"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F16D-07", "Nếu chưa nổ: trả ON, chờ ít nhất 20 giây rồi thử lại. Trả khóa ngược chiều kim đồng hồ về ON; đợi ít nhất 20 giây tính từ lúc lần đề thật sự kết thúc rồi mới ON → START lại. Mỗi lần thử vẫn không quá 30 giây. Nếu máy nổ ở lần đầu, nhánh này không phát sinh: không tạo hỏng giả để bắt học viên thử lại.", "M-096 §2.5.1 lưu ý 2, tr.2-21: về ON, chờ tối thiểu 20 giây. Lệ…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001208"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F16D-08", "Để máy chạy không tải, hâm nóng. Giữ N và phanh tay ON, không đạp ga, không vào số/nhả phanh. Theo dõi máy và cảnh báo liên tục ngay sau khi nổ; có cảnh báo buộc dừng thì tắt/báo ngay, không đợi hâm nóng xong. Mô phỏng tạm dùng 60 giây không tải liên tục; chưa đủ thời gian hoặc trạng thái máy chưa bình thường thì chưa được kết luận sẵn sàng.", "M-096 §2.5.1 gạch 5, tr.2-20 (không tải, hâm nóng). Mốc 60 giây…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001209"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F16D-09", "Kiểm tra đèn báo và đồng hồ sau khi nổ máy. Đọc lần lượt nhóm chỉ thị bên dưới; xác nhận N, phanh tay, tốc độ 0, nhiên liệu, thông số động cơ và thủy lực. Khi số đọc đã có hiệu lực, đèn nhiệt độ/áp suất dầu bôi trơn hoặc vùng đỏ là bất thường. Không tiếp tục nổ máy khi nhiệt độ động cơ/nước >95°C hoặc áp suất dầu bôi trơn Tô sáng: EDM, màn hình số/chẩn đoán của xe, cảnh báo, nhiệt độ động cơ, áp suất dầu bôi trơn, áp suất thủy lực.", "M-096 §2.5.1 gạch cuối, tr.2-21; §2.4; §7.4, tr.7-6; ch.10, tr.…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001210"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S02-F16D-10", "Quan sát tình trạng động cơ ở không tải. Từ vị trí lái, nghe tiếng máy, quan sát rung và khí xả qua góc nhìn quan sát của mô phỏng; không xuống xe, không mở khoang hay chạm bộ phận đang quay/nóng. Ghi nhận bình thường hoặc báo bất thường. Không thực hiện thử phanh bằng ga/vào số; thử hiệu lực khi di chuyển để S03.", "M-096 §7.1 (khoang động cơ c,e), tr.7-1; §7.3; ch.10, tr.10-1–1…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001301"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F16D-01", "Trước khi chạy, đọc bảng đồng hồ: màn hình EDM (tốc độ, nhiên liệu), màn hình số EATON / SPICER, đèn phanh tay; xác định phanh tay ON, cần số N; xem chế độ lái đang chọn trên màn hình chế độ lái (2 bánh trước, 4 bánh hoặc cua bò).", "M-096 §2.4.2 – 2.4.6 (màn hình số, hướng xe, phanh tay, EDM, ch…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001302"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F16D-02", "Chọn chế độ lái theo nhiệm vụ: sắp chạy trên đường công vụ không tải nên chọn 2 bánh trước. Bấm công tắc chọn chế độ lái khi xe còn đứng yên; HUD xác nhận chế độ đã chọn.", "M-096 §2.5.2 (chọn chế độ lái theo nhiệm vụ và khu vực; trên đư…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001303"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F16D-03", "Chạy tiến: đạp giữ phanh chân, chọn số tiến, nhả phanh tay, nhả phanh chân, từ từ tăng ga. Xe lắp hộp số power shift chỉ dùng một chân phải cho cả ga và phanh.", "M-096 §2.5.3 (di chuyển tiến); §2.5.2 lưu ý (chỉ dùng một chân…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001304"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F16D-04", "Chạy thẳng trên làn tập, tăng tới khoảng 20 km/h (không quá 25 km/h khi không tải), rồi nhả ga và phanh chân dừng êm đúng vạch dừng thử phanh.", "M-096 §8.1.2 b) (không quá 25 km/h khi chạy không tải); §2.5.5…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001305"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F16D-05", "Đổi chế độ lái khi xe dừng hẳn: dừng ở vạch giữa làn, chọn 4 bánh chủ động, xem màn hình chế độ lái đổi theo, chạy thử một đoạn ngắn thấy xe quay vòng gọn hơn rồi dừng và trả về 2 bánh trước. Chế độ 4 bánh dùng khi đẩy lùi tàu bay. Bấm đổi lúc xe đang chạy thì mô phỏng từ chối: “Dừng hẳn xe rồi mới đổi chế độ lái”.", "M-096 §2.5.2 (đẩy lùi tàu bay nên chọn chế độ 4 bánh chủ động);…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001306"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F16D-06", "Qua khúc cua phải bằng 2 bánh trước: giảm ga trước cua, đánh lái đều và liên tục, giữ xe trong làn, không tăng tốc hay phanh đột ngột giữa cua.", "M-096 §8.1.2 a) (không tăng tốc hoặc dừng đột ngột, áp dụng như…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001307"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F16D-07", "Tránh vật cản bằng cua bò: gặp cọc chắn giữa làn thì dừng hẳn, chọn chế độ cua bò, tiến rất chậm cho xe đi chéo sang ngang qua vật cản (thân xe không quay), qua xong dừng và trả về 2 bánh trước. Bình thường cấm chọn cua bò: chỉ dùng khi có chướng ngại phía trước.", "M-096 §2.5.2 (khi kéo tàu bay gặp chướng ngại phía trước nên ch…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001308"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F16D-08", "Dừng hẳn trước đầu làn lùi, rồi mới đổi sang số lùi (mô phỏng chỉ cho đổi chiều khi tốc độ dưới 2 km/h). Lùi thẳng giữa hai hàng cọc, tốc độ không quá 5 km/h, nhìn camera sau và gương; đèn lùi và còi báo lùi tự bật.", "M-096 §2.5.4 (di chuyển lùi); §2.4.3 (màn hình hướng xe di chuy…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001309"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F16D-09", "Lùi hết làn, từ từ phanh dừng hẳn. Về N, cài phanh tay ON. Chưa tắt máy (tắt máy, cắt mát, chèn bánh là việc của S04-F16D-DungDoTatMay).", "M-096 §2.5.5 (phanh chân dừng xe, về N, phanh tay ON)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001310"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S03-F16D-10", "Nhả phanh tay, chọn số tiến, chạy chậm về làn quay về bằng 2 bánh trước, dừng cách dãy ô đỗ khoảng 20 m, đầu xe hướng vào bãi. Về N, cài phanh tay ON, giữ máy nổ, ngồi lại ghế lái.", "M-096 §2.5.3; §2.5.5; trạng thái kết thúc khớp trạng thái bắt đ…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001401"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F16D-01", "Xác nhận ô đỗ và đường vào. Giữ xe đứng yên, số N và phanh tay ON. Nhìn phía trước và qua gương, xác định ô đỗ được giao cùng khoảng trống hai bên. Giữ dây an toàn. Chọn lái 2 bánh trước nếu cấu hình yêu cầu chỉnh chế độ khi xe đang đứng yên. Khi gắn cần kéo, xác nhận cần đã khóa ở móc đuôi và ô đủ chỗ cho cả tổ hợp. Tô sáng Ô đỗ, làn vào, gương, chỉ thị chế độ lái, dây an toàn và trạng thái khóa móc nếu có cần. Xác nhận Nhận diện đúng ô và hướng vào. Xe còn đứng yên, số N, phanh tay ON và đủ điều kiện tiến vào. Nguồn M-096 §2.5.2–2.5.3 và §8.2.2 b) khi chạy kèm cần. Vị trí ô và bước xác nhận là thiết kế bài.", null });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001402"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F16D-02", "Cho xe tiến chậm vào bãi. Đạp giữ phanh chân, nhả phanh tay, chọn số tiến phù hợp, nhả phanh chân rồi tăng ga từ từ. Xe dùng hộp số power shift thao tác ga hoặc phanh bằng chân phải. Tốc độ trong đoạn vào ô theo cấu hình bãi, đề xuất thử nghiệm tối đa 5 km/h. Tô sáng Bàn đạp phanh chân, công tắc phanh tay, cần số tiến, bàn đạp ga và tốc độ trên EDM. Xác nhận Trình tự đúng, học viên ở ghế lái có dây an toàn và xe đi tiến trong làn. Nguồn M-096 §2.5.3, tr.2-21. Mốc 5 km/h là thông số mô phỏng thử nghiệm.", null });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001403"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F16D-03", "Căn xe vào giữa ô. Tiến chậm theo vạch. Dùng gương và vô lăng để giữ khoảng trống hai bên. Căn thân xe thẳng theo hướng ô. Nếu xe gắn cần kéo, tính cả vệt quét của cần và chiều dài tổ hợp khi vào ô, giữ nguyên khóa móc. Tô sáng Vô lăng, gương, vạch mép ô, vạch dừng và phần cần kéo đang gắn nếu có. Xác nhận Xe đến vùng dừng của ô được giao. Giữ thân xe và cần kéo, nếu có, trong phạm vi của ô khi dừng. Nguồn M-096 §2.5.3, §8.2.2 b) cho cần kéo và ch.10 lưu ý f), tr.10-2. Hình học ô do bản đồ mô phỏng quy định.", null });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001404"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F16D-04", "Phanh chân dừng êm trong ô. Nhả ga rồi từ từ đạp phanh chân đến khi xe dừng hẳn. Dùng EDM để theo dõi tốc độ. Giữ phanh chân tại điểm dừng. Nếu dừng lệch ô, giữ xe an toàn rồi chỉnh lại vị trí trước khi làm bước tắt máy. Tô sáng Bàn đạp ga, bàn đạp phanh chân, tốc độ EDM và vạch dừng của ô. Xác nhận Xe dừng hẳn đúng ô và đúng hướng. Đọc trạng thái dừng của mô phỏng, không dựa riêng vào số EDM đã làm tròn. Nguồn M-096 §2.5.5 dòng 1, tr.2-22, “Từ từ đạp phanh chân để xe dừng lại”. Ch.10 lưu ý f) về phanh gấp.", null });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001405"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F16D-05", "Trả cần số về N. Khi xe đã dừng, giữ phanh chân và đưa cần số về N. Đối chiếu vị trí cần số với màn hình số của xe. Tô sáng Cần số tại N và chỉ thị N trên bộ hiển thị số tương ứng. Xác nhận Xe vẫn đứng yên, cần số ở N. Nguồn M-096 §2.5.5 dòng 2, tr.2-22, “Trả cần số về vị trí trung hoà ‘N’”. M-096 §2.4.2–2.4.3.", null });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001406"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F16D-06", "Cài phanh tay. Khi xe đứng yên và số N, bật công tắc phanh tay sang ON. Kiểm tra chỉ thị cài phanh lúc hệ thống còn điện. Sau khi xác nhận phanh tay giữ xe, nhả phanh chân từ từ và kiểm tra xe vẫn đứng yên. Tô sáng Công tắc phanh tay, chỉ thị phanh tay, bàn đạp phanh chân và trạng thái tốc độ. Xác nhận Phanh tay ON, N và xe đứng yên. Nếu xe trôi, giữ phanh chân và xử lý trước khi chuyển bước. Nguồn M-096 §2.5.5 dòng 3, tr.2-22, “Bật phanh tay sang vị trí ‘ON’”. M-096 §2.3.2.9 và §2.4.4, §2.4.11.", null });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001407"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F16D-07", "Tắt khóa điện và xác nhận máy dừng. Giữ N và phanh tay ON. Tắt đèn hoặc thiết bị phụ đã dùng cho lượt đỗ nếu còn bật. Xoay công tắc điện chính về OFF, quan sát trạng thái động cơ dừng. Trong bước này cầu dao ắc-quy vẫn ON. Tô sáng Công tắc điện chính số 17 ở OFF, trạng thái động cơ và công tắc đèn đang bật nếu có. Xác nhận Khóa điện OFF, động cơ đã dừng, xe còn N, phanh tay ON và đứng yên. Nguồn M-096 §2.5.5 dòng 4, tr.2-22 và §2.4.12. Tắt thiết bị phụ đã dùng là phần chuẩn bị của bài.", null });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001408"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F16D-08", "Ngắt cầu dao ắc-quy. Khi khóa đã OFF và động cơ đã dừng, đưa công tắc cắt mát số 21 về OFF. Nếu công tắc ở ngoài cabin, tháo dây và xuống xe để tiếp cận sau khi xe đã dừng, N, phanh tay ON và máy tắt. Không tác động công tắc bơm thủy lực khẩn nguy số 25. Tô sáng Cầu dao ắc-quy số 21, vị trí OFF và lối xuống cabin nếu công tắc nằm bên ngoài. Xác nhận Cầu dao OFF. Giữ nguyên N, phanh tay và vị trí đỗ. Nguồn M-096 §2.5.5 dòng cuối, tr.2-22 và §2.4.12, tr.2-20 (công tắc 21 và 25).", null });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001409"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S04-F16D-09", "Đặt chèn bánh và kết thúc. Sau khi máy và nguồn đã tắt, xuống xe nếu còn trong cabin. Lấy đủ hai chèn từ giá, đặt sát lốp ở hai vị trí đã đánh dấu trước và sau bánh được chỉ định trên F16D. Quan sát cả hai chèn và xác nhận đỗ an toàn. Nếu gắn cần kéo, giữ khóa móc và đi ngoài vùng kẹp của tổ hợp. Tô sáng Dây an toàn và lối xuống nếu cần, giá chèn, hai chèn, bánh chỉ định và bảng xác nhận. Xác nhận Đủ chèn ở hai vị trí, xe đứng yên đúng ô, N, phanh tay ON, khóa OFF, máy dừng và cắt mát OFF. Học viên đứng ở vị trí an toàn cạnh xe. Nguồn SRS v7.0 Table 26 yêu cầu chèn bánh. M-096 ch.10, tr.10-1–10-2. Hai vị trí đánh dấu là cấu hình của bài.", null });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001501"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S05-F16D-01", "Xuống kiểm tra cần kéo đã khoá chắc vào chốt đuôi xe (chốt đã cài và khoá, lắc nhẹ không tuột)." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001502"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S05-F16D-02", "Khi xe đang dừng, chọn chế độ lái 2 bánh trước (không dùng cua bò)." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001503"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S05-F16D-03", "Về D, nhả phanh tay, đi theo luồng quy định với tốc độ ≤ 25 km/h, bật đèn xoay (ban đêm, sương mù thêm đèn pha và đèn nóc)." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001504"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S05-F16D-04", "Đến giao cắt với vệt dẫn: giảm tốc hoặc dừng để nhường tàu bay; không cắt ngang luồng hành khách.", "M-096 §8.2.2 b mục 1; M-095 §5.1 e), h)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001505"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S05-F16D-05", "Vào khúc cua với góc đủ rộng để cần kéo phía sau không quét vào vật cản (bán kính quay ngoài nhỏ nhất 4,3 m).", "M-096 §2.2; §9.1; M-095 §5.1 f)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001506"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S05-F16D-06", "Tuyến ĐI: trước vạch 7,5 m cho xe nhích chậm và đạp phanh để thử hiệu lực phanh.", "M-096 §8.2.2 b mục 2" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001507"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S05-F16D-07", "Đến đích: dừng hẳn đúng điểm, về N, phanh tay ON.", "M-096 §8.2.2 b mục 2; §8.5.3 bước 30" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001601"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S06-F16D-01", "Cho xe nhích chậm và thử phanh trước vạch 7,5 m." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001602"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S06-F16D-02", "Tiến vào, dừng cách càng mũi khoảng 6 m (xa hơn chiều dài cần). Về N, phanh tay ON, xuống xe đặt chèn bánh, tháo cần khỏi chốt đuôi xe và để đầu cần cách càng mũi khoảng 50 cm.", "M-096 §8.2.2 b mục 2; ch.10 (tháo cần khỏi xe trước khi lắp vào…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001603"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S06-F16D-03", "Lắp cần vào càng mũi tàu bay theo từng bước rút gọn của §8.3.1; xác nhận chốt ngắt lái của tàu bay đã cài." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001604"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S06-F16D-04", "Lên xe, cất chèn bánh, chờ đến khi cầu hành khách đã rút và cửa tàu bay đã đóng." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001605"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S06-F16D-05", "Khi xe đang dừng, chọn chế độ lái theo kiểu kết nối (TIẾN: 4 bánh; LÙI: 2 bánh trước). Theo tín hiệu, tiến hoặc lùi rất chậm (Tô sáng: công tắc chọn chế độ lái, cần số D / R, đồng hồ tốc độ, vòng móc cần kéo · M-096 §8.3.2 b; §8.5.2 (đẩy lùi: tiếp cận tiến); §8.6 (kéo: tiếp cận lùi)", null });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001606"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S06-F16D-06", "Phanh tay ON, ra tín hiệu đã nối xong; nhân viên cài chốt kéo và khoá; nâng hết bánh cần kéo.", "M-096 §8.3.2 c; §8.3.1 f; ch.10" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001701"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F16D-01", "Kiểm tra trước khi đẩy: cần kéo đã nối, chế độ lái 4 bánh đã chọn, chốt ngắt lái đã cài; thiết bị đã rời khỏi tàu bay, cầu hành khách đã rút, các cửa đóng khoá; tuyến PB-01 thông thoáng và hai nhân viên cảnh giới đã vào vị trí. Xem tuyến và mốc dừng trên mini-map.", "M-096 §8.5.2; §8.6 bước 1, 3, 4 (quan sát thiết bị đã rời tàu b…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001702"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F16D-02", "Chờ tín hiệu, giữ xe đứng yên: nghe qua thông thoại tổ bay trả lời “BRAKES RELEASE, OK FOR PUSH BACK”, nhân viên tháo chèn càng mũi, rồi nhìn tay hiệu của nhân viên thông thoại cho phép đẩy. Chưa có tín hiệu thì không đẩy.", "M-096 §8.5.3 bước 2 – 5; §8.5.1 (tín hiệu tay tiêu chuẩn); SRS…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001703"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F16D-03", "Nhả phanh tay, chọn số tiến (hướng đẩy lùi tàu bay là hướng xe tiến), đạp ga từ từ, đi đều, không đánh lái quá gấp. Tốc độ không quá 5 km/h.", "M-096 §8.5.2 (hướng đẩy là hướng xe tiến); §8.5.3 bước 7, 8; §8…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001704"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F16D-04", "Đẩy lùi dọc đoạn thẳng đầu của PB-01 theo vạch dẫn, giữ càng mũi giữa hành lang. Theo dõi góc càng mũi trên thước góc (vạch đỏ giới hạn), nghe thông thoại, quan sát hai nhân viên cảnh giới.", "M-096 §8.5.3 bước 13 – 17; §8.6 lưu ý (vạch giới hạn màu đỏ trê…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001705"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F16D-05", "Vào đoạn cong của PB-01: đánh lái nhẹ, đều và liên tục để tàu bay quay dần về phía đông. Đẩy lùi dễ gập góc, đánh lái quá tay thì góc càng mũi tăng nhanh: thấy góc sắp tới ngưỡng thì dừng êm, đánh lái ngược lại cho thẳng hướng rồi đẩy tiếp. Có nguy cơ va chạm hoặc hướng đẩy bị giới hạn thì giảm tốc hoặc dừng và báo.", "M-096 §8.5.3 bước 15, 16, 18; §8.1.1; SRS 3.12.6 (TOW_ANGLE, MS…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001706"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F16D-06", "Tới điểm dừng: giảm tốc, lấy thẳng hướng giữa xe và tàu bay, dừng hẳn đúng mốc dừng cuối PB-01.", "M-096 §8.5.3 bước 19, 20; SRS 3.12.6 (STOP_POSITION, MSG-45)" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001707"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F16D-07", "Về N, cài phanh tay ON, ra tín hiệu xe đã dừng hẳn. Rồi trao đổi hiệu lệnh kết thúc với tổ bay theo bảng M-096 §8.5.3 / §8.6 (bước 22, 23): “PUSH BACK COMPLETED - APPLY PARKING BRAKE” rồi “PARKING BRAKE APPLIED - CLEAR AIRCRAFT AND CONFIRM”.", "M-096 §8.5.3 bước 21 – 23" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001708"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S07-F16D-08", "Chờ tổ bay đã phanh và người chỉ huy cho phép. Tháo cần kéo là kịch bản S09-F16D-LapThaoCan, kịch bản này dừng ở đây.", "M-096 §8.5.3 bước 24 – 26" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001801"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S08-F16D-01", "Kiểm tra trước khi kéo: cần kéo đã nối vào móc sau của xe và vào càng mũi, chốt ngắt lái đã cài, chế độ lái 2 bánh trước đã chọn; thiết bị đã rời khỏi tàu bay, cầu hành khách đã rút, mọi cửa (khoang khách, hầm hàng) đã đóng khoá; hai nhân viên cảnh giới đã vào vị trí.", "M-096 §8.6 bước 1 – 3; §2.5.2 (khi kéo chọn 2 bánh trước); §8.1…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001802"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S08-F16D-02", "Xác định cung đường kéo và điểm dừng cùng nhân viên thông thoại: xem tuyến TW-01 và mốc dừng trên mini-map." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001803"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S08-F16D-03", "Chờ tín hiệu, giữ xe đứng yên: nghe tổ bay báo nhả phanh và nhìn tay hiệu của nhân viên thông thoại cho phép kéo. Chưa có tín hiệu thì không kéo.", "M-096 §8.6 bước 5 – 7; §8.5.1 (tín hiệu tay tiêu chuẩn); SRS 3.…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001804"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S08-F16D-04", "Nhả phanh tay, chọn số tiến (hướng kéo tàu bay là hướng xe tiến), đạp ga từ từ, đi đều, không đánh lái quá gấp. Tốc độ không quá 5 km/h.", "M-096 §8.6 bước 8, 9; §8.1.2 a); SRS BR-14" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001805"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S08-F16D-05", "Kéo thẳng theo tuyến TW-01: nhìn camera sau và gương thấy cần kéo và càng mũi, giữ càng mũi giữa hành lang, theo dõi góc càng mũi (vạch đỏ giới hạn), nghe thông thoại, quan sát hai nhân viên cảnh giới.", "M-096 §8.6 bước 11 – 17 và lưu ý (vạch giới hạn màu đỏ trên càn…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001806"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S08-F16D-06", "Vào đoạn cong nhẹ: đánh lái từ từ bằng 2 bánh trước, giữ xe và tàu bay trong hành lang. Bình thường cấm chọn cua bò; có nguy cơ va chạm hoặc hướng kéo bị giới hạn thì giảm tốc hoặc dừng êm và báo.", "M-096 §2.5.2 (bình thường cấm chế độ cua bò); §8.6 bước 9, 15,…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001807"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S08-F16D-07", "Tới điểm dừng: giảm tốc, lấy thẳng hướng giữa xe và tàu bay, dừng hẳn đúng mốc dừng; về N, cài phanh tay ON.", "M-096 §8.6 bước 19 – 21" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001808"),
                columns: new[] { "check_key", "instruction" },
                values: new object[] { "S08-F16D-08", "Ra tín hiệu xe đã dừng hẳn, rồi trao đổi hiệu lệnh kết thúc với tổ bay theo bảng M-096 §8.5.3 / §8.6 (bước 22, 23): “PUSH BACK COMPLETED - APPLY PARKING BRAKE” rồi “PARKING BRAKE APPLIED - CLEAR AIRCRAFT AND CONFIRM”. Chờ tổ bay đã phanh và người chỉ huy cho phép; tháo cần kéo là việc của S09-F16D-LapThaoCan." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001901"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-01", "Lắp · Xác nhận xe đã giữ và cần phù hợp: Xác nhận xe đứng yên, số N, phanh tay ON. Đọc nhãn cần dành cho A320 và xác nhận kết quả kiểm tra cần. Cần đứng trên bánh đỡ, khu vực móc đuôi và đường đẩy cần trống. Người hỗ trợ đứng bên hông, ngoài vùng kẹp.", "M-096 §12.6, tr.12-10–12-11 và §8.4.2. SRS §3.12.5." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001902"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-02", "Lắp · Mở chốt đuôi và chỉnh cao vòng kéo: Mở khóa rồi nhấc chốt tại móc đuôi. Dùng bơm tay để chỉnh cao vòng tròn móc kéo ngang chốt. Giữ bánh đỡ dưới cần, điều khiển cần từ bên hông.", "M-096 §12.5.1, tr.12-8 (nhấc chốt) và §8.4.2 b–c, tr.8-20." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001903"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-03", "Lắp · Đưa vòng kéo vào đúng vị trí: Di chuyển cần bằng tay vào móc sau của F16D, từ bên hông. Căn vòng kéo đúng tâm chốt và đúng độ cao. Dừng chỉnh lại nếu chưa khớp, giữ xe đứng yên trong toàn bộ thao tác.", "M-096 §12.5.1, §8.4.2 d) và SRS §3.12.5." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001904"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-04", "Lắp · Đóng chốt và cài khóa giữ: Hạ chốt qua vòng kéo cho vào hết rồi cài khóa giữ chốt. Kiểm tra chốt và khóa đúng vị trí, giữ xe đứng yên.", "M-096 §12.5.1 và §8.4.2 e), “Cài chốt kéo và khóa lại”." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001905"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-05", "Lắp · Lắc nhẹ để thử khóa: Thử bằng tay khi xe đứng yên. Lắc nhẹ cần và kiểm tra vòng kéo không tuột, chốt không bật khỏi vị trí và khóa còn cài. Giữ bánh cần ở tư thế đỡ khi chuẩn bị vận chuyển riêng theo cấu hình cần đã chọn.", "M-096 §12.5.1, tr.12-8, “Đóng chốt, lắc nhẹ đảm bảo chốt vào hế…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001906"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-06", "Lắp · Xác nhận sẵn sàng bàn giao cho S05: Sau khi khóa và thử đạt, xác nhận người hỗ trợ đã rời đường xe. Nhận tín hiệu OK. Giữ F16D dừng, N, phanh tay ON và cần khóa ở móc đuôi. Học viên ở ghế lái, đã thắt dây để tiếp tục khi bài luyện tập chuyển stage.", "M-096 §8.4.2 f), tr.8-20. SRS Table 27 và quy tắc chuyển stage…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001907"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-07", "Tháo · Xác nhận đã dừng và được phép tháo: Xác nhận F16D đứng yên, số N, phanh tay ON, xe và tàu bay thẳng hàng tại điểm dừng. Kiểm tra tín hiệu tổ bay đã cài phanh, chèn bánh mũi đã đặt và người chỉ huy cho phép tháo. Nếu stage trước đã thực hiện, đọc trạng thái bàn giao để xác nhận.", "M-096 §8.5.3 bước 20–26, tr.8-23. SRS §3.12.5." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001908"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-08", "Tháo · Tháo cần khỏi xe trước: Đỡ cần bằng cụm đỡ của mô hình để đầu tự do được giữ khi nhả liên kết. Người hỗ trợ đứng bên hông, mở khóa, rút chốt tại móc đang nối trên F16D, đưa vòng kéo ra khỏi móc rồi hạ chốt xe xuống. Giữ khóa đầu móc càng mũi đóng trong lúc tháo phía xe.", "M-096 §12.5.1, §8.4.1 a) và §8.5.3 bước 26. Đỡ đầu tự do là điề…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001909"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-09", "Tháo · Đưa xe ra điểm tổ bay nhìn thấy: Chờ hiệu lệnh và người hỗ trợ ra ngoài đường xe. Khi đã tách khỏi cần, đưa F16D đến điểm đã đánh dấu mà tổ bay có thể nhìn thấy. Dừng hẳn, về N và cài phanh tay. Cần kéo vẫn ở càng mũi, A320 giữ phanh và chèn.", "M-096 §8.5.3 bước 27, tr.8-23. Tuyến và điểm dừng lấy từ cấu hì…" });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001910"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-10", "Tháo · Mở khóa càng mũi và đỡ cần bằng bánh: Sau hiệu lệnh tháo ở phía tàu bay, xác nhận cần đã rời xe, phanh và chèn tàu bay còn giữ. Mở cơ cấu khóa số 3 ở đầu nối càng mũi. Dùng bơm tay hạ bánh đỡ và chỉnh đầu cần ngang vị trí lắp để rút ra. Giữ người ngoài vùng kẹp.", "M-096 §8.4.1 b–c, tr.8-19–8-20, §12.5.2 và §8.5.3 bước 28." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001911"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-11", "Tháo · Rút cần khỏi càng mũi: Di chuyển cần bằng tay trên bánh đỡ ra khỏi càng mũi, theo hướng người chỉ huy cho phép. Giữ khoảng trống với càng, thân tàu bay và người hỗ trợ. Xác nhận cần đã tách khỏi tàu bay trước khi đưa về đuôi xe.", "M-096 §8.4.1 d), lưu ý tr.8-20 và §12.5.2, tr.12-9." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001912"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-12", "Tháo · Đưa cần về móc đuôi xe: Giữ F16D đứng yên, N và phanh tay ON. Di chuyển cần đã tháo về đuôi xe, mở chốt đuôi, bơm chỉnh vòng kéo ngang chốt và đưa vòng vào đúng tâm. Dùng các điều kiện căn và hỗ trợ của bước L02–L03.", "M-096 §8.4.2 a–d, tr.8-20 và §8.5.3 bước 28." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001913"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-13", "Tháo · Khóa móc đuôi và lắc thử: Hạ chốt cho vào hết, cài khóa giữ và lắc nhẹ bằng tay khi xe đứng yên. Xác nhận khóa còn cài và cần được đỡ ở tư thế vận chuyển. Dùng lại kiểm tra L04–L05 trên liên kết mới ở móc đuôi.", "M-096 §8.4.2 e–f và §12.5.1." });

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001914"),
                columns: new[] { "check_key", "instruction", "manual_reference" },
                values: new object[] { "S09-F16D-14", "Tháo · Xác nhận trả lái tàu bay và bàn giao: Sau khi cần đã rời càng mũi, xác nhận người chỉ huy bỏ thiết lập ngắt lái. Đọc trạng thái tháo chốt ngắt lái và tín hiệu vùng thao tác đã an toàn. Giữ xe dừng, N, phanh tay ON, máy chạy không tải, cần ở móc đuôi và học viên đã thắt dây trước khi chuyển sang S05 tuyến về.", "M-096 §8.5.3 bước 29–31, tr.8-24. SRS Table 27 và EX03 stage 3." });

            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8007-000000001211"), "S02-F16D-11", null, "Kết luận và bàn giao trạng thái sẵn sàng. Đọc lại kết quả, xác nhận chỉ khi đủ hâm nóng và đủ các mục kiểm tra. Giữ khóa ON, cắt mát ON, máy nổ không tải, N, phanh tay ON, tốc độ 0; chèn đã cất, đã thắt dây và ngồi ghế lái. Xác nhận chế độ đang là 2 bánh trước, bánh hướng thẳng; không vào số hay cho xe lăn để hoàn thành.", true, "M-096 §2.5.1; §2.5.2 (chế độ theo nhiệm vụ); ch.10, tr.10-1. Tr…", new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)11 });
        }
    }
}
