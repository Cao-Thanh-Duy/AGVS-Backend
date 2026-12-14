using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Client;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using FluentValidation;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AGVS.BLL.Modules.Vehicles;

/// <summary>
/// Thêm phương tiện mới bằng dữ liệu (hội đồng 12/12 điểm 2, contract.54): Training Manager tạo bản nháp, tải GLB, xếp cây bộ phận, soạn hoạt động,
/// rồi tự đưa vào sử dụng. Unity nhận ở <c>/client/content.customVehicles</c>. Sửa chữ và từng bộ phận vẫn ở CatalogService.
/// </summary>
public interface IVehicleAuthoringService
{
    Task<IReadOnlyList<VehicleTypeDto>> ListTypesAsync(CancellationToken ct = default);
    Task<VehicleTypeDto> CreateTypeAsync(Guid actorId, VehicleTypeInput input, CancellationToken ct = default);
    Task<IReadOnlyList<ActionTypeDto>> ListActionTypesAsync(CancellationToken ct = default);

    /// <summary>Tạo bản nháp, trả Id.</summary>
    Task<Guid> CreateAsync(Guid actorId, CreateVehicleRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid actorId, Guid vehicleId, CancellationToken ct = default);
    Task<VehicleReadinessDto> CheckAsync(Guid vehicleId, CancellationToken ct = default);
    Task PublishAsync(Guid actorId, Guid vehicleId, CancellationToken ct = default);

    Task<IReadOnlyList<VehicleModelDto>> ListModelsAsync(Guid vehicleId, CancellationToken ct = default);
    Task<VehicleModelDto> UploadModelAsync(Guid actorId, Guid vehicleId, string fileName, Stream content, CancellationToken ct = default);
    Task<VehicleModelDto> ActivateModelAsync(Guid actorId, Guid vehicleId, Guid modelId, ActivateModelRequest request, CancellationToken ct = default);
    Task DeleteModelAsync(Guid actorId, Guid vehicleId, Guid modelId, CancellationToken ct = default);
    Task SetThumbnailAsync(Guid actorId, Guid vehicleId, Guid modelId, Stream content, CancellationToken ct = default);
    /// <summary>File GLB hoặc ảnh đại diện; người không soạn được (<paramref name="canEdit"/> false) không lấy được file của bản nháp.</summary>
    Task<VehicleModelFile?> GetFileAsync(Guid vehicleId, Guid modelId, bool thumbnail, bool canEdit, CancellationToken ct = default);

    Task MoveComponentsAsync(Guid actorId, Guid vehicleId, ComponentTreeRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<ComponentActionDto>> ListActionsAsync(Guid vehicleId, CancellationToken ct = default);
    Task<ComponentActionDto> CreateActionAsync(Guid actorId, Guid vehicleId, Guid componentId, ComponentActionInput input, CancellationToken ct = default);
    Task<ComponentActionDto> UpdateActionAsync(Guid actorId, Guid vehicleId, Guid actionId, ComponentActionInput input, CancellationToken ct = default);
    Task<ComponentActionDto> SetActionStatusAsync(Guid actorId, Guid vehicleId, Guid actionId, SetActiveStatusRequest request, CancellationToken ct = default);
    Task DeleteActionAsync(Guid actorId, Guid vehicleId, Guid actionId, CancellationToken ct = default);

    Task<IReadOnlyList<ClientCustomVehicleDto>> ListForClientAsync(CancellationToken ct = default);
}

public sealed class VehicleAuthoringService(
    IVehicleAuthoringRepository repo,
    IUserRepository users,
    IUnitOfWork uow,
    IAuditTrail audit,
    IVehicleModelStorage storage,
    IOptions<VehicleModelOptions> options,
    IValidator<CreateVehicleRequest> createValidator,
    IValidator<VehicleTypeInput> typeValidator,
    IValidator<ComponentActionInput> actionValidator,
    TimeProvider clock,
    ILogger<VehicleAuthoringService> logger,
    IContentChangeNotifier? changes = null) : IVehicleAuthoringService
{
    // ───────────────────────────── loại phương tiện, kiểu chuyển động

    public async Task<IReadOnlyList<VehicleTypeDto>> ListTypesAsync(CancellationToken ct = default) =>
        [.. (await repo.ListTypesAsync(ct)).Select(VehicleTypeDto.From)];

    public async Task<VehicleTypeDto> CreateTypeAsync(Guid actorId, VehicleTypeInput input, CancellationToken ct = default)
    {
        await typeValidator.EnsureValidAsync(input, ct);
        var actor = await LoadActor(actorId, ct);
        var code = input.Code.Trim().ToUpperInvariant();
        var name = input.Name.Trim();
        var types = await repo.ListTypesAsync(ct);
        if (types.Any(t => t.Code == code)) throw Duplicate("code", $"Mã loại {code} đã có");
        if (types.Any(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase))) throw Duplicate("name", $"Loại {name} đã có");
        var type = new VehicleType { Code = code, Name = name, Group = input.Group, DisplayOrder = (short)(types.Select(t => (int)t.DisplayOrder).DefaultIfEmpty().Max() + 1) };
        repo.Add(type);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE_TYPE", type.Id.ToString(), new { type.Code, type.Name });
        await Save(null, ct);
        return VehicleTypeDto.From(type);
    }

    public async Task<IReadOnlyList<ActionTypeDto>> ListActionTypesAsync(CancellationToken ct = default) =>
        [.. (await repo.ListActionTypesAsync(ct)).Select(t => new ActionTypeDto(
            t.Id, t.Code, t.Name, t.RequiresNodes, VehicleJson.ReadList<ActionParamDto>(t.ParamSchema), t.MinClientVersion))];

    // ───────────────────────────── phương tiện

    public async Task<Guid> CreateAsync(Guid actorId, CreateVehicleRequest request, CancellationToken ct = default)
    {
        await createValidator.EnsureValidAsync(request, ct);
        var actor = await LoadActor(actorId, ct);
        var type = await repo.GetTypeAsync(request.TypeId, ct) ?? throw Invalid("typeId", "Chọn loại trong danh sách");
        var code = request.Code.Trim().ToUpperInvariant();
        if (await repo.VehicleCodeInUseAsync(code, ct)) throw Duplicate("code", $"Mã {code} đã dùng cho xe hoặc thiết bị khác");
        var vehicle = new Vehicle
        {
            Code = code,
            Name = request.Name.Trim(),
            Category = VehicleKind.Custom,
            TypeId = type.Id,
            Type = type,
            Manufacturer = Blank(request.Manufacturer),
            ModelSource = ModelSource.Uploaded,
            ModelAssetKey = "", // Unity không có prefab cho phương tiện này, dựng từ GLB
            Status = VehicleStatus.Draft,
        };
        repo.Add(vehicle);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, vehicle.Name, Created = true });
        await Save(null, ct);
        return vehicle.Id;
    }

    public async Task DeleteAsync(Guid actorId, Guid vehicleId, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadUploaded(vehicleId, ct);
        if (vehicle.Status != VehicleStatus.Draft)
            throw new AppException(ErrorCodes.InvalidState, $"Chỉ xoá được bản nháp. {VehicleRules.NounOf(vehicle)} đã đưa vào sử dụng thì chọn Ngừng dùng", AppErrorKind.BusinessRule);
        if (vehicle.CurrentModel is not null)
        {
            // vehicles và vehicle_models trỏ lẫn nhau: gỡ một chiều trước thì EF mới xếp được thứ tự xoá
            vehicle.CurrentModel = null;
            vehicle.CurrentModelId = null;
            await Save(null, ct);
        }
        repo.Remove(vehicle);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, vehicle.Name, Deleted = true });
        await Save(null, ct);
        TryDeleteFolder(vehicle.Id.ToString());
    }

    public async Task<VehicleReadinessDto> CheckAsync(Guid vehicleId, CancellationToken ct = default)
    {
        var issues = VehicleRules.Issues(await LoadUploaded(vehicleId, ct));
        return new VehicleReadinessDto(issues.Count == 0, [.. issues.Select(i => new VehicleIssueDto(i.Field, i.Message))]);
    }

    public async Task PublishAsync(Guid actorId, Guid vehicleId, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadUploaded(vehicleId, ct);
        if (vehicle.Status == VehicleStatus.Active) throw new AppException(ErrorCodes.InvalidState, $"{VehicleRules.NounOf(vehicle)} đang được sử dụng", AppErrorKind.BusinessRule);
        VehicleRules.EnsureComplete(VehicleRules.Issues(vehicle));
        vehicle.Status = VehicleStatus.Active;
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, Status = vehicle.Status.ToString() });
        await Save(vehicle, ct);
    }

    // ───────────────────────────── model

    public async Task<IReadOnlyList<VehicleModelDto>> ListModelsAsync(Guid vehicleId, CancellationToken ct = default)
    {
        var vehicle = await LoadUploaded(vehicleId, ct);
        return [.. (await repo.ListModelsAsync(vehicleId, ct)).Select(m => ToDto(m, vehicle))];
    }

    public async Task<VehicleModelDto> UploadModelAsync(Guid actorId, Guid vehicleId, string fileName, Stream content, CancellationToken ct = default)
    {
        var limits = options.Value;
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadUploaded(vehicleId, ct);
        var bytes = await ReadLimited(content, limits.MaxUploadBytes, "Model", ct);
        var info = GlbReader.Read(bytes, limits.MaxTriangles, limits.MaxTextureSize);
        VehicleRules.ThrowIfAny([.. info.Errors.Select(e => new ErrorDetail("file", e))]);

        var previous = await repo.ListModelsAsync(vehicleId, ct);
        var id = Guid.CreateVersion7();
        var model = new VehicleModel
        {
            Id = id,
            VehicleId = vehicle.Id,
            Version = previous.Select(m => m.Version).DefaultIfEmpty().Max() + 1,
            FileName = Path.GetFileName(fileName) is { Length: > 0 and <= 255 } n ? n : "model.glb",
            FilePath = $"{vehicle.Id}/{id}/model.glb",
            Sha256 = Convert.ToHexStringLower(SHA256.HashData(bytes)),
            SizeBytes = bytes.Length,
            TriangleCount = info.TriangleCount,
            Nodes = VehicleJson.Write(info.Nodes),
            Clips = VehicleJson.Write(info.Clips),
            Bounds = VehicleJson.Write(info.Bounds),
            Warnings = VehicleJson.Write(info.Warnings),
            CreatedAt = clock.GetUtcNow(),
            UploadedById = actor.Id,
            UploadedBy = actor,
        };
        await storage.SaveAsync(model.FilePath, bytes, ct);
        try
        {
            repo.Add(model);
            audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, ModelUploaded = model.Version, model.FileName, model.SizeBytes });
            await Save(null, ct);
        }
        catch
        {
            TryDeleteFolder($"{vehicle.Id}/{id}");
            throw;
        }
        // Bản đầu tiên dùng luôn. Từ bản thứ hai người soạn tự bấm chuyển: học viên có thể đang dùng và file mới có thể đổi tên mảnh.
        if (vehicle.CurrentModelId is null)
        {
            vehicle.CurrentModel = model;
            vehicle.CurrentModelId = model.Id;
            await Save(vehicle, ct);
        }
        return ToDto(model, vehicle);
    }

    public async Task<VehicleModelDto> ActivateModelAsync(Guid actorId, Guid vehicleId, Guid modelId, ActivateModelRequest request, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadUploaded(vehicleId, ct);
        var model = await LoadModel(vehicleId, modelId, ct);
        var errors = new List<ErrorDetail>();
        var nodeNames = VehicleRules.NodeNames(model);
        var clipNames = VehicleRules.ClipNames(model);
        var renames = new Dictionary<(ReferenceKind, string), string>();
        foreach (var (r, i) in (request.Renames ?? []).Select((r, i) => (r, i)))
        {
            if (!(r.Kind == ReferenceKind.Node ? nodeNames : clipNames).Contains(r.To)) errors.Add(new ErrorDetail($"renames[{i}].to", $"Model mới không có \"{r.To}\""));
            else if (!renames.TryAdd((r.Kind, r.From), r.To)) errors.Add(new ErrorDetail($"renames[{i}].from", $"\"{r.From}\" bị lặp"));
        }
        VehicleRules.ThrowIfAny(errors);

        // Tính trước, gán sau: còn lỗi thì dữ liệu đang theo dõi không bị đổi dở
        var components = vehicle.Components.ToDictionary(c => c, c => Renamed(VehicleRules.NodesOf(c), renames));
        var owners = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (c, nodes) in components)
            foreach (var n in nodes)
                if (!owners.TryAdd(n, c.Name)) errors.Add(new ErrorDetail("renames", $"Mảnh \"{n}\" bị gán cho cả {owners[n]} và {c.Name}"));
        VehicleRules.ThrowIfAny(errors);

        // Bản nháp cho thiếu (còn soạn tiếp, nút Đưa vào sử dụng vẫn khoá); đã dùng rồi thì phải gán lại đủ
        var missing = Missing(vehicle, nodeNames, clipNames).Where(m => !renames.ContainsKey((m.Kind, m.Name))).ToList();
        if (missing.Count > 0 && vehicle.Status != VehicleStatus.Draft)
            throw new AppException(ErrorCodes.VehicleIncomplete, "Model mới thiếu mảnh hoặc animation đang dùng, gán lại rồi thử lại", AppErrorKind.BusinessRule)
            {
                Details = [.. missing.Select(m => new ErrorDetail(m.Kind == ReferenceKind.Node ? "nodes" : "clips", $"{m.Name}: {string.Join(", ", m.UsedBy)}"))],
            };

        if (renames.Count > 0)
        {
            foreach (var (c, nodes) in components) c.Nodes = VehicleRules.WriteNodes(nodes);
            foreach (var m in vehicle.Components.SelectMany(c => c.Actions).SelectMany(a => a.Steps).SelectMany(s => s.Motions))
            {
                m.Nodes = VehicleRules.WriteNodes(Renamed(VehicleJson.ReadList<string>(m.Nodes), renames));
                if (VehicleRules.ClipOf(m) is not { } clip || !renames.TryGetValue((ReferenceKind.Clip, clip), out var to)) continue;
                var parameters = JsonNode.Parse(m.Params)!.AsObject();
                parameters["clip"] = to;
                m.Params = parameters.ToJsonString();
            }
        }
        vehicle.CurrentModel = model;
        vehicle.CurrentModelId = model.Id;
        foreach (var m in vehicle.Components.SelectMany(c => c.Actions).SelectMany(a => a.Steps).SelectMany(s => s.Motions)) SetClipDuration(m, model);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, ModelActivated = model.Version, Renamed = renames.Count });
        await Save(vehicle, ct);
        return ToDto(model, vehicle);
    }

    private static List<string> Renamed(IEnumerable<string> nodes, Dictionary<(ReferenceKind, string), string> renames) =>
        [.. nodes.Select(n => renames.GetValueOrDefault((ReferenceKind.Node, n), n)).Distinct(StringComparer.Ordinal)];

    public async Task DeleteModelAsync(Guid actorId, Guid vehicleId, Guid modelId, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadUploaded(vehicleId, ct);
        var model = await LoadModel(vehicleId, modelId, ct);
        if (vehicle.CurrentModelId == model.Id) throw new AppException(ErrorCodes.InUse, "Đây là bản model đang dùng, chuyển sang bản khác trước khi xoá", AppErrorKind.BusinessRule);
        repo.Remove(model);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, ModelDeleted = model.Version });
        await Save(null, ct);
        TryDeleteFolder($"{vehicle.Id}/{model.Id}");
    }

    public async Task SetThumbnailAsync(Guid actorId, Guid vehicleId, Guid modelId, Stream content, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadUploaded(vehicleId, ct);
        var model = await LoadModel(vehicleId, modelId, ct);
        var bytes = await ReadLimited(content, options.Value.MaxThumbnailBytes, "Ảnh", ct);
        if (GlbReader.ImageSize(bytes) is not var (w, h) || w is < 16 or > 1024 || h is < 16 or > 1024)
            throw Invalid("file", "Ảnh đại diện phải là PNG hoặc JPEG, mỗi cạnh từ 16 đến 1024 điểm ảnh");
        // Tên theo nội dung nên người đang tải ảnh cũ không nhận file ghi dở; ảnh cũ dọn cùng thư mục của bản model
        var hash = Convert.ToHexStringLower(SHA256.HashData(bytes));
        var path = $"{vehicle.Id}/{model.Id}/thumb-{hash[..16]}{(bytes[0] == 0x89 ? ".png" : ".jpg")}";
        await storage.SaveAsync(path, bytes, ct);
        model.ThumbnailPath = path;
        model.ThumbnailSha256 = hash;
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, Thumbnail = model.Version });
        await Save(vehicle, ct);
    }

    public async Task<VehicleModelFile?> GetFileAsync(Guid vehicleId, Guid modelId, bool thumbnail, bool canEdit, CancellationToken ct = default)
    {
        var model = await repo.GetModelAsync(vehicleId, modelId, ct);
        if (model is null || (!canEdit && model.Vehicle.Status == VehicleStatus.Draft)) return null;
        var relative = thumbnail ? model.ThumbnailPath : model.FilePath;
        if (relative is null || storage.Resolve(relative) is not { } path) return null;
        var type = !thumbnail ? "model/gltf-binary" : relative.EndsWith(".png", StringComparison.Ordinal) ? "image/png" : "image/jpeg";
        return new VehicleModelFile(path, type, thumbnail ? model.ThumbnailSha256! : model.Sha256);
    }

    // ───────────────────────────── cây bộ phận

    public async Task MoveComponentsAsync(Guid actorId, Guid vehicleId, ComponentTreeRequest request, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadUploaded(vehicleId, ct);
        var items = request.Items ?? [];
        var components = vehicle.Components.ToDictionary(c => c.Id);
        // Thiếu hoặc lạ nghĩa là người khác vừa thêm / xoá bộ phận: sắp theo danh sách cũ sẽ ra cây sai
        if (items.Count != components.Count || items.Select(i => i.ComponentId).Distinct().Count() != items.Count || items.Any(i => !components.ContainsKey(i.ComponentId)))
            throw new AppException(ErrorCodes.ConcurrentEdit, "Danh sách bộ phận đã thay đổi, tải lại rồi thử lại", AppErrorKind.Conflict);
        var index = items.Select((x, i) => (x.ComponentId, i)).ToDictionary(x => x.ComponentId, x => x.i);
        VehicleRules.CheckTree(items.ToDictionary(i => i.ComponentId, i => i.ParentId), id => $"items[{index[id]}].parentId");
        foreach (var item in items)
        {
            components[item.ComponentId].ParentId = item.ParentId;
            components[item.ComponentId].DisplayOrder = (short)Math.Clamp(item.DisplayOrder, 0, short.MaxValue);
        }
        VehicleRules.EnsureStillUsable(vehicle);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, ComponentsMoved = items.Count });
        await Save(vehicle, ct);
    }

    // ───────────────────────────── hoạt động

    public async Task<IReadOnlyList<ComponentActionDto>> ListActionsAsync(Guid vehicleId, CancellationToken ct = default) =>
        [.. (await LoadUploaded(vehicleId, ct)).Components.OrderBy(c => c.DisplayOrder).SelectMany(Ordered).Select(ToDto)];

    public async Task<ComponentActionDto> CreateActionAsync(Guid actorId, Guid vehicleId, Guid componentId, ComponentActionInput input, CancellationToken ct = default)
    {
        await actionValidator.EnsureValidAsync(input, ct);
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadUploaded(vehicleId, ct);
        var component = vehicle.Components.FirstOrDefault(c => c.Id == componentId) ?? throw NotFound("Không tìm thấy bộ phận");
        var steps = BuildSteps(vehicle, input, await repo.ListActionTypesAsync(ct));
        var action = new ComponentAction { ComponentId = component.Id, Title = input.Title };
        Apply(action, input);
        repo.Add(action);
        repo.ReplaceSteps(action, steps);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, ActionAdded = action.Title, Component = component.Name });
        await Save(vehicle, ct);
        return ToDto(action);
    }

    public async Task<ComponentActionDto> UpdateActionAsync(Guid actorId, Guid vehicleId, Guid actionId, ComponentActionInput input, CancellationToken ct = default)
    {
        await actionValidator.EnsureValidAsync(input, ct);
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadUploaded(vehicleId, ct);
        var action = FindAction(vehicle, actionId);
        if (RowVersionOf(action) != input.RowVersion?.Trim()) throw Concurrent();
        var steps = BuildSteps(vehicle, input, await repo.ListActionTypesAsync(ct));
        Apply(action, input);
        action.UpdatedAt = clock.GetUtcNow(); // chỉ đổi bước thì dòng hoạt động vẫn phải được ghi để rowVersion tăng
        repo.ReplaceSteps(action, steps);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, ActionUpdated = action.Title });
        await Save(vehicle, ct);
        return ToDto(action);
    }

    public async Task<ComponentActionDto> SetActionStatusAsync(Guid actorId, Guid vehicleId, Guid actionId, SetActiveStatusRequest request, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadUploaded(vehicleId, ct);
        var action = FindAction(vehicle, actionId);
        if (action.Status == request.Status) return ToDto(action);
        action.Status = request.Status;
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, ActionStatus = action.Title, Status = action.Status.ToString() });
        await Save(vehicle, ct);
        return ToDto(action);
    }

    public async Task DeleteActionAsync(Guid actorId, Guid vehicleId, Guid actionId, CancellationToken ct = default)
    {
        var actor = await LoadActor(actorId, ct);
        var vehicle = await LoadUploaded(vehicleId, ct);
        var action = FindAction(vehicle, actionId);
        repo.Remove(action);
        audit.Record(actor, AuditActions.VehicleSaved, "VEHICLE", vehicle.Id.ToString(), new { vehicle.Code, ActionDeleted = action.Title });
        await Save(vehicle, ct);
    }

    private static List<ActionStep> BuildSteps(Vehicle vehicle, ComponentActionInput input, List<ActionType> types)
    {
        if (vehicle.CurrentModel is not { } model) throw new AppException(ErrorCodes.InvalidState, "Tải model 3D lên trước khi soạn hoạt động", AppErrorKind.BusinessRule);
        var nodes = VehicleRules.NodeNames(model);
        var clips = VehicleRules.ClipNames(model);
        var errors = new List<ErrorDetail>();
        var steps = new List<ActionStep>();
        foreach (var (s, i) in input.Steps.Select((s, i) => (s, i)))
        {
            var step = new ActionStep
            {
                StepOrder = (short)(i + 1),
                Caption = s.Caption.Trim(),
                Source = Blank(s.Source),
                Note = Blank(s.Note),
                Camera = s.Camera is null ? null : VehicleJson.Write(s.Camera),
                HoldSec = s.HoldSec ?? 0.8m,
                MinDurationSec = s.MinDurationSec ?? 1.5m,
            };
            foreach (var (m, j) in (s.Motions ?? []).Select((m, j) => (m, j)))
            {
                var at = $"steps[{i}].motions[{j}]";
                if (types.FirstOrDefault(t => t.Code == m.TypeCode) is not { } type)
                {
                    errors.Add(new ErrorDetail($"{at}.typeCode", $"Không có kiểu chuyển động {m.TypeCode}"));
                    continue;
                }
                var targets = (m.Nodes ?? []).Select(n => n?.Trim() ?? "").Where(n => n.Length > 0).Distinct(StringComparer.Ordinal).ToList();
                if (targets.Count == 0 && type.RequiresNodes) errors.Add(new ErrorDetail($"{at}.nodes", "Chọn ít nhất một mảnh"));
                errors.AddRange(targets.Where(n => !nodes.Contains(n)).Select(n => new ErrorDetail($"{at}.nodes", $"Model không có mảnh \"{n}\"")));
                var motion = new StepMotion
                {
                    StepId = step.Id,
                    MotionOrder = (short)(j + 1),
                    ActionTypeId = type.Id,
                    ActionType = type,
                    Nodes = VehicleRules.WriteNodes(targets),
                    Params = MotionParams.Normalize(VehicleJson.ReadList<ActionParamDto>(type.ParamSchema), m.Params, clips, $"{at}.params", errors),
                    DelaySec = m.DelaySec,
                    DurationSec = m.DurationSec,
                    Role = m.Role,
                };
                SetClipDuration(motion, model);
                step.Motions.Add(motion);
            }
            steps.Add(step);
        }
        VehicleRules.ThrowIfAny(errors);
        return steps;
    }

    /// <summary>Animation có sẵn: thời lượng lấy từ file và tốc độ, không theo số người soạn gõ.</summary>
    private static void SetClipDuration(StepMotion motion, VehicleModel model)
    {
        if (VehicleRules.ClipOf(motion) is not { } name || VehicleJson.ReadList<GlbClip>(model.Clips).FirstOrDefault(c => c.Name == name) is not { } clip) return;
        var speed = JsonNode.Parse(motion.Params)?["speed"]?.GetValue<double>() ?? 1;
        motion.DurationSec = Math.Round((decimal)(clip.DurationSec / speed), 2);
    }

    // ───────────────────────────── gói cho Unity

    public async Task<IReadOnlyList<ClientCustomVehicleDto>> ListForClientAsync(CancellationToken ct = default)
    {
        var result = new List<ClientCustomVehicleDto>();
        foreach (var id in await repo.ListActiveUploadedIdsAsync(ct))
            if (await repo.GetFullAsync(id, ct) is { CurrentModel: { } model } v)
                result.Add(ToClient(v, model));
        return result;
    }

    private static ClientCustomVehicleDto ToClient(Vehicle v, VehicleModel m)
    {
        var shown = VehicleRules.ShownComponents(v.Components);
        var keys = shown.ToDictionary(c => c.Id, c => c.HighlightKey);
        var nodes = VehicleRules.NodeNames(m);
        var clips = VehicleRules.ClipNames(m);
        // Hoạt động dùng lại sau khi đổi model có thể trỏ tới mảnh đã mất: bỏ khỏi gói để Unity không chạy nửa vời
        bool Playable(ComponentAction a) => a.Status == CatalogStatus.Active && a.Steps.SelectMany(s => s.Motions)
            .All(x => VehicleJson.ReadList<string>(x.Nodes).All(nodes.Contains) && (VehicleRules.ClipOf(x) is not { } clip || clips.Contains(clip)));
        var ordered = new List<VehicleComponent>();
        void Add(Guid? parent)
        {
            foreach (var c in shown.Where(c => c.ParentId == parent))
            {
                ordered.Add(c);
                Add(c.Id);
            }
        }
        Add(null);
        var minVersion = ordered.SelectMany(c => c.Actions).Where(Playable).SelectMany(a => a.Steps).SelectMany(s => s.Motions)
            .Select(x => Version.TryParse(x.ActionType.MinClientVersion, out var n) ? n : null).Max();
        return new ClientCustomVehicleDto(v.Id, v.Code, v.Name, v.Type.Name, v.Type.Group, v.Manufacturer,
            VehicleJson.ReadList<SpecificationItemDto>(v.Specifications), VehicleJson.Read<VehicleOverviewDto>(v.Overview), minVersion?.ToString() ?? "",
            new ClientVehicleModelDto(m.Id, m.Version, m.Sha256, m.SizeBytes, m.TriangleCount, $"/vehicles/{v.Id}/models/{m.Id}/file",
                m.ThumbnailPath is null ? "" : $"/vehicles/{v.Id}/models/{m.Id}/thumbnail", m.ThumbnailSha256 ?? "", BoundsOf(m)),
            [.. ordered.Select(c => new ClientVehicleComponentDto(c.HighlightKey, c.ParentId is { } p ? keys[p] : "", c.Name, c.Location, c.Zone, c.Function,
                c.Operation, c.Inspection, c.SafetyNote, VehicleRules.NodesOf(c),
                [.. Ordered(c).Where(Playable).Select(a => new ClientComponentActionDto(a.Id, a.Title, a.Source, a.DataNote,
                    [.. a.Steps.OrderBy(s => s.StepOrder).Select(ToClient)]))]))]);
    }

    private static ClientActionStepDto ToClient(ActionStep s)
    {
        var camera = VehicleJson.Read<CameraDto>(s.Camera);
        return new ClientActionStepDto(s.Caption, s.Source, s.Note, camera is not null, camera ?? new CameraDto([0, 0, 0], [0, 0, 0]), s.HoldSec, s.MinDurationSec,
            [.. s.Motions.OrderBy(x => x.MotionOrder).Select(x => new ClientStepMotionDto(
                x.ActionType.Code, VehicleJson.ReadList<string>(x.Nodes), MotionParams.ForClient(x.Params), x.DelaySec, x.DurationSec, x.Role))]);
    }

    // ───────────────────────────── ánh xạ

    private static VehicleModelDto ToDto(VehicleModel m, Vehicle vehicle) =>
        new(m.Id, m.Version, vehicle.CurrentModelId == m.Id, m.FileName, m.SizeBytes, m.Sha256, m.TriangleCount, VehicleJson.ReadList<GlbNode>(m.Nodes),
            VehicleJson.ReadList<GlbClip>(m.Clips), BoundsOf(m), VehicleJson.ReadList<string>(m.Warnings), m.ThumbnailPath is not null, m.CreatedAt, m.UploadedBy.FullName)
        {
            Missing = Missing(vehicle, VehicleRules.NodeNames(m), VehicleRules.ClipNames(m)),
        };

    private static GlbBounds BoundsOf(VehicleModel m) => VehicleJson.Read<GlbBounds>(m.Bounds) ?? new GlbBounds([0, 0, 0], [0, 0, 0]);

    /// <summary>Tên mảnh / animation dữ liệu đang trỏ tới (kể cả phần ngừng dùng, để dùng lại không hỏng) mà model không có.</summary>
    private static List<MissingReferenceDto> Missing(Vehicle vehicle, HashSet<string> nodes, HashSet<string> clips)
    {
        var used = new List<(ReferenceKind Kind, string Name, string By)>();
        foreach (var c in vehicle.Components)
        {
            used.AddRange(VehicleRules.NodesOf(c).Select(n => (ReferenceKind.Node, n, c.Name)));
            foreach (var a in c.Actions)
                foreach (var m in a.Steps.SelectMany(s => s.Motions))
                {
                    used.AddRange(VehicleJson.ReadList<string>(m.Nodes).Select(n => (ReferenceKind.Node, n, $"{c.Name} › {a.Title}")));
                    if (VehicleRules.ClipOf(m) is { } clip) used.Add((ReferenceKind.Clip, clip, $"{c.Name} › {a.Title}"));
                }
        }
        return [.. used.Where(u => !(u.Kind == ReferenceKind.Node ? nodes : clips).Contains(u.Name))
            .GroupBy(u => (u.Kind, u.Name)).Select(g => new MissingReferenceDto(g.Key.Kind, g.Key.Name, [.. g.Select(x => x.By).Distinct()]))];
    }

    private static IEnumerable<ComponentAction> Ordered(VehicleComponent c) => c.Actions.OrderBy(a => a.DisplayOrder).ThenBy(a => a.Title, StringComparer.Ordinal);

    private static ComponentActionDto ToDto(ComponentAction a) =>
        new(a.Id, a.ComponentId, a.Title, a.Source, a.DataNote, a.DisplayOrder, a.Status,
            [.. a.Steps.OrderBy(s => s.StepOrder).Select(s => new ActionStepDto(s.Caption, s.Source, s.Note, VehicleJson.Read<CameraDto>(s.Camera), s.HoldSec, s.MinDurationSec,
                [.. s.Motions.OrderBy(m => m.MotionOrder).Select(m => new StepMotionDto(
                    m.ActionType.Code, VehicleJson.ReadList<string>(m.Nodes), JsonSerializer.Deserialize<JsonElement>(m.Params), m.DelaySec, m.DurationSec, m.Role))]))],
            RowVersionOf(a));

    private static void Apply(ComponentAction a, ComponentActionInput input)
    {
        a.Title = input.Title.Trim();
        a.Source = Blank(input.Source);
        a.DataNote = Blank(input.DataNote);
        a.DisplayOrder = (short)input.DisplayOrder;
    }

    // ───────────────────────────── tiện ích

    private static async Task<byte[]> ReadLimited(Stream content, long max, string what, CancellationToken ct)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[1 << 16];
        int read;
        while ((read = await content.ReadAsync(chunk, ct)) > 0)
        {
            if (buffer.Length + read > max)
                throw Invalid("file", $"{what} quá lớn, tối đa {(max / 1048576d).ToString("0.#", CultureInfo.GetCultureInfo("vi-VN"))} MB");
            buffer.Write(chunk, 0, read);
        }
        return buffer.Length > 0 ? buffer.ToArray() : throw Invalid("file", "File rỗng");
    }

    /// <summary>Dọn file là việc phụ: dữ liệu đã lưu xong thì không báo lỗi cho người dùng vì ổ đĩa.</summary>
    private void TryDeleteFolder(string folder)
    {
        try
        {
            storage.DeleteFolder(folder);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(e, "Không xoá được thư mục model {Folder}", folder);
        }
    }

    private static ComponentAction FindAction(Vehicle vehicle, Guid actionId) =>
        vehicle.Components.SelectMany(c => c.Actions).FirstOrDefault(a => a.Id == actionId) ?? throw NotFound("Không tìm thấy hoạt động");

    private async Task<User> LoadActor(Guid id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Phiên đăng nhập không hợp lệ", AppErrorKind.Unauthorized);

    private async Task<Vehicle> LoadUploaded(Guid id, CancellationToken ct)
    {
        var vehicle = await repo.GetFullAsync(id, ct) ?? throw NotFound("Không tìm thấy xe hoặc thiết bị");
        return vehicle.ModelSource == ModelSource.Uploaded ? vehicle
            : throw new AppException(ErrorCodes.InvalidState, $"Model và hoạt động của {VehicleRules.NounOf(vehicle).ToLowerInvariant()} này nằm sẵn trong bản mô phỏng, không sửa được trên Portal", AppErrorKind.BusinessRule);
    }

    private async Task<VehicleModel> LoadModel(Guid vehicleId, Guid modelId, CancellationToken ct) =>
        await repo.GetModelAsync(vehicleId, modelId, ct) ?? throw NotFound("Không tìm thấy bản model");

    /// <param name="affects">Phương tiện có thể đang hiện ở Unity; null hoặc bản nháp thì không cần báo tải lại.</param>
    private async Task Save(Vehicle? affects, CancellationToken ct)
    {
        try
        {
            await uow.SaveChangesAsync(ct);
        }
        catch (ConcurrencyConflictException)
        {
            throw Concurrent();
        }
        catch (UniqueViolationException)
        {
            throw new AppException(ErrorCodes.Duplicate, "Dữ liệu vừa được người khác thêm, tải lại rồi thử lại", AppErrorKind.Conflict);
        }
        if (affects is { Status: not VehicleStatus.Draft }) changes?.Publish("catalog");
    }

    private static string RowVersionOf(ComponentAction a) => a.RowVersion.ToString(CultureInfo.InvariantCulture);

    private static AppException Concurrent() => new(ErrorCodes.ConcurrentEdit, "Dữ liệu đã bị người khác sửa, tải lại rồi thử lại", AppErrorKind.Conflict);
    private static AppException NotFound(string message) => new(ErrorCodes.NotFound, message, AppErrorKind.NotFound);
    private static AppException Duplicate(string field, string message) => new(ErrorCodes.Duplicate, message, AppErrorKind.Conflict) { Details = [new ErrorDetail(field, message)] };
    private static AppException Invalid(string field, string message) => new(ErrorCodes.ValidationFailed, message) { Details = [new ErrorDetail(field, message)] };
    private static string? Blank(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
