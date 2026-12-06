using AGVS.BLL.Common;
using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Users.Dtos;

/// <summary>Schema User của docs/api/openapi.yaml (W-03, P-06).</summary>
public sealed record UserDto(
    Guid Id,
    string Username,
    string FullName,
    string? Email,
    UserRole Role,
    UserStatus Status,
    bool MustChangePassword,
    DateTimeOffset? LockedUntil,
    DateTimeOffset? LastLoginAt,
    DateTimeOffset CreatedAt,
    string RowVersion);

/// <summary>Schema UserPage: PageMeta + items.</summary>
public sealed record UserPageDto(IReadOnlyList<UserDto> Items, int Total, int Page, int PageSize);

public sealed record CreateUserRequest(string Username, string FullName, string Email, UserRole Role, string InitialPassword);

/// <summary>Tên đăng nhập gợi ý theo họ tên (AGVS.CT-Duy), đã tránh trùng; null khi họ tên không có chữ dùng được.</summary>
public sealed record UsernameSuggestionDto(string? Username);

public sealed record UpdateUserRequest(string FullName, string Email, UserStatus Status, string RowVersion);

public sealed record AssignRoleRequest(UserRole Role, string? Reason, string RowVersion);

public sealed record TemporaryPasswordResponse(string TemporaryPassword, DateTimeOffset ExpiresAt);

public sealed record ListUsersRequest(int Page = 1, int PageSize = 20, string? Sort = null, string? Q = null, UserRole? Role = null, UserStatus? Status = null);

// Import (SRS 3.3.2, BR-31)

/// <summary>UsernameGenerated: ô userName trong file trống, tên do hệ thống sinh (AGVS.CT-Duy).</summary>
public sealed record UserImportRowDto(int RowNumber, string FullName, string Username, string Email, bool Valid, IReadOnlyList<ErrorDetail> Errors, bool UsernameGenerated = false);

public sealed record UserImportPreviewDto(Guid PreviewId, int ValidCount, int InvalidCount, IReadOnlyList<UserImportRowDto> Rows);

public sealed record ConfirmUserImportRequest(Guid PreviewId);

public sealed record ImportedAccountDto(string Username, string FullName, string InitialPassword);

public sealed record UserImportResultDto(int CreatedCount, IReadOnlyList<ImportedAccountDto> Accounts);

/// <summary>File gửi lên để xem trước (API đọc từ multipart rồi chuyển xuống BLL).</summary>
public sealed record ImportFile(string FileName, long Length, Stream Content);

public sealed record FileDownload(string FileName, string ContentType, byte[] Content);
