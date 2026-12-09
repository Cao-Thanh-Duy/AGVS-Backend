namespace AGVS.DAL.Entities;

/// <summary>
/// Phương tiện mô phỏng (vehicles): BLISS-FOX F16D, F4D. Mã, loại, model 3D do đội phát triển đặt (seed);
/// Training Manager sửa tên, hãng, thông số, hướng dẫn và retire/reactivate (SRS 3.4.1).
/// </summary>
public class Vehicle : Entity
{
    /// <summary>Mã ngắn: F16D, F4D.</summary>
    public required string Code { get; set; }
    public required string Name { get; set; }
    public VehicleKind Category { get; set; }
    public string? Manufacturer { get; set; }
    /// <summary>jsonb: danh sách { key, value (kèm đơn vị), manualSection }.</summary>
    public string Specifications { get; set; } = "[]";
    public string? Guidelines { get; set; }
    /// <summary>
    /// jsonb 5 mục chữ bảng Tổng quan ở màn Tìm hiểu xe của Unity: { summary, location, usage, inspection, safetyNote } (Duy 09/12, lệch ERD
    /// có chủ ý). null = Unity dùng chữ có sẵn trong bản build.
    /// </summary>
    public string? Overview { get; set; }
    /// <summary>Khoá asset model trong bản build Unity.</summary>
    public required string ModelAssetKey { get; set; }
    public CatalogStatus Status { get; set; } = CatalogStatus.Active;
    public uint RowVersion { get; set; }

    public ICollection<Scenario> Scenarios { get; set; } = [];
    public ICollection<VehicleComponent> Components { get; set; } = [];
}

/// <summary>Bộ phận / điều khiển của xe, được tô sáng khi khám phá 360° và khi học (SRS 3.4.2).</summary>
public class VehicleComponent : Entity
{
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public string? Code { get; set; }
    public required string Name { get; set; }
    /// <summary>EXTERIOR, CAB, ENGINE_BAY, EQUIPMENT…</summary>
    public required string Zone { get; set; }
    public required string Location { get; set; }
    public required string Function { get; set; }
    public string? Operation { get; set; }
    public string? Inspection { get; set; }
    public string? SafetyNote { get; set; }
    /// <summary>Tên mesh trong model; duy nhất trong một xe.</summary>
    public required string HighlightKey { get; set; }
    public short DisplayOrder { get; set; }
    /// <summary>Ngừng dùng thì ẩn khỏi gói nội dung client, vẫn giữ để dùng lại (lệch ERD v7.0 có chủ ý).</summary>
    public CatalogStatus Status { get; set; } = CatalogStatus.Active;
}
