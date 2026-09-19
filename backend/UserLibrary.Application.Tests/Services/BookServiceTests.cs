using NSubstitute;
using UserLibrary.Application.DTOs.Book;
using UserLibrary.Application.Exceptions;
using UserLibrary.Application.Services;
using UserLibrary.Domain.Entities.Enums;
using UserLibrary.Domain.Interfaces;
using DomainBook = UserLibrary.Domain.Entities.Book;

namespace UserLibrary.Application.Tests.Services
{
    public class BookServiceTests
    {
        private const int UserId = 7;
        private const int OtherUserId = 99;

        private readonly IBookRepository _bookRepository = Substitute.For<IBookRepository>();
        private readonly BookService _sut;

        public BookServiceTests()
        {
            _sut = new BookService(_bookRepository);
        }

        private static DomainBook ExistingBook(int id = 1) =>
            new(id, "Dune", "Frank Herbert", Genre.ScienceFiction, ReadingStatus.Reading, UserId);

        [Fact]
        public async Task GetAllAsync_ReturnsBooksOfTheGivenUser()
        {
            _bookRepository.GetAllByUserIdAsync(UserId, Arg.Any<CancellationToken>())
                .Returns(new[] { ExistingBook(1), ExistingBook(2) });

            var books = (await _sut.GetAllAsync(UserId)).ToList();

            Assert.Equal(2, books.Count);
            Assert.Equal([1, 2], books.Select(b => b.Id));
        }

        [Fact]
        public async Task GetAllAsync_ScopesTheQueryToTheUser()
        {
            _bookRepository.GetAllByUserIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
                .Returns([]);

            await _sut.GetAllAsync(UserId);

            await _bookRepository.Received(1).GetAllByUserIdAsync(UserId, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsTheBook()
        {
            _bookRepository.GetByIdAsync(1, UserId, Arg.Any<CancellationToken>()).Returns(ExistingBook());

            var book = await _sut.GetByIdAsync(1, UserId);

            Assert.Equal(1, book.Id);
            Assert.Equal("Dune", book.Title);
            Assert.Equal("Frank Herbert", book.Author);
            Assert.Equal(Genre.ScienceFiction, book.Genre);
            Assert.Equal(ReadingStatus.Reading, book.Status);
        }

        [Fact]
        public async Task GetByIdAsync_WhenBookBelongsToAnotherUser_Throws()
        {
            _bookRepository.GetByIdAsync(1, OtherUserId, Arg.Any<CancellationToken>()).Returns((DomainBook?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetByIdAsync(1, OtherUserId));
        }

        [Fact]
        public async Task CreateAsync_AssignsTheBookToTheUser()
        {
            _bookRepository.AddAsync(Arg.Any<DomainBook>(), Arg.Any<CancellationToken>())
                .Returns(call => call.Arg<DomainBook>());

            var request = new CreateBookRequest
            {
                Title = "Dracula",
                Author = "Bram Stoker",
                Genre = Genre.Horror,
                Status = ReadingStatus.WantToRead
            };

            await _sut.CreateAsync(request, UserId);

            await _bookRepository.Received(1).AddAsync(
                Arg.Is<DomainBook>(b => b.UserId == UserId && b.Title == "Dracula" && b.Author == "Bram Stoker"),
                Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task CreateAsync_ReturnsThePersistedBook()
        {
            _bookRepository.AddAsync(Arg.Any<DomainBook>(), Arg.Any<CancellationToken>())
                .Returns(new DomainBook(10, "Dracula", "Bram Stoker", Genre.Horror, ReadingStatus.WantToRead, UserId));

            var response = await _sut.CreateAsync(new CreateBookRequest
            {
                Title = "Dracula",
                Author = "Bram Stoker",
                Genre = Genre.Horror,
                Status = ReadingStatus.WantToRead
            }, UserId);

            Assert.Equal(10, response.Id);
            Assert.Equal("Dracula", response.Title);
        }

        [Fact]
        public async Task UpdateAsync_AppliesTheChanges()
        {
            var book = ExistingBook();
            _bookRepository.GetByIdAsync(1, UserId, Arg.Any<CancellationToken>()).Returns(book);

            await _sut.UpdateAsync(new UpdateBookRequest
            {
                Id = 1,
                Title = "Dracula",
                Author = "Bram Stoker",
                Genre = Genre.Horror,
                Status = ReadingStatus.Read
            }, UserId);

            Assert.Equal("Dracula", book.Title);
            Assert.Equal("Bram Stoker", book.Author);
            Assert.Equal(Genre.Horror, book.Genre);
            Assert.Equal(ReadingStatus.Read, book.Status);
            await _bookRepository.Received(1).UpdateAsync(book, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task UpdateAsync_KeepsTheOriginalOwner()
        {
            var book = ExistingBook();
            _bookRepository.GetByIdAsync(1, UserId, Arg.Any<CancellationToken>()).Returns(book);

            await _sut.UpdateAsync(new UpdateBookRequest
            {
                Id = 1,
                Title = "Dracula",
                Author = "Bram Stoker",
                Genre = Genre.Horror,
                Status = ReadingStatus.Read
            }, UserId);

            Assert.Equal(UserId, book.UserId);
        }

        [Fact]
        public async Task UpdateAsync_WhenBookBelongsToAnotherUser_Throws()
        {
            _bookRepository.GetByIdAsync(1, OtherUserId, Arg.Any<CancellationToken>()).Returns((DomainBook?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _sut.UpdateAsync(new UpdateBookRequest
            {
                Id = 1,
                Title = "Dracula",
                Author = "Bram Stoker",
                Genre = Genre.Horror,
                Status = ReadingStatus.Read
            }, OtherUserId));

            await _bookRepository.DidNotReceive().UpdateAsync(Arg.Any<DomainBook>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task DeleteAsync_RemovesTheBook()
        {
            var book = ExistingBook();
            _bookRepository.GetByIdAsync(1, UserId, Arg.Any<CancellationToken>()).Returns(book);

            await _sut.DeleteAsync(1, UserId);

            await _bookRepository.Received(1).DeleteAsync(book, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task DeleteAsync_WhenBookBelongsToAnotherUser_Throws()
        {
            _bookRepository.GetByIdAsync(1, OtherUserId, Arg.Any<CancellationToken>()).Returns((DomainBook?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeleteAsync(1, OtherUserId));

            await _bookRepository.DidNotReceive().DeleteAsync(Arg.Any<DomainBook>(), Arg.Any<CancellationToken>());
        }
    }
}
