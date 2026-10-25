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

public interface IReleaseService
{
    Task<ReleaseDto> GetLatestAsync(ReleaseApp app, CancellationToken ct = default);
    Task<ClientVersionDto> GetClientVersionAsync(CancellationToken ct = default);
}

public sealed class ReleaseService(IReleaseRepository releases) : IReleaseService
{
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
}
