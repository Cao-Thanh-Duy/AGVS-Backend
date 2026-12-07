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
    public void T09_NOI_roi_THAO_khop_lien_mach_o_diem_B()
    {
        // Duy 07/12: T-09 tách NỐI / THÁO như G-09; NỐI xong ở điểm B (đã nối dolly ULD) = đầu THÁO
        var r = Assert.Single(StageContinuity.Check([S(1, "S09-F4D-NoiThaoRoMooc", "NỐI"), S(2, "S09-F4D-NoiThaoRoMooc", "THÁO")]));
        Assert.True(r.Matches, string.Join("; ", r.Differences));
        var wrong = Assert.Single(StageContinuity.Check([S(1, "S09-F4D-NoiThaoRoMooc", "THÁO"), S(2, "S09-F4D-NoiThaoRoMooc", "THÁO")]));
        Assert.False(wrong.Matches, "THÁO xong móc trống, không vào được THÁO lần nữa");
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
    public void Kiem_tra_xe_roi_khoi_dong_F4D_cung_o_lech_nguoi_hoc_chen_phanh_so()
    {
        // T-02 làm lại 29/11: cùng ô 3 GSE-A với T-01; đầu T-02 ngồi cabin, máy tắt, số D, phanh tay nhả
        var r = Assert.Single(StageContinuity.Check([S(1, "S01-F4D-KiemTraXe"), S(2, "S02-F4D-KhoiDong")]));
        Assert.False(r.Matches);
        Assert.DoesNotContain(r.Differences, d => d.StartsWith("Vị trí", StringComparison.Ordinal));
        Assert.Contains(r.Differences, d => d.StartsWith("Người học", StringComparison.Ordinal));
        Assert.Contains(r.Differences, d => d.StartsWith("Chèn bánh", StringComparison.Ordinal));
        Assert.Contains(r.Differences, d => d.StartsWith("Phanh tay", StringComparison.Ordinal));
        Assert.Contains(r.Differences, d => d.StartsWith("Số", StringComparison.Ordinal));
        Assert.DoesNotContain(r.Differences, d => d.StartsWith("Động cơ", StringComparison.Ordinal));
    }

    [Fact]
    public void T02_xong_vao_T03_khop_lien_mach()
    {
        var r = Assert.Single(StageContinuity.Check([S(1, "S02-F4D-KhoiDong"), S(2, "S03-F4D-TienLuiLai")]));
        Assert.True(r.Matches);
        Assert.Empty(r.Differences);
    }

    [Fact]
    public void Nhanh_de_trong_thi_goi_y_nhanh_khop()
    {
        var push = Assert.Single(StageContinuity.Check([S(1, "S06-F16D-TiepCanNoiCan"), S(2, "S07-F16D-PushbackA320")]));
        Assert.True(push.Matches);
        Assert.Equal("TIẾN vào (để đẩy lùi)", push.FromBranch);

        // GĐ5 (Unity cs:563): nhánh LÙI làm ở stand 30 như S08 — khớp cả chỗ đỗ lẫn móc sau
        var tow = Assert.Single(StageContinuity.Check([S(1, "S06-F16D-TiepCanNoiCan"), S(2, "S08-F16D-KeoTienA320")]));
        Assert.True(tow.Matches);
        Assert.Equal("LÙI vào (để kéo tiến)", tow.FromBranch);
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
    public void Keo_tien_thao_can_roi_chay_tu_TW01_ve_cat_can_lien_mach()
    {
        // GĐ5: S08 → S13 → S05 (để trống nhánh) → S12 — S05 chọn nhánh "Từ TW-01" cho cả hai cặp
        var rs = StageContinuity.Check([S(1, "S08-F16D-KeoTienA320"), S(2, "S13-F16D-ThaoCanSauKeoTien"), S(3, "S05-F16D-ChayKemCan"), S(4, "S12-F16D-CatCanVeBai")]);
        Assert.Equal(3, rs.Count);
        Assert.All(rs, r => Assert.True(r.Matches));
        Assert.Equal("Từ TW-01", rs[1].ToBranch);
        Assert.Equal("Từ TW-01", rs[2].FromBranch);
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
