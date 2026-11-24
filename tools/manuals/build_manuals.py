#!/usr/bin/env python3
"""Xuất ảnh các trang giáo trình được bài tập dùng tới + mục lục, đóng gói zip để nạp lên Backend.

Chạy trên máy có PDF giáo trình (PDF gốc không lên VPS, chỉ ảnh các trang được dùng):

    pip install pymupdf pillow openpyxl
    python tools/manuals/build_manuals.py \
        --pdf "VJC-VJAA-M-095 ....pdf" --pdf "VJC-VJAA-M-096 ....pdf" \
        --usage usage.json \
        [--excel "AGVS - Kịch bản và bài tập (thời gian dự kiến).xlsx"] \
        --out out/manuals

`usage.json` = kết quả `GET /api/v1/manuals/usage` (Training Manager): mọi mục giáo trình mà kịch bản, bước, bài tập,
quy tắc chấm, vùng tốc độ đang trích (Backend tách chuỗi tham chiếu, script này chỉ tra mục lục để ra số trang).
Kết quả: mỗi giáo trình một file `<mã>_<lần ban hành>_<sửa đổi>.zip` (manifest.json + pages/p<số trang>.webp) và
`report.txt` liệt kê mục không có trong PDF, câu trích không tìm thấy. Nạp zip bằng `POST /api/v1/syllabi/{id}/manual`.

Toạ độ trong manifest (khung tiêu đề, số trang in, câu trích) là tỉ lệ 0 – 1 của trang: Web vẽ khung đè lên ảnh,
đổi màu / kiểu khoanh không phải xuất lại ảnh.
"""
from __future__ import annotations

import argparse
import hashlib
import io
import json
import re
import sys
import unicodedata
import zipfile
from dataclasses import dataclass, field
from pathlib import Path

import pymupdf  # PyMuPDF (AGPL) — chỉ chạy trên máy dựng, không nằm trong sản phẩm
from PIL import Image

WIDTH_PX = 1600
WEBP_QUALITY = 80
HEADER_BOTTOM = 0.17  # phần trên của trang là khung đầu trang (tên công ty, mã giáo trình, "Trang: X-Y")
LABEL_BOTTOM = 0.22
CONTEXT_PAGES = 1  # thêm 1 trang trước và sau mỗi mục để đọc liền mạch

CODE_LINE = re.compile(r"^(\d+(?:\.\d+)+)\.?\s+(\S.*)$")
CHAPTER = re.compile(r"^CHƯƠNG\s+(\d+)\s*:?\s*(.*)$", re.I)
APPENDIX = re.compile(r"^(?:\d+(?:\.\d+)*\s+)?PHỤ LỤC\s+(\d+)\s*:?\s*(.*)$", re.I)
PAGE_LABEL = re.compile(r"Trang\s*:\s*(\d+\s*-\s*\d+)")
META_CODE = re.compile(r"VJC-VJAA-M-\d{3}")
META_ISSUE = re.compile(r"Ban hành\s*/\s*Sửa đổi\s*:\s*(\d+)\s*/\s*(\d+)")


def norm(text: str) -> str:
    """NFC, bỏ dấu kết hợp lạc ở đầu dòng (Word xuất PDF hay để \\u0309 trước số mục), gộp khoảng trắng."""
    text = unicodedata.normalize("NFC", text)
    text = text.lstrip("".join(chr(c) for c in range(0x300, 0x370)) + " \t ")
    return re.sub(r"\s+", " ", text).strip()


def fold(text: str) -> str:
    """So khớp không dấu, không phân biệt hoa thường (tìm câu trích)."""
    text = unicodedata.normalize("NFD", text.replace("đ", "d").replace("Đ", "D"))
    text = "".join(c for c in text if unicodedata.category(c) != "Mn")
    return re.sub(r"[^0-9a-z]+", " ", text.lower()).strip()


@dataclass
class Box:
    page: int
    x: float
    y: float
    w: float
    h: float

    def json(self) -> dict:
        return {"page": self.page, "x": round(self.x, 4), "y": round(self.y, 4), "w": round(self.w, 4), "h": round(self.h, 4)}


@dataclass
class Section:
    code: str
    title: str
    level: int
    start_page: int
    title_box: Box | None
    parent: str | None = None
    end_page: int = 0
    top_of_page: bool = False


@dataclass
class Manual:
    path: Path
    doc: pymupdf.Document
    code: str
    issue: str
    revision: str
    issue_date: str | None
    labels: dict[int, str] = field(default_factory=dict)
    label_boxes: dict[int, Box] = field(default_factory=dict)
    sections: list[Section] = field(default_factory=list)

    @property
    def page_count(self) -> int:
        return self.doc.page_count


def lines_of(page: pymupdf.Page):
    """(text, bbox, size, bold) từng dòng của trang. Word hay tách số mục và tiêu đề thành hai dòng cùng hàng
    ("3.1" | "KHỞI ĐỘNG ĐỘNG CƠ") nên các mảnh cùng hàng được ghép lại theo thứ tự trái → phải."""
    raw = []
    for block in page.get_text("dict")["blocks"]:
        for line in block.get("lines", []):
            spans = [s for s in line["spans"] if s["text"].strip()]
            if not spans:
                continue
            text = "".join(s["text"] for s in line["spans"])
            bold = any("Bold" in s["font"] or s["flags"] & 16 for s in spans)
            raw.append([pymupdf.Rect(line["bbox"]), text, max(s["size"] for s in spans), bold])
    raw.sort(key=lambda r: (round(r[0].y0), r[0].x0))
    merged: list[list] = []
    for rect, text, size, bold in raw:
        last = merged[-1] if merged else None
        if last and abs(last[0].y0 - rect.y0) < 2.5 and abs(last[0].y1 - rect.y1) < 2.5 and rect.x0 >= last[0].x1 - 1:
            last[0] = last[0] | rect
            last[1] += " " + text
            last[2] = max(last[2], size)
            last[3] = last[3] or bold
        else:
            merged.append([rect, text, size, bold])
    for rect, text, size, bold in merged:
        text = norm(text)
        half = len(text) // 2
        if len(text) % 2 == 1 and text[:half] == text[half + 1:]:
            text = text[:half]  # chữ in đè hai lớp (Word) bị ghép thành "A A"
        yield text, rect, size, bold


def rel_box(page: pymupdf.Page, index: int, rect: pymupdf.Rect) -> Box:
    w, h = page.rect.width, page.rect.height
    return Box(index, rect.x0 / w, rect.y0 / h, rect.width / w, rect.height / h)


def open_manual(path: Path) -> Manual:
    doc = pymupdf.open(path)
    # mỗi trang ghi lần ban hành / sửa đổi và ngày của riêng nó (trang sửa ở 02/01 ghi 02/01, trang cũ vẫn 02/00):
    # lần ban hành của cả cuốn = lần mới nhất, ngày = ngày mới nhất của các trang thuộc lần đó
    code, editions = None, {}
    for page in doc:
        text = page.get_text()
        code = code or (m.group(0) if (m := META_CODE.search(text)) else None)
        if m := META_ISSUE.search(text):
            key = (m.group(1).zfill(2), m.group(2).zfill(2))
            dates = editions.setdefault(key, set())
            head = text[m.end():m.end() + 80]
            if d := re.search(r"(\d{1,2})/(\d{1,2})/(\d{4})", head):
                dates.add(f"{d.group(3)}-{int(d.group(2)):02d}-{int(d.group(1)):02d}")
    if not code or not editions:
        sys.exit(f"{path.name}: không đọc được mã giáo trình / lần ban hành")
    issue, revision = max(editions)
    date = max(editions[(issue, revision)], default=None)
    manual = Manual(path, doc, code, issue, revision, date)
    for i, page in enumerate(doc, start=1):
        for text, rect, _, _ in lines_of(page):
            # tiêu đề chương dài 2 dòng đẩy dòng "Trang" xuống thấp hơn khung đầu trang thường
            if rect.y1 < page.rect.height * LABEL_BOTTOM and (m := PAGE_LABEL.search(text)):
                manual.labels[i] = re.sub(r"\s+", "", m.group(1))
                manual.label_boxes[i] = rel_box(page, i, rect)
                break
    build_sections(manual)
    return manual


def find_title(manual: Manual, page_no: int, predicate) -> Box | None:
    page = manual.doc[page_no - 1]
    best = None
    for text, rect, size, _ in lines_of(page):
        if rect.y0 < page.rect.height * HEADER_BOTTOM:
            continue
        if predicate(text) and (best is None or size > best[1]):
            best = (rect, size)
    return rel_box(page, page_no, best[0]) if best else None


def build_sections(manual: Manual) -> None:
    """Chương + mục cấp 2 lấy từ bookmark của PDF; mục sâu hơn (8.5.3, 2.3.2.9…) dò theo dòng tiêu đề trong thân trang.

    M-095 đánh số lại trong phần phụ lục (Phụ lục 3 có mục 3.5) nên mục ở đó mang mã `PL<n>:<mục>`; M-096 đánh số
    phụ lục theo chương 12 nên giữ mã thường.
    """
    toc = manual.doc.get_toc()
    first_body = min((p for _, _, p in toc), default=1)
    sections: dict[str, Section] = {}
    appendix_pages: list[tuple[int, str]] = []  # (trang bắt đầu, số phụ lục) — chỉ dùng khi phụ lục đánh số lại

    for level, raw_title, page_no in toc:
        title = norm(raw_title)
        if level == 1 and (m := CHAPTER.match(title)):
            code, label = m.group(1), norm(m.group(2))
            box = find_title(manual, page_no, lambda t, n=code: re.match(rf"^CHƯƠNG\s+{n}\b", t, re.I) is not None)
            sections[code] = Section(code, f"Chương {code}: {label}", 1, page_no, box)
        elif level == 2 and (m := APPENDIX.match(title)) and not re.match(r"^\d+\.\d+\s", title):
            code = f"PL{m.group(1)}"
            box = find_title(manual, page_no, lambda t, n=m.group(1): re.match(rf"^PHỤ LỤC\s+{n}\b", t, re.I) is not None)
            sections[code] = Section(code, f"Phụ lục {m.group(1)}: {norm(m.group(2))}", 2, page_no, box)
            appendix_pages.append((page_no, m.group(1)))
        elif level == 2 and (m := CODE_LINE.match(title)):
            code = m.group(1)
            box = find_title(manual, page_no, lambda t, c=code: t.startswith(c + " ") or t.startswith(c + "."))
            sections[code] = Section(code, f"{code} {norm(m.group(2))}", 2, page_no, box)

    appendix_pages.sort()
    for i, page in enumerate(manual.doc, start=1):
        if i < first_body:
            continue  # trang mục lục: dòng "8.5 ....... 8-20" không phải tiêu đề
        prefix = next((f"PL{n}:" for p, n in reversed(appendix_pages) if i >= p), "")
        if prefix and any(i >= p for p, _ in appendix_pages):
            # hết vùng phụ lục khi sang chương kế tiếp (Tài liệu tham khảo)
            after = [s for s in sections.values() if s.level == 1 and s.start_page > appendix_pages[0][0]]
            if any(i >= s.start_page for s in after):
                prefix = ""
        for text, rect, _, bold in lines_of(page):
            if rect.x0 > page.rect.width * 0.25 or rect.y0 < page.rect.height * HEADER_BOTTOM:
                continue
            m = CODE_LINE.match(text)
            if not m or "....." in text:
                continue
            number, title = m.group(1), m.group(2)
            depth = number.count(".") + 1
            if prefix:
                if not number.startswith(prefix[2:-1] + "."):
                    continue
                code = prefix + number
                parent = prefix + number.rsplit(".", 1)[0] if depth > 2 else prefix[:-1]
            else:
                if depth < 3:
                    continue
                code, parent = number, number.rsplit(".", 1)[0]
            # số đo kiểu "3.295 mm" hoặc mục đánh số lạc chương (lỗi của bản Word) thì bỏ
            if code in sections or parent not in sections or re.match(r"^(mm|kg|m)\b", title, re.I):
                continue
            if not bold and depth == 3 and not prefix:
                continue
            # mục trong phụ lục đánh số lại nằm dưới "Phụ lục n" (cấp 2) nên sâu thêm một cấp
            sections[code] = Section(code, f"{number} {title}", depth + (1 if prefix else 0), i, rel_box(page, i, rect), parent)

    ordered = sorted(sections.values(), key=lambda s: (s.start_page, s.title_box.y if s.title_box else 0))
    for s in ordered:
        if s.parent is None and s.level == 2:
            s.parent = s.code.split(".")[0] if not s.code.startswith("PL") else next(
                (c.code for c in ordered if c.level == 1 and c.start_page <= s.start_page and "PHỤ LỤC" in c.title.upper()), None)
        s.top_of_page = s.title_box is not None and s.title_box.y < HEADER_BOTTOM + 0.04
    # trang cuối = trước mục kế tiếp cùng cấp hoặc cao hơn (mục kế tiếp bắt đầu giữa trang thì trang đó vẫn thuộc mục này)
    for idx, s in enumerate(ordered):
        end = manual.page_count
        for nxt in ordered[idx + 1:]:
            if nxt.level <= s.level:
                end = nxt.start_page - 1 if nxt.top_of_page or nxt.level == 1 else nxt.start_page
                break
        s.end_page = max(s.start_page, end)
    manual.sections = ordered


def page_of_label(manual: Manual, label: str) -> int | None:
    return next((i for i, l in manual.labels.items() if l == label), None)


def resolve(manual: Manual, ref: dict, report: list[str]) -> set[int]:
    """Trang cần ảnh cho một tham chiếu: cả mục (hoặc khoảng mục) + trang in được ghi riêng (tr. 8-20)."""
    by_code = {s.code: s for s in manual.sections}
    pages: set[int] = set()
    code, end_code = ref["code"], ref.get("endCode")
    section = by_code.get(code)
    probe = code
    while section is None and ("." in probe or ":" in probe):
        probe = probe.rsplit(".", 1)[0] if "." in probe.split(":")[-1] else probe.split(":")[0]
        section = by_code.get(probe)
    if section is None:
        report.append(f"{manual.code} §{code}: không có trong mục lục PDF")
    else:
        last = section
        if end_code and (end := by_code.get(end_code)):
            last = end
        start, stop = section.start_page, max(last.end_page, section.end_page if not end_code else last.end_page)
        # mục rất dài (cả chương) thì chỉ lấy trang đầu, trừ khi tham chiếu ghi trang cụ thể
        if stop - start > 12 and not ref.get("pageLabels"):
            stop = start + 2
        pages.update(range(max(1, start - CONTEXT_PAGES), min(manual.page_count, stop + CONTEXT_PAGES) + 1))
    for label in ref.get("pageLabels") or []:
        if (p := page_of_label(manual, label)) is not None:
            pages.update({p, min(manual.page_count, p + 1)})
        else:
            report.append(f"{manual.code} tr. {label}: không có trang này")
    return pages


def scenario_codes(readme: Path) -> dict[str, str]:
    """Mã cũ T-xx / G-xx → mã kịch bản mới (bảng trong docs/exercises/README.md)."""
    mapping = {}
    for line in readme.read_text(encoding="utf-8").splitlines():
        if m := re.match(r"^\|\s*`(S\d{2}-F\d+D-[^`]+)`\s*\|\s*([TG]-\d{2})\s*\|", line):
            mapping[m.group(2)] = m.group(1)
    return mapping


def excel_quotes(path: Path, codes: dict[str, str]) -> list[tuple[str, str, str, str]]:
    """(mã kịch bản, mã giáo trình, mục, câu trích) từ cột "Từ khóa tìm nhanh" của sheet Tổng quan."""
    import openpyxl

    sheet = openpyxl.load_workbook(path, read_only=True, data_only=True)["Tổng quan"]
    rows = list(sheet.iter_rows(values_only=True))
    header = [str(c or "") for c in rows[0]]
    col = next(i for i, h in enumerate(header) if h.startswith("Từ khóa"))
    out, manual = [], None
    for row in rows[1:]:
        old = str(row[0] or "").strip()
        if old not in codes or not row[col]:
            continue
        manual = "VJC-VJAA-M-095" if old.startswith("T-") else "VJC-VJAA-M-096"
        for line in str(row[col]).splitlines():
            line = norm(line)
            if m := re.match(r"^(?:M-?09[56]\s+)?(\d+(?:\.\d+)*)\s+(.+)$", line):
                quote = m.group(2)
                if quote.upper() == quote:  # dòng chỉ là tiêu đề mục (đã khoanh riêng)
                    continue
                out.append((codes[old], manual, m.group(1), quote[:300]))
    return out


def find_quote(manual: Manual, pages: list[int], quote: str) -> list[Box]:
    """Tìm câu trích trên các trang của mục; trả khung các dòng khớp.

    Đoạn văn: bỏ dấu "/" (xuống dòng trong Excel), tìm trong 1 – 4 dòng liền nhau. Ô bảng ("3. Kiểm tra / tình trạng /
    hoạt động"): Word tách mỗi phần một dòng, cột số thứ tự đứng riêng → tìm từng phần, các phần phải gần nhau trên trang.
    """
    needle = fold(quote.replace("/", " "))
    if len(needle.split()) < 2:
        return []
    parts = [fold(x) for x in quote.split("/") if fold(x)]
    for p in pages:
        page = manual.doc[p - 1]
        lines = [(fold(t), r) for t, r, _, _ in lines_of(page) if r.y0 >= page.rect.height * HEADER_BOTTOM]
        for i in range(len(lines)):
            joined, rects = "", []
            for j, (t, r) in enumerate(lines[i:i + 4], start=i):
                joined = (joined + " " + t).strip()
                rects.append(r)
                if needle in joined:
                    # câu nằm trọn trong các dòng sau → dòng i không thuộc câu, để vòng sau bắt đầu đúng chỗ
                    if needle in " ".join(x for x, _ in lines[i + 1:j + 1]):
                        break
                    return [rel_box(page, p, r) for r in rects]
                if len(joined) > len(needle) + 120:
                    break
        if len(parts) > 1 and (boxes := find_cell(page, p, lines, parts)):
            return boxes
    return []


def find_cell(page, page_no: int, lines: list, parts: list[str]) -> list[Box]:
    """Các phần của ô bảng nằm trên những dòng riêng, cách nhau không quá 12 % chiều cao trang."""
    def hits(part: str) -> list:
        found = [r for t, r in lines if t == part or t.startswith(part + " ") or t.endswith(" " + part)]
        if not found and (bare := re.sub(r"^\d+\.\s*", "", part)) != part:
            found = [r for t, r in lines if t == bare or t.startswith(bare + " ")]
        return found
    candidates = [hits(x) for x in parts]
    if not all(candidates):
        return []
    limit = page.rect.height * 0.12
    for first in candidates[0]:
        chosen = [first]
        for options in candidates[1:]:
            near = [r for r in options if r.y0 >= chosen[-1].y0 - 2 and r.y0 - chosen[-1].y1 < limit]
            if not near:
                break
            chosen.append(min(near, key=lambda r: r.y0))
        if len(chosen) == len(parts):
            return [rel_box(page, page_no, r) for r in chosen]
    return []


def section_title(s: Section) -> str:
    """Tiêu đề không lặp lại số mục ("8.5.3 Thực hiện đẩy lùi" → "Thực hiện đẩy lùi"); chương giữ nguyên "Chương 8: …"."""
    local = s.code.split(":")[-1]
    title = re.sub(rf"^{re.escape(local)}\.?\s+", "", s.title).strip().rstrip(":").strip()
    return title or s.title


def render(manual: Manual, page_no: int) -> tuple[bytes, int, int]:
    page = manual.doc[page_no - 1]
    zoom = WIDTH_PX / page.rect.width
    pix = page.get_pixmap(matrix=pymupdf.Matrix(zoom, zoom), alpha=False)
    image = Image.frombytes("RGB", (pix.width, pix.height), pix.samples)
    buf = io.BytesIO()
    image.save(buf, "WEBP", quality=WEBP_QUALITY, method=6)
    return buf.getvalue(), pix.width, pix.height


def main() -> None:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--pdf", action="append", required=True, type=Path)
    ap.add_argument("--usage", required=True, type=Path, help="JSON từ GET /api/v1/manuals/usage")
    ap.add_argument("--excel", type=Path, help="file Excel kịch bản (cột Từ khóa tìm nhanh) để tô câu trích")
    ap.add_argument("--readme", type=Path, default=Path(__file__).resolve().parents[2] / "docs/exercises/README.md")
    ap.add_argument("--out", type=Path, default=Path("out/manuals"))
    args = ap.parse_args()

    usage = json.loads(args.usage.read_text(encoding="utf-8"))
    wanted = {u["syllabusCode"]: u["references"] for u in usage["syllabi"]}
    quotes = excel_quotes(args.excel, scenario_codes(args.readme)) if args.excel else []
    args.out.mkdir(parents=True, exist_ok=True)
    report: list[str] = []

    for pdf in args.pdf:
        manual = open_manual(pdf)
        refs = wanted.get(manual.code, [])
        pages: set[int] = set()
        for ref in refs:
            pages |= resolve(manual, ref, report)
        by_code = {s.code: s for s in manual.sections}

        quote_items = []
        for scenario, code, section_code, quote in quotes:
            if code != manual.code:
                continue
            section = by_code.get(section_code)
            span = list(range(section.start_page, section.end_page + 1)) if section else []
            boxes = find_quote(manual, span, quote) if section else []
            if not boxes:
                report.append(f"{manual.code} §{section_code} [{scenario}]: không tìm thấy câu \"{quote[:60]}\"")
            else:
                pages.update(b.page for b in boxes)
            quote_items.append({"refKey": f"scenario:{scenario}", "sectionCode": section_code, "quote": quote,
                                "boxes": [b.json() for b in boxes]})

        sha = hashlib.sha256(pdf.read_bytes()).hexdigest()
        name = f"{manual.code}_{manual.issue}_{manual.revision}.zip"
        manifest_pages = []
        with zipfile.ZipFile(args.out / name, "w", zipfile.ZIP_STORED) as zf:
            for p in sorted(pages):
                data, w, h = render(manual, p)
                file = f"pages/p{p:03d}.webp"
                zf.writestr(file, data)
                manifest_pages.append({"index": p, "label": manual.labels.get(p), "file": file, "width": w, "height": h,
                                       "sha256": hashlib.sha256(data).hexdigest(),
                                       "labelBox": manual.label_boxes[p].json() if p in manual.label_boxes else None})
            manifest = {
                "format": 1,
                "syllabusCode": manual.code,
                "issue": manual.issue,
                "revision": manual.revision,
                "issueDate": manual.issue_date,
                "pageCount": manual.page_count,
                "sourceSha256": sha,
                "pages": manifest_pages,
                "sections": [{"code": s.code, "parentCode": s.parent, "title": section_title(s), "level": s.level,
                              "startPage": s.start_page, "startPageLabel": manual.labels.get(s.start_page),
                              "endPage": s.end_page,
                              "titleBox": s.title_box.json() if s.title_box else None} for s in manual.sections],
                "quotes": quote_items,
            }
            zf.writestr("manifest.json", json.dumps(manifest, ensure_ascii=False, indent=1))
        size = (args.out / name).stat().st_size
        print(f"{name}: {len(manifest_pages)} / {manual.page_count} trang, {len(manual.sections)} mục, "
              f"{len(quote_items)} câu trích, {size / 1e6:.1f} MB")

    (args.out / "report.txt").write_text("\n".join(report) + "\n", encoding="utf-8")
    print(f"report.txt: {len(report)} dòng cần xem")


if __name__ == "__main__":
    main()
