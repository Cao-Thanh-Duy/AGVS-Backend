# Các điểm cần chốt sau khi điền S01, S02, S04, S06, S07 (xe F4D)

Ngày 09/11/2026. PR: #103 (S01-F4D-KiemTraXe, Closes #59), #104 (S02-F4D-KhoiDong, Closes #60), #105 (S04-F4D-DungDoTatMay, Closes #62), #106 (S06-F4D-XeHangBangChuyen, Closes #64), #108 (S07-F4D-RoMoocGPU, Closes #65), repo Cao-Thanh-Duy/AGVS-Backend.
Nguồn đối chiếu: M-095 (bản .txt đã tải lên), SRS v7.0 trong repo (`docs/reports/`), seed BE-02 (`ReferenceData.cs`), 19-kich-ban-AGVS.md (16/10). **Chưa đối chiếu bộ docx "Final of Final"**.

## A. Chặn việc merge (cần Duy)

| # | Vấn đề | Đề xuất |
| --- | --- | --- |
| A1 | CI `build-test` trên `develop` đỏ ở bước `dotnet format`: thứ tự `using` ở `src/AGVS.BLL/BllServiceCollection.cs` và `tests/AGVS.BLL.Tests/Auth/AuthServiceTests.cs`. Mọi PR vào `develop` đều đỏ theo. | Duy sửa bằng `dotnet format AGVS.slnx` trong một PR `fix/` riêng. |
| A2 | `AGVS_Scenarios_19.drawio` lưu cả file trên **một dòng**, nên hai PR sửa hai trang khác nhau vẫn xung đột. #103–#106 (và PR của Lanh, Duy) sẽ xung đột lẫn nhau. | Merge từng PR một; PR sau lấy file mới của `develop` rồi thay lại đúng trang (Claude làm được cho 3 PR của Hoàng). Lâu dài: lưu drawio dạng nhiều dòng (mỗi trang/ô một dòng) để git tự gộp. |
| A3 | Không chạy được hook build/test ở máy làm hộ (không có .NET SDK). 3 PR chỉ đổi tài liệu. | Không cần làm gì nếu nhóm chấp nhận; ghi rõ trong mô tả PR. |

## B. Điểm số và mã lỗi (cần thống nhất trước khi seed bước, #87)

| # | Vấn đề | Đề xuất |
| --- | --- | --- |
| B1 | Các trang dùng Nhẹ 5 / Nặng 10 / **Nghiêm trọng 25**; seed BE-02 và StepEngine Unity để Nghiêm trọng **20**. `DEFECT_NOT_REPORTED` và `COLLISION` mặc định 20 trong seed, trang S01/S04 để 10/25. | Chốt một bộ số rồi sửa trang hoặc seed cho khớp. |
| B2 | Một số lỗi không có `rule_key` riêng trong 15 mã của score_rules: giữ START > 30 giây, phanh gấp, rời ghế khi máy nổ, châm nước quá vạch Max, đổi số khi xe chưa dừng. Trang tạm dùng `STEP_ORDER` (kèm "critical" khi là Nghiêm trọng). | Hoặc chấp nhận `STEP_ORDER`, hoặc thêm mã (ví dụ `LEAVE_SEAT_ENGINE_ON`, `PROCEDURE_VIOLATION`). Thêm mã là đổi hợp đồng API (contract), Duy quyết. |
| B3 | Một hư hỏng có thể bị trừ hai lần (không báo + kết luận sai). Trang S01 ghi "không cộng dồn". | Code chấm điểm (task 2.4) cần làm đúng quy tắc này. |

## C. Dữ liệu / thiết kế

| # | Vấn đề | Đề xuất |
| --- | --- | --- |
| C1 | EX01-F4D (SRS Table 27) cần gài **đúng** hư hỏng "gương lệch" ở stage S01. Hợp đồng stage hiện có `fault_trigger`, `start_condition`, chưa thấy chỗ chọn hư hỏng gài sẵn cho VEHICLE_CHECK. | Kiểm tra `start_condition` có chứa được `seededDefect` (RANDOM, FIXABLE_ONLY, một mã cụ thể, NONE) không; nếu không thì thêm field. |
| C2 | Chuỗi trạng thái (luật L7): S02 kết thúc "máy nổ, N, phanh tay, ngồi ghế lái, đã thắt dây, chèn đã thu"; S04 giả định bắt đầu y như vậy. S03 (của Duy) chưa điền. | Báo Duy để S03 bắt đầu và kết thúc khớp hai đầu này. |
| C3 | SRS §3.12.2 nói S01 làm đủ 8 mục của §4.3; trang S01 để mục động cơ sang S02 và hiệu lực phanh khi chạy sang S03. | Sửa câu chữ SRS §3.12.2 cho khớp, hoặc chấp nhận ghi chú trên trang. |

## D. Cần học viện / GVHD xác nhận (giáo trình không nói rõ)

| # | Vấn đề | Đang ghi trên trang |
| --- | --- | --- |
| D1 | §3.1 bảo chờ **đèn xông** tắt 5–10 giây, nhưng bảng đèn F4D ở §2.4 không có đèn này (động cơ phun điện tử). | Mô phỏng hiện biểu tượng đèn xông trên màn hình (15). |
| D2 | Đèn nào sáng khi bật khoá mà máy chưa nổ. | Đèn 3, 4 và 10 sáng là bình thường (theo thói quen chung). |
| D3 | Hư hỏng nào khắc phục được tại chỗ (chèn bánh, nước làm mát, gương lệch) và nào phải treo thẻ. | Bảng 9 hư hỏng trên trang S01. |
| D4 | Thứ tự **thu chèn bánh trước khi nổ máy** (vì ch.7 cấm rời vị trí điều khiển khi máy nổ). Lưu ý §5.1 m) có ngoại lệ cho xe đầu kéo khi nối dolly; S09 đang dùng luật chặt hơn. | S02 bước 1. |
| D5 | Thắt dây an toàn ngay khi lên xe: §5.1 p) chỉ bắt buộc khi chạy trên đường công vụ. | Lỗi Nhẹ ở S02. |
| D6 | Tốc độ tối đa trong bãi tập kết; tắt đèn và rút chìa khi đỗ. | 5 km/h, tắt đèn, rút chìa là đề xuất của nhóm. |
| D7 | Mức Nhẹ / Nặng / Nghiêm trọng là đề xuất của nhóm, giáo trình không chia mức. | Ghi ở chú thích mỗi trang. |
| D8 | Phần thực hành của M-095 (§8.2.1) viết cho F1-40, không phải F4D (vấn đề cũ, chưa chốt). | Bước theo chương 3, 4, 5, 7 dùng chung cho xe đầu kéo. |

## D2. S06-F4D-XeHangBangChuyen (PR #106, Closes #64)

| # | Vấn đề | Đang ghi trên trang / đề xuất |
| --- | --- | --- |
| S6-1 | Giáo trình ghi khoảng cách theo hai cách: "Mooc HH-HL cách xe băng chuyền 10–15 cm" và "cửa trolly cách đầu băng 10–15 cm". | Đo từ cửa moóc tới đầu băng chuyền. |
| S6-2 | Cửa sổ dừng chỉ 5 cm (10–15 cm), điều khiển bằng bàn phím khó đạt. | Client hiện số cm khi còn dưới 1 m; cần thử trên Unity, có thể nới dung sai mô phỏng. |
| S6-3 | SRS Table 26 và 19-kich-ban thiếu 2 ý có trong giáo trình: xe dừng ngoài khu phục vụ cho bốc xếp lấy **chèn chóp**, và **hướng tiếp cận** song song thân tàu bay, vuông góc băng chuyền. | Đã thêm vào bước 1 và 3. Nên bổ sung câu chữ SRS nếu sửa Table 26. |
| S6-4 | "Dừng trong 3 giây khi có tín hiệu dừng" chỉ có trong SRS 3.12.11, giáo trình chỉ ghi "dừng tiếp cận khi không quan sát thấy tín hiệu". | Ghi là quy tắc của SRS. |
| S6-5 | 19-kich-ban xếp "dưới 10 cm hoặc chạm" chung một lỗi Nghiêm trọng. | Tách: dưới 10 cm không chạm = Nặng; chạm = Nghiêm trọng. |
| S6-6 | §5.1 n) yêu cầu tàu bay đã tắt đèn chống va chạm mới tiếp cận; S06 đặt sẵn tàu bay đã sẵn sàng nên lỗi 1 chỉ xảy ra nếu sau này kịch bản cho đèn còn sáng lúc đầu (như EX05-F4D ở S05). | Giữ lỗi để dùng lại; thực thể không cấu hình được (contract.7). |
| S6-7 | Kịch bản cần nhiều tài nguyên Unity: moóc HH-HL, xe băng chuyền có hoạt cảnh áp vào tàu bay, nhân viên xi-nhan có tín hiệu tay, 2 nhân viên bốc xếp. | Kiểm tra với người làm Unity xem đã có model chưa. |
| S6-8 | §8.2.1 thực hành cả "moóc không có hàng và có hàng"; trang chỉ dùng moóc có hàng. | Đề xuất của nhóm; chưa có tùy chọn có / không hàng. |

## D3. S07-F4D-RoMoocGPU (PR #108, Closes #65)

| # | Không đồng nhất / chưa rõ | Đang ghi trên trang / đề xuất |
| --- | --- | --- |
| S7-1 | Mức lỗi "tiếp cận khi đèn chống va chạm còn sáng": 19-kich-ban (T-07) để **Nghiêm trọng**, trang S06 (#106) để **Nặng**. Cùng một quy tắc §5.1 n) nhưng hai trang hai mức. | S07 để Nghiêm trọng 25. Đề xuất sửa S06 lên Nghiêm trọng cho khớp (Claude sửa được trong #106 nếu nhóm đồng ý). |
| S7-2 | 19-kich-ban cho Instructor chọn đèn chống va chạm "tắt" hoặc "còn sáng rồi mới tắt", nhưng contract.7 (07/11) không cho chỉnh thực thể. EX04-F4D (SRS Table 27) lại cần bước "chờ đèn tắt". | Cố định: đèn nháy khoảng 20 giây đầu bài rồi tắt, bài nào cũng tập bước chờ. |
| S7-3 | Tốc độ 5 km/h: §5.2.4 không ghi tốc độ, SRS Table 26 dòng S07 cũng không. | Lấy theo BR-14 (vùng 5 km/h gần tàu bay của F4D trong seed) và §5.2.2. |
| S7-4 | Vị trí ô GPU chỉ ghi "~ 3m" (ngoài càng trước, cách trục giữa), không có dung sai, không nói bên trái hay bên phải trục tàu bay. | Dung sai thử nghiệm 0,5 m / 1 m, 10° / 15°. Bên đặt ô chọn theo sơ đồ phục vụ A320 khi dựng bản đồ (§5.1 n) gạch 3), cần học viện xác nhận. |
| S7-5 | SRS Table 26 viết "chèn bánh, tắt động cơ và đèn chống va chạm", đọc như học viên phải làm. Thực ra là điều kiện của **tàu bay** trước khi được tiếp cận (§5.1 n) gạch 1). | Trang ghi là trạng thái tàu bay đặt sẵn. Nên sửa câu chữ SRS: "tiếp cận khi tàu bay đã dừng, đã chèn bánh, đã tắt động cơ và đèn chống va chạm". |
| S7-6 | §5.1 n) gạch 4 bắt buộc có người hướng dẫn khi tiếp cận tàu bay; SRS Table 26 và 19-kich-ban dòng T-07 không có người hướng dẫn. | Thêm nhân viên vận hành thiết bị cấp điện làm người hướng dẫn (§5.2.4 "phối hợp với nhân viên vận hành thiết bị cấp điện"); lỗi tiếp cận khi chưa có tín hiệu, không dừng trong 3 giây. |
| S7-7 | Sự cố: 19-kich-ban (16/10) liệt kê 13 sự cố cho T-07 theo thư viện 20 mã cũ; seed BE-02 chỉ cho GROUND_CONTROL_STOP, OBSTACLE (danh mục SRS v7.0). | Theo seed. Bỏ danh sách cũ. |
| S7-8 | `PARKING_BRAKE` trong seed mặc định 5; trang S06, S07 để "không cài phanh tay khi dừng" là Nặng 10. | Gộp vào B1 khi chốt bộ số. |
| S7-9 | Tài nguyên Unity: moóc GPU có càng dựng được, đèn chống va chạm nháy trên A320, người hướng dẫn có tín hiệu tay (tiến, chậm, dừng), ô GPU kẻ sơn trên sân đỗ, HUD khoảng lệch ô. | Kiểm tra với người làm Unity. |

Khớp, không cần chốt: trạng thái kết thúc (GPU trong ô, N, phanh tay, máy nổ) khớp trạng thái bắt đầu S09-F4D chế độ THÁO; việc dựng càng GPU để phanh có hiệu lực (§5.2.4) đã có ở bước 9 trang S09-F4D (An).

## E. Dọn nhánh

- Nhánh cũ `feature/SC-59-s01-f4d-kiem-tra-xe` vẫn còn, có thêm commit `Agent-Rules/04_PROJECT_SCOPE.md` + sửa `CLAUDE.md` (không thuộc #59). Muốn giữ file phạm vi thì mở PR riêng (cần rebase lên `develop`), không thì xoá nhánh sau khi #103 merge.
- File `04_PROJECT_SCOPE.md` có vài từ không dùng theo quy ước dự án (dù ở dạng phủ định); nên sửa cách viết nếu giữ file.
