using Microsoft.EntityFrameworkCore;
using UserLibrary.Domain.Entities;
using UserLibrary.Domain.Entities.Enums;
using UserLibrary.Infrastructure.Persistence.Repositories;

namespace UserLibrary.Infrastructure.Tests.Persistence
{
    public class BookRepositoryTests : DatabaseTestBase
    {
        private readonly BookRepository _sut;
        private readonly int _ownerId;
        private readonly int _otherUserId;

        public BookRepositoryTests()
        {
            _sut = new BookRepository(Context);

            var owner = new User("Luiz", "luiz@example.com", "hashed");
            var other = new User("Ana", "ana@example.com", "hashed");

            Context.Users.AddRange(owner, other);
            Context.SaveChanges();

            _ownerId = owner.Id;
            _otherUserId = other.Id;

            Context.ChangeTracker.Clear();
        }

        private Book NewBook(string title = "Dune", int? userId = null) =>
            new(title, "Frank Herbert", Genre.ScienceFiction, ReadingStatus.Reading, userId ?? _ownerId);

        [Fact]
        public async Task AddAsync_AssignsGeneratedIdentity()
        {
            var book = await _sut.AddAsync(NewBook());

            Assert.True(book.Id > 0);
        }

        [Fact]
        public async Task AddAsync_PersistsTheBookWithItsOwner()
        {
            await _sut.AddAsync(NewBook());
            Context.ChangeTracker.Clear();

            var persisted = await Context.Books.SingleAsync();

            Assert.Equal("Dune", persisted.Title);
            Assert.Equal("Frank Herbert", persisted.Author);
            Assert.Equal(Genre.ScienceFiction, persisted.Genre);
            Assert.Equal(ReadingStatus.Reading, persisted.Status);
            Assert.Equal(_ownerId, persisted.UserId);
        }

        [Fact]
        public async Task EnumsArePersistedAsReadableText()
        {
            await _sut.AddAsync(NewBook());
            Context.ChangeTracker.Clear();

            var genres = await Context.Database.SqlQueryRaw<string>("SELECT genre FROM books").ToListAsync();

            Assert.Equal("ScienceFiction", Assert.Single(genres));
        }

        [Fact]
        public async Task GetAllByUserIdAsync_ReturnsOnlyBooksOwnedByThatUser()
        {
            await _sut.AddAsync(NewBook("Dune"));
            await _sut.AddAsync(NewBook("Dracula", _otherUserId));
            Context.ChangeTracker.Clear();

            var books = (await _sut.GetAllByUserIdAsync(_ownerId)).ToList();

            Assert.Equal("Dune", Assert.Single(books).Title);
        }

        [Fact]
        public async Task GetAllByUserIdAsync_OrdersByTitle()
        {
            await _sut.AddAsync(NewBook("Neuromancer"));
            await _sut.AddAsync(NewBook("Dracula"));
            await _sut.AddAsync(NewBook("Dune"));
            Context.ChangeTracker.Clear();

            var titles = (await _sut.GetAllByUserIdAsync(_ownerId)).Select(book => book.Title).ToList();

            Assert.Equal(["Dracula", "Dune", "Neuromancer"], titles);
        }

        [Fact]
        public async Task GetAllByUserIdAsync_WhenUserHasNoBooks_ReturnsEmpty()
        {
            Assert.Empty(await _sut.GetAllByUserIdAsync(_otherUserId));
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsTheBook()
        {
            var created = await _sut.AddAsync(NewBook());
            Context.ChangeTracker.Clear();

            var found = await _sut.GetByIdAsync(created.Id, _ownerId);

            Assert.NotNull(found);
            Assert.Equal("Dune", found.Title);
        }

        [Fact]
        public async Task GetByIdAsync_WhenBookBelongsToAnotherUser_ReturnsNull()
        {
            var created = await _sut.AddAsync(NewBook());
            Context.ChangeTracker.Clear();

            Assert.Null(await _sut.GetByIdAsync(created.Id, _otherUserId));
        }

        [Fact]
        public async Task UpdateAsync_PersistsTheChanges()
        {
            var created = await _sut.AddAsync(NewBook());
            Context.ChangeTracker.Clear();

            var book = await _sut.GetByIdAsync(created.Id, _ownerId);
            book!.Update("Dracula", "Bram Stoker", Genre.Horror, ReadingStatus.Read);

            await _sut.UpdateAsync(book);
            Context.ChangeTracker.Clear();

            var persisted = await Context.Books.SingleAsync();

            Assert.Equal("Dracula", persisted.Title);
            Assert.Equal("Bram Stoker", persisted.Author);
            Assert.Equal(Genre.Horror, persisted.Genre);
            Assert.Equal(ReadingStatus.Read, persisted.Status);
        }

        [Fact]
        public async Task DeleteAsync_RemovesTheBook()
        {
            var created = await _sut.AddAsync(NewBook());
            Context.ChangeTracker.Clear();

            var book = await _sut.GetByIdAsync(created.Id, _ownerId);
            await _sut.DeleteAsync(book!);
            Context.ChangeTracker.Clear();

            Assert.Empty(await Context.Books.ToListAsync());
        }

        [Fact]
        public async Task DeletingAUserCascadesToTheirBooks()
        {
            await _sut.AddAsync(NewBook());
            Context.ChangeTracker.Clear();

            var owner = await Context.Users.SingleAsync(user => user.Id == _ownerId);
            Context.Users.Remove(owner);
            await Context.SaveChangesAsync();
            Context.ChangeTracker.Clear();

            Assert.Empty(await Context.Books.ToListAsync());
        }
    }
}
