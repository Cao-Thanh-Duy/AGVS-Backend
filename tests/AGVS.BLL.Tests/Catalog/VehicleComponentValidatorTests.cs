using AGVS.BLL.Common;
using AGVS.BLL.Modules.Catalog.Dtos;
using AGVS.BLL.Modules.Catalog.Validators;

namespace AGVS.BLL.Tests.Catalog;

// Duy 09/12: mở bộ phận có sẵn rồi Lưu báo lỗi tiếng Anh "The length of 'Location' must be 100 characters or fewer" (dữ liệu có sẵn 104 ký tự).
public class VehicleComponentValidatorTests
{
    public VehicleComponentValidatorTests() => ValidationLanguage.Apply();

    private static VehicleComponentInput Input(string location) =>
        new("F16D-009", "Bánh xe & lốp", location, "EXTERIOR", "Bốn bánh không săm", null, null, null, "banh_xe", 6);

    [Fact]
    public void Vi_tri_dai_hon_100_ky_tu_van_luu_duoc()
    {
        var result = new VehicleComponentInputValidator().Validate(Input(new string('a', 300)));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Vi_tri_qua_500_ky_tu_bao_loi_tieng_Viet()
    {
        var result = new VehicleComponentInputValidator().Validate(Input(new string('a', 501)));
        var error = Assert.Single(result.Errors);
        Assert.Contains("Vị trí", error.ErrorMessage);
        Assert.DoesNotContain("characters", error.ErrorMessage);
    }
}
