using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;

using AGVS.BLL.Common;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Modules.Audit;

/// <summary>Bản ghi nhật ký (schema AuditLogEntry của docs/api/openapi.yaml).</summary>
public sealed record AuditLogEntryDto(
    string Id, DateTimeOffset At, Guid UserId, string Username, UserRole? Role, string Action, string TargetType, string? TargetId, JsonElement? Detail);

public sealed record AuditLogPageDto(IReadOnlyList<AuditLogEntryDto> Items, int Total, int Page, int PageSize);

public sealed record ListAuditLogsRequest(
    int Page = 1, int PageSize = 50, Guid? UserId = null, string? Action = null, string? TargetType = null,
    DateTimeOffset? From = null, DateTimeOffset? To = null);

public sealed record AuditExport(string FileName, byte[] Content);

/// <summary>Xem và xuất nhật ký kiểm tra (SRS 3.5.5, UC-03, W-14). Chỉ đọc: không có thao tác sửa hoặc xoá bản ghi.</summary>
public interface IAuditLogService
{
    Task<AuditLogPageDto> ListAsync(ListAuditLogsRequest request, CancellationToken ct = default);
    Task<AuditExport> ExportAsync(ListAuditLogsRequest request, CancellationToken ct = default);
}

public sealed class AuditLogService(IAuditLogRepository audit, TimeProvider clock) : IAuditLogService
{
    /// <summary>Mặc định 7 ngày gần nhất; tối đa 12 tháng mỗi lần xem (MSG-07).</summary>
    public static readonly TimeSpan DefaultPeriod = TimeSpan.FromDays(7);
    public static readonly TimeSpan MaxPeriod = TimeSpan.FromDays(366);
    public const int MaxPageSize = 200;
    /// <summary>Quá số dòng này thì không xuất, yêu cầu thu hẹp bộ lọc (MSG-48).</summary>
    public const int MaxExportRows = 50_000;

    private static readonly HashSet<string> KnownActions = typeof(AuditActions)
        .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
        .Where(f => f.IsLiteral && f.FieldType == typeof(string)).Select(f => (string)f.GetRawConstantValue()!).ToHashSet();

    public async Task<AuditLogPageDto> ListAsync(ListAuditLogsRequest request, CancellationToken ct = default)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);
        var (items, total) = await audit.ListAsync(ToQuery(request), page, pageSize, ct);
        return new AuditLogPageDto([.. items.Select(ToDto)], total, page, pageSize);
    }

    public async Task<AuditExport> ExportAsync(ListAuditLogsRequest request, CancellationToken ct = default)
    {
        var query = ToQuery(request);
        // Lấy dư một dòng để biết có vượt giới hạn hay không
        var rows = await audit.ListForExportAsync(query, MaxExportRows + 1, ct);
        if (rows.Count > MaxExportRows)
            throw new AppException(ErrorCodes.ExportTooLarge, $"Quá {MaxExportRows} dòng, hãy thu hẹp bộ lọc", AppErrorKind.BusinessRule);

        // UTF-8 có BOM để Excel đọc đúng tiếng Việt
        var csv = new StringBuilder("at,userId,username,role,action,targetType,targetId,detail\r\n");
        foreach (var r in rows)
            csv.Append(string.Join(',', new[]
            {
                r.OccurredAt.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture), r.UserId.ToString(),
                r.User?.Username ?? "", r.Role, r.Action, r.TargetType, r.TargetId ?? "", r.Detail ?? "",
            }.Select(Cell))).Append("\r\n");
        var name = $"audit-logs-{query.From.UtcDateTime:yyyyMMdd}-{query.To.UtcDateTime:yyyyMMdd}.csv";
        return new AuditExport(name, [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())]);
    }

    /// <summary>Ô CSV: bọc nháy kép khi cần, và chặn công thức Excel (ô bắt đầu bằng = + - @ bị thêm dấu nháy đơn).</summary>
    private static string Cell(string value)
    {
        if (value.Length > 0 && value[0] is '=' or '+' or '-' or '@' or '\t' or '\r') value = "'" + value;
        return value.IndexOfAny([',', '"', '\r', '\n']) >= 0 ? $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"" : value;
    }

    private AuditQuery ToQuery(ListAuditLogsRequest r)
    {
        var to = r.To ?? clock.GetUtcNow();
        var from = r.From ?? to - DefaultPeriod;
        var errors = new List<ErrorDetail>();
        // MSG-31: kết thúc phải sau bắt đầu; MSG-07: tối đa 12 tháng
        if (to <= from) errors.Add(new ErrorDetail("to", "Ngày kết thúc phải sau ngày bắt đầu"));
        else if (to - from > MaxPeriod) errors.Add(new ErrorDetail("to", "Khoảng thời gian tối đa 12 tháng"));
        var action = string.IsNullOrWhiteSpace(r.Action) ? null : r.Action.Trim().ToUpperInvariant();
        if (action is not null && !KnownActions.Contains(action)) errors.Add(new ErrorDetail("action", $"Hành động {action} không hợp lệ"));
        if (errors.Count > 0) throw new AppException(ErrorCodes.ValidationFailed, "Bộ lọc không hợp lệ") { Details = errors };
        return new AuditQuery(from, to, r.UserId, action, string.IsNullOrWhiteSpace(r.TargetType) ? null : r.TargetType.Trim().ToUpperInvariant());
    }

    private static AuditLogEntryDto ToDto(AuditLog a)
    {
        JsonElement? detail = null;
        if (!string.IsNullOrWhiteSpace(a.Detail))
        {
            using var doc = JsonDocument.Parse(a.Detail);
            detail = doc.RootElement.Clone();
        }
        return new AuditLogEntryDto(a.Id.ToString(), a.OccurredAt, a.UserId, a.User?.Username ?? "",
            Enum.TryParse<UserRole>(a.Role, out var role) ? role : null, a.Action, a.TargetType, a.TargetId, detail);
    }
}
