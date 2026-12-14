using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Modules.Classes;
using AGVS.BLL.Modules.Classes.Dtos;
using AGVS.DAL.Entities;

using Microsoft.AspNetCore.Mvc;

namespace AGVS.API.Endpoints;

/// <summary>
/// Lớp, thành viên, vào lớp bằng mã, giao bài — W-10, W-11, P-11, P-12, P-15 (SRS 3.7). Giảng viên và Training Manager quản lý lớp
/// (CLASS_MANAGE_OWN, quyền theo chủ lớp kiểm tra ở BLL — BR-12); học viên dùng /me/classes (EXERCISE_PRACTISE).
/// </summary>
public static class ClassEndpoints
{
    public static RouteGroupBuilder MapClassEndpoints(this RouteGroupBuilder api)
    {
        MapClasses(api.MapGroup("/classes").WithTags("Classes").RequireAuthorization(Policies.Instructor));
        MapMyClasses(api.MapGroup("/me/classes").WithTags("Classes").RequireAuthorization(Policies.Trainee));
        MapAssignments(api);
        return api;
    }

    private static void MapClasses(RouteGroupBuilder g)
    {
        g.MapGet("/", ([FromQuery] int? page, [FromQuery] int? pageSize, [FromQuery] string? q, [FromQuery] string? status, [FromQuery] Guid? courseId,
                HttpContext http, IClassService service, CancellationToken ct) =>
                service.ListAsync(http.User.GetUserId(),
                    new ListClassesRequest(page ?? 1, pageSize ?? 20, q, QueryEnum.Parse<ClassStatus>(status, "status"), courseId), ct))
            .WithSummary("Lớp của tôi — Training Manager thấy mọi lớp (W-10)")
            .Produces<ClassPageDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        g.MapPost("/", async (ClassInput body, HttpContext http, IClassService service, CancellationToken ct) =>
            {
                var created = await service.CreateAsync(http.User.GetUserId(), body, ct);
                return TypedResults.Created($"/api/v1/classes/{created.Id}", created);
            })
            .WithSummary("Tạo lớp; mã lớp 6 ký tự do hệ thống sinh (SRS 3.7.1)")
            .Produces<TrainingClassDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict);

        g.MapGet("/{classId:guid}", (Guid classId, HttpContext http, IClassService service, CancellationToken ct) =>
                service.GetAsync(http.User.GetUserId(), classId, ct))
            .WithSummary("Chi tiết lớp")
            .Produces<TrainingClassDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        g.MapPut("/{classId:guid}", (Guid classId, ClassInput body, HttpContext http, IClassService service, CancellationToken ct) =>
                service.UpdateAsync(http.User.GetUserId(), classId, body, ct))
            .WithSummary("Sửa tên, mô tả, mở / đóng việc tham gia bằng mã lớp")
            .Produces<TrainingClassDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        g.MapPost("/{classId:guid}/archive", (Guid classId, HttpContext http, IClassService service, CancellationToken ct) =>
                service.ArchiveAsync(http.User.GetUserId(), classId, ct))
            .WithSummary("Kết thúc lớp (không xoá; ACTIVE → ARCHIVED, không vào lớp được nữa)")
            .Produces<TrainingClassDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        g.MapPost("/{classId:guid}/start", (Guid classId, HttpContext http, IClassService service, CancellationToken ct) =>
                service.StartAsync(http.User.GetUserId(), classId, ct))
            .WithSummary("Bắt đầu lớp sắp mở (PLANNED → ACTIVE, contract.56)")
            .Produces<TrainingClassDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        g.MapPost("/{classId:guid}/reopen", (Guid classId, HttpContext http, IClassService service, CancellationToken ct) =>
                service.ReopenAsync(http.User.GetUserId(), classId, ct))
            .WithSummary("Mở lại lớp đã kết thúc (ARCHIVED → ACTIVE, khoá phải đang mở, contract.56)")
            .Produces<TrainingClassDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        g.MapPost("/{classId:guid}/class-code", (Guid classId, HttpContext http, IClassService service, CancellationToken ct) =>
                service.RegenerateCodeAsync(http.User.GetUserId(), classId, ct))
            .WithSummary("Sinh lại mã lớp (mã cũ hết hiệu lực — BR-40)")
            .Produces<TrainingClassDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        g.MapGet("/{classId:guid}/members", (Guid classId, HttpContext http, IClassService service, CancellationToken ct) =>
                service.ListMembersAsync(http.User.GetUserId(), classId, ct))
            .WithSummary("Học viên của lớp")
            .Produces<IReadOnlyList<ClassMemberDto>>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        g.MapPost("/{classId:guid}/members", (Guid classId, AddMembersRequest body, HttpContext http, IClassService service, CancellationToken ct) =>
                service.AddMembersAsync(http.User.GetUserId(), classId, body, ct))
            .WithSummary("Thêm học viên theo danh sách tên đăng nhập (tối đa 500); tên không hợp lệ được báo và bỏ qua (MSG-32); học viên mới nhận bài giao đang mở (BR-25)")
            .Produces<AddMembersResultDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        g.MapDelete("/{classId:guid}/members/{userId:guid}", async (Guid classId, Guid userId, HttpContext http, IClassService service, CancellationToken ct) =>
            {
                await service.RemoveMemberAsync(http.User.GetUserId(), classId, userId, ct);
                return TypedResults.NoContent();
            })
            .WithSummary("Bỏ học viên khỏi lớp (kết quả cũ giữ nguyên)")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }

    private static void MapMyClasses(RouteGroupBuilder g)
    {
        g.MapGet("/", (HttpContext http, IClassService service, CancellationToken ct) => service.ListMyClassesAsync(http.User.GetUserId(), ct))
            .WithSummary("Các lớp tôi đã tham gia (P-15)")
            .Produces<IReadOnlyList<ClassInfoDto>>();

        g.MapPost("/lookup", (ClassCodeRequest body, HttpContext http, IClassService service, CancellationToken ct) =>
                service.LookupAsync(http.User.GetUserId(), body, ct))
            .WithSummary("Kiểm tra mã lớp, trả tên lớp và giảng viên (bước Check của P-15)")
            .Produces<ClassInfoDto>()
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        g.MapPost("/join", (ClassCodeRequest body, HttpContext http, IClassService service, CancellationToken ct) =>
                service.JoinAsync(http.User.GetUserId(), body, ct))
            .WithSummary("Tham gia lớp bằng mã lớp (SRS 3.7.3, BR-40) — mã sai hoặc lớp đã đóng: CLASS_CODE_INVALID; đã là thành viên: ALREADY_MEMBER")
            .Produces<ClassInfoDto>()
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);
    }

    private static void MapAssignments(RouteGroupBuilder api)
    {
        api.MapGet("/classes/{classId:guid}/assignments", (Guid classId, HttpContext http, IAssignmentService service, CancellationToken ct) =>
                service.ListAsync(http.User.GetUserId(), classId, ct))
            .WithTags("Assignments").RequireAuthorization(Policies.Instructor)
            .WithSummary("Bài đã giao cho lớp (W-11)")
            .Produces<IReadOnlyList<AssignmentDto>>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        api.MapPost("/classes/{classId:guid}/assignments", async (Guid classId, AssignExerciseRequest body, HttpContext http, IAssignmentService service, CancellationToken ct) =>
            {
                var created = await service.AssignAsync(http.User.GetUserId(), classId, body, ct);
                return TypedResults.Created($"/api/v1/assignments/{created.Id}", created);
            })
            .WithTags("Assignments").RequireAuthorization(Policies.Instructor)
            .WithSummary("Giao bài READY hoặc PUBLISHED cho lớp (SRS 3.7.2, BR-26) — enrollment ASSIGNED cho mọi học viên của lớp")
            .Produces<AssignmentDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        api.MapPut("/assignments/{assignmentId:guid}", (Guid assignmentId, UpdateAssignmentRequest body, HttpContext http, IAssignmentService service, CancellationToken ct) =>
                service.UpdateAsync(http.User.GetUserId(), assignmentId, body, ct))
            .WithTags("Assignments").RequireAuthorization(Policies.Instructor)
            .WithSummary("Đổi hạn nộp của bài giao đang mở")
            .Produces<AssignmentDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        api.MapPost("/assignments/{assignmentId:guid}/cancel", (Guid assignmentId, HttpContext http, IAssignmentService service, CancellationToken ct) =>
                service.CancelAsync(http.User.GetUserId(), assignmentId, ct))
            .WithTags("Assignments").RequireAuthorization(Policies.Instructor)
            .WithSummary("Huỷ bài giao (OPEN → CANCELLED): ẩn với học viên, giữ các phiên đã ghi")
            .Produces<AssignmentDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);
    }
}
