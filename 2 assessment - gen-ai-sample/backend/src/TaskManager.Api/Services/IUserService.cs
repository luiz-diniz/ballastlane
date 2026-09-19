using TaskManager.Api.Dtos;

namespace TaskManager.Api.Services;

/// <summary>
/// Looks up the seeded user. There is no real authentication in this sample —
/// <see cref="LoginAsync"/> only checks the credentials against the database.
/// </summary>
public interface IUserService
{
    Task<UserResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    Task<UserResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
