using AGVS.BLL.Common;
using AGVS.BLL.Modules.Users.Dtos;
using AGVS.DAL.Entities;

using FluentValidation;

namespace AGVS.BLL.Modules.Users.Validators;

/// <summary>SRS 3.3.1 Input data: họ tên 2–100, tên đăng nhập BR-04, email đúng định dạng, mật khẩu BR-05.</summary>
public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Nhập tên đăng nhập")
            .Matches(AccountRules.UsernamePattern()).WithMessage("Tên đăng nhập 4–32 ký tự, chỉ gồm chữ, số, dấu chấm và gạch dưới");
        RuleFor(x => x.FullName).NotEmpty().WithMessage("Nhập họ tên")
            .Length(2, 100).WithMessage("Họ tên dài 2–100 ký tự");
        RuleFor(x => x.Email).NotEmpty().WithMessage("Nhập email")
            .MaximumLength(256).Matches(AccountRules.EmailPattern()).WithMessage("Email không đúng định dạng");
        RuleFor(x => x.Role).IsInEnum()
            // Không tạo thêm Quản trị viên từ Portal: tài khoản Admin chỉ có từ khởi tạo hệ thống (27/11)
            .NotEqual(UserRole.Admin).WithMessage("Không tạo được tài khoản Quản trị viên mới");
        RuleFor(x => x.InitialPassword).Br05Password("Mật khẩu khởi tạo");
    }
}

public sealed class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().WithMessage("Nhập họ tên")
            .Length(2, 100).WithMessage("Họ tên dài 2–100 ký tự");
        RuleFor(x => x.Email).NotEmpty().WithMessage("Nhập email")
            .MaximumLength(256).Matches(AccountRules.EmailPattern()).WithMessage("Email không đúng định dạng");
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.RowVersion).NotEmpty();
    }
}

public sealed class AssignRoleRequestValidator : AbstractValidator<AssignRoleRequest>
{
    public AssignRoleRequestValidator()
    {
        RuleFor(x => x.Role).IsInEnum()
            .NotEqual(UserRole.Admin).WithMessage("Không đổi được tài khoản khác thành Quản trị viên");
        RuleFor(x => x.Reason).MaximumLength(200);
        RuleFor(x => x.RowVersion).NotEmpty();
    }
}

public sealed class ListUsersRequestValidator : AbstractValidator<ListUsersRequest>
{
    public ListUsersRequestValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Q).MaximumLength(100);
    }
}
