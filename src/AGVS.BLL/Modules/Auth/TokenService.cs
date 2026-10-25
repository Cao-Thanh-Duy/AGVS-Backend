using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

using AGVS.DAL.Entities;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace AGVS.BLL.Modules.Auth;

public interface ITokenService
{
    /// <summary>JWT kèm claim "sid" (phiên đăng nhập) để kiểm tra phiên Launcher duy nhất (BR-43).</summary>
    (string Token, int ExpiresIn) CreateAccessToken(User user, string client, Guid sessionId);
    /// <summary>Token ngẫu nhiên 64 byte (base64url) trả cho client; CSDL chỉ giữ Hash().</summary>
    string CreateRefreshToken();
    string Hash(string refreshToken);
}

public sealed class TokenService(IOptions<JwtOptions> options, TimeProvider clock) : ITokenService
{
    private readonly JwtOptions _opt = options.Value;
    private readonly JsonWebTokenHandler _handler = new();

    public (string Token, int ExpiresIn) CreateAccessToken(User user, string client, Guid sessionId)
    {
        var now = clock.GetUtcNow();
        var expires = now.AddMinutes(_opt.AccessTokenMinutes);
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _opt.Issuer,
            Audience = _opt.Audience,
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expires.UtcDateTime,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                new Claim(JwtRegisteredClaimNames.Name, user.FullName),
                new Claim("role", user.Role.ToString()),
                new Claim("client", client),
                new Claim("sid", sessionId.ToString()),
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.SigningKey)),
                SecurityAlgorithms.HmacSha256),
        };
        return (_handler.CreateToken(descriptor), _opt.AccessTokenMinutes * 60);
    }

    public string CreateRefreshToken() => Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));

    public string Hash(string refreshToken) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
}
