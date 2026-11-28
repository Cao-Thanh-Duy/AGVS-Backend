using System.Text.Json;
using System.Text.RegularExpressions;

using AGVS.DAL.Entities;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests;

/// <summary>Dữ liệu tham chiếu (BE-02) phải nhất quán: sai ở đây thì migration seed sai cho mọi môi trường.</summary>
public class ReferenceDataTests
{
    private static readonly string[] FaultCatalogue =
        ["BRAKE_FAILURE", "OBSTACLE", "WARNING_LIGHT", "GROUND_CONTROL_STOP", "TOWBAR_DISCONNECTED", "SHEAR_PIN_SHEARED", "HEADSET_LOST"];

    [Fact]
    public void Co_25_kich_ban_13_F4D_12_F16D_ma_duy_nhat_dung_mau()
    {
        var sc = ReferenceData.Scenarios;
        Assert.Equal(25, sc.Length);
        Assert.Equal(13, sc.Count(s => s.VehicleId == ReferenceData.F4dId));
        Assert.Equal(12, sc.Count(s => s.VehicleId == ReferenceData.F16dId));
        Assert.Equal(sc.Length, sc.Select(s => s.Code).Distinct().Count());
        Assert.Equal(sc.Length, sc.Select(s => s.Id).Distinct().Count());
        Assert.All(sc, s => Assert.Matches(new Regex(@"^S\d{2}-F(4|16)D-[A-Za-z0-9]+$"), s.Code));
        Assert.All(sc, s => Assert.True(s.Code.Length <= 32));
    }

    [Fact]
    public void Kich_ban_dung_xe_dung_giao_trinh_va_su_co_trong_danh_muc()
    {
        foreach (var s in ReferenceData.Scenarios)
        {
            var f4d = s.VehicleId == ReferenceData.F4dId;
            Assert.Equal(f4d ? ReferenceData.M095Id : ReferenceData.M096Id, s.SyllabusId);
            Assert.Contains(f4d ? "-F4D-" : "-F16D-", s.Code);
            Assert.Equal(ReferenceData.TsnApronMapId, s.MapId);
            using var faults = JsonDocument.Parse(s.FaultOptions);
            Assert.All(faults.RootElement.EnumerateArray(), f => Assert.Contains(f.GetProperty("code").GetString(), FaultCatalogue));
        }
    }

    [Fact]
    public void Quy_tac_cham_trong_khoang_va_va_cham_tau_bay_luon_critical()
    {
        Assert.All(ReferenceData.ScoreRules, r => Assert.InRange(r.DefaultValue, r.MinValue, r.MaxValue));
        Assert.True(ReferenceData.ScoreRules.Single(r => r.RuleKey == "COLLISION_CRITICAL").Critical); // BR-16
        Assert.Equal(80, ReferenceData.ScoreRules.Single(r => r.RuleKey == "PASS_THRESHOLD").DefaultValue);
    }

    [Fact]
    public void Preset_thoi_tiet_va_vung_toc_do_theo_BR14()
    {
        Assert.All(ReferenceData.WeatherPresets, p =>
        {
            Assert.InRange(p.VisibilityM, 50, 10000);
            Assert.InRange(p.SurfaceFriction, 0.30m, 1.00m);
        });
        Assert.Contains(ReferenceData.WeatherPresets, p => p.Id == ReferenceData.ClearPresetId && p.Weather == Weather.Clear);

        using var zones = JsonDocument.Parse(ReferenceData.Maps.Single().SpeedZones);
        int Limit(string vehicle, string zone) => zones.RootElement.EnumerateArray()
            .Single(z => z.GetProperty("vehicle").GetString() == vehicle && z.GetProperty("zone").GetString() == zone)
            .GetProperty("limitKmh").GetInt32();
        Assert.Equal(20, Limit("F4D", "SERVICE_ROAD"));
        Assert.Equal(5, Limit("F4D", "NEAR_AIRCRAFT"));
        Assert.Equal(25, Limit("F16D", "UNLADEN"));
        Assert.Equal(5, Limit("F16D", "TOWBAR_APPROACH"));
        Assert.Equal(5, Limit("F16D", "PUSHBACK"));
    }
}
