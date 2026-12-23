using Microsoft.EntityFrameworkCore;
using SkillHubTree.Api.Common;
using SkillHubTree.Api.Data;
using SkillHubTree.Api.DTOs.Users;
using SkillHubTree.Api.Models;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Services.Implementations;
public class AuthService(AppDbContext appDbContext, IJwtService jwtService, ICurrentUserService currentUserService) : IAuthService
{
    public async Task RegisterAsync(RegisterUserRequest request, CancellationToken ct = default)
    {
        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var username = request.Username.Trim();
        var exists = await appDbContext.Users.AnyAsync(
            u => u.Email == normalizedEmail || u.Username == username, ct);
        if (exists)
        {
            throw new ConflictException("Email hoặc Username đã tồn tại.");
        }
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        User user = new User
        {
            Username = username,
            Email = normalizedEmail,
            PasswordHash = passwordHash
        };
        appDbContext.Add(user);
        await appDbContext.SaveChangesAsync(ct);
        return;
    }

    public async Task<UserProfileResponse?> GetProfileAsync(CancellationToken ct)
    {
        var userId = currentUserService.GetRequiredUserId();
        var user = await appDbContext.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, ct);
        if(user is null)
        {
            throw new NotFoundException("Không tìm thấy người dùng");
        }
        return new UserProfileResponse(
            user.Id, user.Username, user.Email, user.TotalXp, user.Level, user.CreatedAt);
    }
    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        string normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var user = await appDbContext.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Email hoặc mật khẩu không đúng.");
        }
        var accessToken = jwtService.GenerateAccessToken(user);
        LoginResponse response = new LoginResponse(accessToken, string.Empty);
        return response;
    }

    // public Task RegisterAsync(RegisterUserRequest request, CancellationToken ct = default)
    // {
    //     throw new NotImplementedException();
    // }
}