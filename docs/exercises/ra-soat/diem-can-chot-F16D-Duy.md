# Các điểm cần chốt sau khi điền S03-F4D, S10-F4D, S03/S07/S08-F16D và EX03/EX04/EX05-F16D (phần của Duy)

Ngày 10/11/2026. Issue: #61, #68, #71, #75, #76 (kịch bản), #54, #55, #56 (bài luyện tập), repo Cao-Thanh-Duy/AGVS-Backend.
Nguồn đối chiếu: M-095, M-096 (bản PDF trong `AGVS_Material/Giáo Trình`, trích chữ bằng `pdftotext` nên một số dấu tiếng Việt bị mất, số mục và số bước đã đối chiếu lại với trang của An và Hoàng), SRS v7.0 trong repo (`docs/reports/`), seed BE-02 (`ReferenceData.cs`), mô hình Unity U-04 (`Vehicles/Towing`, cảnh `Apron_F16D_Towing`).

## A. Lệch giữa tài liệu và dữ liệu hiện có (cần sửa ở nơi khác)

| # | Vấn đề | Đề xuất |
| --- | --- | --- |
| A1 | Seed `S07-F16D-PushbackA320` ghi mục giáo trình `8.4`, trang khung cũng ghi M-096 §8.4. Thực tế §8.4 là **ngắt kết nối** với tàu bay; **đẩy lùi là §8.5** (SRS Table 26 cũng ghi section 8.5). | Sửa `manual_ref` của S07-F16D thành `8.5` ở `ReferenceData.cs` (cần một migration nhỏ hoặc đợi seed phần 2). Trang S07 đã ghi §8.1, §8.5. |
| A2 | Hai trang S09-F16D (#77) và S04-F16D (#72) của Nguyễn Quang Lanh chưa điền, EX03-F16D phụ thuộc vào cả hai. | Stage 3 và 5 của EX03 viết tạm theo giáo trình (§8.4.1, §8.5.3 bước 26 – 29, §2.5.5), cần thay bằng bảng lỗi của hai trang đó khi xong. |
| A3 | S03-F16D bắt đầu khớp **kết thúc của S02-F16D** (#70, Lanh) và kết thúc khớp **bắt đầu của S04-F16D** (#72). Hai trang kia chưa điền. | Báo Lanh: S02 kết thúc ở máy nổ, N, phanh tay ON, chèn bánh đã thu, đã thắt dây, chế độ lái 2 bánh trước; S04 bắt đầu ở làn vào bãi cách dãy ô 20 m, đầu xe hướng vào bãi, máy nổ. |

## B. Điểm số và mã lỗi (nối tiếp điểm cần chốt B1, B2 của F4D)

| # | Vấn đề | Đang ghi trên trang / đề xuất |
| --- | --- | --- |
| B1 | Mức Nghiêm trọng 25 như các trang đã điền, trong khi seed để 20 (xem `diem-can-chot-F4D-Hoang.md` mục B1). | Giữ 25 cho khớp; sửa một chỗ khi chốt. |
| B2 | Vài lỗi chưa có `rule_key` riêng: không nhường tàu bay ở chỗ cắt X1 (dùng `STEP_ORDER (critical)`), đổi chế độ lái khi xe chạy, chọn cua bò khi không có chướng ngại, kéo / đẩy khi chưa đóng cửa tàu bay (dùng `STEP_ORDER`). | Hoặc chấp nhận `STEP_ORDER`, hoặc thêm mã (vd. `STEERING_MODE`, `RIGHT_OF_WAY`); thêm mã là đổi hợp đồng API, Duy quyết. |
| B3 | `TOW_ANGLE` có hai ngưỡng (cảnh báo và giới hạn, SRS 3.12.6) nhưng seed chỉ có một dòng `TOW_ANGLE` (10, khoảng 5 – 30). Trang ghi cảnh báo = Nặng 10, ngưỡng thứ hai = Nghiêm trọng 25 + kết thúc phiên FAILED. | **Đã chốt theo giáo trình (13/11):** A320 cảnh báo 71°, giới hạn 75° (M-096 Phụ lục 1, tr.12-1); thân xe so với cần kéo không quá 90° (ch.10, tr.10-5). Điểm trừ ngưỡng thứ hai nằm ngoài khoảng 5 – 30 nên cần quy tắc "ngưỡng 2 = FAILED", không cần điểm. |
| B4 | Lỗi `EMERGENCY_TIMEOUT` lấy mặc định 20 của seed (Nặng 20) như EX04-F4D; các lỗi `COLLISION_CRITICAL` điểm 100. | Giữ như trang của Hoàng. |

## C. Hình học và bản đồ (cần người làm map xác nhận)

| # | Vấn đề | Đang ghi trên trang / đề xuất |
| --- | --- | --- |
| C1 | **Đã xử lý (11/11, Unity U-04 cs:149).** PB-01 cũ gãy 62° tại (300; 191), càng mũi A320 không ôm được cua gắt hơn khoảng cách càng mũi – càng chính 12,74 m nên không thể nằm trong hành lang ±2 m. Đã vẽ lại: giữ điểm đầu (càng mũi stand 20), thẳng tới z = 250 rồi cong Bezier sang +X, kết thúc trên tim TL-A tại (385; 180). Dài **183 m**, ở 5 km/h hết khoảng 2,5 phút. | Lái mẫu đẩy trọn tuyến trong Unity (`TowingApronTests`, 158 s mô phỏng): càng mũi lệch tối đa 1,5 m, góc càng mũi tối đa 21°, không va chạm. Chờ GVHD chốt hình tuyến và thời lượng. Hướng thân tàu bay cuối tuyến ("mũi quay về phía đông") vẫn chưa kiểm, `checkStopHeading` đang tắt. |
| C2 | **Đã xử lý (11/11, Unity U-04 cs:149).** Thêm `TW-01` vào `AL_TSN_T1` (bố cục v7): càng mũi stand 30 (222; 105,07) thẳng về −Z tới z = 85, cong Bezier ra tim TWY-P, kết thúc (277; 40); hành lang 4 m; điểm dừng `STOP-TW-01` (277; 40), hướng 90°. Dài **103 m**. | Cong sang đông khoảng 40 m (đề xuất cũ khoảng 20 m) để góc càng mũi ≤ 19°. Lái mẫu kéo tiến trọn tuyến trong Unity (`TowingForwardTests`): lệch tối đa 0,5 m. Cảnh `Apron_F16D_TowForward` dùng cho S08-F16D, EX05-F16D. Chờ GVHD chốt. |
| C3 | **Cầu hành khách ở stand 20** (`Jetway_Gate01_BridgeB`) nằm sát cửa tàu bay và có collider thật; xe lệch sang phía −X khi đẩy sẽ đâm vào (kiểm bằng `TowingApronTests`). Cột biển `STAND-xx` trước đây cũng chắn đường đẩy lùi, đã dời 5,5 m khỏi tim stand (bố cục v7); quét collider dọc PB-01 chỉ còn cầu stand 20. | Kịch bản ghi cầu đã rút (S06); khi làm map cần rút cầu thật hoặc bỏ collider khi cầu rút. |
| C4 | S03-F4D và S03-F16D cần một **làn tập** trên bãi tập (đoạn thẳng, cua, làn lùi, cọc chắn) và S10-F4D cần tàu bay A320 lăn trên TL-A qua chỗ cắt X1 theo thời điểm cố định. Chưa có trong bản đồ. | Số đo trên trang là giá trị thử nghiệm; làm cùng nhóm map khi dựng thực thể kịch bản. |
| C5 | Vùng tốc độ: `GSE-1` 10 km/h (bãi GSE), 20 km/h trên đường công vụ, 5 km/h trong khu phục vụ tàu bay (`AL_TSN_T1`, SRS BR-14). Seed ghi F16D 25 / 5 / 5 km/h. S03-F16D dùng giới hạn 25 km/h không tải. | Cần chốt vùng bãi tập có áp 10 km/h cho F16D hay 25 km/h. |

## D. Cần học viện / GVHD xác nhận (giáo trình không nói rõ)

| # | Vấn đề | Đang ghi trên trang |
| --- | --- | --- |
| D1 | Tốc độ đẩy: M-096 §8.2.2 ghi 5 – 7 km/h khi đẩy, §8.1.2 a) ghi không quá 10 km/h khi kéo, đẩy; SRS BR-14 ghi 5 km/h. | Dùng 5 km/h của SRS, ghi cả hai giá trị của giáo trình ở chú thích. |
| D2 | Hiệu lệnh của kéo tiến (§8.6) dùng lại nguyên các câu của đẩy lùi ("ARE YOU READY FOR PUSH BACK…", "PUSH BACK COMPLETED…"). | S08 dùng đúng các câu đó và ghi chú; cần xác nhận có câu riêng cho kéo tiến không. |
| D3 | **Đã xử lý (13/11).** Ngưỡng góc càng mũi lấy theo M-096 Phụ lục 1 (tr.12-1): A320 cảnh báo 71°, giới hạn 75°; vạch đỏ trên càng mũi (§8.6 lưu ý) vẽ lại theo hai ngưỡng này. Thêm giới hạn thân xe – cần kéo 90° (ch.10, tr.10-5). | Trang S07, S08 và Unity dùng 71° / 75° / 90°. |
| D4 | Chế độ lái cua bò (§2.5.2) "bình thường cấm", chỉ dùng khi gặp chướng ngại lúc kéo tàu bay. S03-F16D cho tập cua bò ở một đoạn có cọc chắn; EX05 dùng đúng một lần. Ngưỡng 5 km/h khi cua bò là của chương khác (TLD-TMX), không áp cho F16D. | Ghi là giá trị thử nghiệm; không đặt giới hạn riêng cho cua bò của F16D. |
| D5 | Đổi chiều tiến / lùi khi dưới 2 km/h: lấy từ yêu cầu task U-02, M-096 §2.5.3, §2.5.4 chỉ yêu cầu chuyển số đúng thứ tự. | Lỗi "chuyển số khi từ 2 km/h trở lên" ghi nguồn là ngưỡng của mô phỏng. |
| D6 | Thời gian chờ mô phỏng của sự cố (khoảng 20 giây chờ thay chốt, 15 giây chờ tay hiệu, 15 giây chờ tín hiệu tiếp tục) và thời điểm chèn sự cố theo vị trí tuyến. | Giá trị thử nghiệm, cần thử trên Unity. |
| D7 | M-096 §9.3 mục F (hỏng dây thông thoại) dùng cho HEADSET_LOST và mục A (gãy chốt) cho SHEAR_PIN_SHEARED, mục C (hướng đẩy bị giới hạn) cho OBSTACLE; đây là suy luận của nhóm vì danh mục sự cố của SRS không trỏ mục giáo trình. | Xin giảng viên xác nhận. |
| D8 | Mức Nhẹ / Nặng / Nghiêm trọng là đề xuất của nhóm, giáo trình không chia mức. | Ghi ở chú thích mỗi trang. |
| D9 | Thời gian dự kiến của S03 / S10 / S07 / S08 (6, 7, 6, 5 phút) do Duy ước tính, **chưa đối chiếu sheet nhóm** (không có file sheet trong tay). | Ghi "chờ đối chiếu sheet nhóm dòng …" trên từng trang. |
