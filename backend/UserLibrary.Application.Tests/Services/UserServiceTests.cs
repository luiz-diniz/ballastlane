using NSubstitute;
using UserLibrary.Application.DTOs.User;
using UserLibrary.Application.Exceptions;
using UserLibrary.Application.Interfaces;
using UserLibrary.Application.Services;
using UserLibrary.Domain.Interfaces;
using DomainUser = UserLibrary.Domain.Entities.User;

namespace UserLibrary.Application.Tests.Services
{
    public class UserServiceTests
    {
        private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
        private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
        private readonly UserService _sut;

        public UserServiceTests()
        {
            _sut = new UserService(_userRepository, _passwordHasher);
        }

        private static CreateUserRequest ValidRequest() => new()
        {
            Name = "Luiz",
            Email = "luiz@example.com",
            Password = "super-secret"
        };

        [Fact]
        public async Task CreateAsync_WithNewEmail_PersistsHashedPassword()
        {
            _userRepository.ExistsByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(false);
            _passwordHasher.Hash("super-secret").Returns("hashed");
            _userRepository.AddAsync(Arg.Any<DomainUser>(), Arg.Any<CancellationToken>())
                .Returns(call => call.Arg<DomainUser>());

            await _sut.CreateAsync(ValidRequest());

            await _userRepository.Received(1).AddAsync(
                Arg.Is<DomainUser>(u => u.PasswordHash == "hashed"),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task CreateAsync_NeverPersistsThePlainPassword()
        {
            _userRepository.ExistsByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(false);
            _passwordHasher.Hash(Arg.Any<string>()).Returns("hashed");
            _userRepository.AddAsync(Arg.Any<DomainUser>(), Arg.Any<CancellationToken>())
                .Returns(call => call.Arg<DomainUser>());

            await _sut.CreateAsync(ValidRequest());

            await _userRepository.DidNotReceive().AddAsync(
                Arg.Is<DomainUser>(u => u.PasswordHash == "super-secret"),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task CreateAsync_NormalizesEmailBeforeCheckingAndPersisting()
        {
            _userRepository.ExistsByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(false);
            _passwordHasher.Hash(Arg.Any<string>()).Returns("hashed");
            _userRepository.AddAsync(Arg.Any<DomainUser>(), Arg.Any<CancellationToken>())
                .Returns(call => call.Arg<DomainUser>());

            var request = ValidRequest();
            request.Email = "  LUIZ@Example.COM  ";

            await _sut.CreateAsync(request);

            await _userRepository.Received(1).ExistsByEmailAsync("luiz@example.com", Arg.Any<CancellationToken>());
            await _userRepository.Received(1).AddAsync(
                Arg.Is<DomainUser>(u => u.Email == "luiz@example.com"),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task CreateAsync_WithEmailAlreadyInUse_Throws()
        {
            _userRepository.ExistsByEmailAsync("luiz@example.com", Arg.Any<CancellationToken>()).Returns(true);

            await Assert.ThrowsAsync<EmailAlreadyInUseException>(() => _sut.CreateAsync(ValidRequest()));
        }

        [Fact]
        public async Task CreateAsync_WithEmailAlreadyInUse_DoesNotPersist()
        {
            _userRepository.ExistsByEmailAsync("luiz@example.com", Arg.Any<CancellationToken>()).Returns(true);

            await Assert.ThrowsAsync<EmailAlreadyInUseException>(() => _sut.CreateAsync(ValidRequest()));

            await _userRepository.DidNotReceive().AddAsync(Arg.Any<DomainUser>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task CreateAsync_ReturnsPersistedUserWithoutPasswordHash()
        {
            _userRepository.ExistsByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(false);
            _passwordHasher.Hash(Arg.Any<string>()).Returns("hashed");
            _userRepository.AddAsync(Arg.Any<DomainUser>(), Arg.Any<CancellationToken>())
                .Returns(new DomainUser(42, "Luiz", "luiz@example.com", "hashed"));

            var response = await _sut.CreateAsync(ValidRequest());

            Assert.Equal(42, response.Id);
            Assert.Equal("Luiz", response.Name);
            Assert.Equal("luiz@example.com", response.Email);
        }
    }
}
