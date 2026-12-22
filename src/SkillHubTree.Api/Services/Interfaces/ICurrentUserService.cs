namespace SkillHubTree.Api.Services.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    Guid GetRequiredUserId();
}