using System.Text.RegularExpressions;

namespace AGVS.BLL.Modules.Exercises;

/// <summary>
/// Thứ tự mã bài như thẻ S-09 của Unity (Duy 01/12): bài học <c>S07-F4D-…</c> trước, rồi bài định sẵn <c>EX03-F16D-…</c>, rồi bài tự soạn
/// <c>EX-0001</c>; trong mỗi nhóm F4D trước F16D, theo số tăng dần. So chuỗi thường xen S01-F16D với S01-F4D và đẩy F16D lên trước.
/// </summary>
public static partial class ExerciseCodeOrder
{
    [GeneratedRegex(@"^(S|EX)(\d+)-(F4D|F16D)\b", RegexOptions.IgnoreCase)]
    private static partial Regex Catalog();

    [GeneratedRegex(@"^EX-(\d+)$", RegexOptions.IgnoreCase)]
    private static partial Regex Custom();

    /// <summary>Khoá sắp xếp: (nhóm, xe, số, mã).</summary>
    public static (int Group, int Vehicle, int Number, string Code) Key(string code)
    {
        var m = Catalog().Match(code);
        if (m.Success)
        {
            var group = m.Groups[1].Value.Equals("S", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
            var vehicle = m.Groups[3].Value.Equals("F4D", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
            return (group, vehicle, int.Parse(m.Groups[2].Value), code);
        }
        var c = Custom().Match(code);
        return c.Success ? (2, 0, int.Parse(c.Groups[1].Value), code) : (3, 0, 0, code);
    }

    public static readonly IComparer<string> Comparer = Comparer<string>.Create((a, b) =>
    {
        var (ga, va, na, ca) = Key(a);
        var (gb, vb, nb, cb) = Key(b);
        return ga != gb ? ga.CompareTo(gb)
            : va != vb ? va.CompareTo(vb)
            : na != nb ? na.CompareTo(nb)
            : string.CompareOrdinal(ca, cb);
    });
}
