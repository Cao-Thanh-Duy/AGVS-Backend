namespace AGVS.DAL.Entities;

/// <summary>
/// Phương tiện mô phỏng (vehicles). Có sẵn (BuiltIn: F16D, F4D, 3 thiết bị): mã, loại, model do đội phát triển đặt (seed), Training Manager
/// sửa chữ và retire/reactivate (SRS 3.4.1). Tải lên (Uploaded, contract.54): Training Manager tạo, tải GLB, tự soạn bộ phận + hoạt động;
/// chỉ để Tìm hiểu xe, không lái, không kịch bản.
/// </summary>
public class Vehicle : Entity
{
    /// <summary>Mã ngắn: F16D, F4D.</summary>
    public required string Code { get; set; }
    public required string Name { get; set; }
    public VehicleKind Category { get; set; }
    public Guid TypeId { get; set; }
    public VehicleType Type { get; set; } = null!;
    public ModelSource ModelSource { get; set; } = ModelSource.BuiltIn;
    /// <summary>Bản GLB đang dùng; chỉ phương tiện Uploaded.</summary>
    public Guid? CurrentModelId { get; set; }
    public VehicleModel? CurrentModel { get; set; }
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
    public VehicleStatus Status { get; set; } = VehicleStatus.Active;
    /// <summary>
    /// Lúc chuyển vào thùng rác (Duy 17/12); null = không ở thùng rác. Chỉ phương tiện tải lên đang ngừng dùng; khôi phục thì vẫn ngừng dùng.
    /// </summary>
    public DateTimeOffset? DeletedAt { get; set; }
    public uint RowVersion { get; set; }

    public ICollection<Scenario> Scenarios { get; set; } = [];
    public ICollection<VehicleComponent> Components { get; set; } = [];
    public ICollection<VehicleModel> Models { get; set; } = [];
}

/// <summary>Bộ phận / điều khiển của xe, được tô sáng khi khám phá 360° và khi học (SRS 3.4.2).</summary>
public class VehicleComponent : Entity
{
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    /// <summary>Bộ phận cha (cây tối đa 3 cấp); null = cấp 1. Phương tiện có sẵn chưa dùng.</summary>
    public Guid? ParentId { get; set; }
    public VehicleComponent? Parent { get; set; }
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
    /// <summary>jsonb: tên các mảnh (node) trong GLB thuộc bộ phận — khoá nối hình với dữ liệu. Phương tiện có sẵn để rỗng.</summary>
    public string Nodes { get; set; } = "[]";
    /// <summary>jsonb: { kind, clip, axis, color } — lấy từ node P_ của model (quy ước clip trạng thái). Null = bộ phận soạn tay.</summary>
    public string? Rig { get; set; }
    /// <summary>
    /// jsonb: [x, y, z] chỗ đặt chấm của bộ phận ở màn Tìm hiểu, hệ toạ độ GLB (Duy 18/12). Null = Unity tự tính như trước. Lệch ERD có chủ ý.
    /// </summary>
    public string? Anchor { get; set; }
    public ICollection<ComponentAction> Actions { get; set; } = [];
}
