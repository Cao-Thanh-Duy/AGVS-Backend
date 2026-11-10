using AGVS.BLL.Common;
using AGVS.BLL.Modules.Client;
using AGVS.BLL.Modules.Results.Dtos;
using AGVS.DAL.Repositories;

using FluentValidation;

namespace AGVS.BLL.Modules.Results;

/// <summary>
/// Kết quả học viên (W-12), chi tiết và nhận xét phiên (W-13, S-06), lịch sử của học viên (S-07), học viên đang tập (SRS 3.13.1 – 3.13.3).
/// BR-11: giảng viên chỉ thấy học viên các lớp của mình, Training Manager thấy tất cả; kết quả chỉ tính enrollment ASSIGNED (BR-30, BR-39).
/// </summary>
public interface IResultService
{
    Task<PracticeHistoryDto> GetHistoryAsync(Guid userId, CancellationToken ct = default);
    Task<SessionDetailDto> GetSessionAsync(Guid actorId, Guid sessionId, CancellationToken ct = default);
    Task<SessionTrackDto> GetTrackAsync(Guid actorId, Guid sessionId, int everyNth, CancellationToken ct = default);
    Task<SessionSummaryDto> CommentAsync(Guid actorId, Guid sessionId, CommentSessionRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<InProgressSessionDto>> ListInProgressAsync(Guid actorId, Guid? classId, CancellationToken ct = default);
    Task<TraineeResultPageDto> ListResultsAsync(Guid actorId, ListResultsRequest request, CancellationToken ct = default);
    Task<ResultSummaryDto> GetSummaryAsync(Guid actorId, ResultFilter filter, CancellationToken ct = default);
    /// <summary>Xuất đúng các dòng đã lọc; quá 10.000 dòng → 422 EXPORT_TOO_LARGE (MSG-48); ghi audit RESULTS_EXPORTED.</summary>
    Task<ResultExport> ExportAsync(Guid actorId, ResultExportFormat format, ResultFilter filter, CancellationToken ct = default);
}

public sealed class ResultService(
    IResultRepository results,
    IUserRepository users,
    IClientContentService client,
    IAuditTrail audit,
    IUnitOfWork uow,
    IValidator<CommentSessionRequest> commentValidator,
    TimeProvider clock) : IResultService
{
    /// <summary>Quá số dòng này thì không xuất, yêu cầu thu hẹp bộ lọc (MSG-48).</summary>
    public const int MaxExportRows = 10_000;
    public const int MaxPageSize = 200;
    // Tạm giữ phụ thuộc tới khi cài đặt (test viết trước)
    private readonly object[] _pending = [results, users, client, audit, uow, commentValidator, clock];

    public Task<PracticeHistoryDto> GetHistoryAsync(Guid userId, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<SessionDetailDto> GetSessionAsync(Guid actorId, Guid sessionId, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<SessionTrackDto> GetTrackAsync(Guid actorId, Guid sessionId, int everyNth, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<SessionSummaryDto> CommentAsync(Guid actorId, Guid sessionId, CommentSessionRequest request, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<IReadOnlyList<InProgressSessionDto>> ListInProgressAsync(Guid actorId, Guid? classId, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<TraineeResultPageDto> ListResultsAsync(Guid actorId, ListResultsRequest request, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<ResultSummaryDto> GetSummaryAsync(Guid actorId, ResultFilter filter, CancellationToken ct = default) => throw new NotImplementedException();
    public Task<ResultExport> ExportAsync(Guid actorId, ResultExportFormat format, ResultFilter filter, CancellationToken ct = default) => throw new NotImplementedException();
}
