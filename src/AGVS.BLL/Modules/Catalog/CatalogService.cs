using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Client;
using AGVS.BLL.Modules.Vehicles;
using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;
using AGVS.DAL.Repositories;

using FluentValidation;

namespace AGVS.BLL.Modules.Catalog;

/// <summary>
/// Danh mục xe, bộ phận, giáo trình, bản đồ, kịch bản (SRS 3.4.1 – 3.4.3, UC-06, UC-08). Không có thêm kịch bản:
/// đội phát triển seed cùng bản client (BR-09); thực thể tham gia chỉ đọc (BR-35). Thêm phương tiện mới ở VehicleAuthoringService (contract.54).
/// </summary>
public interface ICatalogService
{
    Task<IReadOnlyList<VehicleDto>> ListVehiclesAsync(VehicleStatus? status, CancellationToken ct = default, bool includeDrafts = true, bool trash = false);
    Task<VehicleDetailDto> GetVehicleAsync(Guid vehicleId, CancellationToken ct = default, bool includeDrafts = true);
    Task<VehicleDetailDto> UpdateVehicleAsync(Guid actorId, Guid vehicleId, UpdateVehicleRequest request, CancellationToken ct = default);
    Task<VehicleDto> SetVehicleStatusAsync(Guid actorId, Guid vehicleId, SetActiveStatusRequest request, CancellationToken ct = default);
    /// <summary>Chuyển phương tiện tự thêm đang ngừng dùng vào thùng rác (Duy 17/12, contract.59).</summary>
    Task<VehicleDto> TrashVehicleAsync(Guid actorId, Guid vehicleId, CancellationToken ct = default);
    /// <summary>Khôi phục từ thùng rác; vẫn ngừng dùng.</summary>
    Task<VehicleDto> RestoreVehicleAsync(Guid actorId, Guid vehicleId, CancellationToken ct = default);
    Task<VehicleComponentDto> CreateComponentAsync(Guid actorId, Guid vehicleId, VehicleComponentInput input, CancellationToken ct = default);
    Task<VehicleComponentDto> UpdateComponentAsync(Guid actorId, Guid vehicleId, Guid componentId, VehicleComponentInput input, CancellationToken ct = default);
    Task DeleteComponentAsync(Guid actorId, Guid vehicleId, Guid componentId, CancellationToken ct = default);
    Task<VehicleComponentDto> SetComponentStatusAsync(Guid actorId, Guid vehicleId, Guid componentId, SetActiveStatusRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<SyllabusDto>> ListSyllabiAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ApronMapDto>> ListMapsAsync(CancellationToken ct = default);

    Task<IReadOnlyList<ScenarioSummaryDto>> ListScenariosAsync(ListScenariosRequest request, CancellationToken ct = default);
    Task<ScenarioDto> GetScenarioAsync(Guid scenarioId, CancellationToken ct = default);
    Task<ScenarioDto> UpdateScenarioAsync(Guid actorId, Guid scenarioId, UpdateScenarioRequest request, CancellationToken ct = default);
    Task<ScenarioDto> UpdateRulePenaltiesAsync(Guid actorId, Guid scenarioId, UpdateRulePenaltiesRequest request, CancellationToken ct = default);
    Task<ScenarioSummaryDto> SetScenarioStatusAsync(Guid actorId, Guid scenarioId, SetActiveStatusRequest request, CancellationToken ct = default);
}

public sealed class CatalogService(
    ICatalogRepository catalog,
    IVehicleAuthoringRepository authoring,
    IUserRepository users,
    ISettingsRepository settings,
    IUnitOfWork uow,
    IAuditTrail audit,
    IValidator<UpdateVehicleRequest> vehicleValidator,
    IValidator<VehicleComponentInput> componentValidator,
    IValidator<UpdateScenarioRequest> scenarioValidator,
    TimeProvider clock,
    IContentChangeNotifier? changes = null) : ICatalogService
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    // ───────────────────────────── xe (3.4.1)

    public async Task<IReadOnlyList<VehicleDto>> ListVehiclesAsync(VehicleStatus? status, CancellationToken ct = default, bool includeDrafts = true, bool trash = false)
    {
        // thùng rác chỉ người soạn (Training Manager) thấy, như bản nháp
        if (trash && !includeDrafts) return [];
        var syllabi = await catalog.VehicleSyllabusCodesAsync(ct);
        return [.. (await catalog.ListVehiclesAsync(status, ct, trash)).Where(v => includeDrafts || v.Status != VehicleStatus.Draft).Select(v => ToDto(v, syllabi.GetValueOrDefault(v.Id)))];
    }

    public async Task<VehicleDetailDto> GetVehicleAsync(Guid vehicleId, CancellationToken ct = default, bool includeDrafts = true)
    {
        var vehicle = await LoadVehicle(vehicleId, true, ct);
        return includeDrafts || (vehicle.Status != VehicleStatus.Draft && vehicle.DeletedAt is null) ? await ToDetailAsync(vehicle, ct) : throw NotFound("Không tìm thấy xe");
    }

    public async Task<VehicleDetailDto> UpdateVehicleAsync(Guid actorId, Guid vehicleId, UpdateVehicleRequest request, CancellationToken ct = default)
    {
        await vehicleValidator.EnsureValidAsync(request, ct);
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadVehicle(vehicleId, true, ct);
        EnsureRowVersion(vehicle.RowVersion, request.RowVersion, "Xe");

        // Mã, loại, asset 3D của phương tiện có sẵn chỉ đọc. Phương tiện tải lên đổi được loại
        if (request.TypeId is { } typeId && vehicle.ModelSource == ModelSource.Uploaded && typeId != vehicle.TypeId)
        {
            vehicle.Type = await authoring.GetTypeAsync(typeId, ct)
                ?? throw new AppException(ErrorCodes.ValidationFailed, "Chọn loại trong danh sách") { Details = [new ErrorDetail("typeId", "Chọn loại trong danh sách")] };
            vehicle.TypeId = typeId;
        }
        vehicle.Name = request.Name.Trim();
        vehicle.Manufacturer = Blank(request.Manufacturer);
        vehicle.Specifications = JsonSerializer.Serialize(
            request.Specifications.Select(s => new SpecificationItemDto(s.Label.Trim(), s.Value.Trim(), Blank(s.ManualSection))), Json);
        vehicle.Guidelines = Blank(request.Guidelines);
        // null = giữ nguyên (client cũ không gửi); mục để trống = Unity dùng chữ có sẵn
        if (request.Overview is { } o)
            vehicle.Overview = JsonSerializer.Serialize(new VehicleOverviewDto(
                Blank(o.Summary), Blank(o.Location), Blank(o.Usage), Blank(o.Inspection), Blank(o.SafetyNote)), Json);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, vehicle.Name });
        await Save("Xe", ct);
        return await ToDetailAsync(vehicle, ct);
    }

    public async Task<VehicleDto> SetVehicleStatusAsync(Guid actorId, Guid vehicleId, SetActiveStatusRequest request, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadVehicle(vehicleId, true, ct);
        if (vehicle.Status == VehicleStatus.Draft)
            throw new AppException(ErrorCodes.InvalidState, $"{VehicleRules.NounOf(vehicle)} còn là bản nháp, chọn Đưa vào sử dụng", AppErrorKind.BusinessRule);
        VehicleRules.EnsureNotTrashed(vehicle);
        var status = request.Status == CatalogStatus.Active ? VehicleStatus.Active : VehicleStatus.Retired;
        if (vehicle.Status != status)
        {
            // MSG-27: phải còn ít nhất một xe lái được ACTIVE; thiết bị kéo đẩy (Towbar, Dolly) ngừng dùng thoải mái
            if (request.Status == CatalogStatus.Retired && vehicle.Category.IsDrivable() && await catalog.CountActiveVehiclesAsync(ct) <= 1)
                throw new AppException(ErrorCodes.LastActiveVehicle, "Phải còn ít nhất một xe đang dùng", AppErrorKind.BusinessRule);
            vehicle.Status = status;
            VehicleRules.EnsureStillUsable(vehicle); // lúc ngừng dùng sửa bộ phận tự do nên dùng lại phải kiểm lại
            audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, Status = vehicle.Status.ToString() });
            await Save("Xe", ct);
        }
        var syllabi = await catalog.VehicleSyllabusCodesAsync(ct);
        return ToDto(vehicle, syllabi.GetValueOrDefault(vehicle.Id));
    }

    public async Task<VehicleDto> TrashVehicleAsync(Guid actorId, Guid vehicleId, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadVehicle(vehicleId, false, ct);
        var noun = VehicleRules.NounOf(vehicle);
        if (vehicle.DeletedAt is not null)
            throw new AppException(ErrorCodes.InvalidState, $"{noun} đã ở thùng rác", AppErrorKind.BusinessRule);
        // 5 phương tiện có sẵn gắn với kịch bản, bài tập trong bản Unity: chỉ ngừng dùng, không xoá
        if (vehicle.ModelSource != ModelSource.Uploaded)
            throw new AppException(ErrorCodes.InvalidState, $"{noun} có sẵn trong bản mô phỏng không xoá được, chỉ ngừng dùng", AppErrorKind.BusinessRule);
        // đang dùng thì học viên đang thấy: ngừng dùng trước; bản nháp thì xoá hẳn (DELETE /vehicles/{id})
        if (vehicle.Status != VehicleStatus.Retired)
            throw new AppException(ErrorCodes.InvalidState, $"Chỉ xoá được {noun.ToLowerInvariant()} đang ngừng dùng", AppErrorKind.BusinessRule);
        vehicle.DeletedAt = clock.GetUtcNow();
        audit.Record(actor, AuditActions.VehicleTrashed, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, vehicle.Name });
        await Save(noun, ct);
        return await ToDtoAsync(vehicle, ct);
    }

    public async Task<VehicleDto> RestoreVehicleAsync(Guid actorId, Guid vehicleId, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadVehicle(vehicleId, false, ct);
        if (vehicle.DeletedAt is null)
            throw new AppException(ErrorCodes.InvalidState, $"{VehicleRules.NounOf(vehicle)} không ở thùng rác", AppErrorKind.BusinessRule);
        vehicle.DeletedAt = null;
        vehicle.Status = VehicleStatus.Retired; // khôi phục vẫn ngừng dùng, người soạn tự chọn Dùng lại
        audit.Record(actor, AuditActions.VehicleRestored, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, vehicle.Name });
        await Save(VehicleRules.NounOf(vehicle), ct);
        return await ToDtoAsync(vehicle, ct);
    }

    private async Task<VehicleDto> ToDtoAsync(Vehicle vehicle, CancellationToken ct)
    {
        var syllabi = await catalog.VehicleSyllabusCodesAsync(ct);
        return ToDto(vehicle, syllabi.GetValueOrDefault(vehicle.Id));
    }

    // ───────────────────────────── bộ phận (3.4.2)

    public async Task<VehicleComponentDto> CreateComponentAsync(Guid actorId, Guid vehicleId, VehicleComponentInput input, CancellationToken ct = default)
    {
        await componentValidator.EnsureValidAsync(input, ct);
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadVehicle(vehicleId, true, ct);
        var id = Guid.CreateVersion7();
        var uploaded = vehicle.ModelSource == ModelSource.Uploaded;
        if (!uploaded && (input.ParentId is not null || input.Nodes is { Count: > 0 }))
            throw new AppException(ErrorCodes.InvalidState, "Xe và thiết bị có sẵn chưa hỗ trợ bộ phận con và gán mảnh 3D", AppErrorKind.BusinessRule);
        VehicleRules.EnsureTexts(vehicle, input.Location, input.Function);
        // Khoá bộ phận của phương tiện tải lên: máy chủ sinh và giữ nguyên mãi, Unity lưu tiến độ khám phá theo khoá này nên đổi tên không mất
        var key = (input.HighlightKey ?? "").Trim() is { Length: > 0 } given ? given : uploaded ? $"part_{id.ToString("N")[^12..]}"
            : throw new AppException(ErrorCodes.ValidationFailed, "Nhập highlight key") { Details = [new ErrorDetail("highlightKey", "Nhập highlight key")] };
        await EnsureHighlightKeyFree(vehicle.Id, key, null, ct);
        var nodes = uploaded ? VehicleRules.CheckNodes(vehicle, input.Nodes, null) : [];
        if (uploaded)
        {
            if (vehicle.Components.Count >= VehicleRules.MaxComponents)
                throw new AppException(ErrorCodes.OutOfRange, $"{VehicleRules.NounOf(vehicle)} có tối đa {VehicleRules.MaxComponents} bộ phận", AppErrorKind.BusinessRule);
            var parents = vehicle.Components.ToDictionary(c => c.Id, c => c.ParentId);
            parents[id] = input.ParentId;
            VehicleRules.CheckTree(parents, _ => "parentId");
        }

        var component = new VehicleComponent
        {
            Id = id,
            VehicleId = vehicle.Id,
            Name = input.Name.Trim(),
            Zone = input.Zone,
            Location = (input.Location ?? "").Trim(),
            Function = (input.Function ?? "").Trim(),
            HighlightKey = key,
        };
        Apply(component, input);
        component.HighlightKey = key;
        component.ParentId = input.ParentId;
        component.Nodes = VehicleRules.WriteNodes(nodes);
        catalog.Add(component);
        if (!vehicle.Components.Contains(component)) vehicle.Components.Add(component);
        VehicleRules.EnsureStillUsable(vehicle);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, ComponentAdded = component.Name, component.HighlightKey });
        await Save("Bộ phận", ct);
        return ToDto(component);
    }

    public async Task<VehicleComponentDto> UpdateComponentAsync(Guid actorId, Guid vehicleId, Guid componentId, VehicleComponentInput input, CancellationToken ct = default)
    {
        await componentValidator.EnsureValidAsync(input, ct);
        var actor = await LoadActor(actorId, ct);
        await LoadComponent(vehicleId, componentId, ct);
        var vehicle = await LoadVehicle(vehicleId, true, ct);
        var component = vehicle.Components.Single(c => c.Id == componentId);
        VehicleRules.EnsureTexts(vehicle, input.Location, input.Function, component);
        // Duy 28/11: mã, khu vực, highlight key, thứ tự gắn với mô hình 3D / danh mục của Unity (Unity khớp bộ phận theo highlight key)
        // nên không đổi khi sửa; chỉ nhận phần chữ hiện cho học viên. Giá trị gửi lên ở các trường đó bị bỏ qua.
        ApplyText(component, input);
        // Phương tiện tải lên: khu vực, mã, mảnh do người soạn đặt nên sửa được; vị trí trong cây đổi ở /components/tree; null = giữ mảnh cũ
        if (vehicle.ModelSource == ModelSource.Uploaded)
        {
            component.Code = Blank(input.Code);
            component.Zone = input.Zone;
            if (input.Nodes is not null) component.Nodes = VehicleRules.WriteNodes(VehicleRules.CheckNodes(vehicle, input.Nodes, component.Id));
            VehicleRules.EnsureStillUsable(vehicle);
        }
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicleId.ToString(), new { ComponentUpdated = component.Name, component.HighlightKey });
        await Save("Bộ phận", ct);
        return ToDto(component);
    }

    public async Task DeleteComponentAsync(Guid actorId, Guid vehicleId, Guid componentId, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var component = await LoadComponent(vehicleId, componentId, ct);
        var vehicle = await LoadVehicle(vehicleId, true, ct);
        if (vehicle.Components.Any(c => c.ParentId == component.Id))
            throw new AppException(ErrorCodes.InUse, "Bộ phận còn bộ phận con, chuyển hoặc xoá bộ phận con trước", AppErrorKind.BusinessRule);
        catalog.Remove(component);
        vehicle.Components.Remove(component);
        VehicleRules.EnsureStillUsable(vehicle);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicleId.ToString(), new { ComponentDeleted = component.Name, component.HighlightKey });
        await Save("Bộ phận", ct);
    }

    public async Task<VehicleComponentDto> SetComponentStatusAsync(Guid actorId, Guid vehicleId, Guid componentId, SetActiveStatusRequest request, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        await LoadComponent(vehicleId, componentId, ct);
        var vehicle = await LoadVehicle(vehicleId, true, ct);
        var component = vehicle.Components.Single(c => c.Id == componentId);
        // Bật bộ phận con mà cha đang ẩn thì học viên vẫn không thấy: bật luôn các cấp cha (Duy 18/12)
        var turnOn = new List<VehicleComponent> { component };
        if (request.Status == CatalogStatus.Active)
            for (var at = component.ParentId; at is { } id && vehicle.Components.FirstOrDefault(c => c.Id == id) is { } parent; at = parent.ParentId)
                turnOn.Add(parent);
        var changed = turnOn.Where(c => c.Status != request.Status).ToList();
        if (changed.Count == 0) return ToDto(component);
        foreach (var c in changed) c.Status = request.Status;
        VehicleRules.EnsureStillUsable(vehicle);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicleId.ToString(),
            new { ComponentStatus = component.Name, component.HighlightKey, Status = request.Status.ToString(), Also = changed.Where(c => c != component).Select(c => c.Name).ToList() });
        await Save("Bộ phận", ct);
        return ToDto(component);
    }

    // ───────────────────────────── giáo trình, bản đồ (chỉ đọc)

    public async Task<IReadOnlyList<SyllabusDto>> ListSyllabiAsync(CancellationToken ct = default) =>
        [.. (await catalog.ListSyllabiAsync(ct)).Select(s => new SyllabusDto(s.Id, s.Code, s.Title, s.Issue, s.Revision, s.IssueDate))];

    public async Task<IReadOnlyList<ApronMapDto>> ListMapsAsync(CancellationToken ct = default) =>
        [.. (await catalog.ListMapsAsync(ct)).Select(ToDto)];

    // ───────────────────────────── kịch bản (3.4.3)

    public async Task<IReadOnlyList<ScenarioSummaryDto>> ListScenariosAsync(ListScenariosRequest request, CancellationToken ct = default) =>
        [.. (await catalog.ListScenariosAsync(request.VehicleId, request.ExerciseGroup, request.Status, ct)).Select(ToSummary)];

    public async Task<ScenarioDto> GetScenarioAsync(Guid scenarioId, CancellationToken ct = default) =>
        ToDto(await LoadScenario(scenarioId, ct));

    public async Task<ScenarioDto> UpdateScenarioAsync(Guid actorId, Guid scenarioId, UpdateScenarioRequest request, CancellationToken ct = default)
    {
        await scenarioValidator.EnsureValidAsync(request, ct);
        var actor = await LoadActor(actorId, ct);
        var scenario = await LoadScenario(scenarioId, ct);
        EnsureRowVersion(scenario.RowVersion, request.RowVersion, "Kịch bản");

        // Bước: chỉ sửa instruction + manualReference; thứ tự, checkKey, highlight do đội phát triển đặt
        var steps = scenario.Objectives.SelectMany(o => o.Steps).ToDictionary(s => (int)s.StepOrder);
        var errors = new List<ErrorDetail>();
        foreach (var (edit, i) in request.Steps.Select((e, i) => (e, i)))
            if (!steps.ContainsKey(edit.Order))
                errors.Add(new ErrorDetail($"steps[{i}].order", $"Kịch bản không có bước {edit.Order}"));

        // Vùng tốc độ: chỉ vùng của xe trong bản đồ, không vượt giới hạn hệ thống (MSG-07, SRS 3.5.4)
        var system = SystemZones(scenario.Map, scenario.Vehicle.Code);
        foreach (var (zone, i) in request.SpeedZones.Select((z, i) => (z, i)))
        {
            if (!system.TryGetValue(zone.ZoneCode, out var max))
                errors.Add(new ErrorDetail($"speedZones[{i}].zoneCode", $"Xe {scenario.Vehicle.Code} không có vùng {zone.ZoneCode}"));
            else if (zone.LimitKmh > max)
                errors.Add(new ErrorDetail($"speedZones[{i}].limitKmh", $"Giới hạn vùng {zone.ZoneCode} phải từ 1 đến {Num(max)} km/h"));
        }

        // Sự cố: chỉ trong danh mục (BR-10)
        foreach (var (option, i) in request.FaultOptions.Select((f, i) => (f, i)))
            if (!ReferenceData.FaultCodes.Contains(option.FaultCode))
                errors.Add(new ErrorDetail($"faultOptions[{i}].faultCode", $"Sự cố {option.FaultCode} không có trong danh mục"));
        if (errors.Count > 0)
            throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ") { Details = errors };

        // MSG-08: mỗi sự cố tối đa một lần
        var duplicate = request.FaultOptions.GroupBy(f => f.FaultCode).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
            throw new AppException(ErrorCodes.Duplicate, $"Sự cố {duplicate.Key} đã có trong kịch bản", AppErrorKind.Conflict)
            {
                Details = [new ErrorDetail("faultOptions", $"{duplicate.Key} đã có")],
            };

        // Sự cố đang dùng trong bài READY/PUBLISHED không bỏ được (SRS 3.4.3)
        var kept = request.FaultOptions.Select(f => f.FaultCode).ToHashSet();
        var removed = ReadFaults(scenario.FaultOptions).Select(f => f.FaultCode).Where(c => !kept.Contains(c)).ToList();
        if (removed.Count > 0)
        {
            var used = await catalog.FaultCodesUsedByApprovedAsync(scenario.Id, ct);
            var blocked = removed.Where(used.Contains).ToList();
            if (blocked.Count > 0)
                throw new AppException(ErrorCodes.InUse, $"Sự cố {string.Join(", ", blocked)} đang dùng trong bài đã duyệt", AppErrorKind.BusinessRule)
                {
                    Details = [.. blocked.Select(c => new ErrorDetail("faultOptions", c))],
                };
        }

        scenario.Description = request.Description.Trim();
        foreach (var edit in request.Steps)
        {
            steps[edit.Order].Instruction = edit.Instruction.Trim();
            steps[edit.Order].ManualReference = Blank(edit.ManualReference);
        }
        scenario.FaultOptions = WriteFaults(request.FaultOptions);
        scenario.CompletionTolerances = WriteTolerances(request.CompletionTolerances, request.SpeedZones);
        scenario.UpdatedAt = clock.GetUtcNow();
        audit.Record(actor, AuditActions.ScenarioSaved, "SCENARIO", scenario.Id.ToString(), new { scenario.Code });
        await Save("Kịch bản", ct);
        return ToDto(scenario);
    }

    /// <summary>
    /// Điểm trừ riêng của kịch bản (BE-PENALTY): chỉ loại lỗi có trong bảng quy tắc của kịch bản, trong khoảng tối thiểu – tối đa của
    /// score_rules (BR-24). Bài soạn mới và bài định sẵn lấy điểm trừ này làm mặc định; phiên bản bài đã duyệt giữ nguyên (BR-20).
    /// </summary>
    public async Task<ScenarioDto> UpdateRulePenaltiesAsync(Guid actorId, Guid scenarioId, UpdateRulePenaltiesRequest request, CancellationToken ct = default)
    {
        if (request.Penalties is null || string.IsNullOrWhiteSpace(request.RowVersion))
            throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ")
            {
                Details = [new ErrorDetail(request.Penalties is null ? "penalties" : "rowVersion", "Không được để trống")],
            };
        var actor = await LoadActor(actorId, ct);
        var scenario = await LoadScenario(scenarioId, ct);
        EnsureRowVersion(scenario.RowVersion, request.RowVersion, "Kịch bản");

        var options = Parse(scenario.RuleOptions).OfType<JsonObject>()
            .Select(o => (JsonObject)o.DeepClone()).ToDictionary(o => Str(o, "ruleKey") ?? "", StringComparer.Ordinal);
        var ranges = (await settings.ListScoreRulesAsync(ct)).ToDictionary(r => r.RuleKey, StringComparer.Ordinal);
        var errors = new List<ErrorDetail>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (edit, i) in request.Penalties.Select((e, i) => (e, i)))
        {
            var key = edit.RuleKey ?? "";
            if (!options.ContainsKey(key))
                errors.Add(new ErrorDetail($"penalties[{i}].ruleKey", $"Kịch bản {scenario.Code} không chấm loại lỗi {key}"));
            else if (!seen.Add(key))
                errors.Add(new ErrorDetail($"penalties[{i}].ruleKey", $"Loại lỗi {key} bị lặp"));
            else if (edit.Penalty is { } p && ranges.TryGetValue(key, out var range) && (p < range.MinValue || p > range.MaxValue))
                errors.Add(new ErrorDetail($"penalties[{i}].penalty", $"Điểm trừ phải từ {range.MinValue} đến {range.MaxValue}")); // MSG-54
        }
        if (errors.Count > 0)
            throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ") { Details = errors };

        // Bằng mặc định hệ thống thì không lưu riêng: sau này đổi mặc định ở W-06 thì kịch bản vẫn theo
        var wanted = request.Penalties
            .Where(e => e.Penalty is { } p && (!ranges.TryGetValue(e.RuleKey, out var r) || p != r.DefaultValue))
            .ToDictionary(e => e.RuleKey, e => e.Penalty!.Value, StringComparer.Ordinal);
        var changed = new List<string>();
        foreach (var (key, option) in options)
        {
            var before = (int?)Dec(option, "penalty");
            int? after = wanted.TryGetValue(key, out var p) ? p : null;
            if (before == after) continue;
            if (after is null) option.Remove("penalty");
            else option["penalty"] = after;
            changed.Add(key);
        }
        if (changed.Count > 0)
        {
            scenario.RuleOptions = new JsonArray([.. options.Values]).ToJsonString();
            scenario.UpdatedAt = clock.GetUtcNow();
            audit.Record(actor, AuditActions.ScenarioSaved, "SCENARIO", scenario.Id.ToString(), new { scenario.Code, RulePenalties = changed });
            await Save("Kịch bản", ct);
        }
        return ToDto(scenario);
    }

    public async Task<ScenarioSummaryDto> SetScenarioStatusAsync(Guid actorId, Guid scenarioId, SetActiveStatusRequest request, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var scenario = await LoadScenario(scenarioId, ct);
        if (scenario.Status != request.Status)
        {
            if (request.Status == CatalogStatus.Retired)
            {
                // MSG-66: kịch bản dùng trong bài READY/PUBLISHED không ngừng dùng được
                var count = await catalog.CountApprovedExercisesUsingAsync(scenario.Id, ct);
                if (count > 0)
                    throw new AppException(ErrorCodes.InUse, $"Kịch bản đang dùng trong {count} bài đã duyệt", AppErrorKind.BusinessRule)
                    {
                        Details = [new ErrorDetail("count", count.ToString(CultureInfo.InvariantCulture))],
                    };
            }
            scenario.Status = request.Status;
            scenario.UpdatedAt = clock.GetUtcNow();
            audit.Record(actor, AuditActions.ScenarioSaved, "SCENARIO", scenario.Id.ToString(), new { scenario.Code, Status = scenario.Status.ToString() });
            await Save("Kịch bản", ct);
        }
        return ToSummary(scenario);
    }

    // ───────────────────────────── ánh xạ

    private static VehicleDto ToDto(Vehicle v, string? syllabusCode) =>
        new(v.Id, v.Code, v.Name, v.Category, v.Manufacturer, v.ModelAssetKey, syllabusCode, v.Status)
        {
            Type = v.Type is null ? null : VehicleTypeDto.From(v.Type),
            ModelSource = v.ModelSource,
            Drivable = v.Category.IsDrivable(),
            ThumbnailPath = ThumbnailOf(v),
            DeletedAt = v.DeletedAt,
        };

    private static string? ThumbnailOf(Vehicle v) =>
        v.CurrentModel is { ThumbnailPath: not null } m ? $"/vehicles/{v.Id}/models/{m.Id}/thumbnail" : null;

    private async Task<VehicleDetailDto> ToDetailAsync(Vehicle v, CancellationToken ct)
    {
        var syllabi = await catalog.VehicleSyllabusCodesAsync(ct);
        return new VehicleDetailDto(v.Id, v.Code, v.Name, v.Category, v.Manufacturer, v.ModelAssetKey, syllabi.GetValueOrDefault(v.Id), v.Status,
            ReadList<SpecificationItemDto>(v.Specifications), v.Guidelines,
            [.. v.Components.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).Select(ToDto)], RowVersionOf(v.RowVersion),
            string.IsNullOrWhiteSpace(v.Overview) ? null : JsonSerializer.Deserialize<VehicleOverviewDto>(v.Overview, Json))
        {
            Type = v.Type is null ? null : VehicleTypeDto.From(v.Type),
            ModelSource = v.ModelSource,
            Drivable = v.Category.IsDrivable(),
            CurrentModelId = v.CurrentModelId,
            ThumbnailPath = ThumbnailOf(v),
            DeletedAt = v.DeletedAt,
        };
    }

    private static VehicleComponentDto ToDto(VehicleComponent c) =>
        new(c.Id, c.Code, c.Name, c.Location, c.Zone, c.Function, c.Operation, c.Inspection, c.SafetyNote, c.HighlightKey, c.DisplayOrder, c.Status)
        {
            ParentId = c.ParentId,
            Nodes = VehicleRules.NodesOf(c),
            Anchor = VehicleJson.Read<double[]>(c.Anchor),
        };

    private static ApronMapDto ToDto(ApronMap m)
    {
        var routes = Parse(m.Routes).Select(r => new RouteDto(
            Str(r, "code") ?? "", Str(r, "name") ?? "",
            r?["standCodes"] is JsonArray a ? [.. a.Select(x => x?.GetValue<string>() ?? "")] : [])).ToList();
        var zones = Parse(m.SpeedZones)
            .Select(z => new MapSpeedZoneDto(Str(z, "vehicle") ?? "", Str(z, "zone") ?? "", Dec(z, "limitKmh") ?? 0, Str(z, "source"))).ToList();
        return new ApronMapDto(m.Id, m.Code, m.Name, routes, Codes(m.Stands), Codes(m.StartPoints), zones);
    }

    /// <summary>jsonb rule_options → DTO; chuỗi UPPER_SNAKE như JSON của API.</summary>
    public static IReadOnlyList<ScenarioRuleOptionDto> ReadRuleOptions(string? json) =>
        [.. Parse(json).Select(x =>
        {
            var key = Str(x, "ruleKey") ?? "";
            var t = AGVS.BLL.Modules.Exercises.RuleTemplates.For(key);
            return new ScenarioRuleOptionDto(key,
                Str(x, "requirement") switch { "REQUIRED" => RuleRequirement.Required, "CONDITIONAL" => RuleRequirement.Conditional, _ => RuleRequirement.Optional },
                Str(x, "condition") switch { "NIGHT_OR_WEATHER" => RuleCondition.NightOrWeather, "FAULT" => RuleCondition.Fault, _ => null },
                t.TriggerEvent, t.Detection, DefaultSeverity(key, (int?)Dec(x, "penalty")), t.Feedback, (int?)Dec(x, "penalty"));
        })];

    /// <summary>Mức độ theo điểm trừ của kịch bản (hoặc mặc định score_rules seed) — Web tự suy lại theo điểm đang nhập.</summary>
    private static AGVS.DAL.Entities.Severity DefaultSeverity(string key, int? penalty)
    {
        var rule = ReferenceData.ScoreRules.FirstOrDefault(r => r.RuleKey == key);
        return AGVS.BLL.Modules.Exercises.SeverityScale.Of(penalty ?? rule?.DefaultValue ?? 10, rule?.Critical ?? false);
    }

    /// <summary>Lựa chọn quy tắc áp được cho một stage: bắt buộc + tuỳ chọn, theo điều kiện khi stage có điều kiện đó.</summary>
    public static IEnumerable<ScenarioRuleOptionDto> Applicable(IEnumerable<ScenarioRuleOptionDto> options, bool darkOrWeather, bool hasFault) =>
        options.Where(o => o.Requirement != RuleRequirement.Conditional
            || (o.Condition == RuleCondition.NightOrWeather && darkOrWeather)
            || (o.Condition == RuleCondition.Fault && hasFault));

    private static ScenarioSummaryDto ToSummary(Scenario s) =>
        new(s.Id, s.Code, s.Name, s.ExerciseGroup, s.VehicleId, s.Vehicle.Code, s.Map.Code, s.Status, s.UpdatedAt, Edition(s.Syllabus))
        {
            EstimatedMinutes = s.EstimatedMinutes,
        };

    /// <summary>"VJC-VJAA-M-096 · Ban hành 03 / Sửa đổi 00 · 13/03/2026" — kịch bản theo bản giáo trình nào (null khi chưa nạp quan hệ).</summary>
    private static string? Edition(Syllabus? s) =>
        s is null ? null : $"{s.Code} · {AGVS.BLL.Modules.Manuals.ManualService.EditionLabel(s)}";

    private static ScenarioDto ToDto(Scenario s)
    {
        var objectives = s.Objectives.OrderBy(o => o.ObjectiveOrder).ToList();
        var tolerances = ParseObject(s.CompletionTolerances);
        var overrides = tolerances?["speedZones"] is JsonArray z
            ? z.ToDictionary(x => Str(x, "zoneCode") ?? "", x => Dec(x, "limitKmh") ?? 0)
            : [];
        var zones = SystemZones(s.Map, s.Vehicle.Code)
            .Select(kv => new SpeedZoneDto(kv.Key, Math.Min(kv.Value, overrides.GetValueOrDefault(kv.Key, kv.Value)))).ToList();
        var apron = JsonDocument.Parse(string.IsNullOrWhiteSpace(s.ApronTraffic) ? "null" : s.ApronTraffic).RootElement;

        return new ScenarioDto(s.Id, s.Code, s.Name, s.ExerciseGroup, s.VehicleId, s.Vehicle.Code, s.Map.Code, s.Status, s.UpdatedAt,
            s.Description, s.Syllabus.Code, s.ManualSection, s.ManualPages,
            // Tuyến, điểm xuất phát của kịch bản lấy từ mục tiêu (BE-02 phần 2 seed); chưa có bước thì rỗng
            [.. objectives.Select(o => Str(ParseObject(o.Parameters), "routeCode")).OfType<string>().Distinct()],
            [.. objectives.Select(o => Str(ParseObject(o.Parameters), "startPointCode")).OfType<string>().Distinct()],
            [.. objectives.Select(o =>
            {
                var p = ParseObject(o.Parameters);
                return new ScenarioObjectiveDto(o.ObjectiveOrder, o.ObjectiveType, Str(p, "targetCode"), Dec(p, "toleranceM"), Dec(p, "maxSpeedKmh"), Dec(p, "headingToleranceDeg"));
            })],
            [.. objectives.SelectMany(o => o.Steps.Select(st => (o, st))).OrderBy(x => x.st.StepOrder)
                .Select(x => new ScenarioStepDto(x.st.StepOrder, x.o.ObjectiveOrder, x.st.Instruction, x.st.ManualReference, x.st.HighlightKey, x.st.Mandatory, x.st.CheckKey))],
            zones,
            new CompletionTolerancesDto(Dec(tolerances, "positionM"), Dec(tolerances, "headingDeg")),
            apron.ValueKind is JsonValueKind.Object ? apron.Clone() : null,
            ReadFaults(s.FaultOptions),
            ReadRuleOptions(s.RuleOptions),
            RowVersionOf(s.RowVersion), Edition(s.Syllabus),
            AGVS.BLL.Modules.Exercises.StageContinuity.Read(s.StateVariants))
        {
            EstimatedMinutes = s.EstimatedMinutes,
        };
    }

    // ───────────────────────────── jsonb

    /// <summary>Giới hạn hệ thống theo vùng của một xe (maps.speed_zones, SRS 3.5.4).</summary>
    private static Dictionary<string, decimal> SystemZones(ApronMap map, string vehicleCode) =>
        Parse(map.SpeedZones).Where(z => Str(z, "vehicle") == vehicleCode)
            .ToDictionary(z => Str(z, "zone") ?? "", z => Dec(z, "limitKmh") ?? 0);

    /// <summary>
    /// fault_options lưu dạng của seed và Unity: { code, trigger: { type: TIME|STEP|ROUTE, value }, maxReactionSec };
    /// API trả dạng hợp đồng { faultCode, defaultTrigger: { kind, seconds|stepOrder|routePositionCode }, maxReactionSec }.
    /// </summary>
    private static List<ScenarioFaultOptionDto> ReadFaults(string json) =>
        [.. Parse(json).Select(f =>
        {
            var t = f?["trigger"];
            var trigger = Str(t, "type") switch
            {
                "STEP" => new TriggerDto(TriggerKind.StepReached, StepOrder: (int?)Dec(t, "value")),
                "ROUTE" => new TriggerDto(TriggerKind.RoutePosition, RoutePositionCode: Str(t, "value")),
                _ => new TriggerDto(TriggerKind.TimeSinceStageStart, Seconds: Dec(t, "value")),
            };
            return new ScenarioFaultOptionDto(Str(f, "code") ?? "", trigger, (int?)Dec(f, "maxReactionSec"));
        })];

    private static string WriteFaults(IEnumerable<ScenarioFaultOptionDto> options) =>
        new JsonArray([.. options.Select(o => (JsonNode)new JsonObject
        {
            ["code"] = o.FaultCode,
            ["trigger"] = o.DefaultTrigger.Kind switch
            {
                TriggerKind.StepReached => new JsonObject { ["type"] = "STEP", ["value"] = o.DefaultTrigger.StepOrder },
                TriggerKind.RoutePosition => new JsonObject { ["type"] = "ROUTE", ["value"] = o.DefaultTrigger.RoutePositionCode },
                _ => new JsonObject { ["type"] = "TIME", ["value"] = o.DefaultTrigger.Seconds },
            },
            ["maxReactionSec"] = o.MaxReactionSec ?? 5,
        })]).ToJsonString();

    /// <summary>
    /// completion_tolerances giữ cả vùng tốc độ riêng của kịch bản (ERD không có cột speed_zones ở scenarios — chỉ ở maps).
    /// </summary>
    private static string WriteTolerances(CompletionTolerancesDto? t, IEnumerable<SpeedZoneDto> zones) =>
        new JsonObject
        {
            ["positionM"] = t?.PositionM,
            ["headingDeg"] = t?.HeadingDeg,
            ["speedZones"] = new JsonArray([.. zones.Select(z => (JsonNode)new JsonObject { ["zoneCode"] = z.ZoneCode, ["limitKmh"] = z.LimitKmh })]),
        }.ToJsonString();

    private static List<T> ReadList<T>(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<List<T>>(string.IsNullOrWhiteSpace(json) ? "[]" : json, Json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static List<JsonNode?> Parse(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonNode.Parse(json) is JsonArray a ? [.. a] : [];

    private static JsonObject? ParseObject(string? json) =>
        string.IsNullOrWhiteSpace(json) ? null : JsonNode.Parse(json) as JsonObject;

    private static List<string> Codes(string json) =>
        [.. Parse(json).Select(x => x is JsonValue ? x.GetValue<string>() : Str(x, "code") ?? "")];

    private static string? Str(JsonNode? node, string name) =>
        node?[name] is JsonValue v && v.TryGetValue<string>(out var s) ? s : null;

    private static decimal? Dec(JsonNode? node, string name) =>
        node?[name] is JsonValue v && v.TryGetValue<decimal>(out var d) ? d : null;

    private static string Num(decimal d) => d.ToString("0.##", CultureInfo.InvariantCulture);

    // ───────────────────────────── tiện ích

    private static void Apply(VehicleComponent c, VehicleComponentInput input)
    {
        c.Code = Blank(input.Code);
        c.Name = input.Name.Trim();
        c.Zone = input.Zone;
        c.Location = (input.Location ?? "").Trim();
        c.Function = (input.Function ?? "").Trim();
        c.Operation = Blank(input.Operation);
        c.Inspection = Blank(input.Inspection);
        c.SafetyNote = Blank(input.SafetyNote);
        c.DisplayOrder = (short)input.DisplayOrder;
    }

    private static void ApplyText(VehicleComponent c, VehicleComponentInput input)
    {
        c.Name = input.Name.Trim();
        c.Location = (input.Location ?? "").Trim();
        c.Function = (input.Function ?? "").Trim();
        c.Operation = Blank(input.Operation);
        c.Inspection = Blank(input.Inspection);
        c.SafetyNote = Blank(input.SafetyNote);
    }

    private async Task EnsureHighlightKeyFree(Guid vehicleId, string key, Guid? exceptId, CancellationToken ct)
    {
        // MSG-08: highlight key duy nhất trong một xe
        if (await catalog.HighlightKeyInUseAsync(vehicleId, key, exceptId, ct))
            throw new AppException(ErrorCodes.Duplicate, $"Highlight key {key} đã dùng cho bộ phận khác của xe", AppErrorKind.Conflict)
            {
                Details = [new ErrorDetail("highlightKey", $"{key} đã tồn tại")],
            };
    }

    private async Task<User> LoadActor(Guid id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Phiên đăng nhập không hợp lệ", AppErrorKind.Unauthorized);

    private async Task<Vehicle> LoadVehicle(Guid id, bool withComponents, CancellationToken ct) =>
        await catalog.GetVehicleAsync(id, withComponents, ct) ?? throw NotFound("Không tìm thấy xe");

    private async Task<VehicleComponent> LoadComponent(Guid vehicleId, Guid componentId, CancellationToken ct) =>
        await catalog.GetComponentAsync(vehicleId, componentId, ct) ?? throw NotFound("Không tìm thấy bộ phận");

    private async Task<Scenario> LoadScenario(Guid id, CancellationToken ct) =>
        await catalog.GetScenarioAsync(id, ct) ?? throw NotFound("Không tìm thấy kịch bản");

    private async Task Save(string what, CancellationToken ct)
    {
        try
        {
            await uow.SaveChangesAsync(ct);
        }
        catch (ConcurrencyConflictException)
        {
            throw Concurrent(what);
        }
        // Duy 09/12: lưu xong mới báo Unity đang mở tải lại (xe, bộ phận, kịch bản đều nằm trong /client/content)
        changes?.Publish("catalog");
    }

    private static string RowVersionOf(uint v) => v.ToString(CultureInfo.InvariantCulture);

    private static void EnsureRowVersion(uint current, string rowVersion, string what)
    {
        if (!string.Equals(RowVersionOf(current), rowVersion.Trim(), StringComparison.Ordinal)) throw Concurrent(what);
    }

    private static AppException Concurrent(string what) =>
        new(ErrorCodes.ConcurrentEdit, $"{what} đã bị người khác sửa, tải lại rồi thử lại", AppErrorKind.Conflict);

    private static AppException NotFound(string message) => new(ErrorCodes.NotFound, message, AppErrorKind.NotFound);

    private static string? Blank(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
