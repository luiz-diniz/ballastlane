using UserLibrary.Domain.Entities;

namespace UserLibrary.Domain.Interfaces
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllByUserIdAsync(int userId, CancellationToken cancellationToken = default);

        Task<Book?> GetByIdAsync(int id, int userId, CancellationToken cancellationToken = default);

        Task<Book> AddAsync(Book book, CancellationToken cancellationToken = default);

        Task UpdateAsync(Book book, CancellationToken cancellationToken = default);

        Task DeleteAsync(Book book, CancellationToken cancellationToken = default);
    }
}
