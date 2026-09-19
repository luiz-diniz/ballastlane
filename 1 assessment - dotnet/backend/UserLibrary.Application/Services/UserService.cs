using UserLibrary.Application.DTOs.User;
using UserLibrary.Application.Exceptions;
using UserLibrary.Application.Interfaces;
using UserLibrary.Domain.Entities;
using UserLibrary.Domain.Interfaces;

namespace UserLibrary.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserResponse> CreateAsync(CreateUserRequest user, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(user);

            var email = user.Email.Trim().ToLowerInvariant();

            if (await _userRepository.ExistsByEmailAsync(email, cancellationToken))
                throw new EmailAlreadyInUseException(email);

            var passwordHash = _passwordHasher.Hash(user.Password);

            var created = await _userRepository.AddAsync(new User(user.Name, email, passwordHash), cancellationToken);

            return new UserResponse
            {
                Id = created.Id,
                Name = created.Name,
                Email = created.Email
            };
        }
    }
}
