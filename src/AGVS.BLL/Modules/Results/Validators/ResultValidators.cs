using AGVS.BLL.Modules.Results.Dtos;

using FluentValidation;

namespace AGVS.BLL.Modules.Results.Validators;

/// <summary>Nhận xét của giảng viên tối đa 1.000 ký tự (SRS 3.13.3, MSG-07); chuỗi rỗng = xoá nhận xét.</summary>
public sealed class CommentSessionRequestValidator : AbstractValidator<CommentSessionRequest>
{
    public const int MaxLength = 1000;

    public CommentSessionRequestValidator()
    {
        RuleFor(x => x.Comment).NotNull().WithMessage("Nhận xét là bắt buộc")
            .MaximumLength(MaxLength).WithMessage($"Nhận xét tối đa {MaxLength} ký tự");
    }
}
