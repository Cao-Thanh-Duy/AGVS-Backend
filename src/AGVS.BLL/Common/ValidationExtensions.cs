using FluentValidation;

namespace AGVS.BLL.Common;

public static class ValidationExtensions
{
    /// <summary>Kiểm tra DTO; sai → AppException VALIDATION_FAILED kèm danh sách { field, message }.</summary>
    public static async Task EnsureValidAsync<T>(this IValidator<T> validator, T instance, CancellationToken ct = default)
    {
        var result = await validator.ValidateAsync(instance, ct);
        if (result.IsValid) return;
        throw new AppException(ErrorCodes.ValidationFailed, "Dữ liệu không hợp lệ")
        {
            Details = [.. result.Errors.Select(e => new ErrorDetail(ToCamelCase(e.PropertyName), e.ErrorMessage))],
        };
    }

    // "Limits[0].LimitKmh" → "limits[0].limitKmh": camelCase từng đoạn của đường dẫn lồng nhau
    private static string ToCamelCase(string name) =>
        string.Join('.', name.Split('.').Select(p => string.IsNullOrEmpty(p) ? p : char.ToLowerInvariant(p[0]) + p[1..]));
}
