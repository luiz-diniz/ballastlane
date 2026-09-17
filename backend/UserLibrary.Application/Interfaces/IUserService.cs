using UserLibrary.Application.DTOs.User;

namespace UserLibrary.Application.Interfaces
{
    public interface IUserService
    {
        Task CreateAsync(CreateUserRequest user);
    }
}
