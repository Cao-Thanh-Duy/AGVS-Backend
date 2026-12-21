using AGVS.API.Auth;
using AGVS.API.Middleware;
using AGVS.BLL.Modules.Exercises;
using AGVS.BLL.Modules.Exercises.Dtos;
using AGVS.DAL.Entities;

using Microsoft.AspNetCore.Mvc;

namespace AGVS.API.Endpoints;

/// <summary>
/// Bài tập W-07, W-08, W-09, P-10 (SRS 3.6.1 – 3.6.4). EXERCISE_AUTHOR: Training Manager + Instructor; EXERCISE_REVIEW: Training
/// Manager (duyệt, publish, withdraw, retire, hàng chờ). Quyền theo chủ bài (BR-12) kiểm tra ở BLL.
/// </summary>
public static class ExerciseEndpoints
{
    public static RouteGroupBuilder MapExerciseEndpoints(this RouteGroupBuilder api)
    {
        var ex = api.MapGroup("/exercises").WithTags("Exercises").RequireAuthorization(Policies.Instructor);

        ex.MapGet("/", ([FromQuery] int? page, [FromQuery] int? pageSize, [FromQuery] string? sort, [FromQuery] string? q,
                [FromQuery] Guid? vehicleId, [FromQuery] string? status, [FromQuery] bool? mine, [FromQuery] bool? predefined,
                [FromQuery] string? purpose,
                HttpContext http, IExerciseService service, CancellationToken ct) =>
                service.ListAsync(http.User.GetUserId(), new ListExercisesRequest(page ?? 1, pageSize ?? 20, sort, q, vehicleId,
                    QueryEnum.Parse<VersionStatus>(status, "status"), mine, predefined,
                    QueryEnum.Parse<ExercisePurpose>(purpose, "purpose")), ct))
            .WithSummary("Danh sách bài tập (W-07): Instructor thấy bài của mình và bài READY/PUBLISHED; Training Manager thấy tất cả")
            .Produces<ExercisePageDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        ex.MapPost("/", async (ExerciseVersionInput body, HttpContext http, IExerciseService service, CancellationToken ct) =>
            {
                var created = await service.CreateAsync(http.User.GetUserId(), body, ct);
                return TypedResults.Created($"/api/v1/exercises/{created.Id}", created);
            })
            .WithSummary("Tạo bài tập với phiên bản DRAFT đầu tiên (SRS 3.6.1, 3.6.2)")
            .Produces<ExerciseDetailDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        ex.MapGet("/{exerciseId:guid}", (Guid exerciseId, HttpContext http, IExerciseService service, CancellationToken ct) =>
                service.GetAsync(http.User.GetUserId(), exerciseId, ct))
            .WithSummary("Chi tiết bài tập kèm phiên bản hiện tại và phiên bản đang soạn")
            .Produces<ExerciseDetailDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        ex.MapPut("/{exerciseId:guid}/draft", (Guid exerciseId, ExerciseVersionInput body, HttpContext http, IExerciseService service, CancellationToken ct) =>
                service.SaveDraftAsync(http.User.GetUserId(), exerciseId, body, ct))
            .WithSummary("Lưu bản nháp — DRAFT ghi đè (cần rowVersion); RETURNED/READY/PUBLISHED tạo phiên bản DRAFT kế tiếp (BR-20)")
            .Produces<ExerciseVersionDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        ex.MapDelete("/{exerciseId:guid}", async (Guid exerciseId, HttpContext http, IExerciseService service, CancellationToken ct) =>
            {
                await service.DeleteAsync(http.User.GetUserId(), exerciseId, ct);
                return TypedResults.NoContent();
            })
            .WithSummary("Xoá bài của tôi — nháp / bị trả lại, hoặc READY chưa giao lớp, chưa có học viên làm; lượt chạy thử xoá theo (contract.32)")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        ex.MapPost("/{exerciseId:guid}/duplicate", async (Guid exerciseId, DuplicateExerciseRequest body, HttpContext http, IExerciseService service, CancellationToken ct) =>
            {
                var created = await service.DuplicateAsync(http.User.GetUserId(), exerciseId, body, ct);
                return TypedResults.Created($"/api/v1/exercises/{created.Id}", created);
            })
            .WithSummary("Nhân bản bài READY hoặc PUBLISHED thành bài DRAFT mới của tôi")
            .Produces<ExerciseDetailDto>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        ex.MapGet("/{exerciseId:guid}/versions", (Guid exerciseId, HttpContext http, IExerciseService service, CancellationToken ct) =>
                service.ListVersionsAsync(http.User.GetUserId(), exerciseId, ct))
            .WithSummary("Các phiên bản của bài (lịch sử duyệt)")
            .Produces<IReadOnlyList<ExerciseVersionSummaryDto>>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        var v = api.MapGroup("/exercise-versions/{versionId:guid}").WithTags("Exercises").RequireAuthorization(Policies.Instructor);

        v.MapGet("/", (Guid versionId, HttpContext http, IExerciseService service, CancellationToken ct) =>
                service.GetVersionAsync(http.User.GetUserId(), versionId, ct))
            .WithSummary("Chi tiết một phiên bản (giai đoạn, quy tắc đánh giá, điều kiện hoàn thành)")
            .Produces<ExerciseVersionDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        v.MapPost("/validate", (Guid versionId, HttpContext http, IExerciseService service, CancellationToken ct) =>
                service.ValidateAsync(http.User.GetUserId(), versionId, ct))
            .WithSummary("Kiểm tra đủ điều kiện nộp (BR-23) mà không đổi trạng thái")
            .Produces<ExerciseValidationResultDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        v.MapPost("/submit", (Guid versionId, [FromBody] SubmitRequest? body, HttpContext http, IExerciseService service, CancellationToken ct) =>
                service.SubmitAsync(http.User.GetUserId(), versionId, body ?? new SubmitRequest(null), ct))
            .WithSummary("Nộp phiên bản DRAFT để duyệt (SRS 3.6.3) — Training Manager nộp thì READY ngay (BR-19); thiếu → 422 EXERCISE_INCOMPLETE")
            .Produces<ExerciseVersionSummaryDto>()
            .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        v.MapPost("/review", (Guid versionId, ReviewDecisionRequest body, HttpContext http, IExerciseService service, CancellationToken ct) =>
                service.ReviewAsync(http.User.GetUserId(), versionId, body, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Duyệt (READY) hoặc trả lại (RETURNED, lý do ≥ 10 ký tự — MSG-51) phiên bản PENDING (SRS 3.6.4)")
            .Produces<ExerciseVersionSummaryDto>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        v.MapPost("/publish", (Guid versionId, HttpContext http, IExerciseService service, CancellationToken ct) =>
                service.PublishAsync(http.User.GetUserId(), versionId, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Đưa bài READY vào thư viện luyện tập — PUBLISHED (UC-49)")
            .Produces<ExerciseVersionSummaryDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        v.MapPost("/withdraw", (Guid versionId, HttpContext http, IExerciseService service, CancellationToken ct) =>
                service.WithdrawAsync(http.User.GetUserId(), versionId, ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Rút bài PUBLISHED khỏi thư viện luyện tập về READY (UC-49)")
            .Produces<ExerciseVersionSummaryDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        v.MapPost("/retire", (Guid versionId, [FromBody] RetireRequest? body, HttpContext http, IExerciseService service, CancellationToken ct) =>
                service.RetireAsync(http.User.GetUserId(), versionId, body ?? new RetireRequest(null), ct))
            .RequireAuthorization(Policies.Manager)
            .WithSummary("Ngừng dùng phiên bản READY hoặc PUBLISHED — đóng các bài giao đang mở (MSG-61)")
            .Produces<ExerciseVersionSummaryDto>()
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status422UnprocessableEntity);

        // Duy 21/12: q tìm theo tên / mã bài / người soạn, vehicleId lọc theo xe; sort=-submittedAt đưa bài mới nộp lên đầu; bỏ trống / submittedAt = cũ nhất trước như cũ
        api.MapGet("/exercise-reviews", ([FromQuery] int? page, [FromQuery] int? pageSize, [FromQuery] string? sort, [FromQuery] string? q, [FromQuery] Guid? vehicleId, HttpContext http, IExerciseService service, CancellationToken ct) =>
                service.ListPendingAsync(http.User.GetUserId(), page ?? 1, pageSize ?? 20, string.Equals(sort, "-submittedAt", StringComparison.OrdinalIgnoreCase), q, vehicleId, ct))
            .WithTags("Exercises").RequireAuthorization(Policies.Manager)
            .WithSummary("Hàng chờ duyệt (W-09) — các phiên bản PENDING của tác giả khác, cũ nhất trước (sort=-submittedAt: mới nhất trước)")
            .Produces<ExerciseVersionPageDto>();

        return api;
    }
}
