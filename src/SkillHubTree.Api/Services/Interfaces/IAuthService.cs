using SkillHubTree.Api.DTOs.Users;
namespace SkillHubTree.Api.Services.Interfaces;
public interface IAuthService
{
    Task RegisterAsync(RegisterUserRequest request, CancellationToken ct = default);
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default);

    Task<UserProfileResponse?> GetProfileAsync(CancellationToken ct = default);
}