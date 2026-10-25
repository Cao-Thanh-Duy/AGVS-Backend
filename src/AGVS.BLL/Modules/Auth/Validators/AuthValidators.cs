using AGVS.BLL.Modules.Auth.Dtos;

using FluentValidation;

namespace AGVS.BLL.Modules.Auth.Validators;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Nhập tên đăng nhập").MaximumLength(64);
        RuleFor(x => x.Password).NotEmpty().WithMessage("Nhập mật khẩu").MaximumLength(128);
        RuleFor(x => x.Client)
            .Must(c => AuthClients.All.Contains(c))
            .WithMessage($"client phải là một trong: {string.Join(", ", AuthClients.All)}");
    }
}

public sealed class RefreshRequestValidator : AbstractValidator<RefreshRequest>
{
    public RefreshRequestValidator() => RuleFor(x => x.RefreshToken).NotEmpty().MaximumLength(256);
}

public sealed class ExchangeTicketRequestValidator : AbstractValidator<ExchangeTicketRequest>
{
    public ExchangeTicketRequestValidator() => RuleFor(x => x.Ticket).NotEmpty().MaximumLength(256);
}

/// <summary>BR-05: mật khẩu mới ≥ 8 ký tự, có chữ hoa, chữ thường, chữ số và khác mật khẩu hiện tại.</summary>
public sealed class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("Nhập mật khẩu hiện tại").MaximumLength(128);
        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Nhập mật khẩu mới")
            .MinimumLength(8).WithMessage("Mật khẩu mới dài ít nhất 8 ký tự")
            .MaximumLength(128)
            .Matches("[A-Z]").WithMessage("Mật khẩu mới cần ít nhất một chữ hoa")
            .Matches("[a-z]").WithMessage("Mật khẩu mới cần ít nhất một chữ thường")
            .Matches("[0-9]").WithMessage("Mật khẩu mới cần ít nhất một chữ số")
            .NotEqual(x => x.CurrentPassword).WithMessage("Mật khẩu mới phải khác mật khẩu hiện tại");
    }
}
