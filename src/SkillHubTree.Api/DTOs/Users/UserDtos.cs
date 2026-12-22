using System.ComponentModel.DataAnnotations;

namespace SkillHubTree.Api.DTOs.Users;
public record RegisterUserRequest(
    [Required, MinLength(3), MaxLength(50)] string Username,
    [Required, EmailAddress, MaxLength(30)] string Email,
    [Required,MaxLength(72), MinLength(6)] string Password
);
public record LoginRequest(
    [Required,EmailAddress, MaxLength(30)] string Email,
    [Required, MaxLength(72), MinLength(6)] string Password
);
public record UserProfileResponse(
    Guid Id,
    string Username,
    string Email,
    int TotalXp,
    int Level,
    DateTime CreatedAt
);
public record LoginResponse(
    string AccessToken,
    string RefreshToken
);  

public record UserSumaryResponse(
    Guid Id,
    string? Name,
    string Email
);