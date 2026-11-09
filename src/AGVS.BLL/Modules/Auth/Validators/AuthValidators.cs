using AGVS.BLL.Common;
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

/// <summary>BR-05: mật khẩu mới ≥ 8 ký tự, có chữ cái và chữ số, khác mật khẩu hiện tại.</summary>
public sealed class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("Nhập mật khẩu hiện tại").MaximumLength(128);
        RuleFor(x => x.NewPassword)
            .Br05Password("Mật khẩu mới")
            .NotEqual(x => x.CurrentPassword).WithMessage("Mật khẩu mới phải khác mật khẩu hiện tại");
    }
}
