using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace UserLibrary.Api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal principal)
        {
            var subject = principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
                ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(subject, out var userId))
                throw new InvalidOperationException("The authenticated principal does not carry a valid user id.");

            return userId;
        }
    }
}
