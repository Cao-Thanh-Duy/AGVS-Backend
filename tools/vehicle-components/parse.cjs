// Cách dùng (từ thư mục AGVS-Backend, repo Unity đặt cạnh):
//   node tools/vehicle-components/parse.cjs ../AGVS-Simulation/AGVS-Simuation-Unity/Assets/_AGVS/Scripts/Editor parts.json
//   node tools/vehicle-components/gen.cjs parts.json src/AGVS.DAL/Postgres/ReferenceData.VehicleComponents.cs
//   dotnet format AGVS.slnx
// Đọc danh mục "Tìm hiểu xe" của Unity (Editor/*ExploreCatalog*.cs) → JSON bộ phận cho Backend.
const fs = require('fs');
const path = require('path');
const dir = process.argv[2];

function entriesOf(file) {
  const src = fs.readFileSync(path.join(dir, file), 'utf8');
  const start = src.indexOf('internal static readonly Entry[] Entries');
  if (start < 0) throw new Error(file + ': không có Entries');
  const body = src.slice(start);
  const idRe = /\bId\s*=\s*"((?:[^"\\]|\\.)*)"/g;
  const hits = [...body.matchAll(idRe)];
  return hits.map((m, i) => {
    const block = body.slice(m.index, hits[i + 1]?.index ?? body.length);
    const str = (field) => {
      // chuỗi đơn hoặc ghép "a" + "b"
      const re = new RegExp(`\\b${field}\\s*=\\s*((?:"(?:[^"\\\\]|\\\\.)*"\\s*\\+?\\s*)+)`);
      const mm = re.exec(block);
      if (!mm) return null;
      const parts = [...mm[1].matchAll(/"((?:[^"\\]|\\.)*)"/g)].map((p) => JSON.parse(`"${p[1]}"`));
      return parts.join('');
    };
    const zone = /\bZone\s*=\s*PartZone\.(\w+)/.exec(block)?.[1] ?? 'Exterior';
    return {
      id: JSON.parse(`"${m[1]}"`),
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

const out = {
  F16D: [
    ...entriesOf('F16DExploreCatalog.cs').map((e) => ({ ...e, key: e.id, zoneOut: e.zone === 'Cabin' ? 'CABIN' : 'EXTERIOR' })),
    ...entriesOf('TowbarExploreCatalog.cs').map((e) => ({ ...e, key: `towbar/${e.id}`, zoneOut: 'EXTERNAL_EQUIPMENT' })),
  ],
  F4D: [
    ...entriesOf('F4DExploreCatalog.cs').map((e) => ({ ...e, key: e.id, zoneOut: e.zone === 'Cabin' ? 'CABIN' : 'EXTERIOR' })),
    ...entriesOf('DollyExploreCatalog.cs').map((e) => ({ ...e, key: `dolly/${e.id}`, zoneOut: 'EXTERNAL_EQUIPMENT' })),
  ],
};
for (const [v, list] of Object.entries(out)) {
  const keys = new Set();
  for (const e of list) {
    if (keys.has(e.key)) throw new Error(`${v}: trùng ${e.key}`);
    keys.add(e.key);
    for (const f of ['title', 'summary', 'location']) if (!e[f]) console.error(`${v} ${e.key}: thiếu ${f}`);
  }
  const max = (f) => Math.max(...list.map((e) => (e[f] ?? '').length));
  console.error(v, list.length, 'title', max('title'), 'location', max('location'), 'code', max('code'), 'key', max('key'));
}
fs.writeFileSync(process.argv[3], JSON.stringify(out, null, 2));
