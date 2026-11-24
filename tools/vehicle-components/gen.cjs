// Sinh AGVS-Backend/src/AGVS.DAL/Postgres/ReferenceData.VehicleComponents.cs từ parts.json (đọc danh mục Unity).
const fs = require('fs');
const j = JSON.parse(fs.readFileSync(process.argv[2], 'utf8'));
const q = (s) => (s == null || s === '' ? 'null' : JSON.stringify(s));
const lines = [];
for (const [vehicle, idName] of [['F16D', 'F16dId'], ['F4D', 'F4dId']]) {
  lines.push(`        // ${vehicle}: ${j[vehicle].length} bộ phận`);
  j[vehicle].forEach((e, i) => {
    lines.push(
      `        Part(${idName}, ${i + 1}, ${q(e.code)}, ${q(e.title)}, "${e.zoneOut}", ${q(e.key)},\n` +
        `            ${q(e.location ?? '')},\n` +
        `            ${q(e.summary ?? '')},\n` +
        `            ${q(e.usage)},\n` +
        `            ${q(e.inspection)},\n` +
        `            ${q(e.safety)}),`,
    );
  });
}
const out = `using AGVS.DAL.Entities;

namespace AGVS.DAL.Postgres;

// SINH TỰ ĐỘNG từ danh mục "Tìm hiểu xe" của Unity (bản chốt): AGVS-Simulation .../Scripts/Editor/F16DExploreCatalog.cs,
// TowbarExploreCatalog.cs (thiết bị đi kèm F16D), F4DExploreCatalog.cs, DollyExploreCatalog.cs (thiết bị đi kèm F4D).
// highlight_key = Id bộ phận trong Unity (thiết bị đi kèm thêm tiền tố "towbar/", "dolly/"). Đổi danh mục ở Unity thì sinh lại file,
// đừng sửa tay (sinh lại: tools/vehicle-components). Không gồm mục "tong_quan" (bảng thông tin chung của xe, không phải bộ phận).
public static partial class ReferenceData
{
    /// <summary>
    /// Bộ phận của F16D, F4D theo Unity, tạo mới mỗi lần gọi (thực thể chưa theo dõi). VehicleComponentSeedService chỉ thêm vào xe
    /// chưa có bộ phận nào, nên bộ phận Training Manager đã sửa / xoá trên Portal (W-04) không bị ghi đè.
    /// </summary>
    public static VehicleComponent[] UnityVehicleComponents() =>
    [
${lines.join('\n')}
    ];

    private static VehicleComponent Part(
        Guid vehicleId,
        int order,
        string? code,
        string name,
        string zone,
        string highlightKey,
        string location,
        string function,
        string? operation,
        string? inspection,
        string? safetyNote) => new()
    {
        Id = Guid.CreateVersion7(),
        VehicleId = vehicleId,
        Code = code,
        Name = name,
        Zone = zone,
        Location = location,
        Function = function,
        Operation = operation,
        Inspection = inspection,
        SafetyNote = safetyNote,
        HighlightKey = highlightKey,
        DisplayOrder = (short)order,
    };
}
`;
fs.writeFileSync(process.argv[3], out);
console.log('ok', j.F16D.length + j.F4D.length);
