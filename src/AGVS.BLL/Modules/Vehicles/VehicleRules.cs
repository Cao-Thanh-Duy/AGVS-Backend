using System.Text.Json.Nodes;

using AGVS.BLL.Common;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Vehicles;

/// <summary>Luật của phương tiện tải lên (contract.54), hàm thuần dùng chung cho CatalogService và VehicleAuthoringService.</summary>
public static class VehicleRules
{
    /// <summary>Cụm → bộ phận → chi tiết: đủ cho màn Tìm hiểu xe, sâu hơn thì danh sách bên trái khó đọc.</summary>
    public const int MaxDepth = 3;
    public const int MaxComponents = 200;

    /// <summary>"Xe" hay "Thiết bị" theo nhóm của loại (Duy 15/12) — hai tab ở Portal W-04 và Unity S-02.</summary>
    public static string NounOf(Vehicle vehicle) => vehicle.Type?.Group == VehicleGroup.Equipment ? "Thiết bị" : "Xe";

    /// <summary>Phương tiện trong thùng rác (contract.59) phải khôi phục trước khi dùng lại hay đưa vào sử dụng.</summary>
    public static void EnsureNotTrashed(Vehicle vehicle)
    {
        if (vehicle.DeletedAt is not null)
            throw new AppException(ErrorCodes.InvalidState, $"{NounOf(vehicle)} đang ở thùng rác, khôi phục trước", AppErrorKind.BusinessRule);
    }

    private static string MissingTexts(string? location, string? function) =>
        string.Join(", ", new[] { string.IsNullOrWhiteSpace(location) ? "vị trí" : null, string.IsNullOrWhiteSpace(function) ? "chức năng" : null }.OfType<string>());

    /// <summary>
    /// Vị trí, chức năng của bộ phận là chữ học viên đọc nên bắt buộc khi đang dùng. Bản nháp và lúc ngừng dùng để trống được cho soạn nhanh
    /// (contract.55, Duy 15/12); bộ phận đang ẩn với học viên cũng vậy (Duy 18/12). Lúc đưa vào sử dụng / bật bộ phận kiểm lại ở <see cref="ComponentIssues"/>.
    /// </summary>
    public static void EnsureTexts(Vehicle vehicle, string? location, string? function, VehicleComponent? component = null)
    {
        if (vehicle.ModelSource == ModelSource.Uploaded && vehicle.Status != VehicleStatus.Active) return;
        if (vehicle.ModelSource == ModelSource.Uploaded && component is not null && !ShownComponents(vehicle.Components).Contains(component)) return;
        if (component is not null && IsGroup(component, vehicle.Components)) return;
        var errors = new List<ErrorDetail>();
        if (string.IsNullOrWhiteSpace(location)) errors.Add(new ErrorDetail("location", "Nhập vị trí"));
        if (string.IsNullOrWhiteSpace(function)) errors.Add(new ErrorDetail("function", "Nhập chức năng"));
        ThrowIfAny(errors);
    }

    public static HashSet<string> NodeNames(VehicleModel? model) => [.. VehicleJson.ReadList<GlbNode>(model?.Nodes).Select(n => n.Name)];

    public static HashSet<string> ClipNames(VehicleModel? model) => [.. VehicleJson.ReadList<GlbClip>(model?.Clips).Select(c => c.Name)];

    public static IReadOnlyList<string> NodesOf(VehicleComponent component) => VehicleJson.ReadList<string>(component.Nodes);

    public static string WriteNodes(IEnumerable<string> nodes) => VehicleJson.Write(nodes);

    /// <summary>Mảnh gán cho bộ phận phải có trong model đang dùng và chưa thuộc bộ phận khác (bấm vào mảnh phải ra đúng một bộ phận).</summary>
    public static List<string> CheckNodes(Vehicle vehicle, IReadOnlyList<string>? input, Guid? componentId)
    {
        var nodes = (input ?? []).Select(n => n?.Trim() ?? "").Where(n => n.Length > 0).Distinct(StringComparer.Ordinal).ToList();
        if (nodes.Count == 0) return nodes;
        var known = NodeNames(vehicle.CurrentModel);
        var owners = vehicle.Components.Where(c => c.Id != componentId)
            .SelectMany(c => NodesOf(c).Select(n => (Node: n, c.Name))).GroupBy(x => x.Node, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First().Name, StringComparer.Ordinal);
        var errors = new List<ErrorDetail>();
        foreach (var (node, i) in nodes.Select((n, i) => (n, i)))
        {
            if (!known.Contains(node)) errors.Add(new ErrorDetail($"nodes[{i}]", $"Model không có mảnh \"{node}\""));
            else if (owners.TryGetValue(node, out var owner)) errors.Add(new ErrorDetail($"nodes[{i}]", $"Mảnh \"{node}\" đã gán cho bộ phận {owner}"));
        }
        ThrowIfAny(errors);
        return nodes;
    }

    /// <summary>Kiểm quan hệ cha con: cha phải có, không vòng tròn, không sâu quá <see cref="MaxDepth"/>.</summary>
    public static void CheckTree(IReadOnlyDictionary<Guid, Guid?> parents, Func<Guid, string> field)
    {
        var errors = new List<ErrorDetail>();
        foreach (var id in parents.Keys)
        {
            var depth = 1;
            var seen = new HashSet<Guid> { id };
            for (var parent = parents[id]; parent is { } p; parent = parents[p])
            {
                var problem = !parents.ContainsKey(p) ? "Bộ phận cha không thuộc xe hoặc thiết bị này"
                    : !seen.Add(p) ? "Bộ phận không thể nằm trong chính nó"
                    : ++depth > MaxDepth ? $"Cây bộ phận tối đa {MaxDepth} cấp" : null;
                if (problem is null) continue;
                errors.Add(new ErrorDetail(field(id), problem));
                break;
            }
        }
        ThrowIfAny(errors);
    }

    /// <summary>
    /// Bộ phận nhóm: không gán mảnh riêng, chỉ gom bộ phận con (vd. Bánh xe gồm 4 bánh). Học viên tương tác với bộ phận con nên nhóm
    /// không bắt vị trí, chức năng; Unity không vẽ chấm cho nhóm (Hoàng 19/12).
    /// </summary>
    public static bool IsGroup(VehicleComponent component, IEnumerable<VehicleComponent> components) =>
        NodesOf(component).Count == 0 && components.Any(c => c.ParentId == component.Id);

    /// <summary>Bộ phận học viên thấy: đang dùng và mọi cấp cha cũng đang dùng.</summary>
    public static List<VehicleComponent> ShownComponents(IEnumerable<VehicleComponent> components)
    {
        var all = components.ToDictionary(c => c.Id);
        bool Shown(VehicleComponent component)
        {
            VehicleComponent? at = component;
            for (var depth = 0; at is not null && depth < MaxDepth; depth++)
            {
                if (at.Status != CatalogStatus.Active) return false;
                at = at.ParentId is { } p ? all.GetValueOrDefault(p) : null;
            }
            return true;
        }
        return [.. all.Values.Where(Shown).OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name, StringComparer.Ordinal)];
    }

    /// <summary>Điều kiện để học viên mở được: có model, có bộ phận đang dùng, bộ phận nào cũng có vị trí, chức năng và có hình (của mình hoặc của con).</summary>
    public static List<ErrorDetail> ComponentIssues(Vehicle vehicle)
    {
        var issues = new List<ErrorDetail>();
        if (vehicle.CurrentModel is null) issues.Add(new ErrorDetail("model", "Chưa có model 3D"));
        var shown = ShownComponents(vehicle.Components);
        if (shown.Count == 0) issues.Add(new ErrorDetail("components", "Chưa bật bộ phận nào cho học viên xem"));
        var known = NodeNames(vehicle.CurrentModel);
        // Con có hình thì cha (chỉ để gom nhóm) cũng coi là có hình; mỗi lượt đẩy lên một cấp
        var withShape = shown.Where(c => NodesOf(c).Count > 0).Select(c => c.Id).ToHashSet();
        for (var level = 1; level < MaxDepth; level++)
            foreach (var parent in shown.Where(c => withShape.Contains(c.Id)).Select(c => c.ParentId).OfType<Guid>().ToList()) withShape.Add(parent);
        foreach (var c in shown)
        {
            if (!IsGroup(c, vehicle.Components) && MissingTexts(c.Location, c.Function) is { Length: > 0 } missing) issues.Add(new ErrorDetail($"components.{c.Id}", $"{c.Name}: chưa có {missing}"));
            if (!withShape.Contains(c.Id)) issues.Add(new ErrorDetail($"components.{c.Id}", $"{c.Name}: chưa gán mảnh 3D"));
            if (vehicle.CurrentModel is null) continue;
            issues.AddRange(NodesOf(c).Where(n => !known.Contains(n)).Select(n => new ErrorDetail($"components.{c.Id}", $"{c.Name}: model đang dùng không có mảnh \"{n}\"")));
        }
        return issues;
    }

    /// <summary>Như <see cref="ComponentIssues"/>, kèm hoạt động (phải nạp đủ hoạt động, bước, chuyển động).</summary>
    public static List<ErrorDetail> Issues(Vehicle vehicle)
    {
        var issues = ComponentIssues(vehicle);
        if (vehicle.CurrentModel is null) return issues;
        var nodes = NodeNames(vehicle.CurrentModel);
        var clips = ClipNames(vehicle.CurrentModel);
        foreach (var c in ShownComponents(vehicle.Components))
            foreach (var a in c.Actions.Where(a => a.Status == CatalogStatus.Active))
            {
                var motions = a.Steps.SelectMany(s => s.Motions).ToList();
                var missing = motions.SelectMany(m => VehicleJson.ReadList<string>(m.Nodes)).Where(n => !nodes.Contains(n)).Distinct().Select(n => $"mảnh \"{n}\"")
                    .Concat(motions.Select(ClipOf).OfType<string>().Where(n => !clips.Contains(n)).Distinct().Select(n => $"animation \"{n}\""));
                issues.AddRange(missing.Select(x => new ErrorDetail($"actions.{a.Id}", $"{c.Name} › {a.Title}: model đang dùng không có {x}")));
            }
        return issues;
    }

    /// <summary>Phương tiện học viên đang dùng thì mọi lần sửa bộ phận phải giữ nó mở được.</summary>
    public static void EnsureStillUsable(Vehicle vehicle)
    {
        if (vehicle is { ModelSource: ModelSource.Uploaded, Status: VehicleStatus.Active }) EnsureComplete(ComponentIssues(vehicle));
    }

    public static void EnsureComplete(List<ErrorDetail> issues)
    {
        if (issues.Count > 0)
            throw new AppException(ErrorCodes.VehicleIncomplete, "Chưa đủ điều kiện sử dụng: " + issues[0].Message, AppErrorKind.BusinessRule) { Details = issues };
    }

    public const string StateType = "STATE";

    /// <summary>Tên animation của chuyển động kiểu CLIP, hoặc clip trạng thái máy chủ ghi kèm chuyển động STATE; kiểu khác trả null.</summary>
    public static string? ClipOf(StepMotion motion) =>
        motion.ActionType.Code is "CLIP" or StateType && JsonNode.Parse(motion.Params)?["clip"] is JsonValue v && v.TryGetValue<string>(out var s) ? s : null;

    public static void ThrowIfAny(List<ErrorDetail> errors)
    {
        if (errors.Count > 0) throw new AppException(ErrorCodes.ValidationFailed, errors[0].Message) { Details = errors };
    }
}
