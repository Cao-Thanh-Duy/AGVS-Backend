using System.Text.Json.Nodes;

using AGVS.BLL.Modules.Vehicles;

namespace AGVS.BLL.Tests.Vehicles;

// Kiểm file GLB khi tải lên (contract.54): chỉ nhận thứ Unity nạp được lúc chạy (thử nghiệm bản build 14/12).
public class GlbReaderTests
{
    private static GlbInfo Read(GlbBuilder b, int maxTriangles = 1000) => GlbReader.Read(b.Build(), maxTriangles, 2048);

    [Fact]
    public void Doc_du_manh_cay_tam_giac_kich_thuoc_animation()
    {
        var b = new GlbBuilder("Than").Clip("MoCua").Image(GlbBuilder.Png(1024, 1024), "image/png");
        b.Node("Canh", new JsonObject { ["translation"] = new JsonArray(0, 1, 0) }, root: false);
        // Khung quay 90° quanh Y rồi dời 2 m theo X, chứa mảnh Canh (index 1)
        b.Node("Khung", new JsonObject { ["children"] = new JsonArray(1), ["translation"] = new JsonArray(2, 0, 0), ["rotation"] = new JsonArray(0, 0.70710678, 0, 0.70710678) });

        var info = Read(b);

        Assert.Empty(info.Errors);
        Assert.Empty(info.Warnings);
        Assert.Equal(24, info.TriangleCount);
        Assert.Equal([new GlbNode("Than", null, true), new GlbNode("Khung", null, false), new GlbNode("Canh", "Khung", true)], info.Nodes);
        Assert.Equal(new GlbClip("MoCua", 2.5), Assert.Single(info.Clips));
        Assert.Equal([-0.5, -0.5, -0.5], info.Bounds.Min);
        Assert.Equal([2.5, 1.5, 0.5], info.Bounds.Max);
    }

    [Fact]
    public void Tu_choi_WebP_va_chi_cach_xuat_lai()
    {
        var b = new GlbBuilder("A", "B").Image("RIFFxxxxWEBPVP8 "u8.ToArray(), "image/webp");
        b.Root["extensionsUsed"] = new JsonArray("EXT_texture_webp");
        Assert.Contains("PNG / JPEG", Assert.Single(Read(b).Errors));
    }

    [Fact]
    public void Khong_tin_kieu_anh_khai_trong_file()
    {
        // Khai là PNG nhưng nội dung là WebP: Unity vẫn không đọc được
        Assert.Contains("không phải PNG hoặc JPEG", Assert.Single(Read(new GlbBuilder("A", "B").Image("RIFFxxxxWEBPVP8 "u8.ToArray(), "image/png")).Errors));
    }

    [Fact]
    public void Tu_choi_anh_qua_lon_va_qua_nhieu_tam_giac()
    {
        Assert.Contains("4096 × 4096", Assert.Single(Read(new GlbBuilder("A", "B").Image(GlbBuilder.Png(4096, 4096), "image/png")).Errors));
        Assert.Contains("24 tam giác, tối đa 20", Assert.Single(Read(new GlbBuilder("A", "B"), 20).Errors));
    }

    [Fact]
    public void Tu_choi_file_tro_ra_ngoai_va_phan_mo_rong_Unity_khong_doc()
    {
        var external = new GlbBuilder("A", "B");
        external.Root["buffers"] = new JsonArray(new JsonObject { ["uri"] = "../../etc/passwd", ["byteLength"] = 4 });
        Assert.Contains("file bên ngoài", Assert.Single(Read(external).Errors));

        var meshopt = new GlbBuilder("A", "B");
        meshopt.Root["extensionsRequired"] = new JsonArray("EXT_meshopt_compression");
        Assert.Contains("EXT_meshopt_compression", Assert.Single(Read(meshopt).Errors));

        var draco = new GlbBuilder("A", "B");
        draco.Root["extensionsRequired"] = new JsonArray("KHR_draco_mesh_compression", "KHR_materials_emissive_strength");
        Assert.Empty(Read(draco).Errors);
    }

    [Fact]
    public void Ten_manh_phai_co_va_khong_trung()
    {
        Assert.Contains("Trùng tên mảnh \"Cua\"", Assert.Single(Read(new GlbBuilder("Cua", "Cua")).Errors));
        Assert.Contains("không tên", Assert.Single(Read(new GlbBuilder("Cua").Node(null)).Errors));
    }

    [Fact]
    public void Model_mot_khoi_chi_canh_bao()
    {
        var info = Read(new GlbBuilder("TatCa"));
        Assert.Empty(info.Errors);
        Assert.Contains("một khối", Assert.Single(info.Warnings));
    }

    [Fact]
    public void File_hong_hoac_co_y_pha_bao_loi_gon()
    {
        Assert.NotEmpty(GlbReader.Read("khong phai glb, chi la chu"u8.ToArray(), 1000, 2048).Errors);
        var cut = new GlbBuilder("A").Build()[..^10];
        Assert.NotEmpty(GlbReader.Read(cut, 1000, 2048).Errors);

        // Cây node vòng tròn: A chứa B, B chứa A
        var loop = new GlbBuilder();
        loop.Node("A", new JsonObject { ["children"] = new JsonArray(1) });
        loop.Node("B", new JsonObject { ["children"] = new JsonArray(0) }, root: false);
        Assert.Contains("hỏng", Assert.Single(Read(loop).Errors));

        // Chỉ số lưới ngoài danh sách
        Assert.Contains("hỏng", Assert.Single(Read(new GlbBuilder().Node("A", new JsonObject { ["children"] = new JsonArray(99) })).Errors));
    }
}
