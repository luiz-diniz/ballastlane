using UserLibrary.Application.DTOs.User;

namespace UserLibrary.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserResponse> CreateAsync(CreateUserRequest user, CancellationToken cancellationToken = default);
    }
}
