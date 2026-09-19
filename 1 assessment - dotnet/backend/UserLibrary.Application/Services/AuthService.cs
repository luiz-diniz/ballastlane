using UserLibrary.Application.DTOs.Auth;
using UserLibrary.Application.Exceptions;
using UserLibrary.Application.Interfaces;
using UserLibrary.Domain.Interfaces;

namespace UserLibrary.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<AuthResponse> AuthenticateAsync(AuthRequest authRequest, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(authRequest);

            var email = authRequest.Email.Trim().ToLowerInvariant();

            var user = await _userRepository.GetByEmailAsync(email, cancellationToken);

            if (user is null || !_passwordHasher.Verify(authRequest.Password, user.PasswordHash))
                throw new InvalidCredentialsException();

            return new AuthResponse
            {
                JwtToken = _tokenService.GenerateToken(user)
            };
        }
    }
}
