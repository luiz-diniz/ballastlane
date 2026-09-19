using UserLibrary.Application.DTOs.Auth;

namespace UserLibrary.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> AuthenticateAsync(AuthRequest authRequest, CancellationToken cancellationToken = default);
    }
}
