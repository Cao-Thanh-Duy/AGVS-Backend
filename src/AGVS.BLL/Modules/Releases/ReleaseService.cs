using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

using AGVS.BLL.Common;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Modules.Releases;

/// <summary>Schema LauncherRelease của docs/api/openapi.yaml.</summary>
public sealed record ReleaseDto(
    string Version,
    string FileName,
    string DownloadUrl,
    long SizeBytes,
    string Sha256,
    string Platform,
    DateTimeOffset ReleasedAt,
    IReadOnlyList<string> Notes);

/// <summary>Bản Simulation Client đang phát hành — schema ClientVersion của docs/api/openapi.yaml.</summary>
public sealed record ClientVersionDto(
    string Version,
    bool Mandatory,
    string DownloadUrl,
    string Sha256,
    long SizeBytes,
    string? ReleaseNotes,
    DateTimeOffset ReleasedAt);

/// <summary>Schema LauncherUpdate của docs/api/openapi.yaml, đúng định dạng tauri-plugin-updater.</summary>
public sealed record LauncherUpdateDto(
    string Version,
    string Url,
    string Signature,
    string? Notes,
    [property: JsonPropertyName("pub_date")] DateTimeOffset PubDate,
    bool Mandatory);

/// <summary>Schema ClientRelease (W-15): ClientVersion + id, app, trạng thái, người phát hành.</summary>
public sealed record ClientReleaseDto(
    Guid Id,
    ReleaseApp App,
    string Version,
    bool Mandatory,
    string DownloadUrl,
    string Sha256,
    long SizeBytes,
    string? ReleaseNotes,
    DateTimeOffset ReleasedAt,
    ReleaseStatus Status,
    string PublishedBy,
    string FileName,
    bool Signed,
    long DownloadCount,
    DateTimeOffset? DeletedAt = null);

public sealed record ClientReleasePageDto(IReadOnlyList<ClientReleaseDto> Items, int Total, int Page, int PageSize);

/// <summary>Gói tải lên (UC-04): nội dung đọc một lần, API không giữ cả file trong bộ nhớ.</summary>
public sealed record UploadReleaseCommand(
    ReleaseApp App, string Version, string FileName, Stream Content, string? Signature, bool Mandatory, string? ReleaseNotes, string PublicBaseUrl);

public interface IReleaseService
{
    /// <summary><paramref name="trash"/> = danh sách thùng rác thay cho lịch sử.</summary>
    Task<ClientReleasePageDto> ListAsync(ReleaseApp? app, bool trash, int page, int pageSize, CancellationToken ct = default);
    /// <summary>Lưu gói, tính SHA-256, phát hành; bản đang phát hành của cùng ứng dụng thành SUPERSEDED.</summary>
    Task<ClientReleaseDto> PublishAsync(Guid actorId, UploadReleaseCommand command, CancellationToken ct = default);
    /// <summary>Thu hồi bản đang phát hành (WITHDRAWN), phát hành lại bản SUPERSEDED liền trước (UC-05).</summary>
    Task<ClientReleaseDto> RollbackAsync(Guid actorId, Guid releaseId, CancellationToken ct = default);
    /// <summary>Chuyển bản không còn dùng (không PUBLISHED) vào thùng rác; file vẫn giữ để khôi phục.</summary>
    Task<ClientReleaseDto> TrashAsync(Guid actorId, Guid releaseId, CancellationToken ct = default);
    /// <summary>Đưa bản trong thùng rác về lịch sử.</summary>
    Task<ClientReleaseDto> RestoreAsync(Guid actorId, Guid releaseId, CancellationToken ct = default);
    /// <summary>Xoá vĩnh viễn bản trong thùng rác: xoá file gói trên máy chủ, giữ dòng cho số liệu.</summary>
    Task PurgeAsync(Guid actorId, Guid releaseId, CancellationToken ct = default);
    Task<ReleaseDto> GetLatestAsync(ReleaseApp app, CancellationToken ct = default);
    Task<ClientVersionDto> GetClientVersionAsync(CancellationToken ct = default);
    /// <summary>null khi chưa có bản Launcher đã ký (API trả 204, Launcher chạy tiếp).</summary>
    Task<LauncherUpdateDto?> GetLauncherUpdateAsync(CancellationToken ct = default);
    /// <summary>Ghi một lượt tải gói (GET /downloads). Không ném lỗi: đếm hỏng không được làm hỏng lượt tải.</summary>
    Task RecordDownloadAsync(string appFolder, string version, string fileName, CancellationToken ct = default);
}

public sealed partial class ReleaseService(
    IReleaseRepository releases,
    IReleaseStorage storage,
    IUserRepository users,
    IUnitOfWork uow,
    IAuditTrail audit,
    TimeProvider clock) : IReleaseService
{
    [GeneratedRegex(@"^\d{1,4}\.\d{1,4}\.\d{1,6}$")]
    private static partial Regex SemVer();

    public async Task RecordDownloadAsync(string appFolder, string version, string fileName, CancellationToken ct = default)
    {
        if (!Enum.TryParse<ReleaseApp>(appFolder, ignoreCase: true, out var app)) return;
        try
        {
            await releases.AddDownloadAsync(app, version, fileName, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Đếm là số liệu phụ: CSDL lỗi thì vẫn cho tải file
        }
    }

    public async Task<ClientReleasePageDto> ListAsync(ReleaseApp? app, bool trash, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, total) = await releases.ListAsync(app, trash, page, pageSize, ct);
        return new ClientReleasePageDto([.. items.Select(ToDto)], total, page, pageSize);
    }

    public async Task<ClientReleaseDto> PublishAsync(Guid actorId, UploadReleaseCommand command, CancellationToken ct = default)
    {
        var actor = await users.GetByIdAsync(actorId, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Cần đăng nhập", AppErrorKind.Unauthorized);
        var version = (command.Version ?? "").Trim();
        var fileName = Path.GetFileName(command.FileName ?? "").Trim();
        var errors = new List<ErrorDetail>();
        if (!SemVer().IsMatch(version)) errors.Add(new("version", "Phiên bản dạng X.Y.Z, vd. 1.2.0"));
        if (!LocalReleaseStorage.IsSafe(fileName)) errors.Add(new("package", "Tên file chỉ gồm chữ, số, dấu chấm, gạch"));
        // BR-45: Launcher tự cập nhật bằng tauri-plugin-updater — gói không có chữ ký thì plugin từ chối
        if (command.App == ReleaseApp.Launcher && string.IsNullOrWhiteSpace(command.Signature))
            errors.Add(new("signature", "Bản Launcher bắt buộc có chữ ký (.sig)"));
        if (errors.Count > 0) throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ") { Details = errors };

        // MSG-29: phiên bản phải lớn hơn bản đang phát hành của cùng ứng dụng
        var current = await releases.ListPublishedAsync(command.App, ct);
        var newest = current.Select(r => r.Version).Where(v => SemVer().IsMatch(v)).Select(Version.Parse).DefaultIfEmpty().Max();
        if (newest is not null && Version.Parse(version) <= newest)
            throw new AppException(ErrorCodes.VersionNotGreater, $"Phiên bản phải lớn hơn {newest} đang phát hành", AppErrorKind.BusinessRule)
            {
                Details = [new ErrorDetail("version", $"Phải lớn hơn {newest}")],
            };

        StoredPackage stored;
        try
        {
            stored = await storage.SaveAsync(command.App, version, fileName, command.Content, ct);
        }
        catch (InvalidDataException e)
        {
            throw new AppException(ErrorCodes.ValidationFailed, e.Message) { Details = [new ErrorDetail("package", e.Message)] };
        }
        if (stored.SizeBytes == 0)
        {
            storage.Delete(stored);
            throw new AppException(ErrorCodes.ValidationFailed, "File gói rỗng") { Details = [new ErrorDetail("package", "File gói rỗng")] };
        }

        var now = clock.GetUtcNow();
        foreach (var old in current) old.Status = ReleaseStatus.Superseded;
        var release = new Release
        {
            App = command.App,
            Version = version,
            FileName = fileName,
            DownloadUrl = $"{command.PublicBaseUrl.TrimEnd('/')}/api/v1/downloads/{LocalReleaseStorage.AppFolder(command.App)}/{version}/{Uri.EscapeDataString(fileName)}",
            SizeBytes = stored.SizeBytes,
            Sha256 = stored.Sha256,
            Signature = string.IsNullOrWhiteSpace(command.Signature) ? null : command.Signature.Trim(),
            Mandatory = command.Mandatory,
            ReleasedAt = now,
            Status = ReleaseStatus.Published,
            Notes = [.. (command.ReleaseNotes ?? "").Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0)],
            PublishedById = actor.Id,
            PublishedBy = actor,
        };
        releases.Add(release);
        audit.Record(actor, AuditActions.ReleasePublished, "CLIENT_RELEASE", release.Id.ToString(),
            new { App = command.App.ToString(), release.Version, release.SizeBytes, release.Sha256, release.Mandatory, Superseded = current.Select(r => r.Version).ToList() });
        try
        {
            await uow.SaveChangesAsync(ct);
        }
        catch
        {
            storage.Delete(stored);
            throw;
        }
        return ToDto(release);
    }

    public async Task<ClientReleaseDto> RollbackAsync(Guid actorId, Guid releaseId, CancellationToken ct = default)
    {
        var actor = await users.GetByIdAsync(actorId, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Cần đăng nhập", AppErrorKind.Unauthorized);
        var release = await releases.GetAsync(releaseId, ct) ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy bản phát hành", AppErrorKind.NotFound);
        if (release.Status != ReleaseStatus.Published)
            throw new AppException(ErrorCodes.InvalidState, "Chỉ thu hồi được bản đang phát hành", AppErrorKind.BusinessRule);
        var previous = await releases.GetPreviousAsync(release.App, release.ReleasedAt, ct)
            ?? throw new AppException(ErrorCodes.NoPreviousRelease, "Không có bản trước để phát hành lại", AppErrorKind.BusinessRule);

        release.Status = ReleaseStatus.Withdrawn;
        release.WithdrawnAt = clock.GetUtcNow();
        previous.Status = ReleaseStatus.Published;
        audit.Record(actor, AuditActions.ReleaseRolledBack, "CLIENT_RELEASE", release.Id.ToString(),
            new { App = release.App.ToString(), Withdrawn = release.Version, Republished = previous.Version });
        await uow.SaveChangesAsync(ct);
        return ToDto(previous);
    }

    public async Task<ClientReleaseDto> TrashAsync(Guid actorId, Guid releaseId, CancellationToken ct = default)
    {
        var (actor, release) = await LoadAsync(actorId, releaseId, ct);
        if (release.DeletedAt is not null)
            throw new AppException(ErrorCodes.InvalidState, "Bản này đã ở thùng rác", AppErrorKind.BusinessRule);
        // bản đang phát hành là bản Launcher / Unity đang tải về: thu hồi trước rồi mới xoá được
        if (release.Status == ReleaseStatus.Published)
            throw new AppException(ErrorCodes.InvalidState, "Không xoá được bản đang phát hành", AppErrorKind.BusinessRule);
        release.DeletedAt = clock.GetUtcNow();
        audit.Record(actor, AuditActions.ReleaseTrashed, "CLIENT_RELEASE", release.Id.ToString(),
            new { App = release.App.ToString(), release.Version });
        await uow.SaveChangesAsync(ct);
        return ToDto(release);
    }

    public async Task<ClientReleaseDto> RestoreAsync(Guid actorId, Guid releaseId, CancellationToken ct = default)
    {
        var (actor, release) = await LoadAsync(actorId, releaseId, ct);
        if (release.DeletedAt is null)
            throw new AppException(ErrorCodes.InvalidState, "Bản này không ở thùng rác", AppErrorKind.BusinessRule);
        release.DeletedAt = null;
        audit.Record(actor, AuditActions.ReleaseRestored, "CLIENT_RELEASE", release.Id.ToString(),
            new { App = release.App.ToString(), release.Version });
        await uow.SaveChangesAsync(ct);
        return ToDto(release);
    }

    public async Task PurgeAsync(Guid actorId, Guid releaseId, CancellationToken ct = default)
    {
        var (actor, release) = await LoadAsync(actorId, releaseId, ct);
        if (release.DeletedAt is null)
            throw new AppException(ErrorCodes.InvalidState, "Chỉ xoá vĩnh viễn được bản đã ở thùng rác", AppErrorKind.BusinessRule);
        release.PurgedAt = clock.GetUtcNow();
        audit.Record(actor, AuditActions.ReleasePurged, "CLIENT_RELEASE", release.Id.ToString(),
            new { App = release.App.ToString(), release.Version, release.FileName, release.SizeBytes });
        await uow.SaveChangesAsync(ct);
        // xoá file sau khi đã ghi CSDL: xoá file hỏng thì còn file mồ côi, không có dòng trỏ vào file đã mất
        storage.Delete(new StoredPackage($"{LocalReleaseStorage.AppFolder(release.App)}/{release.Version}/{release.FileName}", release.SizeBytes, release.Sha256));
    }

    /// <summary>Bản phát hành chưa xoá vĩnh viễn + người thao tác.</summary>
    private async Task<(User Actor, Release Release)> LoadAsync(Guid actorId, Guid releaseId, CancellationToken ct)
    {
        var actor = await users.GetByIdAsync(actorId, ct) ?? throw new AppException(ErrorCodes.AuthRequired, "Cần đăng nhập", AppErrorKind.Unauthorized);
        var release = await releases.GetAsync(releaseId, ct);
        if (release is null || release.PurgedAt is not null)
            throw new AppException(ErrorCodes.NotFound, "Không tìm thấy bản phát hành", AppErrorKind.NotFound);
        return (actor, release);
    }

    private static ClientReleaseDto ToDto(Release r) => new(
        r.Id, r.App, r.Version, r.Mandatory, r.DownloadUrl, r.Sha256.Trim(), r.SizeBytes,
        r.Notes.Count == 0 ? null : string.Join('\n', r.Notes), r.ReleasedAt, r.Status, r.PublishedBy?.Username ?? "", r.FileName, r.Signature is not null, r.DownloadCount, r.DeletedAt);

    public async Task<ReleaseDto> GetLatestAsync(ReleaseApp app, CancellationToken ct = default)
    {
        var r = await releases.GetLatestAsync(app, ct)
            ?? throw new AppException(ErrorCodes.NotFound, $"Chưa có bản phát hành {app}", AppErrorKind.NotFound);
        return new ReleaseDto(r.Version, r.FileName, r.DownloadUrl, r.SizeBytes, r.Sha256, r.Platform, r.ReleasedAt, r.Notes);
    }

    public async Task<ClientVersionDto> GetClientVersionAsync(CancellationToken ct = default)
    {
        var r = await releases.GetLatestAsync(ReleaseApp.Simulator, ct)
            ?? throw new AppException(ErrorCodes.NotFound, "Chưa có bản Simulation Client nào được phát hành", AppErrorKind.NotFound);
        var notes = r.Notes.Count == 0 ? null : string.Join('\n', r.Notes);
        return new ClientVersionDto(r.Version, r.Mandatory, r.DownloadUrl, r.Sha256, r.SizeBytes, notes, r.ReleasedAt);
    }

    public async Task<LauncherUpdateDto?> GetLauncherUpdateAsync(CancellationToken ct = default)
    {
        var r = await releases.GetLatestAsync(ReleaseApp.Launcher, ct);
        // Bản chưa ký thì plugin sẽ từ chối, nên coi như chưa có bản cập nhật
        if (r?.Signature is null) return null;
        var notes = r.Notes.Count == 0 ? null : string.Join('\n', r.Notes);
        return new LauncherUpdateDto(r.Version, r.DownloadUrl, r.Signature, notes, r.ReleasedAt, r.Mandatory);
    }
}
