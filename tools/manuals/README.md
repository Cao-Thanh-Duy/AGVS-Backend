# tools/manuals — ảnh trang giáo trình cho tab "Tham chiếu giáo trình"

PDF giáo trình (VJC-VJAA-M-095, M-096) là tài liệu nội bộ: không đưa lên VPS, không commit. Script chạy trên máy có
PDF, chỉ xuất ảnh **các trang được kịch bản / bài tập trích** (± 1 trang), kèm mục lục cả cuốn và khung tiêu đề để Web
khoanh. Backend phục vụ ảnh sau đăng nhập Portal.

## Khi nào chạy lại

- Có PDF ban hành / sửa đổi mới.
- Tham chiếu trong dữ liệu đổi sang mục chưa có ảnh (Web hiện "Trang này chưa có ảnh").
- Sửa cột "Từ khóa tìm nhanh" trong file Excel kịch bản (câu trích được tô).

## Các bước

```bash
pip install pymupdf pillow openpyxl

# 1. Mục đang được trích (tài khoản Training Manager)
curl -s https://<api>/api/v1/manuals/usage -H "Authorization: Bearer <token>" > usage.json

# 2. Xuất gói (mỗi giáo trình một zip + report.txt)
python tools/manuals/build_manuals.py \
  --pdf "M-095.pdf" --pdf "M-096.pdf" --usage usage.json \
  --excel "AGVS - Kịch bản và bài tập (thời gian dự kiến).xlsx" --out tools/manuals/out

# 3. Nạp lên Backend (id giáo trình lấy ở GET /syllabi); cùng lần ban hành thì thay bản cũ
curl -X POST https://<api>/api/v1/syllabi/<id>/manual -H "Authorization: Bearer <token>" \
  -F "file=@tools/manuals/out/VJC-VJAA-M-096_03_00.zip"
```

Gói zip dưới 100 MB nên đi qua tên miền được (giới hạn proxy Hisoft). Đọc `report.txt`: mục không có trong mục lục
PDF (Web dùng mục cha), trang in không tồn tại, câu trích không tìm thấy (Web hiện câu nhưng không tô).

## Nội dung gói

`manifest.json` (format 1): `syllabusCode`, `issue`, `revision`, `issueDate` (lấy lần ban hành mới nhất ghi ở đầu các
trang), `pageCount`, `sourceSha256` (PDF), `pages[]` (`index` = số thứ tự trang trong PDF, `label` = số in "8-22",
`file`, `width`, `height`, `sha256`, `labelBox`), `sections[]` (`code` "8.5.3", chương "8", phụ lục M-095 "PL3:3.5";
`title`, `level`, `startPage`, `startPageLabel`, `endPage`, `titleBox`), `quotes[]` (`refKey` "scenario:<mã kịch bản>",
`sectionCode`, `quote`, `boxes`). Khung là tỉ lệ 0 – 1 của trang. Ảnh `pages/pNNN.webp` rộng 1600 px, WebP 80.

Mục lục: chương và mục cấp 2 lấy từ bookmark của PDF, mục sâu hơn dò trong thân trang (số mục ở lề trái, cấp 3 in
đậm). Word hay tách số mục và tiêu đề thành hai đoạn cùng hàng, script ghép lại.
