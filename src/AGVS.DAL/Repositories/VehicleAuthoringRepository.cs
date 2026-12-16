using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

using Microsoft.EntityFrameworkCore;

namespace AGVS.DAL.Repositories;

internal sealed class VehicleAuthoringRepository(AgvsDbContext db) : IVehicleAuthoringRepository
{
    public Task<List<VehicleType>> ListTypesAsync(CancellationToken ct = default) =>
        db.VehicleTypes.AsNoTracking().OrderBy(t => t.DisplayOrder).ThenBy(t => t.Name).ToListAsync(ct);

    public Task<VehicleType?> GetTypeAsync(Guid typeId, CancellationToken ct = default) =>
        db.VehicleTypes.FirstOrDefaultAsync(t => t.Id == typeId, ct);

    public void Add(VehicleType type) => db.VehicleTypes.Add(type);

    public Task<List<ActionType>> ListActionTypesAsync(CancellationToken ct = default) =>
        db.ActionTypes.OrderBy(t => t.DisplayOrder).ToListAsync(ct);

    public Task<bool> VehicleCodeInUseAsync(string code, CancellationToken ct = default) => db.Vehicles.AnyAsync(v => v.Code == code, ct);

    public void Add(Vehicle vehicle) => db.Vehicles.Add(vehicle);

    public void Remove(Vehicle vehicle) => db.Vehicles.Remove(vehicle);

    public Task<Vehicle?> GetFullAsync(Guid vehicleId, CancellationToken ct = default) =>
        db.Vehicles.Include(v => v.Type).Include(v => v.CurrentModel)
            .Include(v => v.Components).ThenInclude(c => c.Actions).ThenInclude(a => a.Steps).ThenInclude(s => s.Motions).ThenInclude(m => m.ActionType)
            .AsSplitQuery().FirstOrDefaultAsync(v => v.Id == vehicleId, ct);

    public Task<List<Guid>> ListActiveUploadedIdsAsync(CancellationToken ct = default) =>
        db.Vehicles.Where(v => v.ModelSource == ModelSource.Uploaded && v.Status == VehicleStatus.Active).OrderBy(v => v.Code).Select(v => v.Id).ToListAsync(ct);

    public Task<List<VehicleModel>> ListModelsAsync(Guid vehicleId, CancellationToken ct = default) =>
        db.VehicleModels.AsNoTracking().Include(m => m.UploadedBy).Where(m => m.VehicleId == vehicleId).OrderByDescending(m => m.Version).ToListAsync(ct);

    public Task<VehicleModel?> GetModelAsync(Guid vehicleId, Guid modelId, CancellationToken ct = default) =>
        db.VehicleModels.Include(m => m.Vehicle).Include(m => m.UploadedBy).FirstOrDefaultAsync(m => m.Id == modelId && m.VehicleId == vehicleId, ct);

    public void Add(VehicleModel model) => db.VehicleModels.Add(model);

    public void Remove(VehicleModel model) => db.VehicleModels.Remove(model);

    public void Add(VehicleComponent component) => db.VehicleComponents.Add(component);

    public void Add(ComponentAction action) => db.ComponentActions.Add(action);

    public void Remove(ComponentAction action) => db.ComponentActions.Remove(action);

    public void ReplaceSteps(ComponentAction action, IReadOnlyList<ActionStep> steps)
    {
        db.ActionSteps.RemoveRange(action.Steps);
        action.Steps.Clear();
        foreach (var step in steps)
        {
            step.ActionId = action.Id;
            // Khoá Guid tự đặt sẵn: phải Add rõ ràng, nếu chỉ gắn vào quan hệ thì EF coi là dòng đã có và sinh UPDATE
            db.ActionSteps.Add(step);
        }
    }
}
