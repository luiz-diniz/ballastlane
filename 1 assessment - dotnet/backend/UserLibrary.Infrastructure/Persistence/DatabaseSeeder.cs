using Microsoft.EntityFrameworkCore;
using UserLibrary.Application.Interfaces;
using UserLibrary.Domain.Entities;
using UserLibrary.Domain.Entities.Enums;

namespace UserLibrary.Infrastructure.Persistence
{
    public static class DatabaseSeeder
    {
        public const string DemoName = "Demo Reader";
        public const string DemoEmail = "demo@userlibrary.com";
        public const string DemoPassword = "Demo@12345";

        public static async Task SeedAsync(
            AppDbContext context,
            IPasswordHasher passwordHasher,
            CancellationToken cancellationToken = default)
        {
            if (await context.Users.AnyAsync(cancellationToken))
                return;

            var demoUser = new User(DemoName, DemoEmail, passwordHasher.Hash(DemoPassword));

            await context.Users.AddAsync(demoUser, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            var books = new[]
            {
                new Book("Dune", "Frank Herbert", Genre.ScienceFiction, ReadingStatus.Read, demoUser.Id),
                new Book("Neuromancer", "William Gibson", Genre.ScienceFiction, ReadingStatus.Reading, demoUser.Id),
                new Book("Dracula", "Bram Stoker", Genre.Horror, ReadingStatus.Read, demoUser.Id),
                new Book("The Hobbit", "J. R. R. Tolkien", Genre.Fantasy, ReadingStatus.Read, demoUser.Id),
                new Book("A Game of Thrones", "George R. R. Martin", Genre.Fantasy, ReadingStatus.WantToRead, demoUser.Id),
                new Book("Pride and Prejudice", "Jane Austen", Genre.Romance, ReadingStatus.WantToRead, demoUser.Id)
            };

            await context.Books.AddRangeAsync(books, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
