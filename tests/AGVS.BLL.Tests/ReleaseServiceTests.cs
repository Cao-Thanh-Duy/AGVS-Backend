using System.Text;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Releases;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Tests;

public class ReleaseServiceTests
{
    private readonly InMemoryStore _store = new();
    private readonly FakeStorage _files = new();
    private readonly User _admin = new() { Username = "admin", FullName = "Quản trị", Role = UserRole.Admin, PasswordHash = "x" };
    private readonly ReleaseService _sut;

    public ReleaseServiceTests()
    {
        _store.Users.Add(_admin);
        _sut = new ReleaseService(_store, _files, _store, _store, new AuditTrail(_store, TimeProvider.System), TimeProvider.System);
    }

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

    private UploadReleaseCommand Upload(string version, ReleaseApp app = ReleaseApp.Simulator, string? signature = null, string content = "gói") =>
        new(app, version, $"AGVS-Simulator_{version}.zip", new MemoryStream(Encoding.UTF8.GetBytes(content)), signature, false, "Dòng 1\nDòng 2", "https://agvs.test");

    [Fact]
    public async Task Tai_file_ban_phat_hanh_thi_dem_luot_tai_app_la_thi_bo_qua()
    {
        var launcher = Launcher("sig");
        _store.Releases.Add(launcher);

        await _sut.RecordDownloadAsync("launcher", "0.2.0", launcher.FileName);
        await _sut.RecordDownloadAsync("LAUNCHER", "0.2.0", launcher.FileName);
        await _sut.RecordDownloadAsync("khong-co", "0.2.0", launcher.FileName);
        await _sut.RecordDownloadAsync("launcher", "9.9.9", launcher.FileName);

        Assert.Equal(2, launcher.DownloadCount);
    }

    [Fact]
    public async Task Ban_da_ky_tra_thong_tin_cap_nhat()
    {
        _store.Releases.Add(Launcher("sig"));
        var update = await _sut.GetLauncherUpdateAsync();

        Assert.NotNull(update);
        Assert.Equal("0.2.0", update.Version);
        Assert.Equal("sig", update.Signature);
        Assert.True(update.Mandatory);
        Assert.Equal("Sửa lỗi\nCải thiện", update.Notes);
    }

    [Fact]
    public async Task Ban_chua_ky_coi_nhu_chua_co_cap_nhat()
    {
        _store.Releases.Add(Launcher(null));
        Assert.Null(await _sut.GetLauncherUpdateAsync());
    }

    [Fact]
    public async Task Chua_co_ban_nao_tra_null()
    {
        Assert.Null(await _sut.GetLauncherUpdateAsync());
    }

    [Fact]
    public async Task Phat_hanh_tinh_sha256_url_tai_va_thay_ban_cu()
    {
        var first = await _sut.PublishAsync(_admin.Id, Upload("1.0.0"));
        var second = await _sut.PublishAsync(_admin.Id, Upload("1.1.0", content: "khác"));

        Assert.Equal(ReleaseStatus.Published, second.Status);
        Assert.Equal(64, second.Sha256.Length);
        Assert.Equal(_files.Saved[^1].Sha256, second.Sha256);
        Assert.Equal("https://agvs.test/api/v1/downloads/simulator/1.1.0/AGVS-Simulator_1.1.0.zip", second.DownloadUrl);
        Assert.Equal("Dòng 1\nDòng 2", second.ReleaseNotes);
        Assert.Equal(ReleaseStatus.Superseded, _store.Releases.Single(r => r.Id == first.Id).Status);
        Assert.Equal("1.1.0", (await _sut.GetClientVersionAsync()).Version);
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.ReleasePublished);
    }

    [Fact]
    public async Task Phien_ban_khong_lon_hon_bi_tu_choi_MSG29()
    {
        await _sut.PublishAsync(_admin.Id, Upload("1.2.0"));
        var e = await Assert.ThrowsAsync<AppException>(() => _sut.PublishAsync(_admin.Id, Upload("1.2.0")));
        Assert.Equal(ErrorCodes.VersionNotGreater, e.Code);
        e = await Assert.ThrowsAsync<AppException>(() => _sut.PublishAsync(_admin.Id, Upload("1.1.9")));
        Assert.Equal(ErrorCodes.VersionNotGreater, e.Code);
        Assert.Single(_files.Saved); // không lưu file khi bị từ chối
    }

    [Fact]
    public async Task Launcher_bat_buoc_chu_ky_va_phien_ban_dung_dang()
    {
        var e = await Assert.ThrowsAsync<AppException>(() => _sut.PublishAsync(_admin.Id, Upload("0.3.0", ReleaseApp.Launcher)));
        Assert.Equal(ErrorCodes.ValidationFailed, e.Code);
        Assert.Contains(e.Details, d => d.Field == "signature");
        e = await Assert.ThrowsAsync<AppException>(() => _sut.PublishAsync(_admin.Id, Upload("v1")));
        Assert.Contains(e.Details, d => d.Field == "version");
    }

    [Fact]
    public async Task Rollback_thu_hoi_ban_hien_tai_va_phat_hanh_lai_ban_truoc()
    {
        var old = await _sut.PublishAsync(_admin.Id, Upload("1.0.0"));
        // bản sau phát hành muộn hơn (đồng hồ thật có thể trùng tích tắc)
        _store.Releases.Single(r => r.Id == old.Id).ReleasedAt = DateTimeOffset.UtcNow.AddMinutes(-5);
        var current = await _sut.PublishAsync(_admin.Id, Upload("1.1.0"));

        var republished = await _sut.RollbackAsync(_admin.Id, current.Id);

        Assert.Equal(old.Id, republished.Id);
        Assert.Equal(ReleaseStatus.Published, republished.Status);
        Assert.Equal(ReleaseStatus.Withdrawn, _store.Releases.Single(r => r.Id == current.Id).Status);
        Assert.Equal("1.0.0", (await _sut.GetClientVersionAsync()).Version);
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.ReleaseRolledBack);

        var e = await Assert.ThrowsAsync<AppException>(() => _sut.RollbackAsync(_admin.Id, old.Id));
        Assert.Equal(ErrorCodes.NoPreviousRelease, e.Code);
    }

    [Fact]
    public async Task Khong_xoa_duoc_ban_dang_phat_hanh()
    {
        var current = await _sut.PublishAsync(_admin.Id, Upload("1.0.0"));
        var e = await Assert.ThrowsAsync<AppException>(() => _sut.TrashAsync(_admin.Id, current.Id));
        Assert.Equal(ErrorCodes.InvalidState, e.Code);
        Assert.Null(_store.Releases.Single().DeletedAt);
    }

    [Fact]
    public async Task Xoa_vao_thung_rac_roi_khoi_phuc_file_van_con()
    {
        var old = await _sut.PublishAsync(_admin.Id, Upload("1.0.0"));
        await _sut.PublishAsync(_admin.Id, Upload("1.1.0"));

        var trashed = await _sut.TrashAsync(_admin.Id, old.Id);
        Assert.NotNull(trashed.DeletedAt);
        Assert.Equal(2, _files.Saved.Count); // file chưa xoá
        Assert.DoesNotContain((await _sut.ListAsync(null, false, 1, 20)).Items, r => r.Id == old.Id);
        Assert.Contains((await _sut.ListAsync(null, true, 1, 20)).Items, r => r.Id == old.Id);
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.ReleaseTrashed);

        var restored = await _sut.RestoreAsync(_admin.Id, old.Id);
        Assert.Null(restored.DeletedAt);
        Assert.Contains((await _sut.ListAsync(null, false, 1, 20)).Items, r => r.Id == old.Id);
        Assert.Empty((await _sut.ListAsync(null, true, 1, 20)).Items);
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.ReleaseRestored);
    }

    [Fact]
    public async Task Xoa_vinh_vien_chi_tu_thung_rac_va_xoa_file()
    {
        var old = await _sut.PublishAsync(_admin.Id, Upload("1.0.0"));
        await _sut.PublishAsync(_admin.Id, Upload("1.1.0"));

        var e = await Assert.ThrowsAsync<AppException>(() => _sut.PurgeAsync(_admin.Id, old.Id));
        Assert.Equal(ErrorCodes.InvalidState, e.Code);

        await _sut.TrashAsync(_admin.Id, old.Id);
        await _sut.PurgeAsync(_admin.Id, old.Id);

        Assert.Single(_files.Saved);
        Assert.Equal("simulator/1.1.0/AGVS-Simulator_1.1.0.zip", _files.Saved.Single().RelativePath);
        Assert.NotNull(_store.Releases.Single(r => r.Id == old.Id).PurgedAt);
        Assert.Empty((await _sut.ListAsync(null, true, 1, 20)).Items);
        Assert.Single((await _sut.ListAsync(null, false, 1, 20)).Items);
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.ReleasePurged);
        e = await Assert.ThrowsAsync<AppException>(() => _sut.RestoreAsync(_admin.Id, old.Id));
        Assert.Equal(ErrorCodes.NotFound, e.Code);
    }

    [Fact]
    public async Task Rollback_bo_qua_ban_trong_thung_rac()
    {
        var old = await _sut.PublishAsync(_admin.Id, Upload("1.0.0"));
        _store.Releases.Single(r => r.Id == old.Id).ReleasedAt = DateTimeOffset.UtcNow.AddMinutes(-5);
        var current = await _sut.PublishAsync(_admin.Id, Upload("1.1.0"));
        await _sut.TrashAsync(_admin.Id, old.Id);

        var e = await Assert.ThrowsAsync<AppException>(() => _sut.RollbackAsync(_admin.Id, current.Id));
        Assert.Equal(ErrorCodes.NoPreviousRelease, e.Code);
    }

    private sealed class FakeStorage : IReleaseStorage
    {
        public List<StoredPackage> Saved { get; } = [];

        public async Task<StoredPackage> SaveAsync(ReleaseApp app, string version, string fileName, Stream content, CancellationToken ct = default)
        {
            using var ms = new MemoryStream();
            await content.CopyToAsync(ms, ct);
            var sha = Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(ms.ToArray()));
            var stored = new StoredPackage($"{LocalReleaseStorage.AppFolder(app)}/{version}/{fileName}", ms.Length, sha);
            Saved.Add(stored);
            return stored;
        }

        public string? Resolve(string app, string version, string fileName) => null;
        public void Delete(StoredPackage package) => Saved.RemoveAll(p => p.RelativePath == package.RelativePath);
    }
}
