using AGVS.BLL.Common;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Modules.Releases;

/// <summary>Khớp schema LauncherRelease trong mock/openapi.yaml của AGVS_Web.</summary>
public sealed record ReleaseDto(
    string Version,
    string FileName,
    string DownloadUrl,
    long SizeBytes,
    string Sha256,
    string Platform,
    DateTimeOffset ReleasedAt,
    IReadOnlyList<string> Notes);

public interface IReleaseService
{
    Task<ReleaseDto> GetLatestAsync(ReleaseApp app, CancellationToken ct = default);
}

public sealed class ReleaseService(IReleaseRepository releases) : IReleaseService
{
    public async Task<ReleaseDto> GetLatestAsync(ReleaseApp app, CancellationToken ct = default)
    {
        var r = await releases.GetLatestAsync(app, ct)
            ?? throw new AppException(ErrorCodes.NotFound, $"Chưa có bản phát hành {app}", AppErrorKind.NotFound);
        return new ReleaseDto(r.Version, r.FileName, r.DownloadUrl, r.SizeBytes, r.Sha256, r.Platform, r.ReleasedAt, r.Notes);
    }
}
