namespace AGVS.DAL.Entities;

// Phương tiện tự thêm trên Portal (hội đồng 12/12, contract.54). Thêm loại, phương tiện, bộ phận, hoạt động hay tham số chỉ là thêm dữ liệu,
// không đổi schema: tham số của mỗi kiểu chuyển động khai báo ở action_types.param_schema, giá trị ở step_motions.params.

/// <summary>Loại phương tiện (vehicle_types), thay danh sách cứng VehicleKind khi phân loại và chia tab.</summary>
public class VehicleType : Entity
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public VehicleGroup Group { get; set; }
    public short DisplayOrder { get; set; }
}

/// <summary>Một bản GLB của phương tiện. File nằm ở VehicleModels:Root, CSDL giữ phần đọc được từ file để kiểm dữ liệu mà không mở lại file.</summary>
public class VehicleModel : BaseEntity
{
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;
    public int Version { get; set; }
    public required string FileName { get; set; }
    /// <summary>Đường dẫn tương đối trong kho: "vehicleId/modelId/model.glb".</summary>
    public required string FilePath { get; set; }
    public required string Sha256 { get; set; }
    public long SizeBytes { get; set; }
    public int TriangleCount { get; set; }
    /// <summary>jsonb: [{ name, parent, hasMesh }] — mảnh trong cảnh chính của GLB.</summary>
    public string Nodes { get; set; } = "[]";
    /// <summary>jsonb: [{ name, durationSec }] — animation có sẵn trong GLB.</summary>
    public string Clips { get; set; } = "[]";
    /// <summary>jsonb: { min: [x,y,z], max: [x,y,z] } theo hệ toạ độ của GLB (mét, Y lên, +Z đầu xe).</summary>
    public string Bounds { get; set; } = "{}";
    /// <summary>jsonb: cảnh báo không chặn (kích thước lạ, model gộp một khối…).</summary>
    public string Warnings { get; set; } = "[]";
    /// <summary>jsonb: bộ phận đọc từ node P_ (GlbPart) — rỗng khi model không theo quy ước.</summary>
    public string Parts { get; set; } = "[]";
    public string? ThumbnailPath { get; set; }
    public string? ThumbnailSha256 { get; set; }
    public Guid UploadedById { get; set; }
    public User UploadedBy { get; set; } = null!;
}

/// <summary>Kiểu chuyển động Unity và Web biết chạy (action_types): xoay, trượt, đèn… Thêm kiểu hoàn toàn mới thì vẫn phải viết code hai bên.</summary>
public class ActionType : Entity
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    /// <summary>Phải chọn ít nhất một mảnh (chạy animation có sẵn và rung cả xe thì không cần).</summary>
    public bool RequiresNodes { get; set; }
    /// <summary>jsonb: [{ key, label, type, required, min, max, unit, options, defaultValue }] — Web sinh ô nhập, máy chủ kiểm giá trị.</summary>
    public string ParamSchema { get; set; } = "[]";
    /// <summary>Bản Unity thấp nhất chạy được kiểu này; null = mọi bản biết đọc phương tiện tải lên.</summary>
    public string? MinClientVersion { get; set; }
    public short DisplayOrder { get; set; }
}

/// <summary>Một hoạt động xem được của bộ phận, vd. "Mở cửa" (PartDemo của Unity).</summary>
public class ComponentAction : BaseEntity
{
    public Guid ComponentId { get; set; }
    public VehicleComponent Component { get; set; } = null!;
    public required string Title { get; set; }
    /// <summary>Nguồn giáo trình, vd. "M-095 mục 2.3.2.4 (tr. 2-5)".</summary>
    public string? Source { get; set; }
    /// <summary>Ghi chú số liệu, vd. góc là giá trị minh hoạ.</summary>
    public string? DataNote { get; set; }
    public short DisplayOrder { get; set; }
    public CatalogStatus Status { get; set; } = CatalogStatus.Active;
    public uint RowVersion { get; set; }
    public ICollection<ActionStep> Steps { get; set; } = [];
}

/// <summary>Một bước của hoạt động: chú thích, góc nhìn và các chuyển động chạy song song.</summary>
public class ActionStep : Entity
{
    public Guid ActionId { get; set; }
    public ComponentAction Action { get; set; } = null!;
    public short StepOrder { get; set; }
    public required string Caption { get; set; }
    public string? Source { get; set; }
    public string? Note { get; set; }
    /// <summary>jsonb: { position: [x,y,z], target: [x,y,z] } theo hệ toạ độ của GLB; null = giữ góc đang xem.</summary>
    public string? Camera { get; set; }
    public decimal HoldSec { get; set; }
    public decimal MinDurationSec { get; set; }
    public ICollection<StepMotion> Motions { get; set; } = [];
}

/// <summary>Một chuyển động trong bước (MotionAction của Unity).</summary>
public class StepMotion : Entity
{
    public Guid StepId { get; set; }
    public ActionStep Step { get; set; } = null!;
    public short MotionOrder { get; set; }
    public Guid ActionTypeId { get; set; }
    public ActionType ActionType { get; set; } = null!;
    /// <summary>jsonb: tên các mảnh cùng chuyển động.</summary>
    public string Nodes { get; set; } = "[]";
    /// <summary>jsonb: { key: value } đúng theo action_types.param_schema; vector là [x,y,z] theo hệ toạ độ của GLB.</summary>
    public string Params { get; set; } = "{}";
    public decimal DelaySec { get; set; }
    public decimal DurationSec { get; set; }
    public MotionRole Role { get; set; }
}
