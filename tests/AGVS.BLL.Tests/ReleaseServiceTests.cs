using AGVS.BLL.Modules.Releases;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

namespace AGVS.BLL.Tests;

public class ReleaseServiceTests
{
    private static Release Launcher(string? signature) => new()
    {
        App = ReleaseApp.Launcher,
        Version = "0.2.0",
        FileName = "AGVS-Launcher_0.2.0_x64-setup.exe",
        DownloadUrl = "https://example.com/launcher.exe",
        Sha256 = new string('a', 64),
        Signature = signature,
        Mandatory = true,
        ReleasedAt = new DateTimeOffset(2026, 10, 31, 8, 0, 0, TimeSpan.Zero),
        Notes = ["Sửa lỗi", "Cải thiện"],
    };

    [Fact]
    public async Task Ban_da_ky_tra_thong_tin_cap_nhat()
    {
        var update = await new ReleaseService(new OneRelease(Launcher("sig"))).GetLauncherUpdateAsync();

        Assert.NotNull(update);
        Assert.Equal("0.2.0", update.Version);
        Assert.Equal("sig", update.Signature);
        Assert.True(update.Mandatory);
        Assert.Equal("Sửa lỗi\nCải thiện", update.Notes);
    }

    [Fact]
    public async Task Ban_chua_ky_coi_nhu_chua_co_cap_nhat()
    {
        Assert.Null(await new ReleaseService(new OneRelease(Launcher(null))).GetLauncherUpdateAsync());
    }

    [Fact]
    public async Task Chua_co_ban_nao_tra_null()
    {
        Assert.Null(await new ReleaseService(new OneRelease(null)).GetLauncherUpdateAsync());
    }

    private sealed class OneRelease(Release? release) : IReleaseRepository
    {
        public Task<Release?> GetLatestAsync(ReleaseApp app, CancellationToken ct = default) =>
            Task.FromResult(release?.App == app ? release : null);
        public Task<bool> AnyAsync(CancellationToken ct = default) => Task.FromResult(release is not null);
        public void Add(Release r) { }
    }
}
