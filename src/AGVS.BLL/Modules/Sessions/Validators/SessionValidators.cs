using AGVS.BLL.Modules.Sessions.Dtos;
using AGVS.DAL.Entities;

using FluentValidation;

namespace AGVS.BLL.Modules.Sessions.Validators;

public sealed class StartSessionRequestValidator : AbstractValidator<StartSessionRequest>
{
    public StartSessionRequestValidator()
    {
        RuleFor(x => x.SessionId).NotEmpty();
        RuleFor(x => x.Mode).IsInEnum();
        RuleFor(x => x.ExerciseVersionId).NotEmpty();
        RuleFor(x => x.AssignmentId).NotEmpty().When(x => x.Mode == EnrollmentType.Assigned).WithMessage("Bài giao cần assignmentId");
        RuleFor(x => x.TimeOfDay).IsInEnum();
        RuleFor(x => x.ClientVersion).NotEmpty().MaximumLength(32);
    }
}

/// <summary>Kiểm tra cấu trúc bản ghi (400). Nội dung sai nghiệp vụ (stage lạ, thời gian ngược, loại lỗi lạ) trả 422 SESSION_REJECTED ở service.</summary>
public sealed class SessionRecordValidator : AbstractValidator<SessionRecord>
{
    public SessionRecordValidator()
    {
        RuleFor(x => x.SessionId).NotEmpty();
        RuleFor(x => x.Mode).IsInEnum();
        RuleFor(x => x.ExerciseVersionId).NotEmpty();
        RuleFor(x => x.AssignmentId).NotEmpty().When(x => x.Mode == EnrollmentType.Assigned).WithMessage("Bài giao cần assignmentId");
        RuleFor(x => x.EndReason).IsInEnum();
        RuleFor(x => x.TimeOfDay).IsInEnum();
        RuleFor(x => x.ClientVersion).NotEmpty().MaximumLength(32);
        RuleFor(x => x.TelemetryBatchCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ProvisionalScore).InclusiveBetween(0, 100).When(x => x.ProvisionalScore is not null);
        RuleFor(x => x.Stages).NotEmpty().WithMessage("Bản ghi cần ít nhất một giai đoạn");
        RuleForEach(x => x.Stages).ChildRules(stage =>
        {
            stage.RuleFor(s => s.StageNumber).GreaterThanOrEqualTo(1);
            // Duy 07/12: thời gian giai đoạn (giây từ lúc bắt đầu phiên, thời lượng) không âm; cột numeric(8,2)
            stage.RuleFor(s => s.StartedAtSec).InclusiveBetween(0m, 999999m).When(s => s.StartedAtSec is not null);
            stage.RuleFor(s => s.DurationSec).InclusiveBetween(0m, 999999m).When(s => s.DurationSec is not null);
            stage.RuleFor(s => s.CompletionMet).NotNull();
            stage.RuleFor(s => s.Steps).NotNull();
            stage.RuleFor(s => s.Violations).NotNull();
            stage.RuleFor(s => s.FaultInjected).MaximumLength(32);
            stage.RuleForEach(s => s.Steps).ChildRules(step =>
            {
                step.RuleFor(p => p.StepOrder).GreaterThanOrEqualTo(1);
                step.RuleFor(p => p.State).IsInEnum();
            });
            stage.RuleForEach(s => s.Violations).ChildRules(v =>
            {
                v.RuleFor(x => x.MistakeType).NotEmpty().MaximumLength(32);
                v.RuleFor(x => x.AtSec).GreaterThanOrEqualTo(0);
                v.RuleFor(x => x.Severity).IsInEnum();
            });
        });
    }
}
