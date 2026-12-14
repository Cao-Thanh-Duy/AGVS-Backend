using FluentValidation;

namespace AGVS.BLL.Modules.Vehicles;

public sealed class CreateVehicleRequestValidator : AbstractValidator<CreateVehicleRequest>
{
    public CreateVehicleRequestValidator()
    {
        RuleFor(x => x.Code).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Nhập mã phương tiện")
            .Matches("^[A-Za-z0-9][A-Za-z0-9_-]{1,31}$").WithMessage("Mã gồm 2 đến 32 ký tự: chữ không dấu, số, gạch dưới, gạch nối");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Nhập tên phương tiện").MaximumLength(100);
        RuleFor(x => x.TypeId).NotEmpty().WithMessage("Chọn loại phương tiện");
        RuleFor(x => x.Manufacturer).MaximumLength(100);
    }
}

public sealed class VehicleTypeInputValidator : AbstractValidator<VehicleTypeInput>
{
    public VehicleTypeInputValidator()
    {
        RuleFor(x => x.Code).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Nhập mã loại")
            .Matches("^[A-Za-z0-9][A-Za-z0-9_]{1,31}$").WithMessage("Mã gồm 2 đến 32 ký tự: chữ không dấu, số, gạch dưới");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Nhập tên loại").MaximumLength(100);
        RuleFor(x => x.Group).IsInEnum();
    }
}

public sealed class ComponentActionInputValidator : AbstractValidator<ComponentActionInput>
{
    public ComponentActionInputValidator()
    {
        RuleFor(x => x.Title).NotEmpty().WithMessage("Nhập tên hoạt động").MaximumLength(100);
        RuleFor(x => x.Source).MaximumLength(200);
        RuleFor(x => x.DataNote).MaximumLength(500);
        RuleFor(x => x.DisplayOrder).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.Steps).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Thêm ít nhất một bước")
            .Must(s => s.Count <= 20).WithMessage("Tối đa 20 bước");
        RuleForEach(x => x.Steps).ChildRules(step =>
        {
            step.RuleFor(s => s.Caption).NotEmpty().WithMessage("Nhập chú thích của bước").MaximumLength(500);
            step.RuleFor(s => s.Source).MaximumLength(200);
            step.RuleFor(s => s.Note).MaximumLength(500);
            step.RuleFor(s => s.HoldSec).InclusiveBetween(0, 60).When(s => s.HoldSec is not null).WithMessage("Thời gian dừng phải từ 0 đến 60 giây");
            step.RuleFor(s => s.MinDurationSec).InclusiveBetween(0, 120).When(s => s.MinDurationSec is not null).WithMessage("Thời lượng tối thiểu phải từ 0 đến 120 giây");
            step.RuleFor(s => s.Camera).Must(c => c is null || (MotionParams.IsVector(c.Position) && MotionParams.IsVector(c.Target)))
                .WithMessage("Góc nhìn không hợp lệ, lấy lại góc đang xem");
            step.RuleFor(s => s.Motions).Must(m => m is null || m.Count <= 20).WithMessage("Mỗi bước tối đa 20 chuyển động");
            step.RuleForEach(s => s.Motions).ChildRules(motion =>
            {
                motion.RuleFor(m => m.TypeCode).NotEmpty().WithMessage("Chọn kiểu chuyển động");
                motion.RuleFor(m => m.DelaySec).InclusiveBetween(0, 60).WithMessage("Thời gian trễ phải từ 0 đến 60 giây");
                motion.RuleFor(m => m.DurationSec).InclusiveBetween(0, 120).WithMessage("Thời lượng phải từ 0 đến 120 giây");
                motion.RuleFor(m => m.Role).IsInEnum();
            });
        });
    }
}
