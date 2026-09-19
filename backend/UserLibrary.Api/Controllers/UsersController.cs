using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using UserLibrary.Api.Extensions;
using UserLibrary.Application.DTOs.User;
using UserLibrary.Application.Interfaces;

namespace UserLibrary.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private const string CurrentUserRoute = "/api/users/me";

        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<UserResponse>> CreateAsync(
            [FromBody] CreateUserRequest request,
            CancellationToken cancellationToken)
        {
            var user = await _userService.CreateAsync(request, cancellationToken);

            return Created(CurrentUserRoute, user);
        }

        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<UserResponse> GetCurrent()
        {
            return Ok(new UserResponse
            {
                Id = User.GetUserId(),
                Name = User.FindFirstValue(JwtRegisteredClaimNames.Name) ?? string.Empty,
                Email = User.FindFirstValue(JwtRegisteredClaimNames.Email) ?? string.Empty
            });
        }
    }
}
