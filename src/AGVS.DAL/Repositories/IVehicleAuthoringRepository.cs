using AGVS.DAL.Entities;

namespace AGVS.DAL.Repositories;

/// <summary>Phương tiện tự thêm trên Portal: loại, model GLB, hoạt động của bộ phận (contract.54).</summary>
public interface IVehicleAuthoringRepository
{
    Task<List<VehicleType>> ListTypesAsync(CancellationToken ct = default);
    Task<VehicleType?> GetTypeAsync(Guid typeId, CancellationToken ct = default);
    void Add(VehicleType type);
    Task<List<ActionType>> ListActionTypesAsync(CancellationToken ct = default);

    Task<bool> VehicleCodeInUseAsync(string code, CancellationToken ct = default);
    void Add(Vehicle vehicle);
    void Remove(Vehicle vehicle);

    /// <summary>Phương tiện (đang theo dõi) đủ để soạn: loại, model hiện hành, bộ phận → hoạt động → bước → chuyển động.</summary>
    Task<Vehicle?> GetFullAsync(Guid vehicleId, CancellationToken ct = default);
    /// <summary>Id các phương tiện tải lên đang dùng, theo mã — để dựng gói cho Unity.</summary>
    Task<List<Guid>> ListActiveUploadedIdsAsync(CancellationToken ct = default);

    /// <summary>Mọi bản model của phương tiện, mới trước, kèm người tải.</summary>
    Task<List<VehicleModel>> ListModelsAsync(Guid vehicleId, CancellationToken ct = default);
    Task<VehicleModel?> GetModelAsync(Guid vehicleId, Guid modelId, CancellationToken ct = default);
    void Add(VehicleModel model);
    void Remove(VehicleModel model);

    void Add(VehicleComponent component);
    void Add(ComponentAction action);
    void Remove(ComponentAction action);
    /// <summary>Xoá mọi bước cũ và gắn bước mới (lưu một hoạt động là thay trọn danh sách bước).</summary>
    void ReplaceSteps(ComponentAction action, IReadOnlyList<ActionStep> steps);
}
