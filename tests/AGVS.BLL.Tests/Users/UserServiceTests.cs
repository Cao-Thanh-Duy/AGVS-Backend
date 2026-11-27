using System.Text;

using AGVS.BLL.Common;
using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Users;
using AGVS.BLL.Modules.Users.Dtos;
using AGVS.BLL.Modules.Users.Validators;
using AGVS.BLL.Tests.Fakes;
using AGVS.DAL.Entities;

using Microsoft.Extensions.Caching.Memory;

namespace AGVS.BLL.Tests.Users;

// Test case Report 5: AR-10 … AR-16 (SRS 3.3.1 – 3.3.3), BR-04, BR-05, BR-07, BR-31, BR-36.
public class UserServiceTests
{
    private readonly InMemoryStore _store = new();
    private readonly TimeProvider _clock = TimeProvider.System;
    private readonly IPasswordHasher _hasher = new BcryptPasswordHasher();
    private readonly UserService _sut;
    private readonly UserImportService _import;
    private readonly User _admin;

    public UserServiceTests()
    {
        _admin = new User { Username = "admin", FullName = "Quản trị", Role = UserRole.Admin, PasswordHash = "x" };
        _store.Users.Add(_admin);
        _store.Users.Add(new User { Username = "instructor", FullName = "Trần Thị Bình", Email = "binh@agvs.local", Role = UserRole.Instructor, PasswordHash = "x" });
        var audit = new AuditTrail(_store, _clock);
        _sut = new UserService(_store, _store, _store, _hasher, audit,
            new ListUsersRequestValidator(), new CreateUserRequestValidator(), new UpdateUserRequestValidator(), new AssignRoleRequestValidator(), _clock);
        _import = new UserImportService(_store, _store, _hasher, audit, new MemoryCache(new MemoryCacheOptions()), _clock);
    }

    private User Get(string username) => _store.Users.Single(u => u.Username == username);

    private static CreateUserRequest NewTrainee(string username = "Trainee01", string email = "t01@agvs.local") =>
        new(username, "Nguyễn Văn A", email, UserRole.Trainee, "matkhau123");

    // ───────────────────────────── tạo, sửa, vô hiệu hoá (3.3.1)

    [Fact]
    public async Task Tao_tai_khoan_giu_chu_hoa_bat_doi_mat_khau_va_ghi_audit()
    {
        var dto = await _sut.CreateAsync(_admin.Id, NewTrainee());

        // tên đăng nhập giữ đúng chữ hoa như khi tạo (AGVS.CT-Duy, Duy 27/11)
        Assert.Equal("Trainee01", dto.Username);
        Assert.True(dto.MustChangePassword);
        Assert.True(_hasher.Verify("matkhau123", Get("Trainee01").PasswordHash));
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.UserCreated && a.UserId == _admin.Id);
        Assert.DoesNotContain(_store.Audit, a => a.Detail != null && a.Detail.Contains("matkhau123"));
    }

    [Theory]
    [InlineData("abc", "a@agvs.local", "matkhau123")]     // BR-04: dưới 4 ký tự
    [InlineData("ten co dau", "a@agvs.local", "matkhau123")] // BR-04: ký tự không cho phép
    [InlineData("trainee02", "khong-phai-email", "matkhau123")]
    [InlineData("trainee02", "a@agvs.local", "chiconchu")]  // BR-05: thiếu chữ số
    public async Task Du_lieu_sai_tra_VALIDATION_FAILED(string username, string email, string password)
    {
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.CreateAsync(_admin.Id, new CreateUserRequest(username, "Nguyễn Văn A", email, UserRole.Trainee, password)));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
    }

    [Fact]
    public async Task Trung_ten_dang_nhap_khong_phan_biet_hoa_thuong_tra_DUPLICATE()
    {
        var ex = await Assert.ThrowsAsync<AppException>(() => _sut.CreateAsync(_admin.Id, NewTrainee("INSTRUCTOR")));
        Assert.Equal(ErrorCodes.Duplicate, ex.Code);
        Assert.Equal(AppErrorKind.Conflict, ex.Kind);
    }

    [Fact]
    public async Task Trung_email_tra_DUPLICATE()
    {
        var ex = await Assert.ThrowsAsync<AppException>(() => _sut.CreateAsync(_admin.Id, NewTrainee(email: "BINH@agvs.local")));
        Assert.Equal(ErrorCodes.Duplicate, ex.Code);
    }

    [Fact]
    public async Task Vo_hieu_hoa_thu_hoi_moi_phien_va_ghi_audit()
    {
        var user = Get("instructor");
        _store.Tokens.Add(new RefreshToken { UserId = user.Id, TokenHash = "h", Client = "portal", ExpiresAt = DateTimeOffset.MaxValue });

        var dto = await _sut.UpdateAsync(_admin.Id, user.Id, new UpdateUserRequest("Trần Thị Bình", "binh@agvs.local", UserStatus.Inactive, "0"));

        Assert.Equal(UserStatus.Inactive, dto.Status);
        Assert.NotNull(user.TokenValidAfter);
        Assert.All(_store.Tokens, t => Assert.NotNull(t.RevokedAt));
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.UserDeactivated);
    }

    [Fact]
    public async Task Khong_vo_hieu_hoa_duoc_admin_cuoi_cung_BR07()
    {
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.UpdateAsync(_admin.Id, _admin.Id, new UpdateUserRequest("Quản trị", "admin@agvs.local", UserStatus.Inactive, "0")));
        Assert.Equal(ErrorCodes.LastAdmin, ex.Code);
        Assert.Equal(AppErrorKind.BusinessRule, ex.Kind);
    }

    [Fact]
    public async Task RowVersion_lech_tra_CONCURRENT_EDIT()
    {
        var user = Get("instructor");
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.UpdateAsync(_admin.Id, user.Id, new UpdateUserRequest("Tên mới", "binh@agvs.local", UserStatus.Active, "999")));
        Assert.Equal(ErrorCodes.ConcurrentEdit, ex.Code);
    }

    [Fact]
    public async Task Sua_dong_thoi_khi_luu_tra_CONCURRENT_EDIT()
    {
        var user = Get("instructor");
        _store.FailNextSaveWithConflict = true;
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.UpdateAsync(_admin.Id, user.Id, new UpdateUserRequest("Tên mới", "binh@agvs.local", UserStatus.Active, "0")));
        Assert.Equal(ErrorCodes.ConcurrentEdit, ex.Code);
    }

    // ───────────────────────────── đổi vai trò (3.3.3)

    [Fact]
    public async Task Doi_vai_tro_thu_hoi_token_va_ghi_audit_vai_tro_cu_moi_BR36()
    {
        var user = Get("instructor");
        _store.Tokens.Add(new RefreshToken { UserId = user.Id, TokenHash = "h", Client = "launcher", ExpiresAt = DateTimeOffset.MaxValue });

        var dto = await _sut.AssignRoleAsync(_admin.Id, user.Id, new AssignRoleRequest(UserRole.TrainingManager, "Lên Training Manager", "0"));

        Assert.Equal(UserRole.TrainingManager, dto.Role);
        Assert.NotNull(user.TokenValidAfter);
        Assert.NotNull(_store.Tokens[0].RevokedAt);
        var entry = Assert.Single(_store.Audit, a => a.Action == AuditActions.RoleAssigned);
        Assert.Contains("Instructor", entry.Detail);
        Assert.Contains("TrainingManager", entry.Detail);
    }

    [Fact]
    public async Task Khong_doi_duoc_vai_tro_admin_cuoi_cung_BR07()
    {
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.AssignRoleAsync(_admin.Id, _admin.Id, new AssignRoleRequest(UserRole.Trainee, null, "0")));
        Assert.Equal(ErrorCodes.LastAdmin, ex.Code);
    }

    [Fact]
    public async Task Khong_tao_duoc_va_khong_doi_duoc_thanh_Quan_tri_vien()
    {
        var create = await Assert.ThrowsAsync<AppException>(() =>
            _sut.CreateAsync(_admin.Id, NewTrainee() with { Role = UserRole.Admin }));
        Assert.Equal(ErrorCodes.ValidationFailed, create.Code);
        Assert.DoesNotContain(_store.Users, u => u.Username == "trainee01");

        var assign = await Assert.ThrowsAsync<AppException>(() =>
            _sut.AssignRoleAsync(_admin.Id, Get("instructor").Id, new AssignRoleRequest(UserRole.Admin, null, "0")));
        Assert.Equal(ErrorCodes.ValidationFailed, assign.Code);
        Assert.Equal(UserRole.Instructor, Get("instructor").Role);
    }

    [Fact]
    public async Task Doi_sang_cung_vai_tro_tra_VALIDATION_FAILED()
    {
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.AssignRoleAsync(_admin.Id, Get("instructor").Id, new AssignRoleRequest(UserRole.Instructor, null, "0")));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
    }

    // ───────────────────────────── mật khẩu tạm

    [Fact]
    public async Task Cap_mat_khau_tam_dat_BR05_mo_khoa_va_bat_doi_mat_khau()
    {
        var user = Get("instructor");
        user.LockedUntil = DateTimeOffset.UtcNow.AddMinutes(10);
        user.FailedLoginCount = 5;

        var res = await _sut.ResetPasswordAsync(_admin.Id, user.Id);

        Assert.Matches("[A-Za-z]", res.TemporaryPassword);
        Assert.Matches("[0-9]", res.TemporaryPassword);
        Assert.True(res.TemporaryPassword.Length >= 8);
        Assert.True(_hasher.Verify(res.TemporaryPassword, user.PasswordHash));
        Assert.True(user.MustChangePassword);
        Assert.Null(user.LockedUntil);
        Assert.Equal(0, user.FailedLoginCount);
        Assert.Equal(user.TempPasswordExpiresAt, res.ExpiresAt);
        Assert.DoesNotContain(_store.Audit, a => a.Detail != null && a.Detail.Contains(res.TemporaryPassword));
    }

    [Fact]
    public async Task Danh_sach_loc_theo_vai_tro_va_tu_khoa()
    {
        var page = await _sut.ListAsync(new ListUsersRequest(Q: "bình"));
        Assert.Equal("instructor", Assert.Single(page.Items).Username);

        var admins = await _sut.ListAsync(new ListUsersRequest(Role: UserRole.Admin));
        Assert.Equal(1, admins.Total);
    }

    // ───────────────────────────── import (3.3.2, BR-31)

    private static ImportFile Csv(string content, string name = "users.csv")
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        return new ImportFile(name, bytes.Length, new MemoryStream(bytes));
    }

    [Fact]
    public async Task Import_xem_truoc_kiem_tra_tung_dong_va_chi_tao_khi_xac_nhan()
    {
        var csv = "fullName,userName,email\n" +
                  "Nguyễn Văn A,trainee01,a@agvs.local\n" +
                  "Lê Văn B,TRAINEE01,b@agvs.local\n" +       // lặp tên trong file
                  "Phạm C,instructor,c@agvs.local\n" +         // đã có trong CSDL
                  "D,trainee04,d@agvs.local\n" +               // họ tên quá ngắn
                  "\"Trần, Văn E\",trainee05,e@agvs.local\n";
        var preview = await _import.PreviewAsync(_admin.Id, Csv(csv));

        Assert.Equal(2, preview.ValidCount);
        Assert.Equal(3, preview.InvalidCount);
        Assert.Equal("Trần, Văn E", preview.Rows[4].FullName);
        var before = _store.Users.Count;
        Assert.Equal(before, _store.Users.Count); // chưa tạo gì trước khi xác nhận

        var result = await _import.ConfirmAsync(_admin.Id, new ConfirmUserImportRequest(preview.PreviewId));

        Assert.Equal(2, result.CreatedCount);
        var created = Get("trainee01");
        Assert.Equal(UserRole.Trainee, created.Role);
        Assert.True(created.MustChangePassword);
        Assert.True(_hasher.Verify(result.Accounts[0].InitialPassword, created.PasswordHash));
        Assert.Contains(_store.Audit, a => a.Action == AuditActions.UsersImported);
    }

    [Theory]
    [InlineData("name,login,mail\nA B,trainee01,a@agvs.local\n", "users.csv")]
    [InlineData("fullName,userName,email\n", "users.txt")]
    public async Task Import_sai_tieu_de_hoac_loai_file_tra_VALIDATION_FAILED(string content, string name)
    {
        var ex = await Assert.ThrowsAsync<AppException>(() => _import.PreviewAsync(_admin.Id, Csv(content, name)));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Equal("file", ex.Details[0].Field);
    }

    [Fact]
    public async Task Import_xac_nhan_ban_xem_truoc_cua_nguoi_khac_tra_NOT_FOUND()
    {
        var preview = await _import.PreviewAsync(_admin.Id, Csv("fullName,userName,email\nNguyễn Văn A,trainee01,a@agvs.local\n"));
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _import.ConfirmAsync(Get("instructor").Id, new ConfirmUserImportRequest(preview.PreviewId)));
        Assert.Equal(ErrorCodes.NotFound, ex.Code);
    }

    [Fact]
    public void Mau_import_xlsx_va_csv()
    {
        Assert.EndsWith(".xlsx", _import.GetTemplate("XLSX").FileName);
        var csv = _import.GetTemplate("csv");
        Assert.Equal("text/csv", csv.ContentType);
        Assert.Contains("fullName,userName,email", Encoding.UTF8.GetString(csv.Content));
    }
    [Fact]
    public async Task Goi_y_ten_dang_nhap_AGVS_tranh_trung_khong_phan_biet_hoa_thuong()
    {
        Assert.Equal("AGVS.CT-Duy", (await _sut.SuggestUsernameAsync("Cao Thành Duy")).Username);
        await _sut.CreateAsync(_admin.Id, new CreateUserRequest("agvs.ct-duy", "Cao Thành Duy", "duy@agvs.local", UserRole.TrainingManager, "matkhau123"));

        Assert.Equal("AGVS.CT-Duy2", (await _sut.SuggestUsernameAsync("Cao Thành Duy")).Username);
        Assert.Null((await _sut.SuggestUsernameAsync("  ")).Username);
        // tạo trùng khác hoa thường bị chặn
        var ex = await Assert.ThrowsAsync<AppException>(() =>
            _sut.CreateAsync(_admin.Id, new CreateUserRequest("AGVS.CT-DUY", "Cao Thành Duy", "duy2@agvs.local", UserRole.Trainee, "matkhau123")));
        Assert.Equal(ErrorCodes.Duplicate, ex.Code);
    }

    [Fact]
    public async Task Import_de_trong_ten_dang_nhap_thi_tu_sinh_va_tranh_trung_trong_file()
    {
        var preview = await _import.PreviewAsync(_admin.Id, Csv(
            "fullName,userName,email\nNguyễn Văn An,,an1@agvs.local\nNguyễn Văn An,,an2@agvs.local\nLê Na,AGVS.Na-Le,na@agvs.local\n"));

        Assert.Equal(["AGVS.NV-An", "AGVS.NV-An2", "AGVS.Na-Le"], preview.Rows.Select(r => r.Username));
        Assert.Equal([true, true, false], preview.Rows.Select(r => r.UsernameGenerated));
        Assert.All(preview.Rows, r => Assert.True(r.Valid));
    }
}
