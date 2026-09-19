using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Dtos;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

/// <summary>
/// Login endpoint for the single seeded user. No tokens or cookies are issued;
/// the frontend simply keeps the returned user id.
/// </summary>
[ApiController]
[Route("api/users")]
public class UsersController(IUserService userService) : ControllerBase
{
    /// <summary>Validates credentials and returns the matching user.</summary>
    [HttpPost("login")]
    public async Task<ActionResult<UserResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userService.LoginAsync(request, cancellationToken);
        return user is null ? Unauthorized(new { message = "Invalid email or password." }) : Ok(user);
    }

    /// <summary>Returns a user by id.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var user = await userService.GetByIdAsync(id, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }
}
