using System.Globalization;
using System.Text;

namespace AGVS.BLL.Common;

/// <summary>
/// Sinh tên đăng nhập từ họ tên (Duy 27/11): <c>AGVS.&lt;chữ đầu họ và đệm&gt;-&lt;Tên&gt;</c>, vd. Cao Thành Duy → AGVS.CT-Duy,
/// Hoàng Nguyễn Thái An → AGVS.HNT-An. Bỏ dấu (Đ → D), bỏ ký tự không phải chữ / số; tên một chữ → AGVS.Madonna;
/// họ đệm quá 4 chữ thì giữ 4 chữ đầu. Trùng thì thêm số sau tên: AGVS.CT-Duy2, AGVS.CT-Duy3…
/// Chữ cuối luôn là tên — tên nước ngoài (tên trước, họ sau) thì người tạo sửa lại ở ô xem trước.
/// </summary>
public static class UsernameGenerator
{
    public const string Prefix = "AGVS.";
    private const int MaxInitials = 4;
    private const int MaxLength = 32;
    /// <summary>Chừa chỗ cho số thêm vào khi trùng (tối đa 2 chữ số).</summary>
    private const int SuffixRoom = 2;

    /// <summary>Tên gốc chưa kiểm trùng; null khi họ tên không có chữ nào dùng được.</summary>
    public static string? Base(string? fullName)
    {
        var words = (fullName ?? "")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(Clean)
            .Where(w => w.Length > 0)
            .ToList();
        if (words.Count == 0) return null;

        var given = words[^1];
        var initials = string.Concat(words.Take(words.Count - 1).Take(MaxInitials).Select(w => char.ToUpperInvariant(w[0])));
        var head = initials.Length > 0 ? $"{Prefix}{initials}-" : Prefix;
        var room = MaxLength - SuffixRoom - head.Length;
        if (given.Length > room) given = given[..room];
        var result = head + given;
        // tối thiểu 4 ký tự (BR-04) — "AGVS." + 1 chữ đã là 6 nên luôn đạt
        return result;
    }

    /// <summary>Tên đầu tiên chưa có trong <paramref name="taken"/> (so không phân biệt hoa thường): base, base2, base3…</summary>
    public static string NextAvailable(string baseName, IEnumerable<string> taken)
    {
        var set = new HashSet<string>(taken, StringComparer.OrdinalIgnoreCase);
        if (!set.Contains(baseName)) return baseName;
        for (var n = 2; ; n++)
        {
            var candidate = baseName + n.ToString(CultureInfo.InvariantCulture);
            if (!set.Contains(candidate)) return candidate;
        }
    }

    /// <summary>"thành" → "Thanh", "jean-pierre" → "JeanPierre", "Đặng" → "Dang", "o'brien" → "Obrien".</summary>
    private static string Clean(string word)
    {
        var sb = new StringBuilder();
        var startOfPart = true;
        foreach (var ch in RemoveDiacritics(word))
        {
            if (ch is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9'))
            {
                sb.Append(startOfPart ? char.ToUpperInvariant(ch) : char.ToLowerInvariant(ch));
                startOfPart = false;
            }
            else if (ch == '-')
            {
                startOfPart = true; // Jean-Pierre: viết hoa đầu mỗi phần, bỏ dấu gạch
            }
            // ký tự khác (', ., …) bỏ đi, không tách phần: O'Brien → Obrien
        }
        return sb.ToString();
    }

    private static string RemoveDiacritics(string text)
    {
        var normalized = text.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);
        foreach (var ch in normalized)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch);
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}
