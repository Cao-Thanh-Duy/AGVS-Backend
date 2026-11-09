# Mẫu bài tập định sẵn EX-D01 – EX-D10

Đặc tả 10 bài tập định sẵn của chế độ luyện tập (SRS Table 27), làm nguồn cho seed dữ liệu (#13) và cho Unity. Theo dõi ở #46.

`_mau_F4D_F16D.drawio` là diagram mẫu do Duy soạn, gồm 2 trang:

| Trang | Bài mẫu | Dùng làm gốc cho |
| --- | --- | --- |
| F4D | EX-D06 Vận chuyển hàng hóa bằng dolly | EX-D02, EX-D05 |
| F16D | EX-D12 Kéo đẩy tàu bay với xe F16D | EX-D07, EX-D08, EX-D09, EX-D10 |

Mã trong file mẫu là mã nháp; khi làm bài dùng mã EX-D01 – EX-D10 theo bảng dưới.

## Mỗi bài cần có

**Thông tin bài:** tên, phương tiện, chuỗi scenario, điều kiện thời tiết (ngày/đêm, trời quang/mưa/sương mù),
trạng thái xe khi vào bài, mục tiêu hoàn thành (trung bình điểm các stage ≥ 8), thời gian dự kiến.

**Mỗi stage:** scenario (T-xx / G-xx), trạng thái stage trước, thực thể tham gia, các bước kèm trích giáo trình,
điều kiện hoàn thành stage, thời gian tối đa và dự kiến, sự cố khẩn cấp có thể chèn và cách xử lý.

**Bảng lỗi thực hành của mỗi stage:** tên lỗi, trích giáo trình (M-095 / M-096 kèm mục), mức độ (Nhẹ / Nặng /
Nghiêm trọng), điểm trừ trên thang 100.

Được tùy chỉnh cho hợp lý với từng bài (thêm hoặc bớt bước, đổi vị trí, đổi lỗi); không cần giống mẫu từng chữ,
nhưng phải giữ đủ các mục trên và khớp điều kiện hoàn thành chính của SRS Table 27.

## Danh sách và phân công

| Mã | Bài | Chuỗi scenario | Môi trường | Sự cố | Phụ trách | Issue |
| --- | --- | --- | --- | --- | --- | --- |
| EX-D01 | Làm quen xe F4D | T-01, T-02, T-03, T-04 | Ngày, quang | — | Thái Minh Hoàng | #47 |
| EX-D02 | Kéo dolly có ULD đến xe nâng hàng và quay về | T-09 nối, T-10 đi, T-05, T-10 về, T-08 | Ngày, quang | Stage 5: OBSTACLE | Hoàng Nguyễn Thái An | #48 |
| EX-D03 | Băng chuyền hành lý trong mưa | T-06 | Ngày, mưa | BRAKE_FAILURE | Thái Minh Hoàng | #49 |
| EX-D04 | Xe nguồn GPU ban đêm, chuyển sương mù | T-07 | Đêm, sương mù giữa stage | GROUND_CONTROL_STOP | Thái Minh Hoàng | #50 |
| EX-D05 | Ca đêm: kiểm tra xe đến xe nâng ULD | T-01, T-02, T-09 nối, T-10 đi, T-05 lùi | Đêm, quang | Stage 4: WARNING_LIGHT | Hoàng Nguyễn Thái An | #51 |
| EX-D06 | Làm quen xe F16D | G-01, G-02, G-03, G-04 | Ngày, quang | — | Thái Minh Hoàng | #52 |
| EX-D07 | Từ bãi đỗ đến khi nối cần với tàu bay | G-01, G-02, G-09 lắp, G-05 đi, G-06 tiến | Ngày, sương nhẹ từ stage 4 | Stage 5: TOWBAR_DISCONNECTED | Hoàng Nguyễn Thái An | #53 |
| EX-D08 | Pushback hoàn chỉnh | G-06 tiến, G-07, G-09 tháo, G-05 về, G-04 | Ngày, quang | Stage 2: SHEAR_PIN_SHEARED | Nguyễn Quang Lanh | #54 |
| EX-D09 | Pushback ban đêm | G-06 tiến, G-07 | Đêm, quang | Stage 2: HEADSET_LOST | Nguyễn Quang Lanh | #55 |
| EX-D10 | Kéo tiến tàu bay trong sương mù | G-06 lùi, G-08 | Ngày, sương mù | Stage 2: OBSTACLE | Nguyễn Quang Lanh | #56 |

## Nộp bài

Mỗi bài một file `EX-Dxx_<tên ngắn>.drawio` trong thư mục này (ví dụ `EX-D03_bang_chuyen_mua.drawio`),
gửi bằng PR vào `develop`, PR ghi `Closes #<số issue>`.
