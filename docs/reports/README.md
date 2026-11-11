# Tài liệu baseline v7.0

Bản sao các tài liệu đã chốt với GVHD ngày 07/11/2026, để agent và người review đọc cùng phiên bản code
(tag `review-2`). Bản gốc (.docx, .xlsx) ở `AGVS_Material/Materials/Report_Main` và `Materials/Topic_Registration`.

| File | Nội dung |
| --- | --- |
| `AGVS_Registration_v7.0.pdf` | Phiếu đăng ký đề tài v7.0 kèm BM03 Record of Changes |
| `Report01_Project_Introduction_v7.0.pdf` | Report 1 |
| `Report02_Project_Management_Plan_v7.0.pdf` | Report 2, kèm Project Schedule |
| `Report03_SRS_v7.0.pdf` | Report 3 — SRS (49 use case, 51 chức năng) |
| `Report03_Project_Tracking_v7.0.pdf` | Project Tracking: WBS, issues, defects, Q&A hội đồng Review 2 (04/11/2026) |
| `Report04_SDD_v7.0.pdf` | Report 4 — SDD: kiến trúc, ERD, activity (§5, điểm quyết định ghi mã BR, có nhánh ngoại lệ), state machine (§6), khai báo công nghệ (§7) |
| `Report05_Test_v7.0.pdf` | Report 5 — Test Documentation, Test Report (266 case hệ thống, 212 chưa test; sheet Committed Cases: bước chi tiết của case cam kết Defense 1.1, đã có 20 case WF-04) và Unit Test (131 case, 40 viết trước chưa chạy) |
| `text/*.txt` | Văn bản trích từ các PDF trên (pdftotext -layout) để tìm kiếm |

Sơ đồ nguồn (drawio, png, Mermaid) ở `docs/diagrams/`: `usecase/`, `erd/` (Conceptual, Logical, Physical v7.0), `sdd/`
(Figure 47–58 của SDD; `sdd/mermaid/` là nguồn Mermaid tương ứng).

Report thay đổi → xuất lại PDF và text, thay các file ở đây cùng commit.
