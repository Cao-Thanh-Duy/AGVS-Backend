namespace AGVS.BLL.Modules.Auth;

/// <summary>Cấu hình JWT (appsettings "Jwt"). SigningKey production đặt bằng biến môi trường Jwt__SigningKey.</summary>
public sealed class JwtOptions
{
    public const string Section = "Jwt";

    public string Issuer { get; set; } = "agvs-api";
    public string Audience { get; set; } = "agvs-clients";
    /// <summary>Khoá HMAC-SHA256, tối thiểu 32 ký tự.</summary>
    public string SigningKey { get; set; } = "";
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 14;
}
