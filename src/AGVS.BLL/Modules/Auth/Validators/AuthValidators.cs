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
