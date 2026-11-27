using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Modules.Users;
using AGVS.BLL.Modules.Users.Dtos;
using AGVS.DAL.Entities;

using Microsoft.AspNetCore.Mvc;

namespace AGVS.API.Endpoints;

/// <summary>Quản lý tài khoản W-03, P-06, P-07 (SRS 3.3.1 – 3.3.3) — chỉ Administrator (USER_MANAGE).</summary>
public static class UserEndpoints
{
    public static RouteGroupBuilder MapUserEndpoints(this RouteGroupBuilder api)
    {
        var users = api.MapGroup("/users").WithTags("Users").RequireAuthorization(Policies.Admin);

        users.MapGet("/", (
                [FromQuery] int? page, [FromQuery] int? pageSize, [FromQuery] string? sort, [FromQuery] string? q,
                [FromQuery] string? role, [FromQuery] string? status, IUserService service, CancellationToken ct) =>
                service.ListAsync(new ListUsersRequest(page ?? 1, pageSize ?? 20, sort, q,
                    QueryEnum.Parse<UserRole>(role, "role"), QueryEnum.Parse<UserStatus>(status, "status")), ct))
            .WithSummary("Danh sách tài khoản (W-03): tìm theo họ tên / tên đăng nhập, lọc vai trò, trạng thái")
            .Produces<UserPageDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden);

        users.MapGet("/username-suggestion", ([FromQuery] string? fullName, IUserService service, CancellationToken ct) =>
                service.SuggestUsernameAsync(fullName, ct))
            .WithSummary("Gợi ý tên đăng nhập theo họ tên (P-06): AGVS.<chữ đầu họ và đệm>-<Tên>, thêm số khi trùng")
            .Produces<UsernameSuggestionDto>()
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden);

        users.MapPost("/", async (CreateUserRequest body, HttpContext http, IUserService service, CancellationToken ct) =>
            {
                var created = await service.CreateAsync(http.User.GetUserId(), body, ct);
                return TypedResults.Created($"/api/v1/users/{created.Id}", created);
            })
            .WithSummary("Tạo tài khoản (P-06) — phải đổi mật khẩu ở lần đăng nhập đầu (BR-05)")
            .Produces<UserDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        users.MapGet("/{userId:guid}", (Guid userId, IUserService service, CancellationToken ct) =>
                service.GetAsync(userId, ct))
            .WithSummary("Chi tiết tài khoản")
            .Produces<UserDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        users.MapPut("/{userId:guid}", (Guid userId, UpdateUserRequest body, HttpContext http, IUserService service, CancellationToken ct) =>
                service.UpdateAsync(http.User.GetUserId(), userId, body, ct))
            .WithSummary("Sửa họ tên, email, trạng thái (vô hiệu hoá thu hồi mọi phiên; không bỏ được admin cuối, BR-07)")
            .Produces<UserDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        users.MapPut("/{userId:guid}/role", (Guid userId, AssignRoleRequest body, HttpContext http, IUserService service, CancellationToken ct) =>
                service.AssignRoleAsync(http.User.GetUserId(), userId, body, ct))
            .WithSummary("Đổi vai trò (SRS 3.3.3) — thu hồi mọi token, có hiệu lực ở lần đăng nhập sau (BR-36)")
            .Produces<UserDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        users.MapPost("/{userId:guid}/reset-password", (Guid userId, HttpContext http, IUserService service, CancellationToken ct) =>
                service.ResetPasswordAsync(http.User.GetUserId(), userId, ct))
            .WithSummary("Cấp mật khẩu tạm (hiển thị một lần, hiệu lực 72 giờ, phải đổi khi đăng nhập)")
            .Produces<TemporaryPasswordResponse>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        users.MapGet("/import/template", ([FromQuery] string? format, IUserImportService service) =>
            {
                var file = service.GetTemplate(format ?? "XLSX");
                return TypedResults.File(file.Content, file.ContentType, file.FileName);
            })
            .WithSummary("Tải mẫu file import (fullName, userName, email)")
            .Produces(StatusCodes.Status200OK, contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

        users.MapPost("/import/preview", async (IFormFile file, HttpContext http, IUserImportService service, CancellationToken ct) =>
            {
                await using var stream = file.OpenReadStream();
                return await service.PreviewAsync(http.User.GetUserId(), new ImportFile(file.FileName, file.Length, stream), ct);
            })
            .WithSummary("Kiểm tra file import, chưa tạo tài khoản (SRS 3.3.2, BR-31)")
            .Produces<UserImportPreviewDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            // API dùng JWT bearer, không dùng cookie xác thực cho route này → không cần antiforgery token
            .DisableAntiforgery();

        users.MapPost("/import/confirm", (ConfirmUserImportRequest body, HttpContext http, IUserImportService service, CancellationToken ct) =>
                service.ConfirmAsync(http.User.GetUserId(), body, ct))
            .WithSummary("Xác nhận tạo các dòng hợp lệ — trả mật khẩu khởi tạo một lần")
            .Produces<UserImportResultDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
