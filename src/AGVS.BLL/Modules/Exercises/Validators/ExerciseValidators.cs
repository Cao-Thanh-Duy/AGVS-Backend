using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Exercises.Dtos;
using AGVS.DAL.Entities;

using FluentValidation;

using Severity = AGVS.DAL.Entities.Severity;

namespace AGVS.BLL.Modules.Exercises.Validators;

/// <summary>
/// Kiểm tra cấu trúc khi lưu bản nháp (400). Bản nháp được phép thiếu nội dung — đủ hay chưa kiểm tra lúc nộp (BR-23);
/// khoảng giá trị theo score_rules và quy tắc xe / kịch bản kiểm tra ở service (422).
/// </summary>
public sealed class ExerciseVersionInputValidator : AbstractValidator<ExerciseVersionInput>
{
    public ExerciseVersionInputValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Nhập tên bài").Length(3, 120).WithMessage("Tên bài từ 3 đến 120 ký tự");
        RuleFor(x => x.LearningObjective).NotNull().MaximumLength(2_000);
        // không bắt buộc (Duy 27/11): ghi chú thêm của giảng viên; tham chiếu giáo trình suy từ kịch bản
        RuleFor(x => x.ReferenceProcedure).MaximumLength(200);
        RuleFor(x => x.TimeOfDay).IsInEnum();
        RuleFor(x => x.SpeedLimitKmh).InclusiveBetween(1, 40).WithMessage("Giới hạn tốc độ phải từ 1 đến 40 km/h");
        RuleFor(x => x.Stages).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Bài cần ít nhất một stage")
            .Must(s => s.Select(x => x.StageNumber).Order().SequenceEqual(Enumerable.Range(1, s.Count))).WithMessage("Số stage phải liên tục từ 1");
        RuleForEach(x => x.Stages).ChildRules(stage =>
        {
            stage.RuleFor(s => s.ScenarioId).NotEmpty().WithMessage("Chọn kịch bản");
            stage.RuleFor(s => s.RouteCode).NotEmpty().WithMessage("Chọn tuyến").MaximumLength(32);
            stage.RuleFor(s => s.StartPointCode).MaximumLength(32);
            stage.RuleFor(s => s.EndPointCode).MaximumLength(32);
            stage.RuleFor(s => s.StartWeatherPresetId).NotEmpty().WithMessage("Chọn thời tiết lúc bắt đầu (BR-21)");
            stage.RuleFor(s => s.RequiredStepOrders).Cascade(CascadeMode.Stop).NotNull()
                .Must(o => o.Distinct().Count() == o.Count).WithMessage("Bước bắt buộc bị lặp");
            stage.RuleFor(s => s.Fault!.FaultCode).NotEmpty().When(s => s.Fault is not null);
            stage.RuleFor(s => s.Fault!.Trigger).Must(ValidTrigger).When(s => s.Fault is not null).WithMessage("Trigger của sự cố không hợp lệ");
            stage.RuleFor(s => s.WeatherChange!.PresetId).NotEmpty().When(s => s.WeatherChange is not null);
            stage.RuleFor(s => s.WeatherChange!.Trigger).Must(ValidTrigger).When(s => s.WeatherChange is not null).WithMessage("Trigger đổi thời tiết không hợp lệ");
            stage.RuleFor(s => s.Rules).NotNull();
            stage.RuleForEach(s => s.Rules).ChildRules(rule =>
            {
                rule.RuleFor(r => r.Kind).IsInEnum();
                rule.RuleFor(r => r.MistakeType).NotEmpty().When(r => r.Kind == RuleKind.Mistake).WithMessage("Chọn loại lỗi");
                rule.RuleFor(r => r.TriggerEvent).NotEmpty().MaximumLength(40);
                rule.RuleFor(r => r.DetectionMethod).IsInEnum();
                rule.RuleFor(r => r.Severity).IsInEnum();
                rule.RuleFor(r => r.Penalty).InclusiveBetween(0, 100);
                rule.RuleFor(r => r.FeedbackMessage).NotEmpty().WithMessage("Nhập thông báo phản hồi").MaximumLength(500); // MSG-06
                rule.RuleFor(r => r.Source).NotEmpty().WithMessage("Nhập nguồn (mục giáo trình hoặc \"prototype value\")").MaximumLength(64); // BR-24
            });
            stage.RuleFor(s => s.CompletionConditions).NotNull();
            stage.RuleForEach(s => s.CompletionConditions).ChildRules(c =>
            {
                c.RuleFor(x => x.Type).IsInEnum();
                c.RuleFor(x => x.FeedbackWhenMissed).NotEmpty().WithMessage("Nhập phản hồi khi không đạt").MaximumLength(500);
            });
        });
        RuleFor(x => x.RowVersion).MaximumLength(20);
    }

    private static bool ValidTrigger(TriggerDto? t) => t switch
    {
        null => false,
        { Kind: TriggerKind.TimeSinceStageStart } => t.Seconds > 0,
        { Kind: TriggerKind.StepReached } => t.StepOrder > 0,
        { Kind: TriggerKind.RoutePosition } => !string.IsNullOrWhiteSpace(t.RoutePositionCode),
        _ => false,
    };
}
