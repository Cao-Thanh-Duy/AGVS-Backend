using System.Text;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Audit;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Tests.Audit;

// Test case Report 5: RS-11, RS-12, NF-23 (SRS 3.5.5), BR-05.
public class AuditLogServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 10, 8, 0, 0, TimeSpan.Zero);

    private readonly InMemoryStore _store = new();
    private readonly AuditLogService _sut;
    private readonly User _admin = new() { Username = "admin", FullName = "Quản trị", Role = UserRole.Admin, PasswordHash = "x" };
    private readonly User _manager = new() { Username = "manager", FullName = "Lê Văn Quản", Role = UserRole.TrainingManager, PasswordHash = "x" };

    public AuditLogServiceTests()
    {
        _store.Users.AddRange([_admin, _manager]);
        _sut = new AuditLogService(_store, new FixedClock(Now));
    }

    private void Log(User actor, string action, string target, DateTimeOffset at, string? detail = null) =>
        _store.Audit.Add(new AuditLog
        {
            UserId = actor.Id,
            Role = actor.Role.ToString(),
            Action = action,
            TargetType = target,
            TargetId = "t-1",
            Detail = detail,
            OccurredAt = at,
        });

    private static async Task<AppException> Fails(Func<Task> act) => await Assert.ThrowsAsync<AppException>(act);

    [Fact]
    public async Task RS11_Mac_dinh_7_ngay_gan_nhat_moi_nhat_truoc_va_CSV_cung_dong()
    {
        Log(_admin, "LOGIN", "USER", Now.AddDays(-1));
        Log(_manager, "VEHICLE_SAVED", "VEHICLE", Now.AddHours(-2), """{"code":"F16D"}""");
        Log(_admin, "USER_CREATED", "USER", Now.AddDays(-8)); // ngoài 7 ngày

        var page = await _sut.ListAsync(new ListAuditLogsRequest());

        Assert.Equal(2, page.Total);
        Assert.Equal(["VEHICLE_SAVED", "LOGIN"], page.Items.Select(i => i.Action));
        Assert.Equal("manager", page.Items[0].Username);
        Assert.Equal(UserRole.TrainingManager, page.Items[0].Role);
        Assert.Equal("F16D", page.Items[0].Detail!.Value.GetProperty("code").GetString());
        Assert.Equal(50, page.PageSize);

        var csv = Encoding.UTF8.GetString((await _sut.ExportAsync(new ListAuditLogsRequest())).Content).TrimStart('﻿');
        var lines = csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("at,userId,username,role,action,targetType,targetId,detail", lines[0]);
        Assert.Equal(3, lines.Length); // tiêu đề + 2 dòng đã lọc, đúng thứ tự
        Assert.Contains("VEHICLE_SAVED", lines[1]);
        Assert.Contains("\"{\"\"code\"\":\"\"F16D\"\"}\"", lines[1]);
    }

    [Fact]
    public async Task RS11_Loc_theo_nguoi_hanh_dong_loai_doi_tuong_va_khoang_thoi_gian()
    {
        Log(_admin, "LOGIN", "USER", Now.AddDays(-1));
        Log(_manager, "LOGIN", "USER", Now.AddDays(-2));
        Log(_manager, "EXERCISE_SAVED", "EXERCISE", Now.AddDays(-3));
        Log(_manager, "EXERCISE_SAVED", "EXERCISE", Now.AddDays(-40));

        Assert.Equal(2, (await _sut.ListAsync(new ListAuditLogsRequest(UserId: _manager.Id))).Total);
        Assert.Equal(2, (await _sut.ListAsync(new ListAuditLogsRequest(Action: "login"))).Total);
        Assert.Equal(1, (await _sut.ListAsync(new ListAuditLogsRequest(TargetType: "exercise"))).Total);
        var wide = new ListAuditLogsRequest(From: Now.AddDays(-60), To: Now, Action: "EXERCISE_SAVED");
        Assert.Equal(2, (await _sut.ListAsync(wide)).Total);
    }

    [Fact]
    public async Task Phan_trang_50_dong_toi_da_200()
    {
        for (var i = 0; i < 120; i++) Log(_admin, "LOGIN", "USER", Now.AddMinutes(-i));

        var first = await _sut.ListAsync(new ListAuditLogsRequest());
        Assert.Equal(120, first.Total);
        Assert.Equal(50, first.Items.Count);
        Assert.Equal(20, (await _sut.ListAsync(new ListAuditLogsRequest(Page: 3))).Items.Count);
        var capped = await _sut.ListAsync(new ListAuditLogsRequest(PageSize: 999));
        Assert.Equal(200, capped.PageSize);
        Assert.Equal(120, capped.Items.Count);
    }

    [Fact]
    public async Task RS12_Ngay_ket_thuc_truoc_ngay_bat_dau_400_MSG31()
    {
        var ex = await Fails(() => _sut.ListAsync(new ListAuditLogsRequest(From: Now, To: Now.AddDays(-1))));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains(ex.Details, d => d.Field == "to");
        Assert.Equal(ErrorCodes.ValidationFailed, (await Fails(() => _sut.ExportAsync(new ListAuditLogsRequest(From: Now, To: Now)))).Code);
    }

    [Fact]
    public async Task Khoang_thoi_gian_qua_12_thang_va_hanh_dong_la_bi_tu_choi_MSG07()
    {
        var tooLong = await Fails(() => _sut.ListAsync(new ListAuditLogsRequest(From: Now.AddDays(-400), To: Now)));
        Assert.Contains(tooLong.Details, d => d.Field == "to");
        await _sut.ListAsync(new ListAuditLogsRequest(From: Now.AddDays(-365), To: Now)); // đúng 12 tháng thì được

        var unknown = await Fails(() => _sut.ListAsync(new ListAuditLogsRequest(Action: "HACK")));
        Assert.Contains(unknown.Details, d => d.Field == "action");
    }

    [Fact]
    public async Task CSV_chan_cong_thuc_Excel_va_bao_dau_phay()
    {
        Log(_admin, "LOGIN", "USER", Now.AddHours(-1), """{"note":"a,b"}""");
        _store.Audit[0].TargetId = "=HYPERLINK(\"http://x\")";

        var csv = Encoding.UTF8.GetString((await _sut.ExportAsync(new ListAuditLogsRequest())).Content);

        Assert.StartsWith("﻿", csv, StringComparison.Ordinal); // BOM cho Excel
        Assert.Contains("\"'=HYPERLINK(\"\"http://x\"\")\"", csv);
        Assert.DoesNotContain(",=HYPERLINK", csv, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Xuat_qua_50000_dong_bi_tu_choi_422()
    {
        var limit = AuditLogService.MaxExportRows + 1;
        for (var i = 0; i < limit; i++)
            _store.Audit.Add(new AuditLog { UserId = _admin.Id, Role = "Admin", Action = "LOGIN", TargetType = "USER", OccurredAt = Now.AddSeconds(-i) });

        var ex = await Fails(() => _sut.ExportAsync(new ListAuditLogsRequest()));
        Assert.Equal(ErrorCodes.ExportTooLarge, ex.Code);
        Assert.Equal(AppErrorKind.BusinessRule, ex.Kind);
    }

    // ───────────────────────────── BR-05: không ghi mật khẩu / token

    [Fact]
    public void NF23_AuditTrail_xoa_mat_khau_va_token_khoi_detail_ke_ca_long_nhau()
    {
        var trail = new AuditTrail(_store, TimeProvider.System);

        trail.Record(_admin, AuditActions.PasswordReset, "USER", "u-1", new
        {
            Username = "trainee01",
            TemporaryPassword = "Tmp-1234-5678",
            Inner = new { RefreshToken = "abc", Keep = 1 },
            Items = new[] { new { NewPasswordHash = "$2a$..", Name = "ok" } },
        });

        var detail = _store.Audit.Single().Detail!;
        Assert.Contains("trainee01", detail, StringComparison.Ordinal);
        Assert.Contains("\"keep\":1", detail, StringComparison.Ordinal);
        Assert.Contains("\"name\":\"ok\"", detail, StringComparison.Ordinal);
        Assert.DoesNotContain("Tmp-1234", detail, StringComparison.Ordinal);
        Assert.DoesNotContain("abc", detail, StringComparison.Ordinal);
        Assert.DoesNotContain("$2a$", detail, StringComparison.Ordinal);
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
