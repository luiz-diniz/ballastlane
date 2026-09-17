using UserLibrary.Application.DTOs.Book;
using UserLibrary.Application.Interfaces;

namespace UserLibrary.Application.Services
{
    public class BookService : IBookService
    {
        public Task CreateAsync(CreateBookRequest book)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(int idBook)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<BookResponse>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task UpdateAsync(UpdateBookRequest book)
        {
            throw new NotImplementedException();
        }
    }
}
