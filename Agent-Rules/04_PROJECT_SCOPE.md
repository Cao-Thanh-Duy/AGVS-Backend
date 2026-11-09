# 04_PROJECT_SCOPE.md — Phạm vi dự án AGVS (tóm tắt baseline v7.0)

> Thuộc bộ [`Agent-Rules/`](./00_READ_FIRST.md). Tóm tắt từ bộ tài liệu nộp "Docx - Final of Final" (Report 1–5 v7.0,
> sheet nhóm "AGVS - Kịch bản và bài tập (thời gian dự kiến)") và các điểm chốt phạm vi với GVHD. Dùng để hiểu nhanh
> dự án làm gì và **không** làm gì; chi tiết và con số chính xác luôn lấy từ SRS v7.0 (`docs/reports/`).

## 1. Sản phẩm

- **Tên**: Build an Airport Ground Vehicle Simulation System (Xây dựng hệ thống mô phỏng phương tiện mặt đất tại sân bay), mã **AGVS**.
- **Mục đích**: mô phỏng 3D hỗ trợ dạy và học vận hành xe mặt đất sân bay cho cơ sở đào tạo hàng không (học viện, trung tâm
  đào tạo của công ty phục vụ mặt đất). Kết quả chỉ là **phản hồi học tập trong mô phỏng**, không thay thực hành sân đỗ thật,
  không phải sát hạch, chứng chỉ hay giấy phép (BR-28, LI-4).
- **Nguồn nghiệp vụ**: giáo trình Học viện Hàng không Vietjet **VJC-VJAA-M-095** (xe đầu kéo F4D) và **VJC-VJAA-M-096**
  (xe kéo đẩy tàu bay F16D). Giá trị nhóm tự đề xuất ghi là "giá trị thử nghiệm" / "prototype value".
- **Nhóm**: Cao Thành Duy (Leader), Hoàng Nguyễn Thái An, Thái Minh Hoàng, Nguyễn Quang Lanh; GVHD Ngô Đặng Hà An.
- **Lịch**: 07/09 – 26/11/2026, 70 ngày làm việc, 6 giai đoạn, giai đoạn Implementation có 3 vòng lặp 9 ngày.
  Kiểm thử hệ thống 09/11 – 18/11, UAT 23/11 – 24/11/2026.

## 2. Ứng dụng và vai trò

| Ứng dụng | Công nghệ | Ai dùng |
| --- | --- | --- |
| Simulation client | Unity 6, chỉ bàn phím + chuột | Trainee, Instructor, Training Manager |
| Launcher | Tauri | như trên: cập nhật client, mở Unity bằng vé |
| Web portal | ReactJS + TypeScript | Admin, Training Manager, Instructor |
| Backend | ASP.NET Core (.NET 10) + PostgreSQL 17, JWT | API chung cho 3 client, **chấm điểm chính thức trên server** |

Bốn vai trò: **Administrator** (tài khoản, bản phát hành client, nhật ký), **Training Manager** (xe, kịch bản, tham số
mô phỏng, thời tiết, luật chấm; **duyệt / trả lại / publish / retire bài tập**), **Instructor** (tạo bài tập từ kịch bản có
sẵn, lớp đơn giản, giao bài, xem kết quả), **Trainee** (học kịch bản, luyện tập, làm bài được giao). Hosting: VPS, tên miền,
HTTPS thuê của Hisoft.

## 3. Phạm vi mô phỏng (đã chốt)

| Hạng mục | Chốt |
| --- | --- |
| Xe | 2 xe, mỗi loại 1 model: **BLISS-FOX F4D** (xe đầu kéo, M-095) và **BLISS-FOX F16D** (xe kéo đẩy tàu bay dùng cần kéo, M-096) |
| Tàu bay | 1 loại: **A320**, trong 1 khu sân đỗ giới hạn |
| Điều kiện | Ngày, đêm (đèn sân đỗ), mưa, sương mù (giảm tầm nhìn, tăng quãng phanh); có thể đổi thời tiết giữa stage |
| Kịch bản | **19** kịch bản định sẵn: `S01–S10-F4D-…` và `S01–S09-F16D-…` (SRS Table 26), 5 nhóm: VEHICLE_CHECK, BASIC_DRIVING, TRAILER_TRANSPORT, TOWBAR_CONNECTION, PUSHBACK |
| Bài luyện tập | **10** bài định sẵn `EX01–EX05-F4D-…`, `EX01–EX05-F16D-…` (SRS Table 27) + 2 bài demo do giảng viên tạo `EX06-F4D-VanChuyenDolly`, `EX06-F16D-KeoDayTauBay` (tổng 12 bài) |
| Tương tác giữa đối tượng | **Dolly** (F4D nối / kéo / lùi rơ-moóc) và **Towbar** (F16D nối cần với càng mũi A320, đẩy lùi / kéo tiến) |
| Thực thể tham gia | Tàu bay, xe khác, nhân viên (xi-nhan, headset) do nhóm phát triển đặt sẵn trong từng kịch bản, **không cấu hình được** |
| Sự cố khẩn cấp | Danh mục cố định trong client: BRAKE_FAILURE, SHEAR_PIN_SHEARED, TOWBAR_DISCONNECTED, OBSTACLE (người / vật), WARNING_LIGHT (và GROUND_CONTROL_STOP, HEADSET_LOST dùng trong bài); mỗi stage chèn tối đa 1 sự cố (BR-10) |

**Giới hạn của 2 xe**

- **F4D**: chỉ kéo thiết bị mặt đất (dolly, moóc hàng, rơ-moóc GPU); không kéo / đẩy tàu bay, không dùng Towbar của F16D.
  Trong mô phỏng chỉ kéo **1 rơ-moóc mỗi lần** (giáo trình cho tối đa 4 dolly — M-095 §5.1 j — và 1 moóc điện — §5.2.4).
- **F16D**: chỉ làm việc với A320 **qua cần kéo**; không có xe kéo đẩy không cần, không kéo dolly hay moóc.
- **Hai xe không xuất hiện cùng nhau**: mỗi bài tập, mỗi kịch bản chỉ vận hành 1 xe; 1 học viên lái 1 xe mỗi phiên, không multiplayer (LI-8).
- Ngoài 2 xe và các NPC đặt sẵn, không mô phỏng phương tiện khác vì không có tài liệu đạt yêu cầu. A321, model / loại xe khác là điểm mở rộng, không giao (LI-1).
- M-095 phần thực hành (§8.2.1, §8.2.2) viết cho F1-40; kịch bản F4D chuyển thể từ đó (các bước giống nhau, khác thông số và bảng điều khiển).

## 4. Học, luyện tập, chấm điểm

| | Kịch bản (học — Learn Operating Scenario) | Bài luyện tập / bài được giao |
| --- | --- | --- |
| Số stage | 1 stage = 1 kịch bản | 1 hoặc nhiều stage, mỗi stage là 1 kịch bản cùng xe |
| Hướng dẫn | Tô sáng điều khiển, giải thích đèn báo, sai thì giải thích | Không gợi ý |
| Sự cố | Không chèn | Có thể chèn (tối đa 1 / stage) |
| Thời gian | Không giới hạn | Có thời gian tối đa |
| Kết quả | 100 − điểm trừ mặc định, COMPLETED / ABORTED | PASSED / FAILED |

**Tiêu chí hoàn thành một bài tập (BR-17)**: điểm (trung bình các stage, mỗi stage 100 − điểm trừ, sàn 0) **≥ 80**,
**không dính lỗi Nghiêm trọng (CRITICAL)** ở stage nào, và **hoàn thành đúng, đủ mọi stage** (điều kiện hoàn thành của từng stage).
Va chạm với tàu bay hoặc người luôn kết thúc phiên ngay, FAILED (BR-16). Mức lỗi MINOR / MAJOR / CRITICAL (Nhẹ / Nặng /
Nghiêm trọng) là đề xuất của nhóm, điểm trừ cụ thể do Training Manager cấu hình (giá trị thử nghiệm).

Luật ghép bài tập đáng nhớ: kịch bản có tiên quyết phải có stage tiên quyết đứng trước (S01 → S02 cho cả hai xe, L4);
nếu S01 gài hư hỏng không khắc phục được thì stage đó phải là stage cuối (L6). Trình tự bước theo cấu hình, làm sai thứ tự
là STEP_ORDER, máy không nổ khi chưa xong bước trước khởi động (BR-13).

Quy trình bài tập: Instructor tạo bài từ kịch bản có sẵn (không tự dựng kịch bản) → chạy thử → gửi duyệt (DRAFT → PENDING)
→ Training Manager duyệt (READY) hoặc trả lại (RETURNED) → publish vào thư viện luyện tập (PUBLISHED) hoặc retire.

## 5. Ngoài phạm vi

- **Quản lý đào tạo tối giản** (LI-5): chỉ tài khoản, bài tập + duyệt, lớp đơn giản vào bằng mã lớp, giao bài (hạn tùy chọn),
  log phiên và kết quả. **Không** có lộ trình học / thiết kế chương trình (đã thống nhất với GVHD bỏ), học kỳ, thời khoá biểu,
  thi, sổ điểm, chứng chỉ. Training Manager được giữ để duyệt bài tập do giảng viên tạo.
- Không phần cứng cabin / vô lăng / bàn đạp (chỉ bàn phím + chuột), không bản mobile / trình duyệt cho mô phỏng.
- Không sao chép sân bay từ AutoCAD, không chứng nhận theo quy định (CAAV), không multiplayer.
- Nối rơ-moóc, nối cần và chuyển động xe–tàu bay được đơn giản hoá, không có độ chính xác động lực học như thiết bị huấn luyện chuyên dụng (LI-6).

## 6. Tài liệu nguồn

| Tài liệu | Nội dung chính |
| --- | --- |
| Report 1 Project Introduction v7.0 | bối cảnh, so sánh Blue Quadrant / AirportSim, FE-01 – FE-12, giới hạn LI-1 – LI-8 |
| Report 2 Project Management Plan + Schedule v7.0 | 106 task, 6 giai đoạn, 3 vòng lặp, phân công theo luồng |
| Report 3 SRS v7.0 + Project Tracking | 49 use case, 51 chức năng, BR-01 – BR-45, Table 26 (19 kịch bản), Table 27 (bài luyện tập) |
| Report 4 SDD v7.0 | kiến trúc, ERD (25 thực thể), thiết kế chi tiết, WF-01 – WF-04, state machine |
| Report 5 Test v7.0 | phạm vi kiểm thử, 266 case hệ thống, unit test domain rule (coverage ≥ 70%) |
| Sheet nhóm "Kịch bản và bài tập" | bước, lỗi và mức độ (146 lỗi), thời gian dự kiến, luật ghép L1 – L8 cho 19 kịch bản |
| `docs/exercises/` | nội dung seed: 19 trang kịch bản, 10 trang bài luyện tập (#58, #46) |
