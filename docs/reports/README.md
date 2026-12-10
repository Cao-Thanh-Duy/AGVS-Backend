# Tài liệu dự án v7.0 (cập nhật tối 10/12/2026)

Bản PDF của các report đã cập nhật theo bản phát hành 10/12/2026 (simulation client 1.0.25, launcher 1.0.1,
API contract 48), để agent và người review đọc cùng phiên bản với code trên `main`. Bản gốc (.docx, .xlsx) ở
`AGVS_Material/Report/Report_Main`; phiếu đăng ký đề tài ở `AGVS_Material/Materials/Topic_Registration`.

| File | Nội dung |
| --- | --- |
| `AGVS_Registration_v7.0.pdf` | Phiếu đăng ký đề tài v7.0 kèm BM03 Record of Changes |
| `Report01_Project_Introduction_v7.0.pdf` | Report 1 |
| `Report02_Project_Management_Plan_v7.0.pdf` | Report 2, kèm Project Schedule |
| `Report03_SRS_v7.0.pdf` | Report 3 — SRS (49 use case, 51 chức năng) |
| `Report03_Project_Tracking_v7.0.pdf` | Project Tracking: WBS (trạng thái 10/12/2026), issues, defects, Q&A hội đồng Review 2 (04/11/2026) |
| `Report04_SDD_v7.0.pdf` | Report 4 — SDD: kiến trúc, ERD, activity (§5), state machine (§6), khai báo công nghệ (§7) |
| `Report05_Test_v7.0.pdf` | Report 5 — Test Documentation, Test Report (292 case hệ thống: 289 passed, 2 failed, 1 N/A) và Unit Test (135 case, tất cả passed) |
| `Report06_Software_User_Guides_v7.0.pdf` | Report 6 — gói phát hành, hướng dẫn cài đặt và hướng dẫn sử dụng |
| `text/*.txt` | Văn bản trích từ các PDF trên (pdftotext -layout) để tìm kiếm |

Report 7 (Final Project Report) gộp nội dung Report 1–6 nên không chép vào đây (file khoảng 45 MB).

Sơ đồ nguồn (drawio, png) ở `docs/diagrams/`: `usecase/`, `erd/` (Conceptual, Logical, Physical v7.0), `sdd/`
(Figure 47–58 của SDD: activity và state machine).

Report thay đổi → xuất lại PDF và text, thay các file ở đây cùng commit.
