using AGVS.BLL.Modules.Catalog;
using AGVS.BLL.Modules.Catalog.Dtos;

namespace AGVS.BLL.Modules.Seed;

/// <summary>
/// Lưu điểm trừ riêng của kịch bản (BE-PENALTY) rồi cho bài định sẵn dùng kịch bản đó lên phiên bản mới ngay, không chờ API khởi động
/// lại. Tách khỏi <see cref="CatalogService"/> vì <see cref="ContentSeedService"/> đã phụ thuộc vào danh mục.
/// </summary>
public interface IScenarioPenaltyService
{
    Task<ScenarioDto> UpdateAsync(Guid actorId, Guid scenarioId, UpdateRulePenaltiesRequest request, CancellationToken ct = default);
}

public sealed class ScenarioPenaltyService(ICatalogService catalog, ContentSeedService seed) : IScenarioPenaltyService
{
    public async Task<ScenarioDto> UpdateAsync(Guid actorId, Guid scenarioId, UpdateRulePenaltiesRequest request, CancellationToken ct = default)
    {
        var scenario = await catalog.UpdateRulePenaltiesAsync(actorId, scenarioId, request, ct);
        // Phiên bản cũ giữ nguyên cho lượt đã làm và bài giao cũ (BR-20); bài lỗi chỉ ghi log, không làm hỏng lần lưu
        await seed.SeedAsync(ct);
        return scenario;
    }
}
