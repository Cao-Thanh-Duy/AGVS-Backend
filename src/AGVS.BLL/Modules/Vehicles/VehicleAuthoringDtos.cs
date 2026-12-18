using System.Text.Json;

using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Vehicles;

// Phương tiện tự thêm trên Portal (contract.54, docs/api/openapi.yaml)

public sealed record VehicleTypeInput(string Code, string Name, VehicleGroup Group);

public sealed record ActionTypeDto(Guid Id, string Code, string Name, bool RequiresNodes, IReadOnlyList<ActionParamDto> Params, string? MinClientVersion)
{
    /// <summary>false = kiểu cũ chỉ còn để đọc dữ liệu đã có (HIGHLIGHT, LABEL), không cho chọn khi soạn.</summary>
    public bool Selectable { get; init; } = true;
};

public sealed record CreateVehicleRequest(string Code, string Name, Guid TypeId, string? Manufacturer = null);

public sealed record VehicleModelDto(
    Guid Id, int Version, bool Current, string FileName, long SizeBytes, string Sha256, int TriangleCount, IReadOnlyList<GlbNode> Nodes,
    IReadOnlyList<GlbClip> Clips, GlbBounds Bounds, IReadOnlyList<string> Warnings, bool HasThumbnail, DateTimeOffset UploadedAt, string UploadedBy)
{
    /// <summary>Mảnh / animation mà bộ phận và hoạt động đang trỏ tới nhưng bản này không có.</summary>
    public IReadOnlyList<MissingReferenceDto> Missing { get; init; } = [];

    /// <summary>Bộ phận đọc từ node P_ (quy ước clip trạng thái); rỗng khi model không theo quy ước.</summary>
    public IReadOnlyList<GlbPart> Parts { get; init; } = [];

    /// <summary>Mã bộ phận đã lấy từ model trước mà bản này không còn.</summary>
    public IReadOnlyList<string> MissingParts { get; init; } = [];
}

public enum ReferenceKind
{
    Node,
    Clip,
}

public sealed record MissingReferenceDto(ReferenceKind Kind, string Name, IReadOnlyList<string> UsedBy);

public sealed record RenameReference(ReferenceKind Kind, string From, string To);

/// <summary>Chuyển sang dùng bản model này; <c>Renames</c> gán lại tên mảnh / animation đã đổi trong file mới.</summary>
public sealed record ActivateModelRequest(IReadOnlyList<RenameReference>? Renames = null);

public sealed record ComponentTreeItem(Guid ComponentId, Guid? ParentId, int DisplayOrder);

/// <summary>Vị trí mọi bộ phận trong cây (gửi đủ, không chỉ gửi phần đổi).</summary>
public sealed record ComponentTreeRequest(IReadOnlyList<ComponentTreeItem> Items);

public sealed record CameraDto(IReadOnlyList<double> Position, IReadOnlyList<double> Target);

public sealed record StepMotionInput(
    string TypeCode, IReadOnlyList<string>? Nodes, JsonElement? Params, decimal DelaySec, decimal DurationSec, MotionRole Role = MotionRole.Primary);

public sealed record ActionStepInput(
    string Caption, string? Source, string? Note, CameraDto? Camera, decimal? HoldSec, decimal? MinDurationSec, IReadOnlyList<StepMotionInput>? Motions);

public sealed record ComponentActionInput(
    string Title, string? Source, string? DataNote, int DisplayOrder, IReadOnlyList<ActionStepInput> Steps, string? RowVersion = null);

public sealed record StepMotionDto(string TypeCode, IReadOnlyList<string> Nodes, JsonElement Params, decimal DelaySec, decimal DurationSec, MotionRole Role);

public sealed record ActionStepDto(
    string Caption, string? Source, string? Note, CameraDto? Camera, decimal HoldSec, decimal MinDurationSec, IReadOnlyList<StepMotionDto> Motions);

public sealed record ComponentActionDto(
    Guid Id, Guid ComponentId, string Title, string? Source, string? DataNote, int DisplayOrder, CatalogStatus Status,
    IReadOnlyList<ActionStepDto> Steps, string RowVersion);

public sealed record VehicleIssueDto(string Field, string Message);

/// <summary>Còn thiếu gì để đưa vào sử dụng; rỗng thì bật được nút.</summary>
public sealed record VehicleReadinessDto(bool Ready, IReadOnlyList<VehicleIssueDto> Issues);

public sealed record VehicleModelFile(string Path, string ContentType, string Sha256);

// Gói cho Unity (/client/content.customVehicles): chỉ danh sách và trường có kiểu để JsonUtility đọc được.
// Vector là [x,y,z] theo hệ toạ độ của GLB; Unity tự đổi sang hệ của mình.

public sealed record ClientVehicleModelDto(
    Guid Id, int Version, string Sha256, long SizeBytes, int TriangleCount, string FilePath, string ThumbnailPath, string ThumbnailSha256, GlbBounds Bounds);

public sealed record ClientStepMotionDto(
    string TypeCode, IReadOnlyList<string> Nodes, IReadOnlyList<ClientMotionParamDto> Params, decimal DelaySec, decimal DurationSec, MotionRole Role);

public sealed record ClientActionStepDto(
    string Caption, string? Source, string? Note, bool HasCamera, CameraDto Camera, decimal HoldSec, decimal MinDurationSec, IReadOnlyList<ClientStepMotionDto> Motions);

public sealed record ClientComponentActionDto(Guid Id, string Title, string? Source, string? DataNote, IReadOnlyList<ClientActionStepDto> Steps);

/// <summary>ParentKey rỗng = cấp 1. Danh sách xếp sẵn: cha đứng ngay trước các con.</summary>
public sealed record ClientVehicleComponentDto(
    string Key, string ParentKey, string Name, string Location, string Zone, string Function, string? Operation, string? Inspection, string? SafetyNote,
    IReadOnlyList<string> Nodes, IReadOnlyList<ClientComponentActionDto> Actions)
{
    /// <summary>Cách bộ phận chuyển động theo model; Kind rỗng = bộ phận không lấy từ node P_.</summary>
    public ClientComponentRigDto Rig { get; init; } = new("", "", "", "");
    /// <summary>contract.63: chấm ở màn Tìm hiểu đặt tay (hệ GLB). JsonUtility không đọc được null nên kèm cờ.</summary>
    public bool HasAnchor { get; init; }
    public IReadOnlyList<double> Anchor { get; init; } = [0, 0, 0];
}

/// <summary>Chỗ đặt chấm của bộ phận (hệ GLB, mét); null = để bản mô phỏng tự tính.</summary>
public sealed record ComponentAnchorRequest(IReadOnlyList<double>? Anchor);

public sealed record ClientComponentRigDto(string Kind, string Clip, string Axis, string Color);

public sealed record ClientCustomVehicleDto(
    Guid Id, string Code, string Name, string TypeName, VehicleGroup Group, string? Manufacturer, IReadOnlyList<SpecificationItemDto> Specifications,
    VehicleOverviewDto? Overview, string MinClientVersion, ClientVehicleModelDto Model, IReadOnlyList<ClientVehicleComponentDto> Components);

/// <summary>Lưu ở <c>vehicle_components.rig</c>: loại bộ phận, clip trạng thái (cùng tên mã), trục quay bánh, màu đèn.</summary>
public sealed record ComponentRig(string Kind, string? Clip, string? Axis, string? Color);

/// <summary>Kết quả "Lấy cấu trúc từ model".</summary>
/// <summary>Đọc thử file GLB trước khi tạo xe / thiết bị (contract.62): không lưu gì, <c>Errors</c> rỗng thì tải lên được.</summary>
public sealed record ModelInspectionDto(
    string FileName, long SizeBytes, int TriangleCount, int MeshCount, IReadOnlyList<GlbPart> Parts, IReadOnlyList<GlbClip> Clips,
    IReadOnlyList<string> Errors, IReadOnlyList<string> Warnings);

public sealed record ExtractStructureResult(int Created, int Updated, int ActionsCreated, IReadOnlyList<string> MissingParts);
