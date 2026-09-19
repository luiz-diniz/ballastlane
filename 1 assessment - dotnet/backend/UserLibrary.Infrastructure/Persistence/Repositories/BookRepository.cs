using Microsoft.EntityFrameworkCore;
using UserLibrary.Domain.Entities;
using UserLibrary.Domain.Interfaces;

namespace UserLibrary.Infrastructure.Persistence.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            return await _context.Books
                .AsNoTracking()
                .Where(book => book.UserId == userId)
                .OrderBy(book => book.Title)
                .ToListAsync(cancellationToken);
        }

        public async Task<Book?> GetByIdAsync(int id, int userId, CancellationToken cancellationToken = default)
        {
            return await _context.Books
                .FirstOrDefaultAsync(book => book.Id == id && book.UserId == userId, cancellationToken);
        }

        public async Task<Book> AddAsync(Book book, CancellationToken cancellationToken = default)
        {
            await _context.Books.AddAsync(book, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return book;
        }

        public async Task UpdateAsync(Book book, CancellationToken cancellationToken = default)
        {
            _context.Books.Update(book);

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(Book book, CancellationToken cancellationToken = default)
        {
            _context.Books.Remove(book);

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
