using AGVS.BLL.Modules.Classes.Dtos;

using FluentValidation;

namespace AGVS.BLL.Modules.Classes.Validators;

public sealed class ClassInputValidator : AbstractValidator<ClassInput>
{
    public ClassInputValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Nhập tên lớp").MaximumLength(100).WithMessage("Tên lớp tối đa 100 ký tự"); // MSG-06
        RuleFor(x => x.Description).MaximumLength(500).WithMessage("Mô tả tối đa 500 ký tự");
        RuleFor(x => x.RowVersion).MaximumLength(20);
    }
}
