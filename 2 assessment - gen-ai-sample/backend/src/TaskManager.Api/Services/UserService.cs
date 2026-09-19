using TaskManager.Api.Dtos;
using TaskManager.Api.Repositories;

namespace TaskManager.Api.Services;

/// <inheritdoc cref="IUserService"/>
public class UserService(IUserRepository repository) : IUserService
{
    public async Task<UserResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await repository.GetByEmailAsync(request.Email.Trim(), cancellationToken);

        if (user is null || user.Password != request.Password)
        {
            return null;
        }

        return new UserResponse(user.Id, user.Name, user.Email);
    }

    public async Task<UserResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await repository.GetByIdAsync(id, cancellationToken);
        return user is null ? null : new UserResponse(user.Id, user.Name, user.Email);
    }
}
