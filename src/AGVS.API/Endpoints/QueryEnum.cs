using AGVS.BLL.Common;

namespace AGVS.API.Endpoints;

/// <summary>
/// Enum trong query string theo hợp đồng là UPPER_SNAKE (TRAINING_MANAGER); binder mặc định của Minimal API chỉ hiểu
/// tên C# (TrainingManager) → tự đọc ở đây. Giá trị lạ → 400 VALIDATION_FAILED.
/// </summary>
public static class QueryEnum
{
    public static T? Parse<T>(string? value, string field) where T : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (Enum.TryParse<T>(value.Replace("_", "", StringComparison.Ordinal), ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
            return parsed;
        var message = $"Giá trị '{value}' không hợp lệ";
        throw new AppException(ErrorCodes.ValidationFailed, message) { Details = [new ErrorDetail(field, message)] };
    }
}
