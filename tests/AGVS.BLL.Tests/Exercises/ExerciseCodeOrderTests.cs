using AGVS.BLL.Modules.Exercises;

namespace AGVS.BLL.Tests.Exercises;

public sealed class ExerciseCodeOrderTests
{
    [Fact]
    public void Ma_bai_xep_bai_hoc_roi_dinh_san_roi_tu_soan_F4D_truoc_F16D_theo_so()
    {
        // Duy 01/12: thứ tự như thẻ S-09 của Unity; so chuỗi thường xen S01-F16D với S01-F4D và đẩy F16D lên trước
        string[] codes =
        [
            "EX-0002", "S10-F16D-LapCanTaiBai", "EX01-F16D-LamQuenXe", "S02-F4D-KhoiDong", "S12-F4D-NoiDollyRaTapKet",
            "EX-0001", "S01-F16D-KiemTraXeVaCan", "EX02-F4D-DollyULD", "S01-F4D-KiemTraXe", "Khac",
        ];
        var sorted = codes.OrderBy(c => c, ExerciseCodeOrder.Comparer).ToArray();
        Assert.Equal(
            [
                "S01-F4D-KiemTraXe", "S02-F4D-KhoiDong", "S12-F4D-NoiDollyRaTapKet", "S01-F16D-KiemTraXeVaCan", "S10-F16D-LapCanTaiBai",
                "EX02-F4D-DollyULD", "EX01-F16D-LamQuenXe", "EX-0001", "EX-0002", "Khac",
            ],
            sorted);
    }
}
