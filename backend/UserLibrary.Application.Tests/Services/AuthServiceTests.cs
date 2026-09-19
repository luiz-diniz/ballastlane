using NSubstitute;
using UserLibrary.Application.DTOs.Auth;
using UserLibrary.Application.Exceptions;
using UserLibrary.Application.Interfaces;
using UserLibrary.Application.Services;
using UserLibrary.Domain.Interfaces;
using DomainUser = UserLibrary.Domain.Entities.User;

namespace UserLibrary.Application.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
        private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
        private readonly ITokenService _tokenService = Substitute.For<ITokenService>();
        private readonly AuthService _sut;

        public AuthServiceTests()
        {
            _sut = new AuthService(_userRepository, _passwordHasher, _tokenService);
        }

        private static DomainUser ExistingUser() => new(42, "Luiz", "luiz@example.com", "hashed");

        private static AuthRequest ValidRequest() => new()
        {
            Email = "luiz@example.com",
            Password = "super-secret"
        };

        [Fact]
        public async Task AuthenticateAsync_WithValidCredentials_ReturnsToken()
        {
            _userRepository.GetByEmailAsync("luiz@example.com", Arg.Any<CancellationToken>()).Returns(ExistingUser());
            _passwordHasher.Verify("super-secret", "hashed").Returns(true);
            _tokenService.GenerateToken(Arg.Any<DomainUser>()).Returns("jwt-token");

            var response = await _sut.AuthenticateAsync(ValidRequest());

            Assert.Equal("jwt-token", response.JwtToken);
        }

        [Fact]
        public async Task AuthenticateAsync_NormalizesEmailBeforeLookup()
        {
            _userRepository.GetByEmailAsync("luiz@example.com", Arg.Any<CancellationToken>()).Returns(ExistingUser());
            _passwordHasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(true);
            _tokenService.GenerateToken(Arg.Any<DomainUser>()).Returns("jwt-token");

            var request = ValidRequest();
            request.Email = "  LUIZ@Example.COM  ";

            await _sut.AuthenticateAsync(request);

            await _userRepository.Received(1).GetByEmailAsync("luiz@example.com", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task AuthenticateAsync_WithUnknownEmail_Throws()
        {
            _userRepository.GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((DomainUser?)null);

            await Assert.ThrowsAsync<InvalidCredentialsException>(() => _sut.AuthenticateAsync(ValidRequest()));
        }

        [Fact]
        public async Task AuthenticateAsync_WithWrongPassword_Throws()
        {
            _userRepository.GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(ExistingUser());
            _passwordHasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(false);

            await Assert.ThrowsAsync<InvalidCredentialsException>(() => _sut.AuthenticateAsync(ValidRequest()));
        }

        [Fact]
        public async Task AuthenticateAsync_WithWrongPassword_DoesNotGenerateToken()
        {
            _userRepository.GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(ExistingUser());
            _passwordHasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(false);

            await Assert.ThrowsAsync<InvalidCredentialsException>(() => _sut.AuthenticateAsync(ValidRequest()));

            _tokenService.DidNotReceive().GenerateToken(Arg.Any<DomainUser>());
        }

        [Fact]
        public async Task AuthenticateAsync_WithUnknownEmail_DoesNotRevealWhetherUserExists()
        {
            _userRepository.GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((DomainUser?)null);
            _userRepository.GetByEmailAsync("known@example.com", Arg.Any<CancellationToken>()).Returns(ExistingUser());
            _passwordHasher.Verify(Arg.Any<string>(), Arg.Any<string>()).Returns(false);

            var unknown = await Assert.ThrowsAsync<InvalidCredentialsException>(
                () => _sut.AuthenticateAsync(new AuthRequest { Email = "ghost@example.com", Password = "x" }));

            var wrongPassword = await Assert.ThrowsAsync<InvalidCredentialsException>(
                () => _sut.AuthenticateAsync(new AuthRequest { Email = "known@example.com", Password = "x" }));

            Assert.Equal(unknown.Message, wrongPassword.Message);
        }
    }
}
