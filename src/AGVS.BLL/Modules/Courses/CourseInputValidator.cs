using FluentValidation;

namespace AGVS.BLL.Modules.Courses;

public sealed class CourseInputValidator : AbstractValidator<CourseInput>
{
    public CourseInputValidator()
    {
        RuleFor(x => x.Code).Cascade(CascadeMode.Stop).NotEmpty().WithMessage("Nhập mã khoá học")
            .MaximumLength(16).WithMessage("Mã khoá học tối đa 16 ký tự")
            .Matches("^[A-Za-z0-9._-]+$").WithMessage("Mã khoá học chỉ gồm chữ không dấu, số, dấu chấm, gạch dưới, gạch nối");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Nhập tên khoá học").MaximumLength(100).WithMessage("Tên khoá học tối đa 100 ký tự");
        RuleFor(x => x.Description).MaximumLength(500).WithMessage("Mô tả tối đa 500 ký tự");
        RuleFor(x => x.EndsOn).Must((x, end) => end is null || x.StartsOn is null || end >= x.StartsOn)
            .WithMessage("Ngày kết thúc phải sau ngày bắt đầu");
        RuleFor(x => x.RowVersion).MaximumLength(20);
    }
}
