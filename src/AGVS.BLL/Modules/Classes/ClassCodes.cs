using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace AGVS.BLL.Modules.Classes;

/// <summary>Sinh mã lớp 6 ký tự A-Z0-9 (BR-40). Tách ra interface để test dựng được trường hợp trùng mã.</summary>
public interface IClassCodeGenerator
{
    string Next();
}

public sealed class RandomClassCodeGenerator : IClassCodeGenerator
{
    // Bỏ 0, O, 1, I để giảng viên đọc mã cho học viên không nhầm; vẫn thuộc A-Z0-9 của hợp đồng
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public string Next() => string.Create(ClassCodes.Length, 0, static (span, _) =>
    {
        for (var i = 0; i < span.Length; i++) span[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
    });
}

public static partial class ClassCodes
{
    public const int Length = 6;

    [GeneratedRegex("^[A-Z0-9]{6}$")]
    private static partial Regex Pattern();

    /// <summary>Chuẩn hoá mã người dùng nhập: cắt khoảng trắng, chữ hoa. Trả null nếu không đúng dạng 6 ký tự A-Z0-9.</summary>
    public static string? Normalize(string? input)
    {
        var code = input?.Trim().ToUpperInvariant();
        return code is not null && Pattern().IsMatch(code) ? code : null;
    }
}
