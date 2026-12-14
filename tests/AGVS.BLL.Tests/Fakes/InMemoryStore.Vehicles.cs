using AGVS.BLL.Common;
using AGVS.BLL.Modules.Client;
using AGVS.BLL.Modules.Vehicles;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;
using AGVS.DAL.Repositories;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace AGVS.BLL.Tests.Fakes;

// ───────────────────────────── IVehicleAuthoringRepository

public sealed partial class InMemoryStore : IVehicleAuthoringRepository
{
    public List<VehicleType> VehicleTypes { get; } = [.. ReferenceData.VehicleTypes];
    public List<VehicleModel> VehicleModels { get; } = [];

    public Task<List<VehicleType>> ListTypesAsync(CancellationToken ct = default) => Task.FromResult(VehicleTypes.OrderBy(t => t.DisplayOrder).ToList());

    public Task<VehicleType?> GetTypeAsync(Guid typeId, CancellationToken ct = default) => Task.FromResult(VehicleTypes.FirstOrDefault(t => t.Id == typeId));

    public void Add(VehicleType type) => VehicleTypes.Add(type);

    public Task<List<ActionType>> ListActionTypesAsync(CancellationToken ct = default) => Task.FromResult(ReferenceData.ActionTypes.ToList());

    public Task<bool> VehicleCodeInUseAsync(string code, CancellationToken ct = default) => Task.FromResult(Vehicles.Any(v => v.Code == code));

    public void Add(Vehicle vehicle) => Vehicles.Add(vehicle);

    public void Remove(Vehicle vehicle)
    {
        Vehicles.Remove(vehicle);
        Components.RemoveAll(c => c.VehicleId == vehicle.Id);
        VehicleModels.RemoveAll(m => m.VehicleId == vehicle.Id);
    }

    public Task<Vehicle?> GetFullAsync(Guid vehicleId, CancellationToken ct = default) => GetVehicleAsync(vehicleId, true, ct);

    public Task<List<Guid>> ListActiveUploadedIdsAsync(CancellationToken ct = default) =>
        Task.FromResult(Vehicles.Where(v => v is { ModelSource: ModelSource.Uploaded, Status: VehicleStatus.Active }).OrderBy(v => v.Code).Select(v => v.Id).ToList());

    public Task<List<VehicleModel>> ListModelsAsync(Guid vehicleId, CancellationToken ct = default) =>
        Task.FromResult(VehicleModels.Where(m => m.VehicleId == vehicleId).OrderByDescending(m => m.Version).ToList());

    public Task<VehicleModel?> GetModelAsync(Guid vehicleId, Guid modelId, CancellationToken ct = default) =>
        Task.FromResult(VehicleModels.FirstOrDefault(m => m.Id == modelId && m.VehicleId == vehicleId));

    public void Add(VehicleModel model)
    {
        model.Vehicle = Vehicles.Single(v => v.Id == model.VehicleId);
        VehicleModels.Add(model);
    }

    public void Remove(VehicleModel model) => VehicleModels.Remove(model);

    public void Add(ComponentAction action) => Components.Single(c => c.Id == action.ComponentId).Actions.Add(action);

    public void Remove(ComponentAction action) => Components.Single(c => c.Id == action.ComponentId).Actions.Remove(action);

    public void ReplaceSteps(ComponentAction action, IReadOnlyList<ActionStep> steps)
    {
        action.Steps = [.. steps];
        action.RowVersion++;
    }
}

public sealed class InMemoryModelStorage : IVehicleModelStorage
{
    public Dictionary<string, byte[]> Files { get; } = [];

    public Task SaveAsync(string relativePath, byte[] content, CancellationToken ct = default)
    {
        Files[relativePath] = content;
        return Task.CompletedTask;
    }

    public string? Resolve(string relativePath) => Files.ContainsKey(relativePath) ? "/kho/" + relativePath : null;

    public void DeleteFolder(string relativeFolder)
    {
        foreach (var key in Files.Keys.Where(k => k.StartsWith(relativeFolder + "/", StringComparison.Ordinal)).ToList()) Files.Remove(key);
    }
}

public static class VehicleAuthoringSut
{
    public static VehicleAuthoringService Create(InMemoryStore store, IContentChangeNotifier? changes = null, IVehicleModelStorage? storage = null, VehicleModelOptions? options = null) =>
        new(store, store, store, new AuditTrail(store, TimeProvider.System), storage ?? new InMemoryModelStorage(), Options.Create(options ?? new VehicleModelOptions()),
            new CreateVehicleRequestValidator(), new VehicleTypeInputValidator(), new ComponentActionInputValidator(), TimeProvider.System,
            NullLogger<VehicleAuthoringService>.Instance, changes);
}
