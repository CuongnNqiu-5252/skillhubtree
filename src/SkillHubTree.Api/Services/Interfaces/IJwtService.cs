using SkillHubTree.Api.Models;

namespace SkillHubTree.Api.Services.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(User user);
}