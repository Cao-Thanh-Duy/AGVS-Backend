using AGVS.BLL.Modules.Vehicles;

namespace AGVS.BLL.Tests.Vehicles;

// Quy ước clip trạng thái (Duy 16/12): bộ phận là node P_<mã>, chuyển động làm sẵn trong Blender thành clip cùng tên mã.
public class GlbPartsTests
{
    /// <summary>Moóc mẫu: Thân (nhóm) chứa Cửa trượt trái có clip, Bánh trước quay quanh X, Đèn hậu.</summary>
    internal static GlbBuilder Mooc(bool withDoor = true)
    {
        var b = new GlbBuilder();
        var than = b.Part("than", "group", "Thân moóc");
        b.Child("Khung", than);
        if (withDoor)
        {
            var cua = b.Part("cua_trai", "door", "Cửa trượt trái", than, mesh: false);
            var la = b.Child("Cua_L", cua);
            b.Child("Tay_nam", la);
            b.StateClip("cua_trai", 0, 1.2, cua, la);
        }
        b.Part("banh_truoc", "wheel", "Bánh trước", than, axis: "x");
        b.Part("den_hau", "light", "Đèn hậu", than);
        return b;
    }

    [Fact]
    public void Doc_cay_bo_phan_manh_va_clip_trang_thai()
    {
        var info = GlbReader.Read(Mooc().Build(), 1000, 2048);

        Assert.Empty(info.Errors);
        Assert.Empty(info.Warnings);
        Assert.Equal(["than", "cua_trai", "banh_truoc", "den_hau"], info.Parts.Select(p => p.Code));
        var than = info.Parts[0];
        Assert.Null(than.ParentCode);
        Assert.Equal(["P_than", "Khung"], than.Meshes);
        var cua = info.Parts[1];
        Assert.Equal(("than", "door", "Cửa trượt trái"), (cua.ParentCode, cua.Kind, cua.Name));
        Assert.Equal(["Cua_L", "Tay_nam"], cua.Meshes);
        Assert.Equal(new GlbClip("cua_trai", 1.2), cua.Clip);
        Assert.Equal("x", info.Parts[2].Axis);
    }

    [Fact]
    public void Model_khong_theo_quy_uoc_thi_khong_co_bo_phan_khong_loi()
    {
        var info = GlbReader.Read(new GlbBuilder("Than", "Cua").Clip("MoCua").Build(), 1000, 2048);

        Assert.Empty(info.Errors);
        Assert.Empty(info.Parts);
    }

    [Fact]
    public void Bao_loi_tung_quy_tac_cua_bo_phan_va_clip()
    {
        var b = new GlbBuilder("Le");
        b.Part("Cua", "door");
        b.Part("x1", "rocket");
        var a1 = b.Part("a1", "group");
        var a2 = b.Part("a2", "group", parent: a1);
        var a3 = b.Part("a3", "group", parent: a2);
        b.Part("a4", "static", parent: a3);
        b.Part("a1", "static");
        b.Part("banh", "wheel");
        var c2 = b.Part("cua2", "door");
        b.StateClip("cua2", 0.5, 1, c2);
        b.Part("cua3", "door");
        b.StateClip("cua3", 0, 1, 0);
        b.StateClip("khong_ai", 0, 1, 0);

        var info = GlbReader.Read(b.Build(), 1000, 2048);

        Assert.Contains(info.Errors, e => e.StartsWith("P_Cua: mã chỉ gồm chữ thường"));
        Assert.Contains("P_x1: loại \"rocket\" không có trong danh sách", info.Errors);
        Assert.Contains("P_a4: cây bộ phận sâu quá 3 cấp", info.Errors);
        Assert.Contains("P_a1: trùng mã với một bộ phận khác", info.Errors);
        Assert.Contains("banh: bánh xe cần agvs.axis là x, y hoặc z", info.Errors);
        Assert.Contains("Clip \"cua2\" phải bắt đầu ở giây 0 (đang 0.5)", info.Errors);
        Assert.Contains("Clip \"cua3\" làm động mảnh ngoài bộ phận cua3", info.Errors);
        Assert.Contains("Cua: loại cửa cần clip \"Cua\"", info.Errors);
        Assert.Contains("Clip \"khong_ai\" không trùng mã bộ phận nào nên bị bỏ qua", info.Warnings);
        Assert.Contains("1 mảnh chưa thuộc bộ phận nào: Le", info.Warnings);
        Assert.Contains(info.Warnings, w => w.StartsWith("P_a1: chưa có tên"));
    }
}
