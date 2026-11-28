using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Exercises;
using AGVS.DAL.Postgres;

namespace AGVS.BLL.Tests.Exercises;

// GĐ2 bài tập liền mạch (Duy 28/11): cuối giai đoạn trước so với đầu giai đoạn sau theo bảng trạng thái của Unity — chỉ cảnh báo.
public class StageContinuityTests
{
    private static StageContinuity.Stage S(int n, string code, string? branch = null) =>
        new(n, branch, StageContinuity.Read(ReferenceData.ScenarioStateVariants[code]));

    [Fact]
    public void Moi_kich_ban_co_bang_trang_thai_doc_duoc_nhanh_khong_trung()
    {
        Assert.Equal(ReferenceData.Scenarios.Select(s => s.Code).Order(), ReferenceData.ScenarioStateVariants.Keys.Order());
        foreach (var s in ReferenceData.Scenarios)
        {
            var variants = StageContinuity.Read(s.StateVariants);
            Assert.NotEmpty(variants);
            Assert.Equal(variants.Count, variants.Select(v => v.Branch).Distinct().Count());
            // kịch bản nhiều cách làm thì mọi nhánh có tên; một cách làm thì nhánh rỗng
            Assert.True(variants.Count == 1 || variants.All(v => v.Branch.Length > 0), s.Code);
            Assert.All(variants, v => Assert.False(string.IsNullOrEmpty(v.Start.Position)));
        }
    }

    [Fact]
    public void T03_xong_vao_T04_khop_lien_mach()
    {
        var r = Assert.Single(StageContinuity.Check([S(1, "S03-F4D-TienLuiLai"), S(2, "S04-F4D-DungDoTatMay")]));
        Assert.True(r.Matches);
        Assert.Empty(r.Differences);
        Assert.Null(r.FromBranch);
    }

    [Fact]
    public void Kiem_tra_xe_roi_khoi_dong_F4D_lech_vi_tri_nguoi_hoc_va_chen()
    {
        var r = Assert.Single(StageContinuity.Check([S(1, "S01-F4D-KiemTraXe"), S(2, "S02-F4D-KhoiDong")]));
        Assert.False(r.Matches);
        Assert.Contains(r.Differences, d => d.StartsWith("Vị trí: giai đoạn 1 kết thúc ở", StringComparison.Ordinal));
        Assert.Contains(r.Differences, d => d.StartsWith("Người học", StringComparison.Ordinal));
        Assert.Contains(r.Differences, d => d.StartsWith("Chèn bánh", StringComparison.Ordinal));
        Assert.DoesNotContain(r.Differences, d => d.StartsWith("Động cơ", StringComparison.Ordinal));
    }

    [Fact]
    public void Nhanh_de_trong_thi_goi_y_nhanh_khop()
    {
        var push = Assert.Single(StageContinuity.Check([S(1, "S06-F16D-TiepCanNoiCan"), S(2, "S07-F16D-PushbackA320")]));
        Assert.True(push.Matches);
        Assert.Equal("TIẾN vào (để đẩy lùi)", push.FromBranch);

        // S08 ở stand 30: nhánh LÙI khớp móc sau, chỉ còn lệch chỗ đỗ
        var tow = Assert.Single(StageContinuity.Check([S(1, "S06-F16D-TiepCanNoiCan"), S(2, "S08-F16D-KeoTienA320")]));
        Assert.False(tow.Matches);
        Assert.Equal("LÙI vào (để kéo tiến)", tow.FromBranch);
        Assert.Single(tow.Differences);
        Assert.StartsWith("Vị trí", tow.Differences[0], StringComparison.Ordinal);
    }

    [Fact]
    public void Nhanh_da_chon_thi_so_dung_nhanh_do()
    {
        var r = Assert.Single(StageContinuity.Check([S(1, "S06-F16D-TiepCanNoiCan", "LÙI vào (để kéo tiến)"), S(2, "S07-F16D-PushbackA320")]));
        Assert.False(r.Matches);
        Assert.Equal("LÙI vào (để kéo tiến)", r.FromBranch);
        Assert.Contains("Móc kéo: giai đoạn 1 kết thúc đã nối tàu bay (móc sau), giai đoạn 2 bắt đầu đã nối tàu bay (móc trước)", r.Differences);
    }

    [Fact]
    public void Nhanh_giai_doan_sau_theo_hang_cua_giai_doan_truoc()
    {
        var r = Assert.Single(StageContinuity.Check([S(1, "S10-F4D-KeoDuongCongVu", "ĐI · có ULD"), S(2, "S05-F4D-DollyXeNangULD")]));
        Assert.True(r.Matches);
        Assert.Equal("TIẾN · có ULD", r.ToBranch);
    }

    [Fact]
    public void Mot_nhanh_dung_cho_ca_hai_cap_lien_ke()
    {
        // giai đoạn 2 (S10) chọn một nhánh cho cả cặp 1 → 2 và 2 → 3: ĐI · có ULD khớp cả S05 có ULD trước lẫn sau
        var rs = StageContinuity.Check([S(1, "S05-F4D-DollyXeNangULD", "TIẾN · có ULD"), S(2, "S10-F4D-KeoDuongCongVu"), S(3, "S05-F4D-DollyXeNangULD")]);
        Assert.Equal(2, rs.Count);
        Assert.Equal(rs[0].ToBranch, rs[1].FromBranch);
        Assert.True(rs[1].Matches);
        Assert.Equal("TIẾN · có ULD", rs[1].ToBranch);
    }

    [Fact]
    public void Lech_cho_cung_vat_do_ghi_khoang_cach()
    {
        var spot = new SpotDto(SpotReference.Vehicle, 12.25m, 101, 180, 0.6m, 5);
        var a = new ScenarioStateDto("A", "Ô 3", PlayerPosition.InCab, true, true, true, "N", HitchState.None, false, false, spot);
        var b = a with { Position = "B", PositionNote = "Hàng 20 m", Spot = spot with { Z = 126, Yaw = 0 } };
        var d = Assert.Single(StageContinuity.Differences(a, b, 1, 2));
        Assert.Equal("Vị trí: giai đoạn 1 kết thúc ở Ô 3 (A), giai đoạn 2 bắt đầu ở Hàng 20 m (B) — cách 25 m, lệch hướng 180°", d);
    }

    [Fact]
    public void Kich_ban_chua_co_bang_trang_thai_thi_bo_qua_cap_do()
    {
        Assert.Empty(StageContinuity.Check([new StageContinuity.Stage(1, null, []), S(2, "S07-F16D-PushbackA320")]));
        Assert.Empty(StageContinuity.Read("không phải json"));
    }
}
