using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SkillHubTree.Api.Common;
using SkillHubTree.Api.Models;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Services.Implementations;

// IOptions<JwtSettings>: cách chuẩn trong ASP.NET Core để inject config vào Service
public class JwtService(IOptions<JwtSettings> jwtOptions) : IJwtService
{
    private readonly JwtSettings _jwt = jwtOptions.Value;

    public string GenerateAccessToken(User user)
    {
        // 1. Claims: thông tin nhúng bên trong payload của JWT (KHÔNG bỏ mật khẩu vào đây!)
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()), // Subject = UserId
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.UniqueName, user.Username),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // Mã định danh riêng của token
        };

        // 2. Tạo khóa bí mật & chữ ký HMAC-SHA256
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // 3. Tạo đối tượng JWT Token
        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes),
            signingCredentials: credentials
        );

        // 4. Serialize thành chuỗi "header.payload.signature"
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}