using AGVS.BLL.Modules.Catalog.Dtos;

using FluentValidation;

namespace AGVS.BLL.Modules.Catalog.Validators;

/// <summary>Khu vực của bộ phận trên W-04 (openapi VehicleComponentInput.zone).</summary>
public static class ComponentZones
{
    public static readonly string[] All = ["EXTERIOR", "CABIN", "EXTERNAL_EQUIPMENT"];
}

public sealed class SpecificationItemValidator : AbstractValidator<SpecificationItemDto>
{
    public SpecificationItemValidator()
    {
        RuleFor(x => x.Label).NotEmpty().WithMessage("Nhập tên thông số").MaximumLength(100);
        RuleFor(x => x.Value).NotEmpty().WithMessage("Nhập giá trị thông số").MaximumLength(200);
        RuleFor(x => x.ManualSection).MaximumLength(32);
    }
}

public sealed class UpdateVehicleRequestValidator : AbstractValidator<UpdateVehicleRequest>
{
    public UpdateVehicleRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Nhập tên xe").MaximumLength(100);
        RuleFor(x => x.Manufacturer).MaximumLength(100);
        RuleFor(x => x.Specifications).NotNull();
        RuleForEach(x => x.Specifications).SetValidator(new SpecificationItemValidator());
        RuleFor(x => x.Guidelines).MaximumLength(20_000);
        RuleFor(x => x.RowVersion).NotEmpty();
        // Duy 09/12: 5 mục chữ Tổng quan (Unity hiện trong thẻ, giới hạn cho vừa khung)
        When(x => x.Overview is not null, () =>
        {
            RuleFor(x => x.Overview!.Summary).MaximumLength(1000).OverridePropertyName("overview.summary");
            RuleFor(x => x.Overview!.Location).MaximumLength(1000).OverridePropertyName("overview.location");
            RuleFor(x => x.Overview!.Usage).MaximumLength(1000).OverridePropertyName("overview.usage");
            RuleFor(x => x.Overview!.Inspection).MaximumLength(1000).OverridePropertyName("overview.inspection");
            RuleFor(x => x.Overview!.SafetyNote).MaximumLength(1000).OverridePropertyName("overview.safetyNote");
        });
    }
}

public sealed class VehicleComponentInputValidator : AbstractValidator<VehicleComponentInput>
{
    public VehicleComponentInputValidator()
    {
        RuleFor(x => x.Code).MaximumLength(32);
        RuleFor(x => x.Name).NotEmpty().WithMessage("Nhập tên bộ phận").MaximumLength(100);
        // Duy 09/12: 100 ký tự không đủ (dữ liệu có sẵn đã 104) — mở 500, cột vehicle_components.location cũng 500
        // Bắt buộc có vị trí, chức năng hay không tuỳ trạng thái xe / thiết bị (contract.55): VehicleRules.EnsureTexts
        RuleFor(x => x.Location).MaximumLength(500);
        RuleFor(x => x.Zone).Must(z => ComponentZones.All.Contains(z)).WithMessage("Khu vực phải là EXTERIOR, CABIN hoặc EXTERNAL_EQUIPMENT");
        RuleFor(x => x.Function).MaximumLength(1_000);
        RuleFor(x => x.Operation).MaximumLength(5_000);
        RuleFor(x => x.Inspection).MaximumLength(5_000);
        RuleFor(x => x.SafetyNote).MaximumLength(1_000);
        // Phương tiện tải lên để trống được (máy chủ tự sinh); phương tiện có sẵn bắt buộc, kiểm ở CatalogService
        RuleFor(x => x.HighlightKey).MaximumLength(64);
        RuleFor(x => x.DisplayOrder).InclusiveBetween(0, short.MaxValue);
    }
}

public sealed class UpdateScenarioRequestValidator : AbstractValidator<UpdateScenarioRequest>
{
    public UpdateScenarioRequestValidator()
    {
        RuleFor(x => x.Description).NotEmpty().WithMessage("Nhập mô tả").MaximumLength(5_000);
        RuleFor(x => x.Steps).Cascade(CascadeMode.Stop).NotNull()
            .Must(s => s.Select(x => x.Order).Distinct().Count() == s.Count).WithMessage("Thứ tự bước bị lặp");
        RuleForEach(x => x.Steps).ChildRules(step =>
        {
            step.RuleFor(s => s.Instruction).NotEmpty().WithMessage("Nhập hướng dẫn của bước").MaximumLength(1_000);
            step.RuleFor(s => s.ManualReference).MaximumLength(64);
        });
        RuleFor(x => x.SpeedZones).Cascade(CascadeMode.Stop).NotNull()
            .Must(z => z.Select(x => x.ZoneCode).Distinct().Count() == z.Count).WithMessage("Vùng tốc độ bị lặp");
        // MSG-07: giới hạn 1 – 40 km/h (SRS 3.5.4); so với giới hạn hệ thống của vùng ở service
        RuleForEach(x => x.SpeedZones).ChildRules(zone =>
        {
            zone.RuleFor(z => z.ZoneCode).NotEmpty();
            zone.RuleFor(z => z.LimitKmh).InclusiveBetween(1, 40).WithMessage("Giới hạn tốc độ phải từ 1 đến 40 km/h");
        });
        RuleFor(x => x.CompletionTolerances!.PositionM).InclusiveBetween(0.1m, 5m)
            .When(x => x.CompletionTolerances?.PositionM is not null).WithMessage("Dung sai vị trí phải từ 0,1 đến 5 m");
        RuleFor(x => x.CompletionTolerances!.HeadingDeg).InclusiveBetween(1m, 45m)
            .When(x => x.CompletionTolerances?.HeadingDeg is not null).WithMessage("Dung sai hướng phải từ 1 đến 45 độ");
        RuleFor(x => x.FaultOptions).NotNull();
        RuleForEach(x => x.FaultOptions).ChildRules(f =>
        {
            f.RuleFor(o => o.FaultCode).NotEmpty();
            f.RuleFor(o => o.DefaultTrigger).NotNull();
            f.RuleFor(o => o.DefaultTrigger.Seconds).NotNull().GreaterThan(0)
                .When(o => o.DefaultTrigger is { Kind: TriggerKind.TimeSinceStageStart }).WithMessage("Nhập số giây của trigger");
            f.RuleFor(o => o.DefaultTrigger.StepOrder).NotNull().GreaterThan(0)
                .When(o => o.DefaultTrigger is { Kind: TriggerKind.StepReached }).WithMessage("Nhập bước của trigger");
            f.RuleFor(o => o.DefaultTrigger.RoutePositionCode).NotEmpty()
                .When(o => o.DefaultTrigger is { Kind: TriggerKind.RoutePosition }).WithMessage("Nhập vị trí trên tuyến của trigger");
            f.RuleFor(o => o.MaxReactionSec).InclusiveBetween(1, 120).When(o => o.MaxReactionSec is not null);
        });
        RuleFor(x => x.RowVersion).NotEmpty();
    }
}
