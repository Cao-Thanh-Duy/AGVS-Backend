// Cách dùng (từ thư mục AGVS-Backend, repo Unity đặt cạnh):
//   node tools/vehicle-components/parse.cjs ../AGVS-Simulation/AGVS-Simulation-Unity/Assets/_AGVS/Scripts/Editor parts.json
//   node tools/vehicle-components/gen.cjs parts.json src/AGVS.DAL/Postgres/ReferenceData.VehicleComponents.cs
//   dotnet format AGVS.slnx
// Đọc danh mục "Tìm hiểu xe" của Unity (Editor/*ExploreCatalog*.cs) → JSON bộ phận + thông số cho Backend.
const fs = require('fs');
const path = require('path');
const dir = process.argv[2];

const STR = '"((?:[^"\\\\]|\\\\.)*)"';
const unquote = (x) => JSON.parse(`"${x}"`);

// Chuỗi đơn hoặc ghép "a" + "b".
function strOf(block, field) {
  const re = new RegExp(`\\b${field}\\s*=\\s*((?:${STR}\\s*\\+?\\s*)+)`);
  const mm = re.exec(block);
  if (!mm) return null;
  return [...mm[1].matchAll(new RegExp(STR, 'g'))].map((p) => unquote(p[1])).join('');
}

// Specs = new[,] { { "nhãn", "giá trị", "đơn vị" }, … } → [{ label, value, manualSection }]
function specsOf(block, source) {
  const m = /\bSpecs\s*=\s*new\[,\]\s*\{([\s\S]*?)\}\s*,\s*\n/.exec(block);
  if (!m) return [];
  const row = new RegExp(`\\{\\s*${STR}\\s*,\\s*${STR}\\s*,\\s*${STR}\\s*\\}`, 'g');
  return [...m[1].matchAll(row)].map((r) => {
    const [label, value, unit] = r.slice(1).map(unquote);
    return { label, value: unit ? `${value} ${unit}` : value, manualSection: source };
  });
}

// manual_section tối đa 32 ký tự (SpecificationItemValidator): lấy vế đầu của nguồn giáo trình, bỏ tiền tố VJC-VJAA-.
function shortSource(src) {
  if (!src) return null;
  let s = src.replace(/VJC-VJAA-/g, "").replace(/mục /g, "§").split(";")[0].trim();
  while (s.length > 32 && s.includes(",")) s = s.slice(0, s.lastIndexOf(",")).trim();
  if (s.length > 32 && s.includes(" (")) s = s.slice(0, s.indexOf(" (")).trim();
  while (s.length > 32 && s.includes(" ")) s = s.slice(0, s.lastIndexOf(" ")).trim();
  return s;
}

// Mục "tong_quan" (Overview): thông số chung + 5 mục chữ của bảng Tổng quan (Duy 09/12: sửa được trên Portal, Unity đổi theo).
function overviewOf(file) {
  const src = fs.readFileSync(path.join(dir, file), 'utf8');
  const start = src.indexOf('internal static readonly Entry Overview');
  if (start < 0) throw new Error(file + ': không có Overview');
  const block = src.slice(start, src.indexOf('};', start));
  return {
    specs: specsOf(block, shortSource(strOf(block, 'Source'))),
    overview: {
      summary: strOf(block, 'Summary'),
      location: strOf(block, 'Location'),
      usage: strOf(block, 'Usage'),
      inspection: strOf(block, 'Inspection'),
      safetyNote: strOf(block, 'Safety'),
    },
  };
}

function entriesOf(file) {
  const src = fs.readFileSync(path.join(dir, file), 'utf8');
  const start = src.indexOf('internal static readonly Entry[] Entries');
  if (start < 0) throw new Error(file + ': không có Entries');
  const body = src.slice(start);
  const hits = [...body.matchAll(new RegExp(`\\bId\\s*=\\s*${STR}`, 'g'))];
  return hits.map((m, i) => {
    const block = body.slice(m.index, hits[i + 1]?.index ?? body.length);
    const str = (field) => strOf(block, field);
    const zone = /\bZone\s*=\s*PartZone\.(\w+)/.exec(block)?.[1] ?? 'Exterior';
    return {
      id: unquote(m[1]),
      code: str('Code'),
      title: str('Title'),
      category: str('Category'),
      zone,
      summary: str('Summary'),
      location: str('Location'),
      usage: str('Usage'),
      inspection: str('Inspection'),
      safety: str('Safety'),
    };
  });
}

// Mỗi xe / thiết bị một nhóm (khoá = Code của bảng vehicles). Thiết bị kéo đẩy là mục riêng từ BE-EQUIP (trước gộp vào bộ phận
// F16D / F4D với tiền tố towbar/, dolly/): highlight_key = Id bộ phận trong danh mục Unity của chính thiết bị đó.
const groups = {
  F16D: ['F16DExploreCatalog.cs', true],
  F4D: ['F4DExploreCatalog.cs', true],
  TOWBAR_AERO: ['TowbarAeroExploreCatalog.cs', false],
  TOWBAR_HYDRO: ['TowbarExploreCatalog.cs', false],
  DOLLY_5FT: ['DollyExploreCatalog.cs', false],
};
const out = {};
for (const [code, [file, hasCabin]] of Object.entries(groups)) {
  const ov = overviewOf(file);
  out[code] = {
    specs: ov.specs,
    overview: ov.overview,
    parts: entriesOf(file).map((e) => ({ ...e, key: e.id, zoneOut: hasCabin && e.zone === 'Cabin' ? 'CABIN' : 'EXTERIOR' })),
  };
}
for (const [v, { parts: list, specs }] of Object.entries(out)) {
  if (specs.length === 0) console.error(`${v}: không có thông số`);
  const keys = new Set();
  for (const e of list) {
    if (keys.has(e.key)) throw new Error(`${v}: trùng ${e.key}`);
    keys.add(e.key);
    for (const f of ['title', 'summary', 'location']) if (!e[f]) console.error(`${v} ${e.key}: thiếu ${f}`);
  }
  const max = (f) => Math.max(...list.map((e) => (e[f] ?? '').length));
  console.error(v, list.length, 'specs', specs.length, 'title', max('title'), 'location', max('location'), 'code', max('code'), 'key', max('key'));
}
fs.writeFileSync(process.argv[3], JSON.stringify(out, null, 2));
