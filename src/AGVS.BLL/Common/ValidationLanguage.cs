using System.Globalization;

using FluentValidation;

namespace AGVS.BLL.Common;

/// <summary>
/// Duy 09/12: lỗi kiểm tra dữ liệu hiện thẳng lên Portal ("The length of 'Location' must be 100 characters or fewer…"). Đặt thông báo
/// mặc định của FluentValidation sang tiếng Việt và tên trường tiếng Việt cho các trường hay gặp; quy tắc nào đã có WithMessage riêng thì
/// giữ nguyên câu của quy tắc đó.
/// </summary>
public static class ValidationLanguage
{
    private static readonly Dictionary<string, string> Names = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Name"] = "Tên",
        ["FullName"] = "Họ tên",
        ["Username"] = "Tên đăng nhập",
        ["Email"] = "Email",
        ["Password"] = "Mật khẩu",
        ["Code"] = "Mã",
        ["Location"] = "Vị trí",
        ["Function"] = "Chức năng",
        ["Operation"] = "Cách dùng",
        ["Inspection"] = "Kiểm tra trước ca",
        ["SafetyNote"] = "Lưu ý an toàn",
        ["HighlightKey"] = "Highlight key",
        ["DisplayOrder"] = "Thứ tự",
        ["Zone"] = "Khu vực",
        ["Description"] = "Mô tả",
        ["Instruction"] = "Hướng dẫn",
        ["ManualReference"] = "Mục giáo trình",
        ["LearningObjective"] = "Mục tiêu học tập",
        ["ReferenceProcedure"] = "Quy trình tham chiếu",
        ["FeedbackMessage"] = "Lời nhắc",
        ["Comment"] = "Nhận xét",
        ["Reason"] = "Lý do",
        ["Version"] = "Phiên bản",
        ["ReleaseNotes"] = "Ghi chú phát hành",
        ["Title"] = "Tiêu đề",
    };

    private static int _applied;

    /// <summary>Gọi một lần lúc đăng ký dịch vụ (thiết lập toàn cục của FluentValidation).</summary>
    public static void Apply()
    {
        if (Interlocked.Exchange(ref _applied, 1) == 1) return;
        ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("vi");
        var fallback = ValidatorOptions.Global.DisplayNameResolver;
        ValidatorOptions.Global.DisplayNameResolver = (type, member, expression) =>
            member is not null && Names.TryGetValue(member.Name, out var vi) ? vi : fallback(type, member, expression);
    }
}
