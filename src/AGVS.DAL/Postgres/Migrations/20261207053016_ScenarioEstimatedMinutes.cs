using System;

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AGVS.DAL.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class ScenarioEstimatedMinutes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<short>(
                name: "estimated_minutes",
                table: "scenarios",
                type: "smallint",
                nullable: false,
                defaultValue: (short)5);

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000107"),
                column: "instruction",
                value: "Thử còi, xi-nhan trái / phải, đèn pha cốt, đèn nhận biết, gạt mưa");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001204"),
                column: "instruction",
                value: "Bật công tắc cắt mát sang ON");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001205"),
                column: "instruction",
                value: "Xoay khoá điện sang ON, đọc đèn và màn hình");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001407"),
                column: "instruction",
                value: "Tắt khoá điện về OFF, xác nhận máy dừng");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001408"),
                column: "instruction",
                value: "Xuống xe, ngắt công tắc cắt mát ở hông phải");

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000001"),
                column: "estimated_minutes",
                value: (short)8);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000002"),
                column: "estimated_minutes",
                value: (short)4);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000003"),
                column: "estimated_minutes",
                value: (short)6);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000004"),
                column: "estimated_minutes",
                value: (short)4);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000005"),
                column: "estimated_minutes",
                value: (short)6);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000006"),
                column: "estimated_minutes",
                value: (short)7);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000007"),
                column: "estimated_minutes",
                value: (short)6);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000008"),
                column: "estimated_minutes",
                value: (short)6);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000009"),
                column: "estimated_minutes",
                value: (short)7);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000010"),
                column: "estimated_minutes",
                value: (short)7);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000011"),
                column: "estimated_minutes",
                value: (short)9);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000012"),
                column: "estimated_minutes",
                value: (short)4);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000013"),
                column: "estimated_minutes",
                value: (short)8);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000014"),
                column: "estimated_minutes",
                value: (short)4);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000015"),
                column: "estimated_minutes",
                value: (short)12);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000016"),
                column: "estimated_minutes",
                value: (short)6);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000017"),
                column: "estimated_minutes",
                value: (short)7);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000018"),
                column: "estimated_minutes",
                value: (short)6);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000019"),
                column: "estimated_minutes",
                value: (short)4);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000020"),
                column: "estimated_minutes",
                value: (short)6);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000021"),
                column: "estimated_minutes",
                value: (short)4);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000022"),
                column: "estimated_minutes",
                value: (short)6);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000023"),
                column: "estimated_minutes",
                value: (short)4);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000024"),
                column: "estimated_minutes",
                value: (short)6);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000025"),
                column: "estimated_minutes",
                value: (short)4);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000026"),
                column: "estimated_minutes",
                value: (short)6);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000027"),
                column: "estimated_minutes",
                value: (short)6);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000028"),
                column: "estimated_minutes",
                value: (short)8);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000029"),
                column: "estimated_minutes",
                value: (short)8);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000030"),
                column: "estimated_minutes",
                value: (short)8);

            migrationBuilder.UpdateData(
                table: "scenarios",
                keyColumn: "scenario_id",
                keyValue: new Guid("0199e5a0-0000-7000-8005-000000000031"),
                column: "estimated_minutes",
                value: (short)7);

            migrationBuilder.InsertData(
                table: "score_rules",
                columns: new[] { "score_rule_id", "critical", "default_value", "max_value", "min_value", "rule_key", "updated_at" },
                values: new object[] { new Guid("0199e5a0-0000-7000-8004-000000000019"), false, (short)10, (short)30, (short)5, "STAGE_OVERTIME", new DateTimeOffset(new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) });

            // Bỏ số chú thích giáo trình khỏi chữ bộ phận (Unity FIX-p04, Duy 07/12). Bộ phận seed lúc chạy (VehicleComponentSeedService)
            // nên sửa bằng SQL; chỉ đổi dòng còn đúng chữ seed cũ — chữ Training Manager đã sửa trên Portal giữ nguyên.
            migrationBuilder.Sql(@"UPDATE vehicle_components SET operation = 'Đèn cốt/dừng đỗ bằng công tắc 3 vị trí, đèn pha và đèn khẩn nguy bằng công tắc riêng trên bảng điều khiển; nháy pha và xi-nhan bằng công tắc trên trục lái.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'den_truoc' AND operation = 'Đèn cốt/dừng đỗ bằng công tắc 3 vị trí (11), đèn pha bằng công tắc 14; nháy pha và xi-nhan bằng công tắc trên trục lái; đèn khẩn nguy bằng công tắc 12.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET operation = 'Bật gạt mưa và rửa kính bằng công tắc tích hợp trên trục lái; gạt kính sau bằng công tắc trên bảng điều khiển.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'gat_mua' AND operation = 'Bật gạt mưa và rửa kính bằng công tắc tích hợp trên trục lái; gạt kính sau bằng công tắc 24.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Bên trái trục vô-lăng.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'cong_tac_truc_lai' AND location = 'Bên trái trục vô-lăng (vị trí 5).';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Bàn đạp bên phải điều khiển tốc độ động cơ và tốc độ xe.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'ban_dap_ga' AND function = 'Bàn đạp bên phải (vị trí 1) điều khiển tốc độ động cơ và tốc độ xe.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Bàn đạp phanh chính: phanh đĩa ướt lắp trong cả cầu trước và cầu sau, dẫn động thủy lực hoàn toàn.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'ban_dap_phanh' AND function = 'Bàn đạp phanh chính (vị trí 2): phanh đĩa ướt lắp trong cả cầu trước và cầu sau, dẫn động thủy lực hoàn toàn.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Hàng công tắc bập bênh trên bảng điều khiển: đèn cốt/dừng đỗ (3 vị trí), đèn khẩn nguy, đèn nhận biết, đèn làm việc, đèn chiếu sáng chốt kéo, đèn chống mù sau.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'cong_tac_den' AND function = 'Hàng công tắc bập bênh trên bảng điều khiển: đèn cốt/dừng đỗ (3 vị trí), đèn khẩn nguy, đèn nhận biết, đèn pha, đèn làm việc, đèn chiếu sáng chốt kéo.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Ba phím trên cùng bên phải màn hình EDM: 2WS, 4WS, CRAB.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'che_do_lai' AND location = 'Bảng điều khiển bên phải, hàng công tắc trên.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Đèn nhận biết (trên nóc cabin)' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'den_nhan_biet' AND name = 'Đèn nhận biết (đèn xoay trên nóc)';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Đèn nhận biết màu cam trên nóc cabin giúp người và phương tiện khác trên sân đỗ nhận biết xe đang hoạt động.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'den_nhan_biet' AND function = 'Đèn xoay màu cam trên nóc cabin giúp người và phương tiện khác trên sân đỗ nhận biết xe đang hoạt động.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET inspection = 'Bật công tắc, quan sát đèn nhận biết sáng từ bên ngoài.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'den_nhan_biet' AND inspection = 'Bật công tắc, quan sát đèn xoay sáng từ bên ngoài.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cần gạt bên trái trục lái để bật xi-nhan báo rẽ; đèn báo xi-nhan trên bảng đồng hồ nháy theo.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'can_xi_nhan' AND function = 'Cần gạt bên trái trục lái để bật xi-nhan báo rẽ; đèn báo xi-nhan trên bảng đồng hồ (vị trí 7) nháy theo.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET operation = 'Giữ phanh chân, chọn số, xác nhận đèn báo số, nhả phanh tay rồi phanh chân, tăng ga nhẹ. Dừng: về N rồi gài phanh tay.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'can_so' AND operation = 'Giữ phanh chân, chọn số, xác nhận đèn báo số (vị trí 8), nhả phanh tay rồi phanh chân, tăng ga nhẹ. Dừng: về N rồi gài phanh tay.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cần phanh tay cơ khí tác động lên bánh sau, giữ xe đứng yên khi đỗ; khi gài, đèn báo phanh sáng.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'phanh_tay' AND function = 'Cần phanh tay cơ khí tác động lên bánh sau, giữ xe đứng yên khi đỗ; khi gài, đèn báo phanh (vị trí 10) sáng.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Quạt điện nhỏ ở góc nóc cabin để thông gió cho người lái; bật bằng công tắc trên táp-lô.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'quat_cabin' AND function = 'Quạt điện nhỏ ở góc nóc cabin để thông gió cho người lái; bật bằng công tắc vị trí 21.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Bảng đồng hồ phía trước người lái gồm đồng hồ, đèn cảnh báo, đèn báo và các công tắc ở hai cánh trái.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'bang_dong_ho' AND function = 'Bảng đồng hồ phía trước người lái gồm 22 vị trí: đồng hồ, đèn cảnh báo và đèn báo (1–15), các công tắc (16–22) ở hai cánh trái.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Đồng hồ kim cho người lái theo dõi nhiệt độ dầu truyền động của hộp số OKAMURA.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'dong_ho_nhiet_dau' AND function = 'Đồng hồ kim (vị trí 1) cho người lái theo dõi nhiệt độ dầu truyền động của hộp số OKAMURA.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Đồng hồ kim hiển thị lượng nhiên liệu trong thùng.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'dong_ho_nhien_lieu' AND function = 'Đồng hồ kim (vị trí 14) hiển thị lượng nhiên liệu trong thùng.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Màn hình LCD nhỏ giữa cụm đồng hồ, hiển thị thông số xe khi hoạt động.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'man_hinh' AND function = 'Màn hình LCD nhỏ (vị trí 15) giữa cụm đồng hồ, hiển thị thông số xe khi hoạt động.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET operation = 'Bật khóa điện: đèn sáng để kiểm tra. Sau khi nổ máy các đèn phải tắt; đèn phanh tắt khi đã nhả phanh tay.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'den_canh_bao' AND operation = 'Bật khóa điện: đèn sáng để kiểm tra. Sau khi nổ máy các đèn phải tắt; đèn 10 tắt khi đã nhả phanh tay.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET safety_note = 'Đèn nhiệt độ nước làm mát hoặc áp suất dầu sáng khi máy chạy → dừng khai thác. Đèn ắc-quy không sạc sáng → báo kỹ thuật. Đèn phanh vẫn sáng sau khi nhả phanh tay → dừng và kiểm tra phanh.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'den_canh_bao' AND safety_note = 'Đèn 2 hoặc 3 sáng khi máy chạy → dừng khai thác. Đèn 4 sáng → báo kỹ thuật. Đèn 10 vẫn sáng sau khi nhả phanh tay → dừng và kiểm tra phanh.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cụm ba công tắc bập bênh bên trái táp-lô: đèn nhận biết, đèn chiếu sáng/làm việc và đèn khẩn nguy.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'cong_tac_den' AND function = 'Cụm ba công tắc bập bênh bên trái táp-lô: đèn nhận biết (đèn xoay), đèn chiếu sáng/làm việc và đèn khẩn nguy.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Thân cần kéo sơn vàng' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'than_can' AND name = 'Thân cần kéo sơn vàng (1)';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Toàn bộ phần ống sơn vàng giữa vòng móc kéo và đầu kẹp càng mũi.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'than_can' AND location = 'Toàn bộ phần ống sơn vàng giữa vòng móc kéo (#4) và đầu kẹp càng mũi (#5).';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Vòng tròn móc kéo Ø 76 mm' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'vong_moc' AND name = 'Vòng tròn móc kéo Ø 76 mm (4)';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Đầu trước cần kéo (xem hình M-096 tr. 229), cao ngang chốt móc kéo F16D.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'vong_moc' AND location = 'Đầu trước cần kéo (vị trí số 4 trên hình M-096 tr. 229), cao ngang chốt móc kéo F16D.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Gần mặt bích đầu vòng móc và ngay trước cổ đầu kẹp càng mũi.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'tay_dat' AND location = 'Gần mặt bích đầu vòng móc (#1) và ngay trước cổ đầu kẹp càng mũi (#5).';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Hai quai xách chữ U sơn vàng hàn nghiêng hai bên đầu trước và thanh tay dắt ngang bọc cao su đen phía trước cụm đầu kẹp giúp nhân viên mặt đất di chuyển, căn chỉnh cần kéo bằng tay.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'tay_dat' AND function = 'Hai quai xách chữ U sơn vàng hàn nghiêng hai bên đầu trước (#1) và thanh tay dắt ngang bọc cao su đen phía trước cụm đầu kẹp (#5) giúp nhân viên mặt đất di chuyển, căn chỉnh cần kéo bằng tay.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Đầu kẹp càng mũi tàu bay' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'dau_moc' AND name = 'Đầu kẹp càng mũi tàu bay (5)';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Đầu sau cần kéo, đối diện vòng móc kéo.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'dau_moc' AND location = 'Đầu sau cần kéo, đối diện vòng móc kéo #4.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cụm đầu móc nối càng trước tàu bay AERO 2011067 (hình phóng to, M-096 tr. 229): khung hộp thép mạ kẽm sáng, tấm đế chốt cắt mạ vàng 7 màu kèm tem đỏ SHEAR PIN, chốt cánh bướm đen có dây xích chống rơi và hai rãnh clevis đón càng mũi.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'dau_moc' AND function = 'Cụm đầu móc nối càng trước tàu bay AERO 2011067 (hình phóng to số 5, M-096 tr. 229): khung hộp thép mạ kẽm sáng, tấm đế chốt cắt mạ vàng 7 màu kèm tem đỏ SHEAR PIN, chốt cánh bướm đen có dây xích chống rơi và hai rãnh clevis đón càng mũi.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Mũi trước cụm đầu kẹp.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'ngam_kep' AND location = 'Mũi trước cụm đầu kẹp (#5).';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Mặt trên bên phải hộp đầu kẹp càng mũi.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'can_khoa' AND location = 'Mặt trên bên phải hộp đầu kẹp càng mũi (#5).';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cần gạt thép mạ vàng uốn chữ L có tay cầm bọc nhựa xanh dương đậm đặt trên mặt hộp đầu kẹp, điều khiển cơ cấu cam đóng/mở hai ngàm ôm chốt càng mũi tàu bay.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'can_khoa' AND function = 'Cần gạt thép mạ vàng uốn chữ L có tay cầm bọc nhựa xanh dương đậm đặt trên mặt hộp đầu kẹp (#5), điều khiển cơ cấu cam đóng/mở hai ngàm ôm chốt càng mũi tàu bay.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Tấm đế chốt cắt ở nửa sau cụm đầu kẹp.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'chot_cat' AND location = 'Tấm đế chốt cắt ở nửa sau cụm đầu kẹp (#5).';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Bên hông thân ống vàng, phía trước mặt bích nối đầu kẹp.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'chot_du_phong' AND location = 'Bên hông thân ống vàng, phía trước mặt bích nối đầu kẹp (#5).';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Bơm tay thuỷ lực nâng hạ' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'bom_tay' AND name = 'Bơm tay thuỷ lực nâng hạ (3)';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cụm bơm tay thuỷ lực (xem hình M-096 tr. 229) gồm bầu dầu nhôm bạc có dải tem đỏ, cụm đầu bơm đúc có van xả áp và tay đòn bơm sơn đen bọc cao su. Gạt tay bơm lên xuống để đẩy dầu sang xy lanh nâng đầu cần khớp càng mũi hoặc thu hai bánh đỡ khỏi mặt sân.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'bom_tay' AND function = 'Cụm bơm tay thuỷ lực (vị trí số 3 trên hình M-096 tr. 229) gồm bầu dầu nhôm bạc có dải tem đỏ, cụm đầu bơm đúc có van xả áp và tay đòn bơm sơn đen bọc cao su. Gạt tay bơm lên xuống để đẩy dầu sang xy lanh nâng đầu cần khớp càng mũi hoặc thu hai bánh đỡ khỏi mặt sân.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Xy lanh thuỷ lực vỏ sơn trắng với ty piston mạ crôm bóng trượt đồng trục, nhận dầu cao áp từ bơm tay qua ống tuy-ô cao su đen để đẩy hoặc kéo xà đỉnh khung bánh chữ A.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'xy_lanh' AND function = 'Xy lanh thuỷ lực vỏ sơn trắng với ty piston mạ crôm bóng trượt đồng trục, nhận dầu cao áp từ bơm tay (#3) qua ống tuy-ô cao su đen để đẩy hoặc kéo xà đỉnh khung bánh chữ A.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Khung chữ A đỡ bánh xe' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'khung_banh' AND name = 'Khung chữ A đỡ bánh xe (2)';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Khung tam giác ống hộp vuông sơn vàng (xem hình M-096 tr. 229) ôm ngoài hai bên thân ống, xoay tự do quanh chốt bản lề đơn dưới bụng ống khi xy lanh đẩy/kéo xà đỉnh.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'khung_banh' AND function = 'Khung tam giác ống hộp vuông sơn vàng (vị trí số 2 trên hình M-096 tr. 229) ôm ngoài hai bên thân ống, xoay tự do quanh chốt bản lề đơn dưới bụng ống khi xy lanh đẩy/kéo xà đỉnh.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Bánh xe 4.80/4.00-8' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'banh_xe' AND name = 'Bánh xe 4.80/4.00-8 (2)';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Hai đầu trục dưới khung tam giác chữ A.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'banh_xe' AND location = 'Hai đầu trục dưới khung tam giác chữ A (#2).';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET operation = 'Mở khoá → bơm tay hạ bánh, nâng mũi cần ngang vị trí lắp → dắt cần vào sát càng tàu bay → đóng khoá → lắc nhẹ, đảm bảo móc ôm sát.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000102' AND highlight_key = 'dau_moc' AND operation = 'Mở khoá (3) → bơm tay hạ bánh, nâng mũi cần ngang vị trí lắp → dắt cần vào sát càng tàu bay → đóng khoá (3) → lắc nhẹ, đảm bảo móc ôm sát.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cơ cấu khoá của đầu móc nối: gạt cần để mở khoá trước khi lắp/tháo, gạt về để khoá ngàm quanh chốt càng mũi. Cơ cấu khoá đảm bảo đầu cần không tự tháo ra ngẫu nhiên.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000102' AND highlight_key = 'can_khoa' AND function = 'Cơ cấu khoá (3) của đầu móc nối: gạt cần để mở khoá trước khi lắp/tháo, gạt về để khoá ngàm quanh chốt càng mũi. Cơ cấu khoá đảm bảo đầu cần không tự tháo ra ngẫu nhiên.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET operation = 'Lắp: mở khoá → đưa cần vào càng → đóng khoá → lắc nhẹ kiểm tra. Tháo: tháo cần khỏi xe trước → mở khoá → nâng mũi cần → rút cần khỏi càng.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000102' AND highlight_key = 'can_khoa' AND operation = 'Lắp: mở khoá (3) → đưa cần vào càng → đóng khoá (3) → lắc nhẹ kiểm tra. Tháo: tháo cần khỏi xe trước → mở khoá (3) → nâng mũi cần → rút cần khỏi càng.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Bơm thuỷ lực bằng tay điều chỉnh độ cao thân cần cho khớp chiều cao càng trước từng loại tàu bay A318–A321, hoặc nâng vòng móc ngang chốt kéo trên xe. Bơm đẩy dầu sang xy lanh để hạ bánh (nâng mũi cần) hoặc thu bánh lên.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000102' AND highlight_key = 'bom_tay' AND function = 'Bơm thuỷ lực bằng tay (vị trí 3 trong M-096) điều chỉnh độ cao thân cần cho khớp chiều cao càng trước từng loại tàu bay A318–A321, hoặc nâng vòng móc ngang chốt kéo trên xe. Bơm đẩy dầu sang xy lanh để hạ bánh (nâng mũi cần) hoặc thu bánh lên.';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "score_rules",
                keyColumn: "score_rule_id",
                keyValue: new Guid("0199e5a0-0000-7000-8004-000000000019"));

            migrationBuilder.DropColumn(
                name: "estimated_minutes",
                table: "scenarios");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000000107"),
                column: "instruction",
                value: "Thử còi, xi-nhan trái / phải, đèn pha cốt, đèn nhận biết (16), gạt mưa (19)");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001204"),
                column: "instruction",
                value: "Bật công tắc cắt mát (21) sang ON");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001205"),
                column: "instruction",
                value: "Xoay khoá điện (17) sang ON, đọc đèn và màn hình");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001407"),
                column: "instruction",
                value: "Tắt khoá điện (17) về OFF, xác nhận máy dừng");

            migrationBuilder.UpdateData(
                table: "scenario_steps",
                keyColumn: "step_id",
                keyValue: new Guid("0199e5a0-0000-7000-8007-000000001408"),
                column: "instruction",
                value: "Xuống xe, ngắt công tắc cắt mát (21) ở hông phải");

            // Trả chữ bộ phận về bản có số chú thích (chỉ dòng còn đúng chữ mới).
            migrationBuilder.Sql(@"UPDATE vehicle_components SET operation = 'Đèn cốt/dừng đỗ bằng công tắc 3 vị trí (11), đèn pha bằng công tắc 14; nháy pha và xi-nhan bằng công tắc trên trục lái; đèn khẩn nguy bằng công tắc 12.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'den_truoc' AND operation = 'Đèn cốt/dừng đỗ bằng công tắc 3 vị trí, đèn pha và đèn khẩn nguy bằng công tắc riêng trên bảng điều khiển; nháy pha và xi-nhan bằng công tắc trên trục lái.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET operation = 'Bật gạt mưa và rửa kính bằng công tắc tích hợp trên trục lái; gạt kính sau bằng công tắc 24.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'gat_mua' AND operation = 'Bật gạt mưa và rửa kính bằng công tắc tích hợp trên trục lái; gạt kính sau bằng công tắc trên bảng điều khiển.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Bên trái trục vô-lăng (vị trí 5).' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'cong_tac_truc_lai' AND location = 'Bên trái trục vô-lăng.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Bàn đạp bên phải (vị trí 1) điều khiển tốc độ động cơ và tốc độ xe.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'ban_dap_ga' AND function = 'Bàn đạp bên phải điều khiển tốc độ động cơ và tốc độ xe.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Bàn đạp phanh chính (vị trí 2): phanh đĩa ướt lắp trong cả cầu trước và cầu sau, dẫn động thủy lực hoàn toàn.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'ban_dap_phanh' AND function = 'Bàn đạp phanh chính: phanh đĩa ướt lắp trong cả cầu trước và cầu sau, dẫn động thủy lực hoàn toàn.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Hàng công tắc bập bênh trên bảng điều khiển: đèn cốt/dừng đỗ (3 vị trí), đèn khẩn nguy, đèn nhận biết, đèn pha, đèn làm việc, đèn chiếu sáng chốt kéo.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'cong_tac_den' AND function = 'Hàng công tắc bập bênh trên bảng điều khiển: đèn cốt/dừng đỗ (3 vị trí), đèn khẩn nguy, đèn nhận biết, đèn làm việc, đèn chiếu sáng chốt kéo, đèn chống mù sau.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Bảng điều khiển bên phải, hàng công tắc trên.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000016' AND highlight_key = 'che_do_lai' AND location = 'Ba phím trên cùng bên phải màn hình EDM: 2WS, 4WS, CRAB.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Đèn nhận biết (đèn xoay trên nóc)' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'den_nhan_biet' AND name = 'Đèn nhận biết (trên nóc cabin)';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Đèn xoay màu cam trên nóc cabin giúp người và phương tiện khác trên sân đỗ nhận biết xe đang hoạt động.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'den_nhan_biet' AND function = 'Đèn nhận biết màu cam trên nóc cabin giúp người và phương tiện khác trên sân đỗ nhận biết xe đang hoạt động.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET inspection = 'Bật công tắc, quan sát đèn xoay sáng từ bên ngoài.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'den_nhan_biet' AND inspection = 'Bật công tắc, quan sát đèn nhận biết sáng từ bên ngoài.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cần gạt bên trái trục lái để bật xi-nhan báo rẽ; đèn báo xi-nhan trên bảng đồng hồ (vị trí 7) nháy theo.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'can_xi_nhan' AND function = 'Cần gạt bên trái trục lái để bật xi-nhan báo rẽ; đèn báo xi-nhan trên bảng đồng hồ nháy theo.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET operation = 'Giữ phanh chân, chọn số, xác nhận đèn báo số (vị trí 8), nhả phanh tay rồi phanh chân, tăng ga nhẹ. Dừng: về N rồi gài phanh tay.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'can_so' AND operation = 'Giữ phanh chân, chọn số, xác nhận đèn báo số, nhả phanh tay rồi phanh chân, tăng ga nhẹ. Dừng: về N rồi gài phanh tay.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cần phanh tay cơ khí tác động lên bánh sau, giữ xe đứng yên khi đỗ; khi gài, đèn báo phanh (vị trí 10) sáng.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'phanh_tay' AND function = 'Cần phanh tay cơ khí tác động lên bánh sau, giữ xe đứng yên khi đỗ; khi gài, đèn báo phanh sáng.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Quạt điện nhỏ ở góc nóc cabin để thông gió cho người lái; bật bằng công tắc vị trí 21.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'quat_cabin' AND function = 'Quạt điện nhỏ ở góc nóc cabin để thông gió cho người lái; bật bằng công tắc trên táp-lô.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Bảng đồng hồ phía trước người lái gồm 22 vị trí: đồng hồ, đèn cảnh báo và đèn báo (1–15), các công tắc (16–22) ở hai cánh trái.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'bang_dong_ho' AND function = 'Bảng đồng hồ phía trước người lái gồm đồng hồ, đèn cảnh báo, đèn báo và các công tắc ở hai cánh trái.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Đồng hồ kim (vị trí 1) cho người lái theo dõi nhiệt độ dầu truyền động của hộp số OKAMURA.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'dong_ho_nhiet_dau' AND function = 'Đồng hồ kim cho người lái theo dõi nhiệt độ dầu truyền động của hộp số OKAMURA.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Đồng hồ kim (vị trí 14) hiển thị lượng nhiên liệu trong thùng.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'dong_ho_nhien_lieu' AND function = 'Đồng hồ kim hiển thị lượng nhiên liệu trong thùng.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Màn hình LCD nhỏ (vị trí 15) giữa cụm đồng hồ, hiển thị thông số xe khi hoạt động.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'man_hinh' AND function = 'Màn hình LCD nhỏ giữa cụm đồng hồ, hiển thị thông số xe khi hoạt động.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET operation = 'Bật khóa điện: đèn sáng để kiểm tra. Sau khi nổ máy các đèn phải tắt; đèn 10 tắt khi đã nhả phanh tay.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'den_canh_bao' AND operation = 'Bật khóa điện: đèn sáng để kiểm tra. Sau khi nổ máy các đèn phải tắt; đèn phanh tắt khi đã nhả phanh tay.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET safety_note = 'Đèn 2 hoặc 3 sáng khi máy chạy → dừng khai thác. Đèn 4 sáng → báo kỹ thuật. Đèn 10 vẫn sáng sau khi nhả phanh tay → dừng và kiểm tra phanh.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'den_canh_bao' AND safety_note = 'Đèn nhiệt độ nước làm mát hoặc áp suất dầu sáng khi máy chạy → dừng khai thác. Đèn ắc-quy không sạc sáng → báo kỹ thuật. Đèn phanh vẫn sáng sau khi nhả phanh tay → dừng và kiểm tra phanh.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cụm ba công tắc bập bênh bên trái táp-lô: đèn nhận biết (đèn xoay), đèn chiếu sáng/làm việc và đèn khẩn nguy.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000004' AND highlight_key = 'cong_tac_den' AND function = 'Cụm ba công tắc bập bênh bên trái táp-lô: đèn nhận biết, đèn chiếu sáng/làm việc và đèn khẩn nguy.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Thân cần kéo sơn vàng (1)' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'than_can' AND name = 'Thân cần kéo sơn vàng';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Toàn bộ phần ống sơn vàng giữa vòng móc kéo (#4) và đầu kẹp càng mũi (#5).' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'than_can' AND location = 'Toàn bộ phần ống sơn vàng giữa vòng móc kéo và đầu kẹp càng mũi.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Vòng tròn móc kéo Ø 76 mm (4)' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'vong_moc' AND name = 'Vòng tròn móc kéo Ø 76 mm';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Đầu trước cần kéo (vị trí số 4 trên hình M-096 tr. 229), cao ngang chốt móc kéo F16D.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'vong_moc' AND location = 'Đầu trước cần kéo (xem hình M-096 tr. 229), cao ngang chốt móc kéo F16D.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Gần mặt bích đầu vòng móc (#1) và ngay trước cổ đầu kẹp càng mũi (#5).' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'tay_dat' AND location = 'Gần mặt bích đầu vòng móc và ngay trước cổ đầu kẹp càng mũi.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Hai quai xách chữ U sơn vàng hàn nghiêng hai bên đầu trước (#1) và thanh tay dắt ngang bọc cao su đen phía trước cụm đầu kẹp (#5) giúp nhân viên mặt đất di chuyển, căn chỉnh cần kéo bằng tay.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'tay_dat' AND function = 'Hai quai xách chữ U sơn vàng hàn nghiêng hai bên đầu trước và thanh tay dắt ngang bọc cao su đen phía trước cụm đầu kẹp giúp nhân viên mặt đất di chuyển, căn chỉnh cần kéo bằng tay.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Đầu kẹp càng mũi tàu bay (5)' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'dau_moc' AND name = 'Đầu kẹp càng mũi tàu bay';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Đầu sau cần kéo, đối diện vòng móc kéo #4.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'dau_moc' AND location = 'Đầu sau cần kéo, đối diện vòng móc kéo.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cụm đầu móc nối càng trước tàu bay AERO 2011067 (hình phóng to số 5, M-096 tr. 229): khung hộp thép mạ kẽm sáng, tấm đế chốt cắt mạ vàng 7 màu kèm tem đỏ SHEAR PIN, chốt cánh bướm đen có dây xích chống rơi và hai rãnh clevis đón càng mũi.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'dau_moc' AND function = 'Cụm đầu móc nối càng trước tàu bay AERO 2011067 (hình phóng to, M-096 tr. 229): khung hộp thép mạ kẽm sáng, tấm đế chốt cắt mạ vàng 7 màu kèm tem đỏ SHEAR PIN, chốt cánh bướm đen có dây xích chống rơi và hai rãnh clevis đón càng mũi.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Mũi trước cụm đầu kẹp (#5).' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'ngam_kep' AND location = 'Mũi trước cụm đầu kẹp.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Mặt trên bên phải hộp đầu kẹp càng mũi (#5).' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'can_khoa' AND location = 'Mặt trên bên phải hộp đầu kẹp càng mũi.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cần gạt thép mạ vàng uốn chữ L có tay cầm bọc nhựa xanh dương đậm đặt trên mặt hộp đầu kẹp (#5), điều khiển cơ cấu cam đóng/mở hai ngàm ôm chốt càng mũi tàu bay.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'can_khoa' AND function = 'Cần gạt thép mạ vàng uốn chữ L có tay cầm bọc nhựa xanh dương đậm đặt trên mặt hộp đầu kẹp, điều khiển cơ cấu cam đóng/mở hai ngàm ôm chốt càng mũi tàu bay.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Tấm đế chốt cắt ở nửa sau cụm đầu kẹp (#5).' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'chot_cat' AND location = 'Tấm đế chốt cắt ở nửa sau cụm đầu kẹp.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Bên hông thân ống vàng, phía trước mặt bích nối đầu kẹp (#5).' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'chot_du_phong' AND location = 'Bên hông thân ống vàng, phía trước mặt bích nối đầu kẹp.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Bơm tay thuỷ lực nâng hạ (3)' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'bom_tay' AND name = 'Bơm tay thuỷ lực nâng hạ';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cụm bơm tay thuỷ lực (vị trí số 3 trên hình M-096 tr. 229) gồm bầu dầu nhôm bạc có dải tem đỏ, cụm đầu bơm đúc có van xả áp và tay đòn bơm sơn đen bọc cao su. Gạt tay bơm lên xuống để đẩy dầu sang xy lanh nâng đầu cần khớp càng mũi hoặc thu hai bánh đỡ khỏi mặt sân.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'bom_tay' AND function = 'Cụm bơm tay thuỷ lực (xem hình M-096 tr. 229) gồm bầu dầu nhôm bạc có dải tem đỏ, cụm đầu bơm đúc có van xả áp và tay đòn bơm sơn đen bọc cao su. Gạt tay bơm lên xuống để đẩy dầu sang xy lanh nâng đầu cần khớp càng mũi hoặc thu hai bánh đỡ khỏi mặt sân.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Xy lanh thuỷ lực vỏ sơn trắng với ty piston mạ crôm bóng trượt đồng trục, nhận dầu cao áp từ bơm tay (#3) qua ống tuy-ô cao su đen để đẩy hoặc kéo xà đỉnh khung bánh chữ A.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'xy_lanh' AND function = 'Xy lanh thuỷ lực vỏ sơn trắng với ty piston mạ crôm bóng trượt đồng trục, nhận dầu cao áp từ bơm tay qua ống tuy-ô cao su đen để đẩy hoặc kéo xà đỉnh khung bánh chữ A.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Khung chữ A đỡ bánh xe (2)' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'khung_banh' AND name = 'Khung chữ A đỡ bánh xe';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Khung tam giác ống hộp vuông sơn vàng (vị trí số 2 trên hình M-096 tr. 229) ôm ngoài hai bên thân ống, xoay tự do quanh chốt bản lề đơn dưới bụng ống khi xy lanh đẩy/kéo xà đỉnh.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'khung_banh' AND function = 'Khung tam giác ống hộp vuông sơn vàng (xem hình M-096 tr. 229) ôm ngoài hai bên thân ống, xoay tự do quanh chốt bản lề đơn dưới bụng ống khi xy lanh đẩy/kéo xà đỉnh.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET name = 'Bánh xe 4.80/4.00-8 (2)' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'banh_xe' AND name = 'Bánh xe 4.80/4.00-8';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET location = 'Hai đầu trục dưới khung tam giác chữ A (#2).' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000101' AND highlight_key = 'banh_xe' AND location = 'Hai đầu trục dưới khung tam giác chữ A.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET operation = 'Mở khoá (3) → bơm tay hạ bánh, nâng mũi cần ngang vị trí lắp → dắt cần vào sát càng tàu bay → đóng khoá (3) → lắc nhẹ, đảm bảo móc ôm sát.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000102' AND highlight_key = 'dau_moc' AND operation = 'Mở khoá → bơm tay hạ bánh, nâng mũi cần ngang vị trí lắp → dắt cần vào sát càng tàu bay → đóng khoá → lắc nhẹ, đảm bảo móc ôm sát.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Cơ cấu khoá (3) của đầu móc nối: gạt cần để mở khoá trước khi lắp/tháo, gạt về để khoá ngàm quanh chốt càng mũi. Cơ cấu khoá đảm bảo đầu cần không tự tháo ra ngẫu nhiên.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000102' AND highlight_key = 'can_khoa' AND function = 'Cơ cấu khoá của đầu móc nối: gạt cần để mở khoá trước khi lắp/tháo, gạt về để khoá ngàm quanh chốt càng mũi. Cơ cấu khoá đảm bảo đầu cần không tự tháo ra ngẫu nhiên.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET operation = 'Lắp: mở khoá (3) → đưa cần vào càng → đóng khoá (3) → lắc nhẹ kiểm tra. Tháo: tháo cần khỏi xe trước → mở khoá (3) → nâng mũi cần → rút cần khỏi càng.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000102' AND highlight_key = 'can_khoa' AND operation = 'Lắp: mở khoá → đưa cần vào càng → đóng khoá → lắc nhẹ kiểm tra. Tháo: tháo cần khỏi xe trước → mở khoá → nâng mũi cần → rút cần khỏi càng.';");
            migrationBuilder.Sql(@"UPDATE vehicle_components SET function = 'Bơm thuỷ lực bằng tay (vị trí 3 trong M-096) điều chỉnh độ cao thân cần cho khớp chiều cao càng trước từng loại tàu bay A318–A321, hoặc nâng vòng móc ngang chốt kéo trên xe. Bơm đẩy dầu sang xy lanh để hạ bánh (nâng mũi cần) hoặc thu bánh lên.' WHERE vehicle_id = '0199e5a0-0000-7000-8000-000000000102' AND highlight_key = 'bom_tay' AND function = 'Bơm thuỷ lực bằng tay điều chỉnh độ cao thân cần cho khớp chiều cao càng trước từng loại tàu bay A318–A321, hoặc nâng vòng móc ngang chốt kéo trên xe. Bơm đẩy dầu sang xy lanh để hạ bánh (nâng mũi cần) hoặc thu bánh lên.';");
        }
    }
}
