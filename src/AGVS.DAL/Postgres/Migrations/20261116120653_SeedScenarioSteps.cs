using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class SeedScenarioSteps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "scenario_objectives",
                columns: new[] { "objective_id", "objective_order", "objective_type", "parameters", "scenario_id" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8006-000000000011"), (short)1, "COMPLETE_STEPS", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\"}", new Guid("0199e5a0-0000-7000-8005-000000000001") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000021"), (short)1, "COMPLETE_STEPS", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\"}", new Guid("0199e5a0-0000-7000-8005-000000000002") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000031"), (short)1, "FOLLOW_PATH", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\"}", new Guid("0199e5a0-0000-7000-8005-000000000003") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000041"), (short)1, "PARK_IN_BOX", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":0.5}", new Guid("0199e5a0-0000-7000-8005-000000000004") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000051"), (short)1, "STOP_AT_LINE", "{\"routeCode\":\"ULD-LOADER-A320\",\"startPointCode\":\"RED-LINE\",\"targetCode\":\"ULD-LOADER-A320\",\"toleranceM\":0.5,\"maxSpeedKmh\":5}", new Guid("0199e5a0-0000-7000-8005-000000000005") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000061"), (short)1, "STOP_AT_LINE", "{\"routeCode\":\"BELT-LOADER-A320\",\"startPointCode\":\"RED-LINE\",\"targetCode\":\"BELT-LOADER-A320\",\"toleranceM\":0.15,\"maxSpeedKmh\":5}", new Guid("0199e5a0-0000-7000-8005-000000000006") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000071"), (short)1, "PARK_IN_BOX", "{\"routeCode\":\"GPU-A320\",\"startPointCode\":\"RED-LINE\",\"targetCode\":\"GPU-A320\",\"toleranceM\":0.5,\"maxSpeedKmh\":5}", new Guid("0199e5a0-0000-7000-8005-000000000007") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000081"), (short)1, "PARK_IN_BOX", "{\"routeCode\":\"DOLLY-BAY\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"DOLLY-BAY\",\"toleranceM\":0.5}", new Guid("0199e5a0-0000-7000-8005-000000000008") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000091"), (short)1, "HITCH_DOLLY", "{\"routeCode\":\"DOLLY-BAY\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"DOLLY-BAY\"}", new Guid("0199e5a0-0000-7000-8005-000000000009") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000101"), (short)1, "FOLLOW_PATH", "{\"routeCode\":\"SVC-T1\",\"startPointCode\":\"PARKING-AREA\",\"maxSpeedKmh\":20}", new Guid("0199e5a0-0000-7000-8005-000000000010") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000102"), (short)2, "FOLLOW_PATH", "{\"routeCode\":\"SVC-T1-RETURN\",\"startPointCode\":\"RED-LINE\",\"targetCode\":\"PARKING-AREA\",\"maxSpeedKmh\":20}", new Guid("0199e5a0-0000-7000-8005-000000000010") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)1, "COMPLETE_STEPS", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\"}", new Guid("0199e5a0-0000-7000-8005-000000000011") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)1, "COMPLETE_STEPS", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\"}", new Guid("0199e5a0-0000-7000-8005-000000000012") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000131"), (short)1, "FOLLOW_PATH", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\",\"maxSpeedKmh\":25}", new Guid("0199e5a0-0000-7000-8005-000000000013") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000141"), (short)1, "PARK_IN_BOX", "{\"routeCode\":\"CHECK-COURSE\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"PARKING-AREA\",\"toleranceM\":0.5}", new Guid("0199e5a0-0000-7000-8005-000000000014") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000151"), (short)1, "REACH_ZONE", "{\"routeCode\":\"SVC-T1\",\"startPointCode\":\"PARKING-AREA\",\"targetCode\":\"WAITING-POINT\",\"toleranceM\":1,\"maxSpeedKmh\":25}", new Guid("0199e5a0-0000-7000-8005-000000000015") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000161"), (short)1, "HITCH_TOWBAR", "{\"routeCode\":\"TOWBAR-APPROACH\",\"startPointCode\":\"WAITING-POINT\",\"targetCode\":\"STAND-12-NOSE\",\"maxSpeedKmh\":5}", new Guid("0199e5a0-0000-7000-8005-000000000016") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000171"), (short)1, "FOLLOW_PATH", "{\"routeCode\":\"PB-01\",\"startPointCode\":\"STAND-12-NOSE\",\"targetCode\":\"PB-01\",\"toleranceM\":1,\"maxSpeedKmh\":5}", new Guid("0199e5a0-0000-7000-8005-000000000017") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000181"), (short)1, "FOLLOW_PATH", "{\"routeCode\":\"TOW-FWD-01\",\"startPointCode\":\"STAND-12-NOSE\",\"targetCode\":\"TOW-FWD-01\",\"toleranceM\":1,\"maxSpeedKmh\":5}", new Guid("0199e5a0-0000-7000-8005-000000000018") },
                    { new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)1, "HITCH_TOWBAR", "{\"routeCode\":\"PB-01\",\"startPointCode\":\"STAND-12-NOSE\"}", new Guid("0199e5a0-0000-7000-8005-000000000019") }
                });

            migrationBuilder.InsertData(
                table: "scenario_steps",
                columns: new[] { "step_id", "check_key", "highlight_key", "instruction", "mandatory", "manual_reference", "objective_id", "step_order" },
                values: new object[,]
                {
                    { new Guid("0199e5a0-0000-7000-8007-000000000101"), "S01-F4D-01", null, "Đi quanh xe, quan sát gầm xe và khoang động cơ để tìm vết rò rỉ dầu động cơ, dầu hộp số, nhiên liệu, nước làm mát.", true, "M-095 §4.1 (khoang động cơ a; hệ thống truyền động a); §4.3 gạc…", new Guid("0199e5a0-0000-7000-8006-000000000011"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000102"), "S01-F4D-02", null, "Kiểm tra tình trạng 4 lốp (rách, phồng, xẹp) và chèn bánh có đủ, đặt đúng chỗ. Thiếu chèn bánh thì lấy chèn bánh đặt vào bánh xe.", true, "M-095 §4.1 (tình trạng lốp); §4.3 gạch 2; §5.1 u) (vật chèn bán…", new Guid("0199e5a0-0000-7000-8006-000000000011"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000103"), "S01-F4D-03", null, "Kiểm tra bình chữa cháy trên xe có đủ và còn dùng được.", true, "M-095 §4.1 gạch 1 (thiết bị PCCN); ch.7 (không có đủ thiết bị p…", new Guid("0199e5a0-0000-7000-8006-000000000011"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000104"), "S01-F4D-04", null, "Kiểm tra nước làm mát ở bình nước phụ: F4D dùng bình nhựa màu trắng, mức phải nằm giữa vạch max và min. Thiếu thì châm đến giữa hai vạch, không châm quá vạch Max. Chỉ mở nắp két nước khi máy nguội; nước có màu lạ hoặc váng nhớt thì báo cáo.", true, "M-095 §4.4 (kiểm tra mức nước làm mát, phần xe F4D)", new Guid("0199e5a0-0000-7000-8006-000000000011"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000105"), "S01-F4D-05", null, "Quan sát ngoài cabin: gương vỡ, kính biến dạng, gạt mưa hỏng. Lên xe, chỉnh gương chiếu hậu trái và phải cho đúng tầm nhìn.", true, "M-095 §4.4 (tình trạng ngoài của cabin); §4.3 gạch 3", new Guid("0199e5a0-0000-7000-8006-000000000011"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000106"), "S01-F4D-06", null, "Bật khoá điện, không khởi động máy. Quan sát bảng đèn báo, đọc đồng hồ nhiên liệu (số 14) và đèn gần hết nhiên liệu (số 11).", true, "M-095 §2.4; §4.3 gạch 4 (phần đèn báo), gạch 5", new Guid("0199e5a0-0000-7000-8006-000000000011"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000107"), "S01-F4D-07", null, "Thử còi, xi-nhan trái và phải, đèn pha / cốt, đèn nhận biết (đèn xoay, công tắc số 16) và gạt mưa (công tắc số 19).", true, "M-095 §4.1 (đèn chiếu sáng, còi, gạt mưa, đèn nhận biết); §4.3…", new Guid("0199e5a0-0000-7000-8006-000000000011"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000108"), "S01-F4D-08", null, "Kiểm tra phanh khi máy tắt (giữ số N, phanh tay cài): đạp bàn đạp phanh để cảm nhận hành trình tự do (khoảng 1–2 cm); kéo thêm cần phanh tay để cảm nhận độ căng (kéo hết vẫn kéo thêm được là phanh không ăn, căng không kéo được là bó phanh). Làm quen chân ga và vị trí cần số D, L, N, R (không chuyển số). Tắt khoá điện.", true, "M-095 §4.4 (kiểm tra phanh ngoài khu vực thử; hành trình tự do…", new Guid("0199e5a0-0000-7000-8006-000000000011"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000109"), "S01-F4D-09", null, "Báo hư hỏng tìm được (nút Báo hư hỏng). Hư hỏng khắc phục được thì khắc phục trước (bước 2, 4 hoặc 5). Kết luận tình trạng xe: \"đủ điều kiện\" hoặc \"không hoạt động\" (treo thẻ, báo cáo). Xuống xe.", true, "M-095 §5.2.1 mục 4 (\"Xe hư hỏng phải được treo thẻ Không hoạt đ…", new Guid("0199e5a0-0000-7000-8006-000000000011"), (short)9 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000201"), "S02-F4D-01", null, "Khi máy còn tắt: thu chèn bánh, cất vào vị trí để chèn trên xe. Lên xe, ngồi vào ghế lái, thắt dây an toàn.", true, "M-095 §5.1 u) (vật chèn bánh để ở vị trí thuận lợi để sử dụng);…", new Guid("0199e5a0-0000-7000-8006-000000000021"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000202"), "S02-F4D-02", null, "Kiểm tra cần số ở N và phanh tay đã cài.", true, "M-095 §3.1 (\"Cần điều khiển số ở vị trí trung gian N\", \"Phanh t…", new Guid("0199e5a0-0000-7000-8006-000000000021"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000203"), "S02-F4D-03", null, "Ấn chìa khoá vào hết trong khoá điện, xoay ¼ vòng theo chiều kim đồng hồ (ON). Một số đèn tín hiệu sáng; chờ khoảng 5–10 giây đến khi đèn báo hâm nóng động cơ (xông) tắt.", true, "M-095 §3.1", new Guid("0199e5a0-0000-7000-8006-000000000021"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000204"), "S02-F4D-04", null, "Xoay tiếp chìa khoá theo chiều kim đồng hồ sang START để khởi động. Máy nổ thì thả tay, chìa khoá tự trả về vị trí ON. Không giữ ở START quá 30 giây.", true, "M-095 §3.1; §3.1 lưu ý 1", new Guid("0199e5a0-0000-7000-8006-000000000021"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000205"), "S02-F4D-05", null, "Nếu máy không nổ: xoay chìa khoá ngược chiều kim đồng hồ về vị trí tắt, chờ ít nhất 20 giây rồi làm lại bước 3 và 4.", true, "M-095 §3.1 lưu ý 2", new Guid("0199e5a0-0000-7000-8006-000000000021"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000206"), "S02-F4D-06", null, "Kiểm tra đèn báo và đồng hồ sau khi nổ máy: đèn áp suất nhớt (3) và đèn sạc ắc-quy (4) phải tắt; đèn nhiệt độ nước (2), lọc tách nước (12), lọc gió (13) không sáng; đèn phanh tay (10) vẫn sáng vì phanh tay đang cài. Đọc nhiệt độ nước và áp suất nhớt trên màn hình (15), nhiệt độ dầu hộp số (1), mức nhiên liệu (14). 8. Kiểm tra tĩnh khi máy nổ (giữ số N, phanh tay cài): đạp bàn đạp phanh, cảm nhận lực đạp nhẹ hơn lúc máy tắt (trợ lực hoạt động); đánh lái sang hai phía rồi trả về giữa, lực tác động nhẹ. 9. Kết luận. Bình thường: giữ máy nổ, số N, phanh tay cài, ngồi yên ở ghế lái chờ di chuyển. Có đèn cảnh báo sáng (2 hoặc 3) hay tiếng kêu lạ: tắt máy ngay, báo cáo, không vận hành xe.", true, "M-095 ch.7 mục \"Không được\" gạch 1, 2 (không tiếp tục nổ máy kh…", new Guid("0199e5a0-0000-7000-8006-000000000021"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000301"), "S03-F4D-01", null, "Trước khi chạy, đọc đèn báo và đồng hồ: máy nổ ổn định, không đèn cảnh báo nào sáng, số đang ở N, đèn phanh tay sáng. Nhắc lại thứ tự khởi hành tiến.", true, "M-095 §2.4 (đèn báo và đồng hồ); §3.2", new Guid("0199e5a0-0000-7000-8006-000000000031"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000302"), "S03-F4D-02", null, "Chạy tiến: đạp giữ phanh chân, chuyển cần số sang D (trên sân bằng phẳng chỉ dùng số D), ấn nút trên đầu cần phanh tay và hạ cần xuống để nhả phanh tay, nhả phanh chân, từ từ tăng ga ra làn tập. Chỉ dùng chân phải cho cả ga và phanh.", true, "M-095 §3.2 (cách đi tiến; số D trên sân bằng phẳng; lưu ý chỉ d…", new Guid("0199e5a0-0000-7000-8006-000000000031"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000303"), "S03-F4D-03", null, "Chạy thẳng khoảng 30 m rồi thử phanh: nhả ga, đạp phanh chân từ từ cho xe dừng êm đúng vạch dừng. Xe dừng thẳng, không chúi đầu đột ngột.", true, "M-095 §3.4 (“từ từ đạp phanh chân để xe dừng lại”); M-095 ch.7…", new Guid("0199e5a0-0000-7000-8006-000000000031"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000304"), "S03-F4D-04", null, "Thử số L khi xe còn đứng yên: giữ phanh chân, chuyển D sang L rồi về D. Số L (số tiến thứ hai) chỉ dùng khi kéo hàng nặng hoặc lên, xuống dốc; sân bằng phẳng không dùng L, tốc độ tối đa ở L thấp hơn ở D.", true, "M-095 §3.2 (số L chỉ dùng khi kéo hàng nặng hoặc lên, xuống dốc)", new Guid("0199e5a0-0000-7000-8006-000000000031"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000305"), "S03-F4D-05", null, "Nhả phanh, chạy tiếp tới khúc cua phải: giảm ga trước khi vào cua, đánh lái đều và liên tục, không phanh gấp trong cua, giữ xe trong làn 4 m, không chạm cọc tiêu. Tốc độ qua cua không quá 5 km/h.", true, "M-095 ch.7 lưu ý khi di chuyển 3 (không đánh lái, phanh gấp); 5…", new Guid("0199e5a0-0000-7000-8006-000000000031"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000306"), "S03-F4D-06", null, "Ra khỏi cua, dừng hẳn trước đầu làn lùi. Chỉ khi xe đã dừng hẳn mới đổi sang số lùi R; đổi số khi xe còn chạy thì mô phỏng từ chối và báo “Dừng hẳn xe trước khi đổi hướng”.", true, "M-095 §3.3 (cách đi lùi); M-095 ch.7 lưu ý khi di chuyển 5 (đổi…", new Guid("0199e5a0-0000-7000-8006-000000000031"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000307"), "S03-F4D-07", null, "Lùi thẳng giữa hai hàng cọc: ấn nút đầu cần phanh tay và hạ cần xuống, nhả phanh chân, từ từ tăng ga. Tốc độ lùi không quá 5 km/h (xe bị giới hạn 8 km/h ở số R). Nhìn qua gương và theo vạch, chỉnh lái nhỏ; đèn lùi và còi báo lùi tự bật.", true, "M-095 §3.3 (đi lùi: số R, nhả phanh tay, nhả phanh chân, từ từ…", new Guid("0199e5a0-0000-7000-8006-000000000031"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000308"), "S03-F4D-08", null, "Lùi hết 20 m, từ từ phanh dừng hẳn. Về số N, kéo cần phanh tay cài lại. Chưa tắt máy (tắt máy là việc của S04-F4D-DungDoTatMay).", true, "M-095 §3.4 (phanh chân dừng xe, về N, cài phanh tay)", new Guid("0199e5a0-0000-7000-8006-000000000031"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000309"), "S03-F4D-09", null, "Nhả phanh tay, vào số D, chạy tiến chậm về làn quay về, dừng cách dãy ô đỗ khoảng 20 m, đầu xe hướng vào bãi. Về N, cài phanh tay, giữ máy nổ, ngồi lại ghế lái.", true, "M-095 §3.2 và §3.4; trạng thái kết thúc khớp trạng thái bắt đầu…", new Guid("0199e5a0-0000-7000-8006-000000000031"), (short)9 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000401"), "S04-F4D-01", null, "Đạp giữ phanh chân, chuyển cần số sang D. Ấn nút trên đầu cần phanh tay và hạ cần xuống để nhả phanh tay. Nhả phanh chân, từ từ đạp ga cho xe đi chậm vào bãi (≤ 5 km/h, giá trị thử nghiệm). Chỉ dùng chân phải cho cả ga và phanh. Trời tối, mưa hoặc sương mù: bật đèn cốt và đèn xoay trước khi chạy.", true, "M-095 §3.2 (cách đi tiến và lưu ý dùng một chân phải); ch.7 lưu…", new Guid("0199e5a0-0000-7000-8006-000000000041"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000402"), "S04-F4D-02", null, "Quan sát phía trước và hai bên qua gương, xác định ô đỗ quy định và khoảng trống với thiết bị đang đỗ hai bên.", true, "M-095 §5.1 c) (tránh va chạm với phương tiện khác); §5.1 y) (đỗ…", new Guid("0199e5a0-0000-7000-8006-000000000041"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000403"), "S04-F4D-03", null, "Lái xe thẳng vào giữa ô, giữ xe nằm trong vạch, không chạm thiết bị hai bên.", true, "M-095 §5.2.2 (dừng / đỗ gọn gàng tại vị trí tập kết, ngoài vạch…", new Guid("0199e5a0-0000-7000-8006-000000000041"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000404"), "S04-F4D-04", null, "Nhả ga, từ từ đạp phanh chân để xe dừng hẳn trong ô. Không phanh gấp, không dùng phanh tay để hãm xe.", true, "M-095 §3.4 (\"Từ từ đạp phanh chân để xe dừng lại\"); ch.7 lưu ý…", new Guid("0199e5a0-0000-7000-8006-000000000041"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000405"), "S04-F4D-05", null, "Trả cần số về N.", true, "M-095 §3.4 (\"Trả cần số về vị trí trung hoà N\")", new Guid("0199e5a0-0000-7000-8006-000000000041"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000406"), "S04-F4D-06", null, "Ấn nút trên đầu cần phanh tay và kéo cần lên để gài phanh tay.", true, "M-095 §3.4", new Guid("0199e5a0-0000-7000-8006-000000000041"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000407"), "S04-F4D-07", null, "Tắt đèn cốt và đèn xoay nếu đang bật. Xoay khoá điện về vị trí tắt máy, rút chìa khoá.", true, "M-095 §3.4 (\"Xoay công tắc khóa điện chính … về vị trí tắt máy\"…", new Guid("0199e5a0-0000-7000-8006-000000000041"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000408"), "S04-F4D-08", null, "Tháo dây an toàn, xuống xe, đặt chèn bánh vào bánh xe.", true, "M-095 §5.2.2 (\"Đóng chèn, cài phanh tay khi rời khỏi xe\"); §5.1…", new Guid("0199e5a0-0000-7000-8006-000000000041"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000501"), "S05-F4D-01", null, "Dừng chờ ngoài vạch đỏ đến khi nhân viên xi-nhan ra tín hiệu cho phép vào khu vực phục vụ.", true, "M-095 §5.1 n); §5.2.2 b mục 3 (nhận tín hiệu từ nhân viên xi-nh…", new Guid("0199e5a0-0000-7000-8006-000000000051"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000502"), "S05-F4D-02", null, "Về D, nhả phanh tay, vào khu vực phục vụ với tốc độ ≤ 5 km/h. Không đi dưới thân, cánh hay động cơ tàu bay.", true, "M-095 §5.2.2 (tốc độ 5 km/h); §5.1 i); ch.7 Nghiêm cấm mục 2", new Guid("0199e5a0-0000-7000-8006-000000000051"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000503"), "S05-F4D-03", null, "Tiếp cận xe nâng hàng theo kiểu đã chọn, theo tín hiệu tay. TIẾN: đi thẳng tới. LÙI: dừng hẳn, quan sát phía sau, về R rồi lùi chậm đưa dolly về phía xe nâng.", true, "M-095 §8.2.1; §5.2.2 b mục 3; ch.7 mục 5", new Guid("0199e5a0-0000-7000-8006-000000000051"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000504"), "S05-F4D-04", null, "Nếu mất tín hiệu (nhân viên xi-nhan khuất tầm nhìn): dừng ngay, chờ có tín hiệu lại mới đi tiếp.", true, "M-095 §5.2.2 b mục 3 (dừng tiếp cận khi không quan sát thấy tín…", new Guid("0199e5a0-0000-7000-8006-000000000051"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000505"), "S05-F4D-05", null, "Dừng đúng điểm trước xe nâng hàng theo tín hiệu dừng, về N, cài phanh tay.", true, "M-095 §5.2.2; §3.4", new Guid("0199e5a0-0000-7000-8006-000000000051"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000601"), "S06-F4D-01", null, "Chờ ở điểm chờ ngoài vạch đỏ. Quan sát: tàu bay đã dừng hẳn, chèn bánh, động cơ tắt, đèn chống va chạm tắt; xe băng chuyền đã áp vào tàu bay và đứng yên. Trong lúc chờ, nhân viên bốc xếp lấy chèn chóp trên moóc; giữ xe đứng yên đến khi họ ra xa.", true, "M-095 §5.1 n) (chỉ tiếp cận khi tàu bay đã dừng hẳn, chèn bánh,…", new Guid("0199e5a0-0000-7000-8006-000000000061"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000602"), "S06-F4D-02", null, "Nhận tín hiệu tiếp cận từ nhân viên xi-nhan. Đạp giữ phanh chân, chuyển D, nhả phanh tay.", true, "M-095 §5.2.2 mục 3 (\"Nhận tín hiệu từ nhân viên xi-nhan và tiếp…", new Guid("0199e5a0-0000-7000-8006-000000000061"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000603"), "S06-F4D-03", null, "Tiếp cận chậm (≤ 5 km/h) theo hướng song song với thân tàu bay, moóc vuông góc với băng chuyền. Luôn quan sát chướng ngại vật; không đi dưới thân, cánh tàu bay.", true, "M-095 §5.2.2 mục 3 (tốc độ không quá 5 km/h; trolly tiếp cận so…", new Guid("0199e5a0-0000-7000-8006-000000000061"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000604"), "S06-F4D-04", null, "Không thấy tín hiệu, hoặc nhân viên xi-nhan ra tín hiệu dừng: dừng ngay (trong 3 giây), chờ có tín hiệu lại.", true, "M-095 §5.2.2 mục 3 (\"Dừng tiếp cận khi không quan sát thấy tín…", new Guid("0199e5a0-0000-7000-8006-000000000061"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000605"), "S06-F4D-05", null, "Theo tín hiệu, phanh chân nhẹ để dừng hẳn khi cửa moóc cách đầu băng chuyền 10–15 cm.", true, "M-095 §5.2.2 mục 3 (\"cửa trolly cách đầu băng 10-15cm\"); §3.4", new Guid("0199e5a0-0000-7000-8006-000000000061"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000606"), "S06-F4D-06", null, "Về N, cài phanh tay. Ra tín hiệu sẵn sàng cho nhân viên vận hành xe băng chuyền.", true, "M-095 §3.4; §5.1 v); §5.2.2 mục 5 (\"Sau khi tiếp cận xe băng ch…", new Guid("0199e5a0-0000-7000-8006-000000000061"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000607"), "S06-F4D-07", null, "Ngồi yên ở ghế lái trong lúc bốc xếp (rút gọn trong mô phỏng). Không rời xe khi máy đang nổ.", true, "M-095 ch.7 Nghiêm cấm 3; §5.1 m)", new Guid("0199e5a0-0000-7000-8006-000000000061"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000608"), "S06-F4D-08", null, "Khi có tín hiệu rời đi: đạp giữ phanh, chuyển D, nhả phanh tay, rời khỏi xe băng chuyền ≤ 5 km/h theo hướng chỉ dẫn, ra điểm chờ ngoài vạch đỏ.", true, "M-095 §5.2.2 mục 5 (\"Rời khỏi xe băng chuyền với tốc độ không q…", new Guid("0199e5a0-0000-7000-8006-000000000061"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000609"), "S06-F4D-09", null, "Dừng hẳn ngoài vạch đỏ, về N, cài phanh tay.", true, "M-095 §3.4; §5.2.2 (đỗ ngoài vạch đỏ, không cản trở tàu bay và…", new Guid("0199e5a0-0000-7000-8006-000000000061"), (short)9 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000701"), "S07-F4D-01", null, "Chờ ở điểm chờ ngoài vạch đỏ phía sau tàu bay. Quan sát: tàu bay đã dừng hẳn, đã chèn bánh, động cơ tắt. Đèn chống va chạm còn nháy thì tiếp tục giữ xe đứng yên đến khi tắt hẳn.", true, "M-095 §5.1 n) gạch 1 (\"Chỉ được phép tiếp cận khi tàu bay đã dừ…", new Guid("0199e5a0-0000-7000-8006-000000000071"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000702"), "S07-F4D-02", null, "Nhận tín hiệu tiếp cận của nhân viên vận hành thiết bị cấp điện. Đạp giữ phanh chân, chuyển D, nhả phanh tay.", true, "M-095 §5.1 n) gạch 4 (phải có người hướng dẫn khi tiếp cận tàu…", new Guid("0199e5a0-0000-7000-8006-000000000071"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000703"), "S07-F4D-03", null, "Tiếp cận từ phía sau tàu bay theo vạch dẫn, đi vòng bên ngoài đầu cánh, tốc độ ≤ 5 km/h, không tăng tốc hoặc phanh đột ngột. Không đi dưới thân, cánh, động cơ; không cắt qua phía trước mũi tàu bay.", true, "M-095 §5.2.4 (\"Tiếp cận vị trí phục vụ từ phía sau tàu bay sau…", new Guid("0199e5a0-0000-7000-8006-000000000071"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000704"), "S07-F4D-04", null, "Không thấy tín hiệu, hoặc người hướng dẫn ra tín hiệu dừng: dừng ngay (trong 3 giây), chờ có tín hiệu lại.", true, "M-095 §5.1 n) gạch 4; SRS 3.12.11 (dừng trong 3 giây)", new Guid("0199e5a0-0000-7000-8006-000000000071"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000705"), "S07-F4D-05", null, "Tạo góc cua hợp lý, đánh lái vừa phải để moóc không gập góc, đưa GPU vào ô: thân GPU dọc theo trục tàu bay, ngoài càng mũi khoảng 3 m, cách trục giữa khoảng 3 m. Xe đầu kéo nằm phía trước GPU, ngoài thân tàu bay.", true, "M-095 §5.2.4 (\"Tạo 1 góc cua hợp lý để GPU đỗ theo dọc trục giữ…", new Guid("0199e5a0-0000-7000-8006-000000000071"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000706"), "S07-F4D-06", null, "Theo tín hiệu dừng, phanh chân nhẹ để dừng hẳn khi GPU nằm trong ô. Không dùng phanh tay để hãm khi xe chưa dừng.", true, "M-095 §3.4; §5.1 b); ch.7 lưu ý khi di chuyển 4", new Guid("0199e5a0-0000-7000-8006-000000000071"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000707"), "S07-F4D-07", null, "Về N, cài phanh tay. Ngồi yên ở ghế lái, báo đã đặt GPU vào vị trí. Tháo moóc và dựng càng GPU làm ở S09-F4D (chế độ THÁO), sau khi tắt máy.", true, "M-095 §3.4; §5.1 v); ch.7 Nghiêm cấm 3; §5.2.4 (càng moóc điện…", new Guid("0199e5a0-0000-7000-8006-000000000071"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000801"), "S08-F4D-01", null, "Dừng hẳn trước ô. Quan sát hai bên và phía sau qua gương chiếu hậu, xác định ô đỗ và khoảng trống hai bên.", true, "M-095 §5.1 c); §5.2.2", new Guid("0199e5a0-0000-7000-8006-000000000081"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000802"), "S08-F4D-02", null, "Đạp giữ phanh chân, chỉ chuyển cần số sang R khi xe đã dừng hẳn.", true, "M-095 §3.3; ch.7 mục 5", new Guid("0199e5a0-0000-7000-8006-000000000081"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000803"), "S08-F4D-03", null, "Nhả phanh tay.", true, "M-095 §3.6", new Guid("0199e5a0-0000-7000-8006-000000000081"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000804"), "S08-F4D-04", null, "Nhả phanh chân, lùi thật chậm (≤ 5 km/h, giá trị minh hoạ). Đánh lái ngược chiều để đưa đuôi dolly về phía ô: muốn dolly lệch sang trái thì đánh lái sang phải và ngược lại.", true, "M-095 §3.3; §8.2.1 (kéo 01 dolly di chuyển lùi)", new Guid("0199e5a0-0000-7000-8006-000000000081"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000805"), "S08-F4D-05", null, "Khi dolly đã bắt đầu vào hướng ô: trả lái từ từ cho xe đi theo dolly, giữ góc gập nhỏ. Không đánh lái hoặc phanh gấp.", true, "M-095 ch.7 mục 3; Phụ lục 1 §1.2", new Guid("0199e5a0-0000-7000-8006-000000000081"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000806"), "S08-F4D-06", null, "Nếu dolly lệch quá hoặc gập góc: dừng hẳn, về D, tiến lên một đoạn cho xe và dolly thẳng lại, dừng hẳn, về R rồi lùi lại. Được chỉnh tối đa 2 lần.", true, "M-095 ch.7 mục 5", new Guid("0199e5a0-0000-7000-8006-000000000081"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000807"), "S08-F4D-07", null, "Khi dolly đã nằm trọn trong ô và gần thẳng hàng với xe: đạp phanh dừng hẳn, về N, cài phanh tay.", true, "M-095 §3.4; §5.2.2 (đỗ gọn tại vị trí tập kết, ngoài vạch đỏ)", new Guid("0199e5a0-0000-7000-8006-000000000081"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000901"), "S09-F4D-01", null, "Quan sát phía sau qua gương, chỉ chuyển sang R khi xe đã dừng hẳn, nhả phanh tay.", true, "M-095 §3.3; ch.7 mục 5", new Guid("0199e5a0-0000-7000-8006-000000000091"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000902"), "S09-F4D-02", null, "Lùi thật chậm đến càng dolly, dừng hẳn khi móc kéo thẳng hàng và sát vòng càng.", true, "M-095 §5.1 b); §8.2.1", new Guid("0199e5a0-0000-7000-8006-000000000091"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000903"), "S09-F4D-03", null, "Về N, cài phanh tay, tắt máy và rút chìa trước khi rời ghế lái. Xuống xe, đặt chèn bánh cho xe.", true, "M-095 §5.1 m); ch.7 mục 3; §5.2.2", new Guid("0199e5a0-0000-7000-8006-000000000091"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000904"), "S09-F4D-04", null, "Xuống xe: rút chốt chặn, đặt vòng càng dolly vào móc kéo, cắm chốt chặn lại và lắc kiểm tra chốt đã vào hết.", true, "M-095 §3.5 Móc kéo; Phụ lục 3 §3.5", new Guid("0199e5a0-0000-7000-8006-000000000091"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000905"), "S09-F4D-05", null, "Kiểm tra chốt khoá ULD trên dolly đã nâng (ULD bị giữ chặt).", true, "M-095 §5.2.2 (kiểm tra thẻ mâm, lưới chằng, chốt dolly); Phụ lụ…", new Guid("0199e5a0-0000-7000-8006-000000000091"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000906"), "S09-F4D-06", null, "Nhả phanh tay dolly (nhấc càng khỏi vị trí phanh).", true, "M-095 Phụ lục 1 §1.3.5; Phụ lục 3 §3.6", new Guid("0199e5a0-0000-7000-8006-000000000091"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000907"), "S09-F4D-07", null, "Cất chèn bánh của xe, lên xe, khởi động lại, giữ xe đứng yên ở N với phanh tay cài. THÁO", true, "M-095 §3.1", new Guid("0199e5a0-0000-7000-8006-000000000091"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000908"), "S09-F4D-08", null, "Kiểm tra xe đã dừng hẳn, về N, cài phanh tay; tắt máy, rút chìa trước khi rời ghế lái. Xuống xe, đặt chèn bánh cho xe.", true, "M-095 §5.1 j), m); ch.7 mục 3", new Guid("0199e5a0-0000-7000-8006-000000000091"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000909"), "S09-F4D-09", null, "Cài phanh tay dolly (rơ-moóc GPU thì dựng càng để phanh có hiệu lực) và đặt chèn bánh cho dolly.", true, "M-095 §5.2.4; Phụ lục 1 §1.3.5", new Guid("0199e5a0-0000-7000-8006-000000000091"), (short)9 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000910"), "S09-F4D-10", null, "Rút chốt chặn, nhấc vòng càng ra khỏi móc kéo, cắm chốt chặn lại vào móc.", true, "M-095 §3.5; Phụ lục 3 §3.5", new Guid("0199e5a0-0000-7000-8006-000000000091"), (short)10 },
                    { new Guid("0199e5a0-0000-7000-8007-000000000911"), "S09-F4D-11", null, "Cất chèn bánh của xe, lên xe, khởi động, về D, nhả phanh tay, tiến chậm khoảng 2 m tách khỏi càng; dừng hẳn, về N, cài phanh tay.", true, "M-095 §3.2; §3.4", new Guid("0199e5a0-0000-7000-8006-000000000091"), (short)11 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001001"), "S10-F4D-01", null, "Chọn tuyến ĐI hoặc VỀ. Kiểm tra đoàn xe: dolly nối chắc, chốt chặn đã cài, phanh tay dolly đã nhả. Đạp giữ phanh chân, vào số D, nhả phanh tay, nhả phanh chân, tăng ga từ từ. Chỉ dùng số L khi kéo ULD nặng.", true, "M-095 §3.2; §5.1 j) (kiểm tra chốt cần kéo đã lắp chắc trước kh…", new Guid("0199e5a0-0000-7000-8006-000000000101"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001002"), "S10-F4D-02", null, "Ra khỏi bãi GSE chậm (không quá 10 km/h), đi giữa làn vào đường nối SVC-C1. Vào cua đủ rộng để dolly không cắt vào mép đường hay thiết bị đỗ hai bên; nhìn gương theo dõi dolly.", true, "M-095 §5.1 f) (giảm tốc khi vào góc cua); SRS BR-14 (vùng tốc đ…", new Guid("0199e5a0-0000-7000-8006-000000000101"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001003"), "S10-F4D-03", null, "Tiến tới chỗ cắt X1 với đường lăn: giảm tốc, dừng đúng vạch dừng (cách tâm chỗ cắt 17 m). Quan sát tàu bay đang lăn trên TL-A, chờ tàu bay đi qua hẳn khỏi điểm giao cắt rồi mới đi tiếp.", true, "M-095 §5.1 e) (tại giao điểm với đường lăn phải quan sát, dừng…", new Guid("0199e5a0-0000-7000-8006-000000000101"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001004"), "S10-F4D-04", null, "Khi đã hết tàu bay và nhìn hai phía rõ: nhả phanh, tăng ga đều qua chỗ cắt, không dừng giữa chỗ cắt. Sau X1 chạy trên đường công vụ SVC-1 trong làn của mình, không quá 20 km/h.", true, "M-095 §5.1 e), g) (không dừng, đỗ trên đường công vụ); §5.2.2 (…", new Guid("0199e5a0-0000-7000-8006-000000000101"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001005"), "S10-F4D-05", null, "Chạy tới khu phục vụ tàu bay: khi qua vạch đỏ giảm xuống không quá 5 km/h; không đi dưới thân, cánh, động cơ tàu bay và không cắt ngang luồng hành khách.", true, "M-095 §5.2.2 (5 km/h trong khu vực phục vụ tàu bay); §5.1 h), i…", new Guid("0199e5a0-0000-7000-8006-000000000101"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001006"), "S10-F4D-06", null, "Tới điểm chờ ngoài vạch đỏ: nhả ga, phanh êm, dừng thẳng đoàn xe trước vạch, không cản đường công vụ.", true, "M-095 §5.1 g); §5.2.2 (dừng ngoài vạch đỏ, không cản thiết bị k…", new Guid("0199e5a0-0000-7000-8006-000000000101"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001007"), "S10-F4D-07", null, "Về N, ấn nút đầu cần phanh tay và kéo cần lên cài phanh tay. Giữ máy nổ, ngồi lại ghế lái. Tuyến VỀ: làm các bước 5 → 2 theo thứ tự ngược lại (ra khỏi khu phục vụ tàu bay không quá 5 km/h → đường công vụ → chỗ cắt X1 nhường tàu bay → bãi GSE), bước 6 và 7 dừng ở ô tập kết. Ban đêm, mưa, sương mù: bật đèn cốt và đèn xoay trước khi chạy (M-095 ch.7 lưu ý khi di chuyển 1), bài luyện tập đặt điều kiện này ở môi trường của stage.", true, "M-095 §3.4; §5.1 v)", new Guid("0199e5a0-0000-7000-8006-000000000101"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001101"), "S01-F16D-01", null, "Xác nhận nhiệm vụ và trạng thái an toàn. Đọc phiếu A320; quan sát động cơ tắt, số N, phanh tay ON, chèn bánh và cần chưa nối. Chỉ xác nhận khi đúng trạng thái; giữ các trạng thái này trong suốt bài.", true, "M-096 §2.4.3–2.4.4; §2.5.1 (N, phanh tay); §7.4, tr.7-5 (xe trê…", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001102"), "S01-F16D-02", null, "Kiểm tra gầm xe và khoang động cơ. Quan sát từng vùng dưới gầm, động cơ, hộp số/cầu; tìm rò dầu, nhiên liệu, nước làm mát. Mở khoang khi máy tắt; xem dây cu-roa và cơ cấu dẫn động bằng quan sát. Có bất thường thì báo đúng vị trí ngay.", true, "M-096 §7.1 (khoang động cơ a,d; truyền động a); §7.3 gạch 1, tr…", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001103"), "S01-F16D-03", null, "Kiểm tra chất lỏng khi máy nguội. Rút thước dầu động cơ, lau, cắm lại rồi đọc mức giữa Min–Max; quan sát màu dầu. Kiểm tra nước làm mát khi máy nguội và đóng chặt nắp. Báo thiếu/bất thường; bài này không yêu cầu tự châm hay sửa. Không kiểm tra dầu hộp số theo dải HOT khi máy đang tắt.", true, "M-096 §7.1 (mức chất lỏng); §7.4, tr.7-4–7-5 (dầu động cơ, nước…", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001104"), "S01-F16D-04", null, "Kiểm tra ngoại thất, bánh xe và thiết bị an toàn. Quan sát khung/vỏ, kính, gương, đèn, gạt mưa và bình chữa cháy; kiểm tra cả 4 lốp, đo từng lốp và đối chiếu trị số quy định cho F16D. Xác nhận chèn bánh còn đúng vị trí. Báo lốp hỏng hoặc thiết bị thiếu.", true, "M-096 §2.3.2.7 (8,27 bar / 120 psi); §7.1; §7.3; §7.4, tr.7-3 v…", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001105"), "S01-F16D-05", null, "Kiểm tra hệ thống thủy lực của xe. Đọc thước mức dầu thùng thủy lực; quan sát ống cứng/mềm, các đầu nối và xy lanh để tìm rò rỉ, nứt, hỏng. Kiểm tra phần nhìn được của mạch phanh/lái. Không nới đầu nối hay bật bơm khẩn nguy để thử trong bài này.", true, "M-096 §2.3.2.9, §2.3.2.11; §7.1 (phanh/lái/thủy lực), tr.7-1.", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001106"), "S01-F16D-06", null, "Nhận biết cabin và đọc màn hình khi bật điện. Lên cabin, chỉnh gương; nhận biết ga, phanh, vô lăng, cần số, phanh tay, khóa điện, cắt mát và công tắc bơm khẩn nguy. Giữ N và phanh tay ON; bật cắt mát rồi khóa ON, không START. Đọc mức nhiên liệu, N, phanh tay và chọn các mục giải thích màn hình bên dưới.", true, "M-096 §2.4.1–2.4.12; §2.5.1 (ON); §7.1; §7.3; §7.4, tr.7-6.", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001107"), "S01-F16D-07", null, "Thử thiết bị điện và nhận biết bàn đạp. Thử riêng còi, xi-nhan trái/phải, đèn cốt/pha, đèn nhận biết và gạt mưa; quan sát phản hồi của từng thiết bị, sau đó trả OFF. Nhận biết chân ga; ấn bàn đạp phanh để kiểm tra hành trình tự do, giữ phanh tay cài và số N. Kết thúc: khóa OFF rồi cắt mát OFF; xuống xe.", true, "M-096 §2.4.1, §2.4.12; §7.1; §7.3, tr.7-3; §7.4, tr.7-4 (hành t…", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001108"), "S01-F16D-08", null, "Chọn đúng chủng loại cần kéo. Đọc nhãn/chủng loại tàu bay phục vụ trên từng cần, đối chiếu phiếu A320. Chọn HYDRO TOWA320S20RH1; không suy từ màu sơn hay kích thước. Cần HYDRO TOWUNIV4S20RH1 có danh sách tàu bay thân rộng, không có A320, nên không được chọn cho nhiệm vụ này.", true, "M-096 §12.3.1, tr.12-3; §12.4.1, tr.12-5; §12.6, tr.12-11 (đúng…", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001109"), "S01-F16D-09", null, "Kiểm tra thân cần và hai đầu nối. Quan sát toàn thân, vòng móc phía xe, đầu móc càng mũi và cơ cấu khóa: không nứt, biến dạng, mòn/hỏng rõ ràng; xem chốt móc xe và xích giữ chốt. Kiểm tra khóa của cần khi rời tải; không đưa cần vào móc xe hay càng tàu bay.", true, "M-096 §2.3.2.3; §12.3.3–12.3.5; §12.5.1–12.5.2; §12.6, tr.12-10…", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)9 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001110"), "S01-F16D-10", null, "Kiểm tra chốt cắt và chốt dẫn hướng. Mở góc nhìn đầu cần; xác định đúng chốt cắt bảo vệ và chốt dẫn hướng. Kiểm tra chốt có mặt, nguyên vẹn và đúng chủng loại của cần. Đọc giải thích: chốt cắt bảo vệ kết cấu khi quá tải; không thay bằng bu-lông/chốt tùy ý, không rút hay thay chốt trong bài.", true, "M-096 §12.3.6; §12.5.3 (lắp chốt đúng quy cách); §12.6, tr.12-1…", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)10 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001111"), "S01-F16D-11", null, "Kiểm tra chốt dự phòng. Quan sát vị trí giữ chốt dự phòng, đếm và đối chiếu số lượng 1 hoặc 2 theo loại cần đã chọn; kiểm tra đúng chủng loại. Client hiển thị số lượng yêu cầu theo cấu hình của chính cần, không tự mặc định mọi cần đều 2 chốt. Thiếu chốt thì báo; chưa được kết luận cần đủ điều kiện.", true, "M-096 §12.6, tr.12-11: 1 hoặc 2 tùy loại cần, đúng chủng loại t…", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)11 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001112"), "S01-F16D-12", null, "Kiểm tra thủy lực nâng/hạ và bánh cần. Quan sát mức dầu, đầu xy lanh, dấu rò; kiểm tra bơm tay và cơ cấu nâng/hạ bằng thao tác không tải có kiểm soát, giữ bánh đỡ thân cần khi chưa nối. Kiểm tra 2 bánh và đo áp suất; với TOWA320S20RH1 đối chiếu 7 bar. Không thu bánh khỏi mặt đất khi cần chưa được nối đỡ đúng quy trình.", true, "M-096 §12.3.4, tr.12-5 (7 bar); §12.5.2, tr.12-8–12-9; §12.6, t…", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)12 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001113"), "S01-F16D-13", null, "Báo hư hỏng, khắc phục hoặc đổi cần. Chọn Báo hư hỏng với đối tượng, vị trí và loại quan sát được; báo ngay khi phát hiện, không cần chờ bước này. Gương lệch thì chỉnh; thiếu chèn thì đặt lại. Cần thiếu chốt/hỏng thì đánh dấu không sử dụng; dùng nút Đổi cần dự phòng (thao tác bố trí của mô phỏng), đọc nhãn và lặp lại bước 8–12 trên cần mới. Không tự sửa chốt hay rò dầu.", true, "M-096 §7.3 (gương); §7.4, tr.7-6 (báo bất thường); §12.6; SRS §…", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)13 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001114"), "S01-F16D-14", null, "Kết luận riêng xe và cần, bàn giao trạng thái. Đối chiếu checklist, kết luận xe và cần: đủ điều kiện trong phạm vi kiểm tra khi tắt máy, hoặc không hoạt động kèm báo cáo. Đóng khoang, trả toàn bộ điện OFF, N, phanh tay ON, chèn bánh còn đặt; cần chưa nối, có bánh đỡ. Xác nhận kết thúc khi học viên đứng cạnh xe. Phân nhánh an toàn: Nếu phát hiện rò nhiên liệu, hỏng phanh/lái hoặc bất thường không cho phép tiếp tục kiểm tra: báo ngay, giữ xe ngừng hoạt động; không cấp điện/thao tác trên phần hỏng. Mục không thể làm an toàn ghi “không thực hiện do hư hỏng”, miễn trừ khỏi lỗi bỏ mục và không đánh dấu đạt. Kết luận đúng là không hoạt động; nhánh dừng an toàn này được tính đã xử lý. Ở chế độ học, đọc tooltip tĩnh để hoàn thành nhận biết. Phần chuyển bài: Tiếng ồn/rung/màu khí xả, thông số khi máy chạy thuộc S02; thử hiệu lực phanh/lái tại khu vực thử thuộc S03 (§7.4, tr.7-4–7-5). Không xác nhận chúng đạt từ bài kiểm tra máy tắt.", true, "M-096 §7.1, §7.3–7.4, §12.6; SRS §3.12.2. Trạng thái bàn giao l…", new Guid("0199e5a0-0000-7000-8006-000000000111"), (short)14 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001201"), "S02-F16D-01", null, "Xác nhận xe đã kiểm tra và được phép khởi động. Đọc kết quả S01/cấu hình vào bài: xe đủ điều kiện, không còn thẻ không hoạt động. Quan sát xe đứng yên, N, phanh tay cài, chèn bánh; xác nhận vùng quanh xe an toàn và cửa khoang đã đóng. Có hư hỏng chưa xử lý thì báo, không đề máy.", true, "M-096 ch.10, tr.10-1 (chưa kiểm tra/xe hỏng không được điều khi…", new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001202"), "S02-F16D-02", null, "Thu chèn khi máy còn tắt, lên ghế lái và thắt dây. Xác nhận N và phanh tay ON rồi mới thu chèn, cất đúng vị trí trên xe. Lên cabin, ngồi vào ghế lái, điều chỉnh ghế/gương và thắt dây; không để việc thu chèn tới sau khi máy nổ. Trình tự này chuẩn bị đúng đầu vào của S03.", true, "SRS §3.11.1 (dây an toàn); M-096 §2.3.2.2 (ghế/gương), §7.3 (gư…", new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001203"), "S02-F16D-03", null, "Xác nhận phanh tay ON và cần số N. Kiểm tra vị trí công tắc phanh tay ON và cần số ở trung hòa N. Khi nguồn còn OFF đọc vị trí điều khiển; sau khi cấp điện đối chiếu chỉ thị ở bước 5. Chưa đủ hai điều kiện thì không chuyển sang đề máy.", true, "M-096 §2.5.1 gạch 1–2, tr.2-20; §2.4.3–2.4.4, §2.4.11.", new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001204"), "S02-F16D-04", null, "Bật cầu dao ắc-quy / cắt mát. Chuyển công tắc bình ắc-quy (khóa mát) sang ON; giữ khóa điện ở OFF cho tới bước tiếp. Chọn chú giải để biết đây là công tắc cấp nguồn tổng; công tắc bơm điện thủy lực khẩn nguy là thiết bị khác, không dùng thay cắt mát.", true, "M-096 §2.4.12, tr.2-20 (công tắc 21 và 25); SRS Table 26, dòng…", new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001205"), "S02-F16D-05", null, "Xoay khóa điện sang ON và đọc chỉ thị trước khi đề. Xoay công tắc điện chính sang ON; quan sát màn hình và các đèn tín hiệu sáng theo cấu hình xe. Xác nhận lại N, phanh tay cài, tốc độ 0 và mức nhiên liệu. Có cảnh báo kỹ thuật thực sự thì báo và không START. Chỉ thị tự kiểm tra khi ON cần phân biệt với lỗi còn tồn tại sau khi nổ máy.", true, "M-096 §2.5.1 gạch 3, tr.2-20; §2.4.2–2.4.7; §7.4, tr.7-6. Không…", new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001206"), "S02-F16D-06", null, "Đề START không quá 30 giây, nhả ngay khi máy nổ. Xoay từ ON sang START, theo dõi thời gian đề. Khi động cơ đã nổ (trạng thái và âm thanh xác nhận), thả tay để khóa tự trả về ON. Không đạp ga để hâm nóng, không xoay START lại khi máy đang chạy. Nếu chưa nổ thì kết thúc lần đề chậm nhất ở 30 giây rồi sang bước 7.", true, "M-096 §2.5.1 gạch 4–5 và lưu ý 1, tr.2-20. Bảo vệ mô phỏng ngắt…", new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001207"), "S02-F16D-07", null, "Nếu chưa nổ: trả ON, chờ ít nhất 20 giây rồi thử lại. Trả khóa ngược chiều kim đồng hồ về ON; đợi ít nhất 20 giây tính từ lúc lần đề thật sự kết thúc rồi mới ON → START lại. Mỗi lần thử vẫn không quá 30 giây. Nếu máy nổ ở lần đầu, nhánh này không phát sinh: không tạo hỏng giả để bắt học viên thử lại.", true, "M-096 §2.5.1 lưu ý 2, tr.2-21: về ON, chờ tối thiểu 20 giây. Lệ…", new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001208"), "S02-F16D-08", null, "Để máy chạy không tải, hâm nóng. Giữ N và phanh tay ON, không đạp ga, không vào số/nhả phanh. Theo dõi máy và cảnh báo liên tục ngay sau khi nổ; có cảnh báo buộc dừng thì tắt/báo ngay, không đợi hâm nóng xong. Mô phỏng tạm dùng 60 giây không tải liên tục; chưa đủ thời gian hoặc trạng thái máy chưa bình thường thì chưa được kết luận sẵn sàng.", true, "M-096 §2.5.1 gạch 5, tr.2-20 (không tải, hâm nóng). Mốc 60 giây…", new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001209"), "S02-F16D-09", null, "Kiểm tra đèn báo và đồng hồ sau khi nổ máy. Đọc lần lượt nhóm chỉ thị bên dưới; xác nhận N, phanh tay, tốc độ 0, nhiên liệu, thông số động cơ và thủy lực. Khi số đọc đã có hiệu lực, đèn nhiệt độ/áp suất dầu bôi trơn hoặc vùng đỏ là bất thường. Không tiếp tục nổ máy khi nhiệt độ động cơ/nước >95°C hoặc áp suất dầu bôi trơn Tô sáng: EDM, màn hình số/chẩn đoán của xe, cảnh báo, nhiệt độ động cơ, áp suất dầu bôi trơn, áp suất thủy lực.", true, "M-096 §2.5.1 gạch cuối, tr.2-21; §2.4; §7.4, tr.7-6; ch.10, tr.…", new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)9 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001210"), "S02-F16D-10", null, "Quan sát tình trạng động cơ ở không tải. Từ vị trí lái, nghe tiếng máy, quan sát rung và khí xả qua góc nhìn quan sát của mô phỏng; không xuống xe, không mở khoang hay chạm bộ phận đang quay/nóng. Ghi nhận bình thường hoặc báo bất thường. Không thực hiện thử phanh bằng ga/vào số; thử hiệu lực khi di chuyển để S03.", true, "M-096 §7.1 (khoang động cơ c,e), tr.7-1; §7.3; ch.10, tr.10-1–1…", new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)10 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001211"), "S02-F16D-11", null, "Kết luận và bàn giao trạng thái sẵn sàng. Đọc lại kết quả, xác nhận chỉ khi đủ hâm nóng và đủ các mục kiểm tra. Giữ khóa ON, cắt mát ON, máy nổ không tải, N, phanh tay ON, tốc độ 0; chèn đã cất, đã thắt dây và ngồi ghế lái. Xác nhận chế độ đang là 2 bánh trước, bánh hướng thẳng; không vào số hay cho xe lăn để hoàn thành.", true, "M-096 §2.5.1; §2.5.2 (chế độ theo nhiệm vụ); ch.10, tr.10-1. Tr…", new Guid("0199e5a0-0000-7000-8006-000000000121"), (short)11 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001301"), "S03-F16D-01", null, "Trước khi chạy, đọc bảng đồng hồ: màn hình EDM (tốc độ, nhiên liệu), màn hình số EATON / SPICER, đèn phanh tay; xác định phanh tay ON, cần số N; xem chế độ lái đang chọn trên màn hình chế độ lái (2 bánh trước, 4 bánh hoặc cua bò).", true, "M-096 §2.4.2 – 2.4.6 (màn hình số, hướng xe, phanh tay, EDM, ch…", new Guid("0199e5a0-0000-7000-8006-000000000131"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001302"), "S03-F16D-02", null, "Chọn chế độ lái theo nhiệm vụ: sắp chạy trên đường công vụ không tải nên chọn 2 bánh trước. Bấm công tắc chọn chế độ lái khi xe còn đứng yên; HUD xác nhận chế độ đã chọn.", true, "M-096 §2.5.2 (chọn chế độ lái theo nhiệm vụ và khu vực; trên đư…", new Guid("0199e5a0-0000-7000-8006-000000000131"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001303"), "S03-F16D-03", null, "Chạy tiến: đạp giữ phanh chân, chọn số tiến, nhả phanh tay, nhả phanh chân, từ từ tăng ga. Xe lắp hộp số power shift chỉ dùng một chân phải cho cả ga và phanh.", true, "M-096 §2.5.3 (di chuyển tiến); §2.5.2 lưu ý (chỉ dùng một chân…", new Guid("0199e5a0-0000-7000-8006-000000000131"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001304"), "S03-F16D-04", null, "Chạy thẳng trên làn tập, tăng tới khoảng 20 km/h (không quá 25 km/h khi không tải), rồi nhả ga và phanh chân dừng êm đúng vạch dừng thử phanh.", true, "M-096 §8.1.2 b) (không quá 25 km/h khi chạy không tải); §2.5.5…", new Guid("0199e5a0-0000-7000-8006-000000000131"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001305"), "S03-F16D-05", null, "Đổi chế độ lái khi xe dừng hẳn: dừng ở vạch giữa làn, chọn 4 bánh chủ động, xem màn hình chế độ lái đổi theo, chạy thử một đoạn ngắn thấy xe quay vòng gọn hơn rồi dừng và trả về 2 bánh trước. Chế độ 4 bánh dùng khi đẩy lùi tàu bay. Bấm đổi lúc xe đang chạy thì mô phỏng từ chối: “Dừng hẳn xe rồi mới đổi chế độ lái”.", true, "M-096 §2.5.2 (đẩy lùi tàu bay nên chọn chế độ 4 bánh chủ động);…", new Guid("0199e5a0-0000-7000-8006-000000000131"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001306"), "S03-F16D-06", null, "Qua khúc cua phải bằng 2 bánh trước: giảm ga trước cua, đánh lái đều và liên tục, giữ xe trong làn, không tăng tốc hay phanh đột ngột giữa cua.", true, "M-096 §8.1.2 a) (không tăng tốc hoặc dừng đột ngột, áp dụng như…", new Guid("0199e5a0-0000-7000-8006-000000000131"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001307"), "S03-F16D-07", null, "Tránh vật cản bằng cua bò: gặp cọc chắn giữa làn thì dừng hẳn, chọn chế độ cua bò, tiến rất chậm cho xe đi chéo sang ngang qua vật cản (thân xe không quay), qua xong dừng và trả về 2 bánh trước. Bình thường cấm chọn cua bò: chỉ dùng khi có chướng ngại phía trước.", true, "M-096 §2.5.2 (khi kéo tàu bay gặp chướng ngại phía trước nên ch…", new Guid("0199e5a0-0000-7000-8006-000000000131"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001308"), "S03-F16D-08", null, "Dừng hẳn trước đầu làn lùi, rồi mới đổi sang số lùi (mô phỏng chỉ cho đổi chiều khi tốc độ dưới 2 km/h). Lùi thẳng giữa hai hàng cọc, tốc độ không quá 5 km/h, nhìn camera sau và gương; đèn lùi và còi báo lùi tự bật.", true, "M-096 §2.5.4 (di chuyển lùi); §2.4.3 (màn hình hướng xe di chuy…", new Guid("0199e5a0-0000-7000-8006-000000000131"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001309"), "S03-F16D-09", null, "Lùi hết làn, từ từ phanh dừng hẳn. Về N, cài phanh tay ON. Chưa tắt máy (tắt máy, cắt mát, chèn bánh là việc của S04-F16D-DungDoTatMay).", true, "M-096 §2.5.5 (phanh chân dừng xe, về N, phanh tay ON)", new Guid("0199e5a0-0000-7000-8006-000000000131"), (short)9 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001310"), "S03-F16D-10", null, "Nhả phanh tay, chọn số tiến, chạy chậm về làn quay về bằng 2 bánh trước, dừng cách dãy ô đỗ khoảng 20 m, đầu xe hướng vào bãi. Về N, cài phanh tay ON, giữ máy nổ, ngồi lại ghế lái.", true, "M-096 §2.5.3; §2.5.5; trạng thái kết thúc khớp trạng thái bắt đ…", new Guid("0199e5a0-0000-7000-8006-000000000131"), (short)10 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001401"), "S04-F16D-01", null, "Xác nhận ô đỗ và đường vào. Giữ xe đứng yên, số N và phanh tay ON. Nhìn phía trước và qua gương, xác định ô đỗ được giao cùng khoảng trống hai bên. Giữ dây an toàn. Chọn lái 2 bánh trước nếu cấu hình yêu cầu chỉnh chế độ khi xe đang đứng yên. Khi gắn cần kéo, xác nhận cần đã khóa ở móc đuôi và ô đủ chỗ cho cả tổ hợp. Tô sáng Ô đỗ, làn vào, gương, chỉ thị chế độ lái, dây an toàn và trạng thái khóa móc nếu có cần. Xác nhận Nhận diện đúng ô và hướng vào. Xe còn đứng yên, số N, phanh tay ON và đủ điều kiện tiến vào. Nguồn M-096 §2.5.2–2.5.3 và §8.2.2 b) khi chạy kèm cần. Vị trí ô và bước xác nhận là thiết kế bài.", true, null, new Guid("0199e5a0-0000-7000-8006-000000000141"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001402"), "S04-F16D-02", null, "Cho xe tiến chậm vào bãi. Đạp giữ phanh chân, nhả phanh tay, chọn số tiến phù hợp, nhả phanh chân rồi tăng ga từ từ. Xe dùng hộp số power shift thao tác ga hoặc phanh bằng chân phải. Tốc độ trong đoạn vào ô theo cấu hình bãi, đề xuất thử nghiệm tối đa 5 km/h. Tô sáng Bàn đạp phanh chân, công tắc phanh tay, cần số tiến, bàn đạp ga và tốc độ trên EDM. Xác nhận Trình tự đúng, học viên ở ghế lái có dây an toàn và xe đi tiến trong làn. Nguồn M-096 §2.5.3, tr.2-21. Mốc 5 km/h là thông số mô phỏng thử nghiệm.", true, null, new Guid("0199e5a0-0000-7000-8006-000000000141"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001403"), "S04-F16D-03", null, "Căn xe vào giữa ô. Tiến chậm theo vạch. Dùng gương và vô lăng để giữ khoảng trống hai bên. Căn thân xe thẳng theo hướng ô. Nếu xe gắn cần kéo, tính cả vệt quét của cần và chiều dài tổ hợp khi vào ô, giữ nguyên khóa móc. Tô sáng Vô lăng, gương, vạch mép ô, vạch dừng và phần cần kéo đang gắn nếu có. Xác nhận Xe đến vùng dừng của ô được giao. Giữ thân xe và cần kéo, nếu có, trong phạm vi của ô khi dừng. Nguồn M-096 §2.5.3, §8.2.2 b) cho cần kéo và ch.10 lưu ý f), tr.10-2. Hình học ô do bản đồ mô phỏng quy định.", true, null, new Guid("0199e5a0-0000-7000-8006-000000000141"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001404"), "S04-F16D-04", null, "Phanh chân dừng êm trong ô. Nhả ga rồi từ từ đạp phanh chân đến khi xe dừng hẳn. Dùng EDM để theo dõi tốc độ. Giữ phanh chân tại điểm dừng. Nếu dừng lệch ô, giữ xe an toàn rồi chỉnh lại vị trí trước khi làm bước tắt máy. Tô sáng Bàn đạp ga, bàn đạp phanh chân, tốc độ EDM và vạch dừng của ô. Xác nhận Xe dừng hẳn đúng ô và đúng hướng. Đọc trạng thái dừng của mô phỏng, không dựa riêng vào số EDM đã làm tròn. Nguồn M-096 §2.5.5 dòng 1, tr.2-22, “Từ từ đạp phanh chân để xe dừng lại”. Ch.10 lưu ý f) về phanh gấp.", true, null, new Guid("0199e5a0-0000-7000-8006-000000000141"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001405"), "S04-F16D-05", null, "Trả cần số về N. Khi xe đã dừng, giữ phanh chân và đưa cần số về N. Đối chiếu vị trí cần số với màn hình số của xe. Tô sáng Cần số tại N và chỉ thị N trên bộ hiển thị số tương ứng. Xác nhận Xe vẫn đứng yên, cần số ở N. Nguồn M-096 §2.5.5 dòng 2, tr.2-22, “Trả cần số về vị trí trung hoà ‘N’”. M-096 §2.4.2–2.4.3.", true, null, new Guid("0199e5a0-0000-7000-8006-000000000141"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001406"), "S04-F16D-06", null, "Cài phanh tay. Khi xe đứng yên và số N, bật công tắc phanh tay sang ON. Kiểm tra chỉ thị cài phanh lúc hệ thống còn điện. Sau khi xác nhận phanh tay giữ xe, nhả phanh chân từ từ và kiểm tra xe vẫn đứng yên. Tô sáng Công tắc phanh tay, chỉ thị phanh tay, bàn đạp phanh chân và trạng thái tốc độ. Xác nhận Phanh tay ON, N và xe đứng yên. Nếu xe trôi, giữ phanh chân và xử lý trước khi chuyển bước. Nguồn M-096 §2.5.5 dòng 3, tr.2-22, “Bật phanh tay sang vị trí ‘ON’”. M-096 §2.3.2.9 và §2.4.4, §2.4.11.", true, null, new Guid("0199e5a0-0000-7000-8006-000000000141"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001407"), "S04-F16D-07", null, "Tắt khóa điện và xác nhận máy dừng. Giữ N và phanh tay ON. Tắt đèn hoặc thiết bị phụ đã dùng cho lượt đỗ nếu còn bật. Xoay công tắc điện chính về OFF, quan sát trạng thái động cơ dừng. Trong bước này cầu dao ắc-quy vẫn ON. Tô sáng Công tắc điện chính số 17 ở OFF, trạng thái động cơ và công tắc đèn đang bật nếu có. Xác nhận Khóa điện OFF, động cơ đã dừng, xe còn N, phanh tay ON và đứng yên. Nguồn M-096 §2.5.5 dòng 4, tr.2-22 và §2.4.12. Tắt thiết bị phụ đã dùng là phần chuẩn bị của bài.", true, null, new Guid("0199e5a0-0000-7000-8006-000000000141"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001408"), "S04-F16D-08", null, "Ngắt cầu dao ắc-quy. Khi khóa đã OFF và động cơ đã dừng, đưa công tắc cắt mát số 21 về OFF. Nếu công tắc ở ngoài cabin, tháo dây và xuống xe để tiếp cận sau khi xe đã dừng, N, phanh tay ON và máy tắt. Không tác động công tắc bơm thủy lực khẩn nguy số 25. Tô sáng Cầu dao ắc-quy số 21, vị trí OFF và lối xuống cabin nếu công tắc nằm bên ngoài. Xác nhận Cầu dao OFF. Giữ nguyên N, phanh tay và vị trí đỗ. Nguồn M-096 §2.5.5 dòng cuối, tr.2-22 và §2.4.12, tr.2-20 (công tắc 21 và 25).", true, null, new Guid("0199e5a0-0000-7000-8006-000000000141"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001409"), "S04-F16D-09", null, "Đặt chèn bánh và kết thúc. Sau khi máy và nguồn đã tắt, xuống xe nếu còn trong cabin. Lấy đủ hai chèn từ giá, đặt sát lốp ở hai vị trí đã đánh dấu trước và sau bánh được chỉ định trên F16D. Quan sát cả hai chèn và xác nhận đỗ an toàn. Nếu gắn cần kéo, giữ khóa móc và đi ngoài vùng kẹp của tổ hợp. Tô sáng Dây an toàn và lối xuống nếu cần, giá chèn, hai chèn, bánh chỉ định và bảng xác nhận. Xác nhận Đủ chèn ở hai vị trí, xe đứng yên đúng ô, N, phanh tay ON, khóa OFF, máy dừng và cắt mát OFF. Học viên đứng ở vị trí an toàn cạnh xe. Nguồn SRS v7.0 Table 26 yêu cầu chèn bánh. M-096 ch.10, tr.10-1–10-2. Hai vị trí đánh dấu là cấu hình của bài.", true, null, new Guid("0199e5a0-0000-7000-8006-000000000141"), (short)9 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001501"), "S05-F16D-01", null, "Xuống kiểm tra cần kéo đã khoá chắc vào chốt đuôi xe (chốt đã cài và khoá, lắc nhẹ không tuột).", true, "M-096 §8.2.2 b mục 1; §8.4.2 e", new Guid("0199e5a0-0000-7000-8006-000000000151"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001502"), "S05-F16D-02", null, "Khi xe đang dừng, chọn chế độ lái 2 bánh trước (không dùng cua bò).", true, "M-096 §2.5.2", new Guid("0199e5a0-0000-7000-8006-000000000151"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001503"), "S05-F16D-03", null, "Về D, nhả phanh tay, đi theo luồng quy định với tốc độ ≤ 25 km/h, bật đèn xoay (ban đêm, sương mù thêm đèn pha và đèn nóc).", true, "M-096 §8.2.2 b mục 1; ch.10", new Guid("0199e5a0-0000-7000-8006-000000000151"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001504"), "S05-F16D-04", null, "Đến giao cắt với vệt dẫn: giảm tốc hoặc dừng để nhường tàu bay; không cắt ngang luồng hành khách.", true, "M-096 §8.2.2 b mục 1; M-095 §5.1 e), h)", new Guid("0199e5a0-0000-7000-8006-000000000151"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001505"), "S05-F16D-05", null, "Vào khúc cua với góc đủ rộng để cần kéo phía sau không quét vào vật cản (bán kính quay ngoài nhỏ nhất 4,3 m).", true, "M-096 §2.2; §9.1; M-095 §5.1 f)", new Guid("0199e5a0-0000-7000-8006-000000000151"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001506"), "S05-F16D-06", null, "Tuyến ĐI: trước vạch 7,5 m cho xe nhích chậm và đạp phanh để thử hiệu lực phanh.", true, "M-096 §8.2.2 b mục 2", new Guid("0199e5a0-0000-7000-8006-000000000151"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001507"), "S05-F16D-07", null, "Đến đích: dừng hẳn đúng điểm, về N, phanh tay ON.", true, "M-096 §8.2.2 b mục 2; §8.5.3 bước 30", new Guid("0199e5a0-0000-7000-8006-000000000151"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001601"), "S06-F16D-01", null, "Cho xe nhích chậm và thử phanh trước vạch 7,5 m.", true, "M-096 §8.2.2 b mục 2", new Guid("0199e5a0-0000-7000-8006-000000000161"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001602"), "S06-F16D-02", null, "Tiến vào, dừng cách càng mũi khoảng 6 m (xa hơn chiều dài cần). Về N, phanh tay ON, xuống xe đặt chèn bánh, tháo cần khỏi chốt đuôi xe và để đầu cần cách càng mũi khoảng 50 cm.", true, "M-096 §8.2.2 b mục 2; ch.10 (tháo cần khỏi xe trước khi lắp vào…", new Guid("0199e5a0-0000-7000-8006-000000000161"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001603"), "S06-F16D-03", null, "Lắp cần vào càng mũi tàu bay theo từng bước rút gọn của §8.3.1; xác nhận chốt ngắt lái của tàu bay đã cài.", true, "M-096 §8.3.1; ch.10", new Guid("0199e5a0-0000-7000-8006-000000000161"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001604"), "S06-F16D-04", null, "Lên xe, cất chèn bánh, chờ đến khi cầu hành khách đã rút và cửa tàu bay đã đóng.", true, "M-096 §8.3.2; ch.10", new Guid("0199e5a0-0000-7000-8006-000000000161"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001605"), "S06-F16D-05", null, "Khi xe đang dừng, chọn chế độ lái theo kiểu kết nối (TIẾN: 4 bánh; LÙI: 2 bánh trước). Theo tín hiệu, tiến hoặc lùi rất chậm (Tô sáng: công tắc chọn chế độ lái, cần số D / R, đồng hồ tốc độ, vòng móc cần kéo · M-096 §8.3.2 b; §8.5.2 (đẩy lùi: tiếp cận tiến); §8.6 (kéo: tiếp cận lùi)", true, null, new Guid("0199e5a0-0000-7000-8006-000000000161"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001606"), "S06-F16D-06", null, "Phanh tay ON, ra tín hiệu đã nối xong; nhân viên cài chốt kéo và khoá; nâng hết bánh cần kéo.", true, "M-096 §8.3.2 c; §8.3.1 f; ch.10", new Guid("0199e5a0-0000-7000-8006-000000000161"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001701"), "S07-F16D-01", null, "Kiểm tra trước khi đẩy: cần kéo đã nối, chế độ lái 4 bánh đã chọn, chốt ngắt lái đã cài; thiết bị đã rời khỏi tàu bay, cầu hành khách đã rút, các cửa đóng khoá; tuyến PB-01 thông thoáng và hai nhân viên cảnh giới đã vào vị trí. Xem tuyến và mốc dừng trên mini-map.", true, "M-096 §8.5.2; §8.6 bước 1, 3, 4 (quan sát thiết bị đã rời tàu b…", new Guid("0199e5a0-0000-7000-8006-000000000171"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001702"), "S07-F16D-02", null, "Chờ tín hiệu, giữ xe đứng yên: nghe qua thông thoại tổ bay trả lời “BRAKES RELEASE, OK FOR PUSH BACK”, nhân viên tháo chèn càng mũi, rồi nhìn tay hiệu của nhân viên thông thoại cho phép đẩy. Chưa có tín hiệu thì không đẩy.", true, "M-096 §8.5.3 bước 2 – 5; §8.5.1 (tín hiệu tay tiêu chuẩn); SRS…", new Guid("0199e5a0-0000-7000-8006-000000000171"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001703"), "S07-F16D-03", null, "Nhả phanh tay, chọn số tiến (hướng đẩy lùi tàu bay là hướng xe tiến), đạp ga từ từ, đi đều, không đánh lái quá gấp. Tốc độ không quá 5 km/h.", true, "M-096 §8.5.2 (hướng đẩy là hướng xe tiến); §8.5.3 bước 7, 8; §8…", new Guid("0199e5a0-0000-7000-8006-000000000171"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001704"), "S07-F16D-04", null, "Đẩy lùi dọc đoạn thẳng đầu của PB-01 theo vạch dẫn, giữ càng mũi giữa hành lang. Theo dõi góc càng mũi trên thước góc (vạch đỏ giới hạn), nghe thông thoại, quan sát hai nhân viên cảnh giới.", true, "M-096 §8.5.3 bước 13 – 17; §8.6 lưu ý (vạch giới hạn màu đỏ trê…", new Guid("0199e5a0-0000-7000-8006-000000000171"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001705"), "S07-F16D-05", null, "Vào đoạn cong của PB-01: đánh lái nhẹ, đều và liên tục để tàu bay quay dần về phía đông. Đẩy lùi dễ gập góc, đánh lái quá tay thì góc càng mũi tăng nhanh: thấy góc sắp tới ngưỡng thì dừng êm, đánh lái ngược lại cho thẳng hướng rồi đẩy tiếp. Có nguy cơ va chạm hoặc hướng đẩy bị giới hạn thì giảm tốc hoặc dừng và báo.", true, "M-096 §8.5.3 bước 15, 16, 18; §8.1.1; SRS 3.12.6 (TOW_ANGLE, MS…", new Guid("0199e5a0-0000-7000-8006-000000000171"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001706"), "S07-F16D-06", null, "Tới điểm dừng: giảm tốc, lấy thẳng hướng giữa xe và tàu bay, dừng hẳn đúng mốc dừng cuối PB-01.", true, "M-096 §8.5.3 bước 19, 20; SRS 3.12.6 (STOP_POSITION, MSG-45)", new Guid("0199e5a0-0000-7000-8006-000000000171"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001707"), "S07-F16D-07", null, "Về N, cài phanh tay ON, ra tín hiệu xe đã dừng hẳn. Rồi trao đổi hiệu lệnh kết thúc với tổ bay theo bảng M-096 §8.5.3 / §8.6 (bước 22, 23): “PUSH BACK COMPLETED - APPLY PARKING BRAKE” rồi “PARKING BRAKE APPLIED - CLEAR AIRCRAFT AND CONFIRM”.", true, "M-096 §8.5.3 bước 21 – 23", new Guid("0199e5a0-0000-7000-8006-000000000171"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001708"), "S07-F16D-08", null, "Chờ tổ bay đã phanh và người chỉ huy cho phép. Tháo cần kéo là kịch bản S09-F16D-LapThaoCan, kịch bản này dừng ở đây.", true, "M-096 §8.5.3 bước 24 – 26", new Guid("0199e5a0-0000-7000-8006-000000000171"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001801"), "S08-F16D-01", null, "Kiểm tra trước khi kéo: cần kéo đã nối vào móc sau của xe và vào càng mũi, chốt ngắt lái đã cài, chế độ lái 2 bánh trước đã chọn; thiết bị đã rời khỏi tàu bay, cầu hành khách đã rút, mọi cửa (khoang khách, hầm hàng) đã đóng khoá; hai nhân viên cảnh giới đã vào vị trí.", true, "M-096 §8.6 bước 1 – 3; §2.5.2 (khi kéo chọn 2 bánh trước); §8.1…", new Guid("0199e5a0-0000-7000-8006-000000000181"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001802"), "S08-F16D-02", null, "Xác định cung đường kéo và điểm dừng cùng nhân viên thông thoại: xem tuyến TW-01 và mốc dừng trên mini-map.", true, "M-096 §8.6 bước 4", new Guid("0199e5a0-0000-7000-8006-000000000181"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001803"), "S08-F16D-03", null, "Chờ tín hiệu, giữ xe đứng yên: nghe tổ bay báo nhả phanh và nhìn tay hiệu của nhân viên thông thoại cho phép kéo. Chưa có tín hiệu thì không kéo.", true, "M-096 §8.6 bước 5 – 7; §8.5.1 (tín hiệu tay tiêu chuẩn); SRS 3.…", new Guid("0199e5a0-0000-7000-8006-000000000181"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001804"), "S08-F16D-04", null, "Nhả phanh tay, chọn số tiến (hướng kéo tàu bay là hướng xe tiến), đạp ga từ từ, đi đều, không đánh lái quá gấp. Tốc độ không quá 5 km/h.", true, "M-096 §8.6 bước 8, 9; §8.1.2 a); SRS BR-14", new Guid("0199e5a0-0000-7000-8006-000000000181"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001805"), "S08-F16D-05", null, "Kéo thẳng theo tuyến TW-01: nhìn camera sau và gương thấy cần kéo và càng mũi, giữ càng mũi giữa hành lang, theo dõi góc càng mũi (vạch đỏ giới hạn), nghe thông thoại, quan sát hai nhân viên cảnh giới.", true, "M-096 §8.6 bước 11 – 17 và lưu ý (vạch giới hạn màu đỏ trên càn…", new Guid("0199e5a0-0000-7000-8006-000000000181"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001806"), "S08-F16D-06", null, "Vào đoạn cong nhẹ: đánh lái từ từ bằng 2 bánh trước, giữ xe và tàu bay trong hành lang. Bình thường cấm chọn cua bò; có nguy cơ va chạm hoặc hướng kéo bị giới hạn thì giảm tốc hoặc dừng êm và báo.", true, "M-096 §2.5.2 (bình thường cấm chế độ cua bò); §8.6 bước 9, 15,…", new Guid("0199e5a0-0000-7000-8006-000000000181"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001807"), "S08-F16D-07", null, "Tới điểm dừng: giảm tốc, lấy thẳng hướng giữa xe và tàu bay, dừng hẳn đúng mốc dừng; về N, cài phanh tay ON.", true, "M-096 §8.6 bước 19 – 21", new Guid("0199e5a0-0000-7000-8006-000000000181"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001808"), "S08-F16D-08", null, "Ra tín hiệu xe đã dừng hẳn, rồi trao đổi hiệu lệnh kết thúc với tổ bay theo bảng M-096 §8.5.3 / §8.6 (bước 22, 23): “PUSH BACK COMPLETED - APPLY PARKING BRAKE” rồi “PARKING BRAKE APPLIED - CLEAR AIRCRAFT AND CONFIRM”. Chờ tổ bay đã phanh và người chỉ huy cho phép; tháo cần kéo là việc của S09-F16D-LapThaoCan.", true, "M-096 §8.6 bước 21 – 26", new Guid("0199e5a0-0000-7000-8006-000000000181"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001901"), "S09-F16D-01", null, "Lắp · Xác nhận xe đã giữ và cần phù hợp: Xác nhận xe đứng yên, số N, phanh tay ON. Đọc nhãn cần dành cho A320 và xác nhận kết quả kiểm tra cần. Cần đứng trên bánh đỡ, khu vực móc đuôi và đường đẩy cần trống. Người hỗ trợ đứng bên hông, ngoài vùng kẹp.", true, "M-096 §12.6, tr.12-10–12-11 và §8.4.2. SRS §3.12.5.", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)1 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001902"), "S09-F16D-02", null, "Lắp · Mở chốt đuôi và chỉnh cao vòng kéo: Mở khóa rồi nhấc chốt tại móc đuôi. Dùng bơm tay để chỉnh cao vòng tròn móc kéo ngang chốt. Giữ bánh đỡ dưới cần, điều khiển cần từ bên hông.", true, "M-096 §12.5.1, tr.12-8 (nhấc chốt) và §8.4.2 b–c, tr.8-20.", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)2 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001903"), "S09-F16D-03", null, "Lắp · Đưa vòng kéo vào đúng vị trí: Di chuyển cần bằng tay vào móc sau của F16D, từ bên hông. Căn vòng kéo đúng tâm chốt và đúng độ cao. Dừng chỉnh lại nếu chưa khớp, giữ xe đứng yên trong toàn bộ thao tác.", true, "M-096 §12.5.1, §8.4.2 d) và SRS §3.12.5.", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)3 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001904"), "S09-F16D-04", null, "Lắp · Đóng chốt và cài khóa giữ: Hạ chốt qua vòng kéo cho vào hết rồi cài khóa giữ chốt. Kiểm tra chốt và khóa đúng vị trí, giữ xe đứng yên.", true, "M-096 §12.5.1 và §8.4.2 e), “Cài chốt kéo và khóa lại”.", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)4 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001905"), "S09-F16D-05", null, "Lắp · Lắc nhẹ để thử khóa: Thử bằng tay khi xe đứng yên. Lắc nhẹ cần và kiểm tra vòng kéo không tuột, chốt không bật khỏi vị trí và khóa còn cài. Giữ bánh cần ở tư thế đỡ khi chuẩn bị vận chuyển riêng theo cấu hình cần đã chọn.", true, "M-096 §12.5.1, tr.12-8, “Đóng chốt, lắc nhẹ đảm bảo chốt vào hế…", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)5 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001906"), "S09-F16D-06", null, "Lắp · Xác nhận sẵn sàng bàn giao cho S05: Sau khi khóa và thử đạt, xác nhận người hỗ trợ đã rời đường xe. Nhận tín hiệu OK. Giữ F16D dừng, N, phanh tay ON và cần khóa ở móc đuôi. Học viên ở ghế lái, đã thắt dây để tiếp tục khi bài luyện tập chuyển stage.", true, "M-096 §8.4.2 f), tr.8-20. SRS Table 27 và quy tắc chuyển stage…", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)6 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001907"), "S09-F16D-07", null, "Tháo · Xác nhận đã dừng và được phép tháo: Xác nhận F16D đứng yên, số N, phanh tay ON, xe và tàu bay thẳng hàng tại điểm dừng. Kiểm tra tín hiệu tổ bay đã cài phanh, chèn bánh mũi đã đặt và người chỉ huy cho phép tháo. Nếu stage trước đã thực hiện, đọc trạng thái bàn giao để xác nhận.", true, "M-096 §8.5.3 bước 20–26, tr.8-23. SRS §3.12.5.", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)7 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001908"), "S09-F16D-08", null, "Tháo · Tháo cần khỏi xe trước: Đỡ cần bằng cụm đỡ của mô hình để đầu tự do được giữ khi nhả liên kết. Người hỗ trợ đứng bên hông, mở khóa, rút chốt tại móc đang nối trên F16D, đưa vòng kéo ra khỏi móc rồi hạ chốt xe xuống. Giữ khóa đầu móc càng mũi đóng trong lúc tháo phía xe.", true, "M-096 §12.5.1, §8.4.1 a) và §8.5.3 bước 26. Đỡ đầu tự do là điề…", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)8 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001909"), "S09-F16D-09", null, "Tháo · Đưa xe ra điểm tổ bay nhìn thấy: Chờ hiệu lệnh và người hỗ trợ ra ngoài đường xe. Khi đã tách khỏi cần, đưa F16D đến điểm đã đánh dấu mà tổ bay có thể nhìn thấy. Dừng hẳn, về N và cài phanh tay. Cần kéo vẫn ở càng mũi, A320 giữ phanh và chèn.", true, "M-096 §8.5.3 bước 27, tr.8-23. Tuyến và điểm dừng lấy từ cấu hì…", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)9 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001910"), "S09-F16D-10", null, "Tháo · Mở khóa càng mũi và đỡ cần bằng bánh: Sau hiệu lệnh tháo ở phía tàu bay, xác nhận cần đã rời xe, phanh và chèn tàu bay còn giữ. Mở cơ cấu khóa số 3 ở đầu nối càng mũi. Dùng bơm tay hạ bánh đỡ và chỉnh đầu cần ngang vị trí lắp để rút ra. Giữ người ngoài vùng kẹp.", true, "M-096 §8.4.1 b–c, tr.8-19–8-20, §12.5.2 và §8.5.3 bước 28.", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)10 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001911"), "S09-F16D-11", null, "Tháo · Rút cần khỏi càng mũi: Di chuyển cần bằng tay trên bánh đỡ ra khỏi càng mũi, theo hướng người chỉ huy cho phép. Giữ khoảng trống với càng, thân tàu bay và người hỗ trợ. Xác nhận cần đã tách khỏi tàu bay trước khi đưa về đuôi xe.", true, "M-096 §8.4.1 d), lưu ý tr.8-20 và §12.5.2, tr.12-9.", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)11 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001912"), "S09-F16D-12", null, "Tháo · Đưa cần về móc đuôi xe: Giữ F16D đứng yên, N và phanh tay ON. Di chuyển cần đã tháo về đuôi xe, mở chốt đuôi, bơm chỉnh vòng kéo ngang chốt và đưa vòng vào đúng tâm. Dùng các điều kiện căn và hỗ trợ của bước L02–L03.", true, "M-096 §8.4.2 a–d, tr.8-20 và §8.5.3 bước 28.", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)12 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001913"), "S09-F16D-13", null, "Tháo · Khóa móc đuôi và lắc thử: Hạ chốt cho vào hết, cài khóa giữ và lắc nhẹ bằng tay khi xe đứng yên. Xác nhận khóa còn cài và cần được đỡ ở tư thế vận chuyển. Dùng lại kiểm tra L04–L05 trên liên kết mới ở móc đuôi.", true, "M-096 §8.4.2 e–f và §12.5.1.", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)13 },
                    { new Guid("0199e5a0-0000-7000-8007-000000001914"), "S09-F16D-14", null, "Tháo · Xác nhận trả lái tàu bay và bàn giao: Sau khi cần đã rời càng mũi, xác nhận người chỉ huy bỏ thiết lập ngắt lái. Đọc trạng thái tháo chốt ngắt lái và tín hiệu vùng thao tác đã an toàn. Giữ xe dừng, N, phanh tay ON, máy chạy không tải, cần ở móc đuôi và học viên đã thắt dây trước khi chuyển sang S05 tuyến về.", true, "M-096 §8.5.3 bước 29–31, tr.8-24. SRS Table 27 và EX03 stage 3.", new Guid("0199e5a0-0000-7000-8006-000000000191"), (short)14 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000102"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000101"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000102"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000103"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000104"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000105"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000106"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000107"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000108"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000109"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000201"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000202"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000203"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000204"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000205"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000206"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000301"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000302"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000303"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000304"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000305"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000306"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000307"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000308"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000309"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000401"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000402"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000403"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000404"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000405"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000406"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000407"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000408"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000501"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000502"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000503"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000504"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000505"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000601"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000602"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000603"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000604"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000605"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000606"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000607"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000608"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000609"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000701"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000702"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000703"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000704"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000705"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000706"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000707"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000801"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000802"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000803"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000804"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000805"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000806"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000807"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000901"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000902"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000903"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000904"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000905"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000906"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000907"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000908"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000909"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000910"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000911"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001001"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001002"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001003"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001004"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001005"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001006"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001007"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001101"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001102"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001103"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001104"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001105"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001106"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001107"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001108"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001109"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001110"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001111"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001112"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001113"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001114"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001201"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001202"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001203"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001204"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001205"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001206"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001207"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001208"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001209"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001210"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001211"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001301"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001302"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001303"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001304"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001305"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001306"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001307"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001308"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001309"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001310"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001401"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001402"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001403"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001404"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001405"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001406"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001407"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001408"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001409"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001501"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001502"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001503"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001504"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001505"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001506"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001507"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001601"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001602"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001603"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001604"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001605"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001606"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001701"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001702"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001703"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001704"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001705"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001706"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001707"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001708"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001801"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001802"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001803"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001804"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001805"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001806"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001807"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001808"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001901"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001902"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001903"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001904"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001905"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001906"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001907"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001908"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001909"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001910"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001911"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001912"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001913"));

            migrationBuilder.DeleteData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001914"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000011"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000021"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000031"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000041"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000051"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000061"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000071"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000081"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000091"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000101"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000111"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000121"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000131"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000141"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000151"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000161"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000171"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000181"));

            migrationBuilder.DeleteData(
                table: "scenario_objectives",
                keyColumn: "objective_id",
                keyValue: new Guid("0199e5a0-0000-7000-8006-000000000191"));
        }
    }
}
