# Rà soát trang `S01-F4D-KiemTraXe` (issue #59)

Ngày rà soát: 09/11/2026. Nhánh: `feature/SC-59-s01-f4d-kiem-tra-xe` (repo Cao-Thanh-Duy/AGVS-Backend), 2 commit `1fd5979`, `4b7b82e` của Hoang141104.
Đối chiếu: checklist issue #59, M-095 §2.4, §4.1, §4.3, §4.4, §5.1, §5.2.1, ch.7; SRS v7.0 §3.12.2, Table 26, Table 27; `kich-ban/19-kich-ban-AGVS.md` (T-01); các trang đã merge (S08-F4D của An).

## 1. Quy định nộp

| Mục | Kết quả |
| --- | --- |
| PR vào `develop` | **Chưa có PR.** Nhánh đã push nhưng chưa mở PR nào. |
| `Closes #59` | **Chưa có** (commit chỉ ghi `(#59)`, cần ghi trong mô tả PR). |
| Chỉ sửa trang của mình | Trong file drawio: **đạt** (so từng trang, chỉ `S01-F4D-KiemTraXe` đổi, 19 trang giữ thứ tự và tên). Nhưng nhánh còn sửa 4 file khác: `Agent-Rules/04_PROJECT_SCOPE.md` (mới, 96 dòng), `Agent-Rules/00_READ_FIRST.md`, `CLAUDE.md`, `Agent-Rules/03_PROGRESS.md`. Cập nhật `03_PROGRESS.md` là quy định bắt buộc nên giữ. File phạm vi + `CLAUDE.md` + `00_READ_FIRST.md` không thuộc #59, nên tách ra PR riêng để Duy duyệt. |
| Cập nhật theo `develop` | **Chậm 10 commit.** README yêu cầu `git pull --rebase origin develop` trước khi mở PR. Thử merge thì **xung đột** ở `AGVS_Scenarios_19.drawio` (file 1 dòng, An đã sửa S05/S08/S09-F4D, S05/S06-F16D) và `03_PROGRESS.md`. Không gộp bằng tay theo dòng được: phải lấy file của `develop` rồi thay đúng trang S01-F4D. |
| Tác giả commit | Đạt (email noreply của Hoangtm1411, không có dòng Co-Authored-By). |
| Hiển thị | Ước lượng kích thước chữ trong từng ô: không tràn. |

## 2. Checklist nội dung

| Mục checklist | Kết quả |
| --- | --- |
| Vị trí bắt đầu, trạng thái xe, thực thể, môi trường | Đủ. Khớp 19-kich-ban T-01 và SRS (walkaround camera mở ở mục đầu). |
| Các bước + tô sáng + trích | Đủ 9 bước, mỗi bước có tô sáng và trích. Có vài chỗ cần sửa (mục 3). |
| Đèn báo / đồng hồ | Có, nhưng có chỗ sai so với §2.4 (mục 3.2). |
| Điều kiện hoàn thành, thời gian | Đủ. 6 phút khớp sheet nhóm. |
| Bảng lỗi | Có 5 lỗi với mức và điểm (Nhẹ 5 / Nặng 10 / Nghiêm trọng 25, giống các trang khác). Thiếu vài lỗi và có 1 lỗi mâu thuẫn (mục 3.3). |

## 3. Thiếu sót nội dung

### 3.1 Bước và hư hỏng gài sẵn
1. **EX01-F4D cần gài đúng hư hỏng "gương"** (SRS Table 27: "Repairable defect (mirror) found and corrected"), nhưng trang chỉ cho 3 lựa chọn: ngẫu nhiên / chỉ loại khắc phục được / không gài. Cần thêm lựa chọn **chọn một hư hỏng cụ thể**.
2. **Chưa nói hư hỏng nào khắc phục được, nào không**, cho từng mục trong danh sách. Ví dụ "thiếu chèn bánh **hoặc bình chữa cháy**" đang gộp một mục, trong khi chỉ thiếu chèn bánh được ghi là khắc phục được. Nhiên liệu thấp, đèn xoay không sáng, gương vỡ, lốp hỏng, rò rỉ thì chưa ghi rõ là "không khắc phục được, treo thẻ". Nên thêm một bảng nhỏ: hư hỏng · nhìn thấy ở bước nào · khắc phục được không · thao tác khắc phục.
3. **Chưa có thao tác khắc phục.** Bước 9 ghi "khắc phục rồi mới kết luận" nhưng không nói làm gì: chỉnh gương (bước 5), đặt chèn bánh, châm nước làm mát đến giữa vạch (M-095 §4.4: "Không được châm thêm nước làm mát quá vạch Max").
4. **SRS §3.12.2 ghi F4D làm đủ 8 mục của §4.3** (có "engine and warning lights" và "brakes"), còn trang chỉ làm phần làm được khi tắt máy. 19-kich-ban có ghi chú "mục động cơ chuyển sang T-02, hiệu lực phanh chuyển sang T-03", trang thì không có. Nên thêm ghi chú này để người làm Unity và người viết test không hiểu nhầm.
5. **Kiểm tra phanh khi máy tắt làm được mà chưa có.** M-095 §4.4 cho phép kiểm tra ngoài khu vực thử khi số N, phanh tay cài: độ rơ bàn đạp phanh (hành trình tự do 1–2 cm), độ căng cáp phanh tay. Đưa vào bước 8 thì khớp hơn với "brakes and controls" của SRS.
6. **§4.4 "tình trạng ngoài của cabin"** có gương vỡ, kính biến dạng, gạt mưa hỏng. Bước 5 chỉ có gương. Nên thêm kính và gạt mưa vào phần quan sát.
7. Trích nguồn: bước 3 (bình chữa cháy) nên trích thêm §4.1 dòng đầu ("…thiết bị PCCN"); bước 2 (chèn bánh) trích thêm §5.1 u) ("vật chèn bánh phải được kiểm tra thường xuyên"). "§4.3 mục 1…8" là số thứ tự tự đếm vì §4.3 chỉ là danh sách gạch đầu dòng, nên ghi một câu giải thích như 19-kich-ban.

### 3.2 Đèn báo / đồng hồ
1. **"đèn số 1 đến 22" sai.** Theo M-095 §2.4, số 1 và 14 là đồng hồ, 15 là màn hình, 16–22 là **công tắc** (đèn nhận biết, đèn pha, khẩn nguy, gạt mưa, phun nước, quạt). Đèn cảnh báo thật sự là 2, 3, 4, 10, 11, 12, 13 (cùng đèn kích thước 5, cốt 6, xi-nhan 7, báo số 8, pha 9).
2. **"sáng khi bật khoá điện để kiểm tra bóng" không có trong giáo trình** (M-095 không nói F4D kiểm tra bóng khi bật khoá). Nếu giữ thì ghi là giả định của nhóm.
3. Nên liệt kê từng đèn cần giải thích với ý nghĩa ngắn: 2 nhiệt độ nước cao, 3 áp suất nhớt thấp, 4 ắc quy không sạc, 10 hỏng phanh / phanh tay đang gài, 11 gần hết nhiên liệu (khớp hư hỏng "nhiên liệu thấp"), 12 nước trong lọc tách nước, 13 lọc gió nghẹt, 1 nhiệt độ dầu hộp số, 14 mức nhiên liệu.
4. Chỉ báo số: F4D có D, L, R (§2.2), trang ghi "L / D / N / R" là được.

### 3.3 Bảng lỗi
1. **Lỗi 4 "Khởi động máy trong lúc kiểm tra" mâu thuẫn với ghi chú cuối trang và SRS §3.12.2**: khởi động khi chưa kiểm tra xong thì máy không nổ, chỉ hiện MSG-12. Nên đổi thành "Xoay khoá sang START khi chưa kiểm tra xong" (vẫn Nhẹ) hoặc bỏ.
2. **Thiếu lỗi "nhả phanh tay hoặc chuyển số khỏi N trong lúc kiểm tra"**: M-095 ch.7 lưu ý b) ("Không thực hiện công tác kiểm tra… khi: chưa chuyển số về mo, chưa cài phanh tay, không chèn bánh xe"). Đề xuất Nặng.
3. **Thiếu lỗi "châm nước làm mát quá vạch Max"** (§4.4), nếu giữ hư hỏng nước làm mát khắc phục tại chỗ. Đề xuất Nhẹ.
4. **Chưa rõ trường hợp hư hỏng khắc phục được mà không khắc phục, vẫn kết luận "đủ điều kiện"** (ví dụ gương lệch không chỉnh). Lỗi 5 chỉ nói hư hỏng không khắc phục được. Cần ghi rõ trường hợp này tính lỗi nào.
5. **Chưa rõ có cộng dồn lỗi 3 và lỗi 5 không**: không phát hiện hư hỏng thì gần như chắc chắn kết luận "đủ điều kiện", bị trừ 10 + 25. Nên ghi một câu.
6. Gợi ý cho seed (#13): ghi mã sự kiện SRS bên cạnh lỗi: lỗi 1 = STEP_MISSING, lỗi 2 = STEP_ORDER, lỗi 3 = thiếu DEFECT_REPORTED.

### 3.4 Ghép với kịch bản sau
- Trang kết thúc khi học viên đang ngồi trong cabin (bước 8 tắt khoá điện), còn 19-kich-ban T-02 bắt đầu "học viên đứng cạnh xe" rồi bước 1 "Lên xe". Trang S02-F4D (#60, cũng của Hoàng) chưa điền, nên khi điền S02 chọn một trong hai cho khớp (luật L7).

## 4. Phần đạt
- Khung trang giữ đủ mục, cùng cách trình bày với trang S08-F4D đã merge.
- Thời gian 6 phút, điểm trừ 5/10/25, chế độ học, luật L6 (hư hỏng không khắc phục được thì là stage cuối) đều khớp.
- Lỗi 1, 2, 3, 5 trích đúng câu giáo trình (ch.7, §5.2.1 mục 4), ghi rõ "đề xuất của nhóm" ở chỗ giáo trình không quy định.
- Không có từ cấm trong trang.

## 5. Việc cần làm để nộp
1. Sửa các mục ở phần 3 (ít nhất 3.1.1, 3.1.2, 3.2.1, 3.3.1, 3.3.2).
2. Tách `04_PROJECT_SCOPE.md`, `CLAUDE.md`, `00_READ_FIRST.md` ra nhánh/PR riêng; giữ `03_PROGRESS.md`.
3. Rebase lên `develop`: lấy `AGVS_Scenarios_19.drawio` của `develop`, thay đúng trang S01-F4D bằng bản mới; gộp tay `03_PROGRESS.md`.
4. Mở PR vào `develop`, mô tả có `Closes #59`.
