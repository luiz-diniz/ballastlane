using UserLibrary.Application.DTOs.Book;

namespace UserLibrary.Application.Interfaces
{
    public interface IBookService
    {
        Task CreateAsync(CreateBookRequest book);
        Task<IEnumerable<BookResponse>> GetAllAsync();
        Task UpdateAsync(UpdateBookRequest book);
        Task DeleteAsync(int idBook);
    }
}
