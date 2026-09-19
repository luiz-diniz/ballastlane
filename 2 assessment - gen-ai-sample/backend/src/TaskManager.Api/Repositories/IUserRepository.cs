using TaskManager.Api.Models;

namespace TaskManager.Api.Repositories;

/// <summary>Data access for <see cref="User"/>.</summary>
public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
