// Sinh src/AGVS.DAL/Postgres/ReferenceData.ScenarioStates.cs từ bảng trạng thái đầu / cuối kịch bản của Unity (bản chốt).
// Cách dùng (GĐ2 bài tập liền mạch, 28/11):
//   1. Unity: AGVS ▸ Học quy trình ▸ Xuất trạng thái đầu - cuối kịch bản → lưu đè tools/scenario-states/scenario_states.json
//   2. node tools/scenario-states/gen.cjs
//   3. dotnet ef migrations add <Ten> (dữ liệu tham chiếu đổi thì có migration UpdateData)
// Mỗi kịch bản một mảng nhánh { branch, start, end }; biến thể "Có hư hỏng" của Unity trùng trạng thái với bản thường nên gộp theo nhánh.
const fs = require("fs");
const path = require("path");

const src = path.join(__dirname, "scenario_states.json");
const out = path.join(__dirname, "..", "..", "src", "AGVS.DAL", "Postgres", "ReferenceData.ScenarioStates.cs");
const data = JSON.parse(fs.readFileSync(src, "utf8").replace(/^﻿/, ""));

const state = s => ({
  position: s.position,
  positionNote: s.positionNote,
  player: s.player === "InCab" ? "IN_CAB" : "ON_FOOT",
  engineRunning: s.engineRunning,
  powered: s.powered,
  parkingBrake: s.parkingBrake,
  gear: s.gear,
  hitch: s.hitch.replace(/([a-z0-9])([A-Z])/g, "$1_$2").toUpperCase(),
  chocked: s.chocked,
  towbarWheelsUp: s.towbarWheelsUp,
  spot: s.spot && s.spot.reference !== "None"
    ? { reference: s.spot.reference.toUpperCase(), x: s.spot.x, z: s.spot.z, yaw: s.spot.yaw, positionTolerance: s.spot.positionTolerance, yawTolerance: s.spot.yawTolerance }
    : null,
});

const byCode = new Map();
for (const sc of data.scenarios) {
  const list = byCode.get(sc.code) ?? [];
  const branch = sc.branch ?? "";
  const entry = { branch, start: state(sc.start), end: state(sc.end) };
  const same = list.find(v => v.branch === branch);
  if (same) {
    if (JSON.stringify(same) !== JSON.stringify(entry)) throw new Error(`${sc.code} nhánh "${branch}": biến thể khác trạng thái`);
    continue;
  }
  list.push(entry);
  byCode.set(sc.code, list);
}

const lines = [...byCode.entries()].map(([code, variants]) =>
  `            ["${code}"] = """${JSON.stringify(variants)}""",`);

const cs = `namespace AGVS.DAL.Postgres;

// Trạng thái đầu / cuối theo nhánh của 31 kịch bản — sinh từ bảng ScenarioStates của Unity bằng tools/scenario-states/gen.cjs.
// Đừng sửa tay: sửa ở Unity, xuất lại JSON rồi chạy lại công cụ. JSON dạng hợp đồng ScenarioStateVariant (enum UPPER_SNAKE).
public static partial class ReferenceData
{
    /// <summary>Mã kịch bản → jsonb scenarios.state_variants.</summary>
    public static IReadOnlyDictionary<string, string> ScenarioStateVariants => StateTable.Map;

    // Lớp lồng: khởi tạo khi dùng lần đầu, không phụ thuộc thứ tự khởi tạo giữa các file partial (Scenarios dùng bảng này).
    private static class StateTable
    {
        public static readonly Dictionary<string, string> Map = new()
        {
${lines.join("\n")}
        };
    }
}
`;
fs.writeFileSync(out, cs, "utf8");
console.log(`Đã sinh ${byCode.size} kịch bản, ${[...byCode.values()].reduce((n, v) => n + v.length, 0)} nhánh → ${path.relative(process.cwd(), out)}`);
