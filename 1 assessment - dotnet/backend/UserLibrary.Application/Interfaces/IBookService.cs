using UserLibrary.Application.DTOs.Book;

namespace UserLibrary.Application.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookResponse>> GetAllAsync(int userId, CancellationToken cancellationToken = default);

        Task<BookResponse> GetByIdAsync(int idBook, int userId, CancellationToken cancellationToken = default);

        Task<BookResponse> CreateAsync(CreateBookRequest book, int userId, CancellationToken cancellationToken = default);

        Task UpdateAsync(UpdateBookRequest book, int userId, CancellationToken cancellationToken = default);

        Task DeleteAsync(int idBook, int userId, CancellationToken cancellationToken = default);
    }
}
