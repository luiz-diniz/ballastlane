using UserLibrary.Domain.Entities;

namespace UserLibrary.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
