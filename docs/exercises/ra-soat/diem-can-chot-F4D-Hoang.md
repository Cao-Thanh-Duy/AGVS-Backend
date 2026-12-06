# Các điểm cần chốt sau khi điền S01, S02, S04, S06, S07 và bài EX03, EX04 (xe F4D)

Ngày 09/11/2026. PR: #103 (S01-F4D-KiemTraXe, Closes #59), #104 (S02-F4D-KhoiDong, Closes #60), #105 (S04-F4D-DungDoTatMay, Closes #62), #106 (S06-F4D-XeHangBangChuyen, Closes #64), #108 (S07-F4D-RoMoocGPU, Closes #65), #109 (EX04-F4D-GPUDemSuongMu, Closes #50), repo Cao-Thanh-Duy/AGVS-Backend.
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
| B1 | Các trang dùng Nhẹ 5 / Nặng 10 / **Nghiêm trọng 25**; seed BE-02 và StepEngine Unity để Nghiêm trọng **20**. `DEFECT_NOT_REPORTED` và `COLLISION` mặc định 20 trong seed, trang S01/S04 để 10/25. | **Đã chốt 10/11/2026 (Hoàng): Nghiêm trọng 20**, khớp seed. Đã sửa các trang S01, S02, S04, S06, S07-F4D và EX04-F4D (25 → 20). Nhẹ 5 / Nặng 10 giữ nguyên. |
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
| S7-1 | Mức lỗi "tiếp cận khi đèn chống va chạm còn sáng": 19-kich-ban (T-07) để **Nghiêm trọng**, trang S06 (#106) để **Nặng**. Cùng một quy tắc §5.1 n) nhưng hai trang hai mức. | S07 để Nghiêm trọng (20 sau khi chốt B1). Đề xuất sửa S06 lên Nghiêm trọng cho khớp (Claude sửa được trong #106 nếu nhóm đồng ý). |
| S7-2 | 19-kich-ban cho Instructor chọn đèn chống va chạm "tắt" hoặc "còn sáng rồi mới tắt", nhưng contract.7 (07/11) không cho chỉnh thực thể. EX04-F4D (SRS Table 27) lại cần bước "chờ đèn tắt". | Cố định: đèn nháy khoảng 20 giây đầu bài rồi tắt, bài nào cũng tập bước chờ. |
| S7-3 | Tốc độ 5 km/h: §5.2.4 không ghi tốc độ, SRS Table 26 dòng S07 cũng không. | Lấy theo BR-14 (vùng 5 km/h gần tàu bay của F4D trong seed) và §5.2.2. |
| S7-4 | Vị trí ô GPU chỉ ghi "~ 3m" (ngoài càng trước, cách trục giữa), không có dung sai, không nói bên trái hay bên phải trục tàu bay. | Dung sai thử nghiệm 0,5 m / 1 m, 10° / 15°. Bên đặt ô chọn theo sơ đồ phục vụ A320 khi dựng bản đồ (§5.1 n) gạch 3), cần học viện xác nhận. |
| S7-5 | SRS Table 26 viết "chèn bánh, tắt động cơ và đèn chống va chạm", đọc như học viên phải làm. Thực ra là điều kiện của **tàu bay** trước khi được tiếp cận (§5.1 n) gạch 1). | Trang ghi là trạng thái tàu bay đặt sẵn. Nên sửa câu chữ SRS: "tiếp cận khi tàu bay đã dừng, đã chèn bánh, đã tắt động cơ và đèn chống va chạm". |
| S7-6 | §5.1 n) gạch 4 bắt buộc có người hướng dẫn khi tiếp cận tàu bay; SRS Table 26 và 19-kich-ban dòng T-07 không có người hướng dẫn. | Thêm nhân viên vận hành thiết bị cấp điện làm người hướng dẫn (§5.2.4 "phối hợp với nhân viên vận hành thiết bị cấp điện"); lỗi tiếp cận khi chưa có tín hiệu, không dừng trong 3 giây. |
| S7-7 | Sự cố: 19-kich-ban (16/10) liệt kê 13 sự cố cho T-07 theo thư viện 20 mã cũ; seed BE-02 chỉ cho GROUND_CONTROL_STOP, OBSTACLE (danh mục SRS v7.0). | Theo seed. Bỏ danh sách cũ. |
| S7-8 | `PARKING_BRAKE` trong seed mặc định 5; trang S06, S07 để "không cài phanh tay khi dừng" là Nặng 10. | Gộp vào B1 khi chốt bộ số. |
| S7-9 | Tài nguyên Unity: moóc GPU có càng dựng được, đèn chống va chạm nháy trên A320, người hướng dẫn có tín hiệu tay (tiến, chậm, dừng), ô GPU kẻ sơn trên sân đỗ, HUD khoảng lệch ô. | Kiểm tra với người làm Unity. |

Khớp, không cần chốt: trạng thái kết thúc (GPU trong ô, N, phanh tay, máy nổ) khớp trạng thái bắt đầu S09-F4D chế độ THÁO; việc dựng càng GPU để phanh có hiệu lực (§5.2.4) đã có ở bước 9 trang S09-F4D (An).

## D4. EX04-F4D-GPUDemSuongMu (PR #109, Closes #50)

| # | Không đồng nhất / chưa rõ | Đang ghi trên trang / đề xuất |
| --- | --- | --- |
| E4-1 | SRS Table 27 ghi "bật đèn cốt và đèn xoay **khi sương mù**", sheet nhóm dòng EX-D04 cũng ghi "sương mù kéo đến thì phải bật". Nhưng bài chạy **ban đêm**: M-095 ch.7 lưu ý khi di chuyển 1 bắt bật đèn cốt và đèn xoay cả ban đêm, nên phải bật từ đầu bài. | Trang bắt bật trước khi lăn bánh (lỗi 12, Nặng 10) và giữ trong sương mù, không đèn pha (lỗi 13). Đề xuất sửa câu SRS: "bật đèn cốt và đèn xoay suốt bài (đêm, sương mù), không dùng đèn pha". |
| E4-2 | GROUND_CONTROL_STOP có trong danh mục sự cố (seed, Table 27) nhưng **SRS §3.12.8 không nhắc tới** (chỉ liệt kê mất phanh, gãy chốt, tuột cần, vật cản / người, đèn cảnh báo) và §3.12.11 cũng không. Phản ứng mong đợi chỉ có ở `SettingsService` ("Dừng ngay, cài phanh tay, chờ lệnh tiếp"). | Bổ sung GROUND_CONTROL_STOP vào §3.12.8 (hoặc §3.12.11): sự kiện, phản ứng, thời gian phản ứng 5 giây. |
| E4-3 | Không có định nghĩa **lệnh tiếp tục**: khi nào client cho học viên đi tiếp, có sự kiện telemetry nào (SRS chỉ có EMERGENCY_TRIGGERED / HANDLED / TIMEOUT). | Trang đề xuất client phát "TIẾP TỤC" khoảng 20 giây sau khi xe đã dừng và cài phanh tay (giá trị thử nghiệm). Cần Duy và người làm Unity chốt, có thể thêm sự kiện `GROUND_CONTROL_RESUME`. |
| E4-4 | M-095 §6.2 mục 4 ghi khi có hiệu lệnh của đài kiểm soát mặt đất thì "dừng khai thác ... **di chuyển xe về khu vực an toàn**"; seed và trang ghi "dừng tại chỗ, cài phanh tay, chờ lệnh". | Giữ "dừng tại chỗ và chờ" vì xe đang sát tàu bay và SRS Table 27 ghi "stops and waits". Cần GVHD xác nhận cách hiểu này. |
| E4-5 | Trigger mặc định của seed cho GROUND_CONTROL_STOP ở S07 là TIME 60 giây. Đèn chống va chạm nháy 20 giây đầu, học viên còn bật đèn và chờ tín hiệu, nên 60 giây có thể rơi lúc xe còn đứng yên, không tập được phản ứng. | Trang dùng trigger `ROUTE_POSITION` ở điểm vòng ngoài đầu cánh (hợp đồng đã có `routePositionCode`). Bản đồ S07 cần đặt mã điểm cho vạch đỏ (đổi thời tiết) và đầu cánh (sự cố). Seed bài EX04 sau này phải dùng trigger này, không dùng mặc định. |
| E4-6 | Issue #50 ghi "trung bình điểm các stage **≥ 8**" (thang 10); SRS và seed `PASS_THRESHOLD` dùng **80/100**. | Trang ghi ≥ 80/100 (tức ≥ 8 thang 10). Nên sửa mẫu issue các bài còn lại cho cùng thang. |
| E4-7 | "Đi tiếp khi chưa có lệnh tiếp tục" là điều kiện hoàn thành chính của SRS nhưng `SIGNAL_IGNORED` trong seed **không critical**. | Trang đặt Nghiêm trọng 20 (critical) riêng cho bài. Đã kiểm tra code BE-08: quy tắc của stage tự chọn mức (chỉ `COLLISION_CRITICAL` bị ép CRITICAL), nên đặt được. |
| E4-8 | Dòng điều kiện hoàn thành chính trên khung trang ghi "điều phái" (sai chính tả). | Đã sửa thành "điều phối" trên trang EX04. |
| E4-9 | Thời gian: sheet nhóm EX-D04 = 5 phút; seed `TIME_LIMIT_MIN` mặc định 15. SRS Table 27 không ghi thời gian tối đa. | Dự kiến 5, tối đa 12 phút (thử nghiệm). Preset Sương mù dày (150 m) cũng là lựa chọn của nhóm; Table 27 chỉ ghi "fog". |
| E4-10 | Tài nguyên Unity thêm so với S07: hiệu ứng sương mù dày lên trong 10 giây ban đêm, lệnh dừng / tiếp tục của điều phối mặt đất (âm thanh + P-04), nút Báo cáo sự cố. | Kiểm tra với người làm Unity. |

Khớp, không cần chốt: chỉ 1 sự cố mỗi stage (BR-10), thời điểm ngày/đêm cố định và thời tiết đổi một lần trong stage (BR-21), sự cố được chọn nằm trong `fault_options` của S07 (GROUND_CONTROL_STOP, OBSTACLE).

## D5. EX03-F4D-BangChuyenMua (Closes #49)

| # | Điểm | Trên trang đang để |
| --- | --- | --- |
| E3-1 | SRS cần cả "dừng 10–15 cm" và "xử lý mất phanh", sự cố lại chèn lúc đang tiếp cận. Muốn tập được đoạn dừng 10–15 cm thì sau sự cố phải có bước "phanh đã hoạt động lại", nhưng M-095 ch.7 cấm vận hành xe đang hư hỏng. Cách khác: kết thúc stage ngay sau EMERGENCY_HANDLED, khi đó điều kiện 10–15 cm không còn chấm được. | Giữ bước "phanh đã hoạt động lại" sau 20 giây (giả định của nhóm). Cần GVHD chọn. |
| E3-2 | Hợp đồng API chưa có sự kiện cho thông báo "phanh đã hoạt động lại" (giống lệnh tiếp tục của EX04, E4-3). | Client tự phát thông báo; Backend chỉ thấy EMERGENCY_HANDLED. |
| E3-3 | Seed BE-02 để BRAKE_FAILURE của S06 trigger TIME 60 giây; trang dùng trigger theo vị trí (cách ô dừng 10 m) để sự cố luôn rơi lúc đang tiếp cận. | Trigger ROUTE, cần Unity đặt điểm trên tuyến. |
| E3-4 | SRS 3.12.9 nói dừng bằng phanh tay và phanh động cơ; F4D số tự động nên cần Unity mô phỏng phanh động cơ khi nhả ga, và quãng dừng trên ma sát 0,55 (Mưa to). | Preset Mưa to; dừng trong 10 giây (seed). |
| E3-5 | Issue ghi "trung bình điểm ≥ 8" trong khi SRS và seed dùng 80/100 (như E4-6). | Ghi rõ 80/100 trên trang. |
| E3-6 | Tài nguyên Unity thêm so với S06: mưa to (hạt mưa, mặt đường ướt, gạt mưa), mất phanh chân, đèn khẩn nguy, thông báo phanh hoạt động lại, nút Báo cáo sự cố. | Kiểm tra với người làm Unity. |

## E. Dọn nhánh

- Nhánh cũ `feature/SC-59-s01-f4d-kiem-tra-xe` vẫn còn, có thêm commit `Agent-Rules/04_PROJECT_SCOPE.md` + sửa `CLAUDE.md` (không thuộc #59). Muốn giữ file phạm vi thì mở PR riêng (cần rebase lên `develop`), không thì xoá nhánh sau khi #103 merge.
- File `04_PROJECT_SCOPE.md` có vài từ không dùng theo quy ước dự án (dù ở dạng phủ định); nên sửa cách viết nếu giữ file.
