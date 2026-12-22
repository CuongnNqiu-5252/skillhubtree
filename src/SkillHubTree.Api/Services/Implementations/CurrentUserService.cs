using System.Security.Claims;
using SkillHubTree.Api.Services.Interfaces;
namespace SkillHubTree.Api.Services.Implementations; 
public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public Guid? UserId
    {
        get
        {
            var raw = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(raw, out var id) ? id : null;
        }
    }

    public string? Email => User?.FindFirstValue(ClaimTypes.Email);

    public Guid GetRequiredUserId()
        => UserId ?? throw new UnauthorizedAccessException("Người dùng chưa đăng nhập.");
}