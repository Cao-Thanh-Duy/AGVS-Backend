using AGVS.DAL.Entities;

namespace AGVS.BLL.Modules.Exercises;

/// <summary>
/// Thang mức độ theo điểm trừ (Duy 25/11): người soạn không chọn mức, máy chủ suy từ điểm trừ khi lưu bài. Chỉ loại lỗi critical của
/// score_rules (Nguy hiểm) mới đánh rớt bài; Nghiêm trọng trừ nhiều nhưng vẫn làm tiếp.
/// </summary>
public static class SeverityScale
{
    public static Severity Of(int penalty, bool dangerous) => dangerous ? Severity.Critical
        : penalty <= 5 ? Severity.Minor
        : penalty <= 10 ? Severity.Major
        : penalty <= 30 ? Severity.Severe
        : Severity.Serious;
}
