using System.Security.Cryptography;
using System.Text.RegularExpressions;

using FluentValidation;

namespace AGVS.BLL.Common;

/// <summary>Luật tài khoản dùng chung cho tạo tài khoản, import và đổi mật khẩu.</summary>
public static partial class AccountRules
{
    /// <summary>
    /// BR-04: 4–32 ký tự, chỉ chữ không dấu, số, dấu chấm, gạch dưới và gạch ngang (dạng AGVS.CT-Duy, Duy 27/11).
    /// Lưu đúng chữ hoa / thường như khi tạo, so sánh và đăng nhập không phân biệt hoa thường.
    /// </summary>
    [GeneratedRegex("^[A-Za-z0-9._-]{4,32}$")]
    public static partial Regex UsernamePattern();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    public static partial Regex EmailPattern();

    /// <summary>BR-05: ít nhất 8 ký tự, có ít nhất một chữ cái và một chữ số (SRS v7.0; trước đây đòi thêm chữ hoa — SR-31).</summary>
    public static IRuleBuilderOptions<T, string> Br05Password<T>(this IRuleBuilder<T, string> rule, string label = "Mật khẩu") =>
        rule.NotEmpty().WithMessage($"Nhập {label.ToLowerInvariant()}")
            .MinimumLength(8).WithMessage($"{label} dài ít nhất 8 ký tự")
            .MaximumLength(128)
            .Matches("[A-Za-z]").WithMessage($"{label} cần ít nhất một chữ cái")
            .Matches("[0-9]").WithMessage($"{label} cần ít nhất một chữ số");

    /// <summary>Tên đăng nhập để lưu: chỉ bỏ khoảng trắng hai đầu, giữ chữ hoa (AGVS.CT-Duy).</summary>
    public static string NormalizeUsername(string username) => username.Trim();

    /// <summary>Khoá so sánh tên đăng nhập (chữ thường) — mọi chỗ kiểm trùng / tìm theo tên dùng khoá này.</summary>
    public static string UsernameKey(string username) => username.Trim().ToLowerInvariant();

    public const string UsernameRuleMessage = "Tên đăng nhập 4–32 ký tự, chỉ gồm chữ không dấu, số, dấu chấm, gạch dưới và gạch ngang";

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    /// <summary>Mật khẩu tạm / khởi tạo: 12 ký tự dạng Tmp-xxxx-xxxx, luôn có chữ và số (đạt BR-05).</summary>
    public static string GeneratePassword()
    {
        const string letters = "abcdefghjkmnpqrstuvwxyzABCDEFGHJKMNPQRSTUVWXYZ";
        const string digits = "23456789";
        Span<char> part = stackalloc char[8];
        for (var i = 0; i < part.Length; i++)
        {
            // vị trí 0 luôn là chữ số, vị trí 1 luôn là chữ, còn lại lẫn lộn
            var pool = i == 0 ? digits : i == 1 ? letters : letters + digits;
            part[i] = pool[RandomNumberGenerator.GetInt32(pool.Length)];
        }
        return $"Tmp-{part[..4]}-{part[4..]}";
    }
}
