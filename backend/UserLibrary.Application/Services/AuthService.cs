using UserLibrary.Application.DTOs.Auth;
using UserLibrary.Application.Interfaces;

namespace UserLibrary.Application.Services
{
    public class AuthService : IAuthService
    {
        public Task<AuthResponse> AuthenticateAsync(AuthRequest authRequest)
        {
            throw new NotImplementedException();
        }
    }
}
