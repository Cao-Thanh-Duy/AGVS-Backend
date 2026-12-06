using AGVS.BLL.Modules.Sessions.Dtos;

namespace AGVS.BLL.Modules.Seed;

/// <summary>
/// Đường chạy mẫu cho phiên demo, toạ độ thế giới (x, z) của sân đỗ TSN trong Unity. Tuyến PB-01, TW-01, RT-SVC-OUT lấy đúng
/// điểm của <c>ApronRoute</c> trong scene <c>Apron_TSN_Logic</c>; bài tập trong ô (kiểm tra xe, tiến lùi, đỗ, lùi dolly…) là đường
/// ngắn quanh điểm xuất phát của cảnh bài (<c>AGVS-Web/public/media/images/results/maps/apron-maps.json</c>). Mỗi học viên lệch
/// tim tuyến khác nhau, người kém lệch nhiều hơn.
/// </summary>
public static class DemoTracks
{
    private static readonly (double X, double Z)[] Pb01 =
    [
        (294, 316), (294, 294.9), (294, 250), (294.2, 240.6), (294.8, 231.9), (295.9, 224), (297.4, 216.9), (299.3, 210.5),
        (301.8, 204.8), (304.9, 199.7), (308.4, 195.3), (312.6, 191.5), (317.4, 188.3), (322.8, 185.7), (328.8, 183.6), (335.5, 182),
        (343, 180.9), (351.1, 180.2), (360, 180), (385, 180),
    ];

    private static readonly (double X, double Z)[] Tw01 =
    [
        (222, 86), (222, 85), (222.3, 78.4), (223.3, 72.3), (224.9, 66.6), (227, 61.3), (229.8, 56.6), (233, 52.4), (236.8, 48.7),
        (241, 45.7), (245.6, 43.2), (250.7, 41.5), (256.2, 40.4), (262, 40), (277, 40),
    ];

    private static readonly Dictionary<string, (double X, double Z)[]> Templates = new(StringComparer.OrdinalIgnoreCase)
    {
        ["S01-F4D"] = [(12.25, 101), (12.25, 104), (12.5, 102)],
        ["S03-F4D"] = [(12.25, 101), (12.25, 126), (22.25, 116), (32.25, 126), (32.25, 138), (22.25, 148), (12.25, 138), (12.25, 126)],
        ["S04-F4D"] = [(12.25, 126), (22, 136), (30, 146), (20, 138), (12.25, 127)],
        ["S05-F4D"] = [(305.02, 256), (312, 246), (324, 240), (312, 250), (305.5, 256)],
        ["S06-F4D"] = [(303.5, 310), (312, 322), (322, 330), (310, 318), (304, 310.5)],
        ["S07-F4D"] = [(317.5, 250), (326, 242), (336, 236), (324, 246), (318, 250)],
        ["S08-F4D"] = [(100, 136), (100, 152), (110, 160), (100, 150), (100, 138)],
        ["S09-F4D"] = [(100, 140), (100, 146), (100, 141)],
        ["S10-F4D"] = [(47.5, 118), (45, 150), (45, 232), (622, 232), (629, 290)],
        ["S01-F16D"] = [(7.75, 101), (7.75, 103.5), (8, 102)],
        ["S02-F16D"] = [(7.75, 101), (7.75, 102.5)],
        ["S03-F16D"] = [(7.75, 101), (7.75, 135), (7.75, 112), (7.75, 128)],
        ["S04-F16D"] = [(97, 130), (108, 142), (115, 150), (104, 140), (97.5, 131)],
        ["S05-F16D"] = [(47, 145), (45, 150), (45, 232), (300, 232)],
        ["S06-F16D"] = [(310, 321), (302, 319.5), (294.5, 317.5)],
        ["S07-F16D"] = Pb01,
        ["S08-F16D"] = Tw01,
        ["S09-F16D"] = [(294, 317), (294.5, 318.5), (294, 317.2)],
    };

    /// <summary>Tốc độ chạy (km/h) theo loại bài: đẩy lùi / tiếp cận càng chậm, đường công vụ nhanh.</summary>
    public static double CruiseKmh(string scenarioCode) => Key(scenarioCode) switch
    {
        "S10-F4D" or "S05-F16D" => 17,
        "S07-F16D" or "S08-F16D" => 4.2,
        "S06-F16D" or "S09-F16D" or "S05-F4D" or "S06-F4D" or "S07-F4D" => 3.5,
        _ => 7,
    };

    public static (double X, double Z)[] Template(string scenarioCode) =>
        Templates.TryGetValue(Key(scenarioCode), out var t) ? t : [(100, 140), (104, 146), (100, 141)];

    private static string Key(string scenarioCode)
    {
        var parts = scenarioCode.Split('-');
        return parts.Length >= 2 ? $"{parts[0]}-{parts[1]}" : scenarioCode;
    }

    /// <summary>
    /// Mẫu telemetry 2 giây / mẫu: đứng yên <paramref name="idleSec"/> giây (kiểm tra, thao tác bước) rồi chạy dọc đường mẫu với độ lệch
    /// <paramref name="wobbleM"/> mét. Trả mẫu và thời lượng.
    /// </summary>
    public static (List<TelemetrySampleDto> Samples, double DurationSec) Build(
        string scenarioCode, double startSec, double idleSec, double wobbleM, double speedFactor, Random rng)
    {
        var pts = Template(scenarioCode);
        var cruise = CruiseKmh(scenarioCode) * speedFactor;
        var samples = new List<TelemetrySampleDto>();
        var t = 0.0;
        var phase = rng.NextDouble() * Math.PI * 2;
        var (x0, z0) = pts[0];
        var heading = pts.Length > 1 ? Heading(pts[0], pts[1]) : 0;
        for (; t < idleSec; t += 2) samples.Add(Sample(startSec + t, x0, z0, heading, 0));

        var dist = 0.0;
        for (var i = 0; i < pts.Length - 1; i++)
        {
            var a = pts[i];
            var b = pts[i + 1];
            var len = Math.Sqrt(Math.Pow(b.X - a.X, 2) + Math.Pow(b.Z - a.Z, 2));
            if (len < 0.01) continue;
            heading = Heading(a, b);
            var nx = -(b.Z - a.Z) / len;
            var nz = (b.X - a.X) / len;
            for (var d = 0.0; d < len;)
            {
                // tăng tốc / giảm tốc đầu và cuối mỗi đoạn, dao động nhẹ quanh tốc độ chạy
                var ramp = Math.Min(1, Math.Min(d + 1.5, len - d + 1.5) / 6);
                var kmh = Math.Max(0.6, cruise * (0.55 + 0.45 * ramp) * (0.92 + 0.16 * rng.NextDouble()));
                var off = wobbleM * Math.Sin(phase + (dist + d) / 9.0);
                var f = d / len;
                samples.Add(Sample(startSec + t, a.X + (b.X - a.X) * f + nx * off, a.Z + (b.Z - a.Z) * f + nz * off, heading, kmh));
                var step = kmh / 3.6 * 2;
                d += step;
                t += 2;
            }
            dist += len;
        }
        var last = pts[^1];
        samples.Add(Sample(startSec + t, last.X, last.Z, heading, 0));
        return (samples, t + 2);
    }

    private static double Heading((double X, double Z) a, (double X, double Z) b)
    {
        var deg = Math.Atan2(b.X - a.X, b.Z - a.Z) * 180 / Math.PI;
        return deg < 0 ? deg + 360 : deg;
    }

    private static TelemetrySampleDto Sample(double t, double x, double z, double heading, double kmh) =>
        new((decimal)Math.Round(t, 1), (decimal)Math.Round(x, 2), (decimal)Math.Round(z, 2), (decimal)Math.Round(heading, 1), (decimal)Math.Round(kmh, 1));
}
