using AGVS.BLL.Modules.Settings.Dtos;
using AGVS.DAL.Entities;

using FluentValidation;

namespace AGVS.BLL.Modules.Settings.Validators;

public sealed class WeatherPresetInputValidator : AbstractValidator<WeatherPresetInput>
{
    public WeatherPresetInputValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Nhập tên preset").MaximumLength(60);
        RuleFor(x => x.Weather).IsInEnum();
        // Cường độ: mưa / sương mù bắt buộc, trời quang không dùng (SRS 3.5.2)
        RuleFor(x => x.Intensity).Null().When(x => x.Weather == Weather.Clear).WithMessage("Trời quang không có cường độ");
        RuleFor(x => x.Intensity).NotNull().IsInEnum().When(x => x.Weather != Weather.Clear).WithMessage("Chọn cường độ mưa / sương mù");
        // MSG-07
        RuleFor(x => x.VisibilityM).InclusiveBetween(50, 10_000).WithMessage("Tầm nhìn phải từ 50 đến 10000 m");
        RuleFor(x => x.SurfaceFriction).InclusiveBetween(0.30m, 1.00m).WithMessage("Hệ số ma sát phải từ 0,30 đến 1,00")
            .PrecisionScale(3, 2, true).WithMessage("Hệ số ma sát tối đa 2 chữ số thập phân");
        RuleFor(x => x.Status).IsInEnum();
    }
}

public sealed class ScoringSettingsValidator : AbstractValidator<ScoringSettingsDto>
{
    public ScoringSettingsValidator()
    {
        RuleFor(x => x.Rules).Cascade(CascadeMode.Stop).NotNull()
            .Must(r => r.Select(x => x.MistakeType).Distinct().Count() == r.Count).WithMessage("Loại lỗi bị lặp");
        // MSG-07: 0 ≤ min ≤ mặc định ≤ max ≤ 100
        RuleForEach(x => x.Rules).ChildRules(r =>
        {
            r.RuleFor(x => x.MistakeType).NotEmpty();
            r.RuleFor(x => x.MinPenalty).InclusiveBetween(0, 100).WithMessage("Điểm trừ phải từ 0 đến 100");
            r.RuleFor(x => x.MaxPenalty).InclusiveBetween(0, 100).WithMessage("Điểm trừ phải từ 0 đến 100")
                .GreaterThanOrEqualTo(x => x.MinPenalty).WithMessage("Tối thiểu không được lớn hơn tối đa");
            r.RuleFor(x => x.DefaultPenalty).InclusiveBetween(0, 100).WithMessage("Điểm trừ phải từ 0 đến 100")
                .Must((x, d) => d >= x.MinPenalty && d <= x.MaxPenalty).WithMessage("Mặc định phải nằm trong khoảng tối thiểu – tối đa");
        });
        RuleFor(x => x.PassThreshold).NotNull().ChildRules(v => Range(v, 0, 100, "Ngưỡng đạt"));
        RuleFor(x => x.TimeLimitMin).NotNull().ChildRules(v => Range(v, 1, 120, "Giới hạn thời gian"));
    }

    // Không tách thành AbstractValidator<RangeDto> riêng: AddValidatorsFromAssembly sẽ đăng ký nó vào DI (ctor có tham số int)
    private static void Range(InlineValidator<RangeDto> v, int low, int high, string label)
    {
        v.RuleFor(x => x.Min).InclusiveBetween(low, high).WithMessage($"{label} phải từ {low} đến {high}");
        v.RuleFor(x => x.Max).InclusiveBetween(low, high).WithMessage($"{label} phải từ {low} đến {high}")
            .GreaterThanOrEqualTo(x => x.Min).WithMessage("Tối thiểu không được lớn hơn tối đa");
        v.RuleFor(x => x.Default).Must((x, d) => d >= x.Min && d <= x.Max).WithMessage("Mặc định phải nằm trong khoảng tối thiểu – tối đa");
    }
}

public sealed class SpeedLimitSettingsValidator : AbstractValidator<SpeedLimitSettingsDto>
{
    /// <summary>Vùng / trạng thái xe của SRS 3.5.4.</summary>
    public static readonly string[] Zones = ["SERVICE_ROAD", "NEAR_AIRCRAFT", "TOWBAR_APPROACH", "PUSHBACK", "UNLADEN", "LADEN"];

    public SpeedLimitSettingsValidator()
    {
        RuleFor(x => x.Limits).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Cần ít nhất một giới hạn tốc độ")
            .Must(l => l.Select(x => (x.VehicleCode, x.ZoneOrState)).Distinct().Count() == l.Count).WithMessage("Một xe và vùng chỉ có một giới hạn");
        RuleForEach(x => x.Limits).ChildRules(l =>
        {
            l.RuleFor(x => x.VehicleCode).NotEmpty();
            l.RuleFor(x => x.ZoneOrState).Must(z => Zones.Contains(z)).WithMessage("Vùng / trạng thái không hợp lệ");
            l.RuleFor(x => x.LimitKmh).InclusiveBetween(1, 40).WithMessage("Giới hạn tốc độ phải từ 1 đến 40 km/h"); // MSG-07
            l.RuleFor(x => x.Source).NotEmpty().WithMessage("Nhập nguồn (mục giáo trình hoặc \"prototype value\")").MaximumLength(64); // MSG-06
        });
        RuleFor(x => x.OverspeedToleranceSec).InclusiveBetween(1, 5).WithMessage("Dung sai quá tốc phải từ 1 đến 5 giây");
    }
}
