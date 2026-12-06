# Kịch bản và bài luyện tập (nội dung seed)

Nguồn nội dung cho seed dữ liệu (#13) và Unity. Làm theo 2 bước: **19 kịch bản trước (#58), rồi 10 bài luyện tập (#46)** ghép từ các kịch bản đó.

| File | Nội dung |
| --- | --- |
| `AGVS_Scenarios_19.drawio` | 19 trang, mỗi trang một kịch bản. Chế độ học (Learn Operating Scenario): **1 bài học = 1 stage = 1 kịch bản** |
| `AGVS_Exercises_10.drawio` | 10 trang, mỗi trang một bài. Chế độ luyện tập (Practise Simulation Exercise): **1 bài = nhiều stage**, mỗi stage là một kịch bản |
| `_mau_F4D_F16D.drawio` | Diagram mẫu của Duy (bài dolly F4D, bài kéo đẩy tàu bay F16D); các stage trong mẫu chính là cách viết một kịch bản |

**Quy tắc làm chung file:** các trang đã có sẵn khung, mỗi người **chỉ sửa trang của mình**, không thêm hoặc đổi tên trang khác.
Trước khi mở PR: `git pull --rebase origin develop`. PR vào `develop`, ghi `Closes #<số issue>`. Được tùy chỉnh cho hợp lý,
không cần cứng nhắc như mẫu, nhưng giữ đủ các mục trên trang khung.

## Mã

- Kịch bản: `Sxx-F4D-TenKhongDau` (S01–S10) và `Sxx-F16D-TenKhongDau` (S01–S09). Cột Mã cũ là mã T-xx / G-xx dùng trước 09/11; SRS v7.0 Table 26 đã dùng mã mới.
- Bài luyện tập: `EXxx-F4D-TenKhongDau` và `EXxx-F16D-TenKhongDau` (EX01–EX05 mỗi xe). Cột Mã cũ là mã EX-Dxx dùng trước 09/11; SRS v7.0 Table 27 đã dùng mã mới.

## Học và luyện tập khác nhau

| | Kịch bản (học) | Bài luyện tập |
| --- | --- | --- |
| Số stage | 1 | 1 hoặc nhiều |
| Hướng dẫn từng bước | Có | Không |
| Sự cố khẩn cấp | Không | Có thể chèn |
| Thời gian | Không giới hạn | Có thời gian tối đa |
| Chấm | 100 − điểm trừ mặc định, COMPLETED | Theo bảng lỗi từng stage; trung bình ≥ 80 và không lỗi Nghiêm trọng → PASSED |

## Bước 1 — 19 kịch bản (#58, hạn 12/11)

| Mã | Mã cũ | Kịch bản | Phụ trách | Hạn | Issue |
| --- | --- | --- | --- | --- | --- |
| `S01-F4D-KiemTraXe` | T-01 | Kiểm tra xe trước khi vận hành | Thái Minh Hoàng | 10/11 | #59 |
| `S02-F4D-KhoiDong` | T-02 | Khởi động động cơ | Thái Minh Hoàng | 10/11 | #60 |
| `S03-F4D-TienLuiLai` | T-03 | Chạy tiến, lùi và đánh lái | Cao Thành Duy | 10/11 | #61 |
| `S04-F4D-DungDoTatMay` | T-04 | Dừng, đỗ xe và tắt máy | Thái Minh Hoàng | 11/11 | #62 |
| `S05-F4D-DollyXeNangULD` | T-05 | Đưa dolly đến xe nâng ULD | Hoàng Nguyễn Thái An | 11/11 | #63 |
| `S06-F4D-XeHangBangChuyen` | T-06 | Đưa xe hàng đến băng chuyền | Thái Minh Hoàng | 11/11 | #64 |
| `S07-F4D-RoMoocGPU` | T-07 | Đưa rơ-moóc GPU đến tàu bay | Thái Minh Hoàng | 12/11 | #65 |
| `S08-F4D-LuiDollyVaoO` | T-08 | Lùi dolly vào ô đỗ | Hoàng Nguyễn Thái An | 10/11 | #66 |
| `S09-F4D-NoiThaoRoMooc` | T-09 | Nối và tháo rơ-moóc | Hoàng Nguyễn Thái An | 10/11 | #67 |
| `S10-F4D-KeoDuongCongVu` | T-10 | Kéo rơ-moóc trên đường công vụ | Cao Thành Duy | 10/11 | #68 |
| `S01-F16D-KiemTraXeVaCan` | G-01 | Kiểm tra xe và cần kéo | Nguyễn Quang Lanh | 10/11 | #69 |
| `S02-F16D-KhoiDong` | G-02 | Khởi động động cơ | Nguyễn Quang Lanh | 10/11 | #70 |
| `S03-F16D-TienLuiCheDoLai` | G-03 | Chạy tiến, lùi và chọn chế độ lái | Cao Thành Duy | 11/11 | #71 |
| `S04-F16D-DungDoTatMay` | G-04 | Dừng, đỗ xe và tắt máy | Nguyễn Quang Lanh | 11/11 | #72 |
| `S05-F16D-ChayKemCan` | G-05 | Chạy kèm cần kéo đến và rời tàu bay | Hoàng Nguyễn Thái An | 11/11 | #73 |
| `S06-F16D-TiepCanNoiCan` | G-06 | Tiếp cận và nối cần với tàu bay | Hoàng Nguyễn Thái An | 12/11 | #74 |
| `S07-F16D-PushbackA320` | G-07 | Đẩy lùi tàu bay A320 theo tuyến | Cao Thành Duy | 11/11 | #75 |
| `S08-F16D-KeoTienA320` | G-08 | Kéo tiến tàu bay A320 đến vị trí mới | Cao Thành Duy | 12/11 | #76 |
| `S09-F16D-LapThaoCan` | G-09 | Lắp và tháo cần kéo | Nguyễn Quang Lanh | 11/11 | #77 |

## Bước 2 — 10 bài luyện tập (#46, 13/11 – 15/11)

Mỗi issue bài tập đã gắn **blocked by** các issue kịch bản của nó.

| Mã | Mã cũ | Bài | Chuỗi stage | Môi trường | Sự cố | Phụ trách | Hạn | Issue |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `EX01-F4D-LamQuenXe` | EX-D01 | Làm quen xe F4D | S01-F4D-KiemTraXe → S02-F4D-KhoiDong → S03-F4D-TienLuiLai → S04-F4D-DungDoTatMay | Ngày, trời quang | Không chèn sự cố | Nguyễn Quang Lanh | 13/11 | #47 |
| `EX02-F4D-DollyULD` | EX-D02 | Kéo dolly có ULD đến xe nâng hàng và quay về | S09-F4D-NoiThaoRoMooc (nối) → S10-F4D-KeoDuongCongVu (đi) → S05-F4D-DollyXeNangULD → S10-F4D-KeoDuongCongVu (về) → S08-F4D-LuiDollyVaoO | Ngày, trời quang | Stage 5: OBSTACLE (người đi bộ sau dolly) | Hoàng Nguyễn Thái An | 13/11 | #48 |
| `EX03-F4D-BangChuyenMua` | EX-D03 | Băng chuyền hành lý trong mưa | S06-F4D-XeHangBangChuyen | Ngày, mưa | BRAKE_FAILURE khi đang tiếp cận | Thái Minh Hoàng | 13/11 | #49 |
| `EX04-F4D-GPUDemSuongMu` | EX-D04 | Rơ-moóc GPU ban đêm, chuyển sương mù | S07-F4D-RoMoocGPU | Đêm; sương mù giữa stage | GROUND_CONTROL_STOP | Thái Minh Hoàng | 14/11 | #50 |
| `EX05-F4D-CaDemULD` | EX-D05 | Ca đêm: từ kiểm tra xe đến xe nâng ULD | S01-F4D-KiemTraXe → S02-F4D-KhoiDong → S09-F4D-NoiThaoRoMooc (nối) → S10-F4D-KeoDuongCongVu (đi) → S05-F4D-DollyXeNangULD (lùi tiếp cận) | Đêm, trời quang | Stage 4: WARNING_LIGHT (áp suất dầu thấp) | Hoàng Nguyễn Thái An | 14/11 | #51 |
| `EX01-F16D-LamQuenXe` | EX-D06 | Làm quen xe F16D | S01-F16D-KiemTraXeVaCan → S02-F16D-KhoiDong → S03-F16D-TienLuiCheDoLai → S04-F16D-DungDoTatMay | Ngày, trời quang | Không chèn sự cố | Nguyễn Quang Lanh | 14/11 | #52 |
| `EX02-F16D-NoiCanTauBay` | EX-D07 | Từ bãi đỗ đến khi nối cần với tàu bay | S01-F16D-KiemTraXeVaCan → S02-F16D-KhoiDong → S09-F16D-LapThaoCan (lắp) → S05-F16D-ChayKemCan (đi) → S06-F16D-TiepCanNoiCan (tiến) | Ngày; sương nhẹ từ stage 4 | Stage 5: TOWBAR_DISCONNECTED | Nguyễn Quang Lanh | 15/11 | #53 |
| `EX03-F16D-PushbackHoanChinh` | EX-D08 | Pushback hoàn chỉnh | S06-F16D-TiepCanNoiCan (tiến) → S07-F16D-PushbackA320 → S09-F16D-LapThaoCan (tháo) → S05-F16D-ChayKemCan (về) → S04-F16D-DungDoTatMay | Ngày, trời quang | Stage 2: SHEAR_PIN_SHEARED | Cao Thành Duy | 13/11 | #54 |
| `EX04-F16D-PushbackDem` | EX-D09 | Pushback ban đêm | S06-F16D-TiepCanNoiCan (tiến) → S07-F16D-PushbackA320 | Đêm, trời quang | Stage 2: HEADSET_LOST | Cao Thành Duy | 14/11 | #55 |
| `EX05-F16D-KeoTienSuongMu` | EX-D10 | Kéo tiến tàu bay trong sương mù | S06-F16D-TiepCanNoiCan (lùi) → S08-F16D-KeoTienA320 | Ngày, sương mù | Stage 2: OBSTACLE trên tuyến | Cao Thành Duy | 15/11 | #56 |
