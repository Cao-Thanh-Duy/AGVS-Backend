using AGVS.BLL.Common;
using AGVS.BLL.Modules.Auth;
using AGVS.BLL.Modules.Users.Dtos;
using AGVS.DAL.Entities;
using AGVS.DAL.Repositories;

using FluentValidation;

namespace AGVS.BLL.Modules.Users;

/// <summary>Quản lý tài khoản của Administrator (SRS 3.3.1, 3.3.3; UC-01, UC-02).</summary>
public interface IUserService
{
    Task<UserPageDto> ListAsync(ListUsersRequest request, CancellationToken ct = default);
    Task<UserDto> GetAsync(Guid userId, CancellationToken ct = default);
    /// <summary>Gợi ý tên đăng nhập AGVS.&lt;viết tắt họ đệm&gt;-&lt;Tên&gt; cho P-06, thêm số khi trùng (Duy 27/11).</summary>
    Task<UsernameSuggestionDto> SuggestUsernameAsync(string? fullName, CancellationToken ct = default);
    Task<UserDto> CreateAsync(Guid actorId, CreateUserRequest request, CancellationToken ct = default);
    Task<UserDto> UpdateAsync(Guid actorId, Guid userId, UpdateUserRequest request, CancellationToken ct = default);
    Task<UserDto> AssignRoleAsync(Guid actorId, Guid userId, AssignRoleRequest request, CancellationToken ct = default);
    Task<TemporaryPasswordResponse> ResetPasswordAsync(Guid actorId, Guid userId, CancellationToken ct = default);
}

public sealed class UserService(
    IUserRepository users,
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork uow,
    IPasswordHasher hasher,
    IAuditTrail audit,
    IValidator<ListUsersRequest> listValidator,
    IValidator<CreateUserRequest> createValidator,
    IValidator<UpdateUserRequest> updateValidator,
    IValidator<AssignRoleRequest> roleValidator,
    TimeProvider clock) : IUserService
{
    /// <summary>Mật khẩu tạm dùng được 72 giờ (users.temp_password_expires_at).</summary>
    public static readonly TimeSpan TempPasswordLifetime = TimeSpan.FromHours(72);

    public async Task<UserPageDto> ListAsync(ListUsersRequest request, CancellationToken ct = default)
    {
        await listValidator.EnsureValidAsync(request, ct);
        var (items, total) = await users.ListAsync(
            new UserQuery(request.Page, request.PageSize, request.Sort, request.Q, request.Role, request.Status), ct);
        return new UserPageDto([.. items.Select(ToDto)], total, request.Page, request.PageSize);
    }

    public async Task<UserDto> GetAsync(Guid userId, CancellationToken ct = default) => ToDto(await Load(userId, ct));

    public async Task<UsernameSuggestionDto> SuggestUsernameAsync(string? fullName, CancellationToken ct = default)
    {
        if (UsernameGenerator.Base(fullName) is not { } baseName) return new UsernameSuggestionDto(null);
        return new UsernameSuggestionDto(UsernameGenerator.NextAvailable(baseName, await users.UsernamesStartingWithAsync(baseName, ct)));
    }

    public async Task<UserDto> CreateAsync(Guid actorId, CreateUserRequest request, CancellationToken ct = default)
    {
        await createValidator.EnsureValidAsync(request, ct);
        var actor = await Load(actorId, ct);
        var username = AccountRules.NormalizeUsername(request.Username);
        var email = AccountRules.NormalizeEmail(request.Email);
        if (await users.GetByUsernameAsync(username, ct) is not null)
            throw Duplicate("username", "Tên đăng nhập đã tồn tại");
        if (await users.EmailInUseAsync(email, null, ct))
            throw Duplicate("email", "Email đã được dùng");

        var user = new User
        {
            Username = username,
            FullName = request.FullName.Trim(),
            Email = email,
            Role = request.Role,
            PasswordHash = hasher.Hash(request.InitialPassword),
            // BR-05: tài khoản mới phải đổi mật khẩu ở lần đăng nhập đầu
            MustChangePassword = true,
            CreatedAt = clock.GetUtcNow(),
        };
        users.Add(user);
        audit.Record(actor, AuditActions.UserCreated, "USER", user.Id.ToString(), new { user.Username, Role = user.Role.ToString() });
        await Save(ct);
        return ToDto(user);
    }

    public async Task<UserDto> UpdateAsync(Guid actorId, Guid userId, UpdateUserRequest request, CancellationToken ct = default)
    {
        await updateValidator.EnsureValidAsync(request, ct);
        var actor = await Load(actorId, ct);
        var user = await Load(userId, ct);
        EnsureRowVersion(user, request.RowVersion);

        var email = AccountRules.NormalizeEmail(request.Email);
        if (await users.EmailInUseAsync(email, user.Id, ct))
            throw Duplicate("email", "Email đã được dùng");

        var deactivating = user.Status == UserStatus.Active && request.Status == UserStatus.Inactive;
        if (deactivating && user.Role == UserRole.Admin && await users.CountActiveAdminsAsync(ct) <= 1)
            throw LastAdmin();

        user.FullName = request.FullName.Trim();
        user.Email = email;
        user.Status = request.Status;
        if (deactivating)
        {
            // Vô hiệu hoá: thu hồi mọi phiên ngay (SRS 3.3.1 Normal flow)
            var now = clock.GetUtcNow();
            user.TokenValidAfter = now;
            user.LauncherSessionId = null;
            await refreshTokens.RevokeAllForUserAsync(user.Id, now, ct);
        }
        audit.Record(actor, deactivating ? AuditActions.UserDeactivated : AuditActions.UserUpdated, "USER", user.Id.ToString(),
            new { user.Username, Status = user.Status.ToString() });
        await Save(ct);
        return ToDto(user);
    }

    public async Task<UserDto> AssignRoleAsync(Guid actorId, Guid userId, AssignRoleRequest request, CancellationToken ct = default)
    {
        await roleValidator.EnsureValidAsync(request, ct);
        var actor = await Load(actorId, ct);
        var user = await Load(userId, ct);
        EnsureRowVersion(user, request.RowVersion);
        if (user.Role == request.Role)
            throw new AppException(ErrorCodes.ValidationFailed, "Vai trò mới phải khác vai trò hiện tại")
            {
                Details = [new ErrorDetail("role", "Vai trò mới phải khác vai trò hiện tại")],
            };
        // BR-07: admin ACTIVE cuối cùng không đổi được vai trò (MSG-25)
        if (user.Role == UserRole.Admin && user.Status == UserStatus.Active && await users.CountActiveAdminsAsync(ct) <= 1)
            throw LastAdmin();

        var oldRole = user.Role;
        user.Role = request.Role;
        // BR-36: thu hồi mọi token, vai trò mới có hiệu lực ở lần đăng nhập sau
        var now = clock.GetUtcNow();
        user.TokenValidAfter = now;
        user.LauncherSessionId = null;
        await refreshTokens.RevokeAllForUserAsync(user.Id, now, ct);
        audit.Record(actor, AuditActions.RoleAssigned, "USER", user.Id.ToString(),
            new { user.Username, OldRole = oldRole.ToString(), NewRole = user.Role.ToString(), request.Reason });
        await Save(ct);
        return ToDto(user);
    }

    public async Task<TemporaryPasswordResponse> ResetPasswordAsync(Guid actorId, Guid userId, CancellationToken ct = default)
    {
        var actor = await Load(actorId, ct);
        var user = await Load(userId, ct);
        var password = AccountRules.GeneratePassword();
        var now = clock.GetUtcNow();
        user.PasswordHash = hasher.Hash(password);
        user.MustChangePassword = true;
        user.TempPasswordExpiresAt = now + TempPasswordLifetime;
        // Cấp mật khẩu tạm cũng mở khoá tài khoản và đăng xuất mọi nơi
        user.FailedLoginCount = 0;
        user.FailedLoginWindowStart = null;
        user.LockedUntil = null;
        user.TokenValidAfter = now;
        user.LauncherSessionId = null;
        await refreshTokens.RevokeAllForUserAsync(user.Id, now, ct);
        // Mật khẩu không bao giờ vào audit (BR-05)
        audit.Record(actor, AuditActions.PasswordReset, "USER", user.Id.ToString(), new { user.Username });
        await Save(ct);
        return new TemporaryPasswordResponse(password, user.TempPasswordExpiresAt.Value);
    }

    internal static UserDto ToDto(User u) => new(
        u.Id, u.Username, u.FullName, u.Email, u.Role, u.Status, u.MustChangePassword,
        u.LockedUntil, u.LastLoginAt, u.CreatedAt, u.RowVersion.ToString(System.Globalization.CultureInfo.InvariantCulture));

    private async Task<User> Load(Guid id, CancellationToken ct) =>
        await users.GetByIdAsync(id, ct) ?? throw new AppException(ErrorCodes.NotFound, "Không tìm thấy tài khoản", AppErrorKind.NotFound);

    private async Task Save(CancellationToken ct)
    {
        try
        {
            await uow.SaveChangesAsync(ct);
        }
        catch (ConcurrencyConflictException)
        {
            throw Concurrent();
        }
    }

    // Client gửi lại rowVersion đọc được lúc mở form; lệch → người khác đã sửa (MSG-26)
    private static void EnsureRowVersion(User user, string rowVersion)
    {
        if (!string.Equals(user.RowVersion.ToString(System.Globalization.CultureInfo.InvariantCulture), rowVersion.Trim(), StringComparison.Ordinal))
            throw Concurrent();
    }

    private static AppException Concurrent() =>
        new(ErrorCodes.ConcurrentEdit, "Tài khoản đã bị người khác sửa, tải lại rồi thử lại", AppErrorKind.Conflict);

    private static AppException LastAdmin() =>
        new(ErrorCodes.LastAdmin, "Không thể bỏ quyền Administrator đang hoạt động cuối cùng", AppErrorKind.BusinessRule);

    private static AppException Duplicate(string field, string message) =>
        new(ErrorCodes.Duplicate, message, AppErrorKind.Conflict) { Details = [new ErrorDetail(field, message)] };
}
