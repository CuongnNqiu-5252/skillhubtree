using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillHubTree.Api.DTOs.Users;
using SkillHubTree.Api.Services.Interfaces;

namespace SkillHubTree.Api.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserRequest registerUserRequest, CancellationToken ct)
    {
        await authService.RegisterAsync(registerUserRequest, ct);
        return StatusCode(StatusCodes.Status201Created);
    }
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest loginRequest, CancellationToken ct)
    {
        var response = await authService.LoginAsync(loginRequest, ct);
        return Ok(response);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<UserProfileResponse?> GetMe()
    {
        return await authService.GetProfileAsync();
    }


}