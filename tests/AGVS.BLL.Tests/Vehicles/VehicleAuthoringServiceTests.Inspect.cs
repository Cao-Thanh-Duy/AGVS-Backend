namespace AGVS.BLL.Tests.Vehicles;

// Đọc thử GLB trong hộp Thêm xe / thiết bị (Duy 18/12, contract.62): không lưu gì, file hỏng kiểu nào cũng ra câu báo.
public partial class VehicleAuthoringServiceTests
{
    [Fact]
    public async Task Doc_thu_model_tra_cay_bo_phan_va_clip_khong_luu_gi()
    {
        var before = _store.Vehicles.Count;

        var result = await _sut.InspectModelAsync("mooc.glb", new MemoryStream(GlbPartsTests.Mooc().Build()));

        Assert.Empty(result.Errors);
        Assert.Equal(["than", "cua_trai", "banh_truoc", "den_hau"], result.Parts.Select(p => p.Code));
        Assert.Contains(result.Clips, c => c.Name == "cua_trai");
        Assert.True(result.TriangleCount > 0);
        Assert.Equal(before, _store.Vehicles.Count);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task Doc_thu_file_hong_rong_hay_cat_do_tra_loi_khong_nem(int kind)
    {
        var good = GlbPartsTests.Mooc().Build();
        byte[] bytes = kind switch
        {
            0 => [],
            1 => [.. Enumerable.Range(0, 4096).Select(i => (byte)(i * 37))],
            _ => good[..(good.Length / 2)],
        };

        var result = await _sut.InspectModelAsync("hong.glb", new MemoryStream(bytes));

        Assert.NotEmpty(result.Errors);
        Assert.Empty(result.Parts);
    }

    [Fact]
    public async Task Doc_thu_file_bi_sua_lung_tung_khong_bao_gio_nem_loi()
    {
        var good = GlbPartsTests.Mooc().Build();
        var random = new Random(18_12);
        for (var i = 0; i < 300; i++)
        {
            var bytes = (byte[])good.Clone();
            // Giữ nguyên 20 byte đầu để phần lớn lần thử đi vào được phần đọc JSON / BIN
            for (var k = 0; k < 1 + i % 8; k++) bytes[random.Next(20, bytes.Length)] = (byte)random.Next(256);

            var result = await _sut.InspectModelAsync("lung-tung.glb", new MemoryStream(bytes));

            Assert.NotNull(result.Errors);
        }
    }
}
