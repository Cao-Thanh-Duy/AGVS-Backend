// Sinh AGVS-Backend/src/AGVS.DAL/Postgres/ReferenceData.VehicleComponents.cs từ parts.json (đọc danh mục Unity).
const fs = require('fs');
const j = JSON.parse(fs.readFileSync(process.argv[2], 'utf8'));
const q = (s) => (s == null || s === '' ? 'null' : JSON.stringify(s));
// Code của bảng vehicles → tên Id trong ReferenceData.cs
const ids = { F16D: 'F16dId', F4D: 'F4dId', TOWBAR_AERO: 'TowbarAeroId', TOWBAR_HYDRO: 'TowbarHydroId', DOLLY_5FT: 'DollyId' };
const lines = [];
const specs = [];
const overviews = [];
let total = 0;
for (const [vehicle, idName] of Object.entries(ids)) {
  const group = j[vehicle];
  if (!group) throw new Error(`parts.json thiếu ${vehicle}`);
  lines.push(`        // ${vehicle}: ${group.parts.length} bộ phận`);
  group.parts.forEach((e, i) => {
    lines.push(
      `        Part(${idName}, ${i + 1}, ${q(e.code)}, ${q(e.title)}, "${e.zoneOut}", ${q(e.key)},\n` +
        `            ${q(e.location ?? '')},\n` +
        `            ${q(e.summary ?? '')},\n` +
        `            ${q(e.usage)},\n` +
        `            ${q(e.inspection)},\n` +
        `            ${q(e.safety)}),`,
    );
  });
  total += group.parts.length;
  specs.push(`        [${idName}] = ${q(JSON.stringify(group.specs))},`);
  if (!group.overview) throw new Error(`parts.json thiếu overview của ${vehicle}`);
  overviews.push(`        [${idName}] = ${q(JSON.stringify(group.overview))},`);
}
const out = `using AGVS.DAL.Entities;

namespace AGVS.DAL.Postgres;

// SINH TỰ ĐỘNG từ danh mục "Tìm hiểu xe" của Unity (bản chốt): AGVS-Simulation .../Scripts/Editor/F16DExploreCatalog.cs,
// F4DExploreCatalog.cs, TowbarAeroExploreCatalog.cs, TowbarExploreCatalog.cs, DollyExploreCatalog.cs. highlight_key = Id bộ phận trong
// Unity. Đổi danh mục ở Unity thì sinh lại file, đừng sửa tay (sinh lại: tools/vehicle-components). Mục "tong_quan" (bảng thông tin
// chung) không là bộ phận: lấy bảng thông số và 5 mục chữ của nó.
public static partial class ReferenceData
{
    /// <summary>
    /// Bộ phận của xe / thiết bị theo Unity, tạo mới mỗi lần gọi (thực thể chưa theo dõi). VehicleComponentSeedService chỉ thêm vào xe
    /// chưa có bộ phận nào, nên bộ phận Training Manager đã sửa / xoá trên Portal (W-04) không bị ghi đè.
    /// </summary>
    public static VehicleComponent[] UnityVehicleComponents() =>
    [
${lines.join('\n')}
    ];

    /// <summary>
    /// Thông số kỹ thuật (jsonb vehicles.specifications: [{ label, value, manualSection }]) theo mục tổng quan của danh mục Unity.
    /// VehicleComponentSeedService chỉ điền vào xe còn trống thông số.
    /// </summary>
    public static readonly IReadOnlyDictionary<Guid, string> UnityVehicleSpecifications = new Dictionary<Guid, string>
    {
${specs.join('\n')}
    };

    /// <summary>
    /// 5 mục chữ bảng Tổng quan (jsonb vehicles.overview: { summary, location, usage, inspection, safetyNote }) theo mục tổng quan của
    /// danh mục Unity (Duy 09/12). VehicleComponentSeedService chỉ điền vào xe còn trống; Training Manager sửa trên Portal thì giữ.
    /// </summary>
    public static readonly IReadOnlyDictionary<Guid, string> UnityVehicleOverviews = new Dictionary<Guid, string>
    {
${overviews.join('\n')}
    };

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
console.log('ok', total);
