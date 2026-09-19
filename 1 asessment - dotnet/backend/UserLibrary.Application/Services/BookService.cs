using UserLibrary.Application.DTOs.Book;
using UserLibrary.Application.Exceptions;
using UserLibrary.Application.Interfaces;
using UserLibrary.Domain.Entities;
using UserLibrary.Domain.Interfaces;

namespace UserLibrary.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<IEnumerable<BookResponse>> GetAllAsync(int userId, CancellationToken cancellationToken = default)
        {
            var books = await _bookRepository.GetAllByUserIdAsync(userId, cancellationToken);

            return books.Select(ToResponse).ToList();
        }

        public async Task<BookResponse> GetByIdAsync(int idBook, int userId, CancellationToken cancellationToken = default)
        {
            var book = await FindOwnedBookAsync(idBook, userId, cancellationToken);

            return ToResponse(book);
        }

        public async Task<BookResponse> CreateAsync(CreateBookRequest book, int userId, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(book);

            var entity = new Book(book.Title, book.Author, book.Genre, book.Status, userId);

            var created = await _bookRepository.AddAsync(entity, cancellationToken);

            return ToResponse(created);
        }

        public async Task UpdateAsync(UpdateBookRequest book, int userId, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(book);

            var entity = await FindOwnedBookAsync(book.Id, userId, cancellationToken);

            entity.Update(book.Title, book.Author, book.Genre, book.Status);

            await _bookRepository.UpdateAsync(entity, cancellationToken);
        }

        public async Task DeleteAsync(int idBook, int userId, CancellationToken cancellationToken = default)
        {
            var book = await FindOwnedBookAsync(idBook, userId, cancellationToken);

            await _bookRepository.DeleteAsync(book, cancellationToken);
        }

        private async Task<Book> FindOwnedBookAsync(int idBook, int userId, CancellationToken cancellationToken)
        {
            return await _bookRepository.GetByIdAsync(idBook, userId, cancellationToken)
                ?? throw new NotFoundException($"Book {idBook} was not found.");
        }

        private static BookResponse ToResponse(Book book) => new()
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Genre = book.Genre,
            Status = book.Status
        };
    }
}
