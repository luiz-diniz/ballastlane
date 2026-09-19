using UserLibrary.Domain.Entities;
using UserLibrary.Domain.Entities.Enums;

namespace UserLibrary.Domain.Tests.Entities
{
    public class BookTests
    {
        private const int OwnerId = 7;

        private static Book CreateBook() =>
            new("Dune", "Frank Herbert", Genre.ScienceFiction, ReadingStatus.Reading, OwnerId);

        [Fact]
        public void Constructor_WithValidData_SetsProperties()
        {
            var book = CreateBook();

            Assert.Equal(0, book.Id);
            Assert.Equal("Dune", book.Title);
            Assert.Equal("Frank Herbert", book.Author);
            Assert.Equal(Genre.ScienceFiction, book.Genre);
            Assert.Equal(ReadingStatus.Reading, book.Status);
            Assert.Equal(OwnerId, book.UserId);
        }

        [Fact]
        public void Constructor_TrimsTitleAndAuthor()
        {
            var book = new Book("  Dune  ", "  Frank Herbert  ", Genre.ScienceFiction, ReadingStatus.Read, OwnerId);

            Assert.Equal("Dune", book.Title);
            Assert.Equal("Frank Herbert", book.Author);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_WithoutTitle_Throws(string? title)
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new Book(title!, "Frank Herbert", Genre.ScienceFiction, ReadingStatus.Read, OwnerId));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_WithoutAuthor_Throws(string? author)
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new Book("Dune", author!, Genre.ScienceFiction, ReadingStatus.Read, OwnerId));
        }

        [Fact]
        public void Constructor_WithTitleLongerThanAllowed_Throws()
        {
            var title = new string('a', Book.TitleMaxLength + 1);

            Assert.ThrowsAny<ArgumentException>(() =>
                new Book(title, "Frank Herbert", Genre.ScienceFiction, ReadingStatus.Read, OwnerId));
        }

        [Fact]
        public void Constructor_WithAuthorLongerThanAllowed_Throws()
        {
            var author = new string('a', Book.AuthorMaxLength + 1);

            Assert.ThrowsAny<ArgumentException>(() =>
                new Book("Dune", author, Genre.ScienceFiction, ReadingStatus.Read, OwnerId));
        }

        [Fact]
        public void Constructor_WithUndefinedGenre_Throws()
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new Book("Dune", "Frank Herbert", (Genre)99, ReadingStatus.Read, OwnerId));
        }

        [Fact]
        public void Constructor_WithUndefinedStatus_Throws()
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new Book("Dune", "Frank Herbert", Genre.ScienceFiction, (ReadingStatus)99, OwnerId));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_WithoutValidOwner_Throws(int userId)
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new Book("Dune", "Frank Herbert", Genre.ScienceFiction, ReadingStatus.Read, userId));
        }

        [Fact]
        public void Constructor_WithId_SetsId()
        {
            var book = new Book(42, "Dune", "Frank Herbert", Genre.ScienceFiction, ReadingStatus.Read, OwnerId);

            Assert.Equal(42, book.Id);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_WithNonPositiveId_Throws(int id)
        {
            Assert.ThrowsAny<ArgumentException>(() =>
                new Book(id, "Dune", "Frank Herbert", Genre.ScienceFiction, ReadingStatus.Read, OwnerId));
        }

        [Fact]
        public void Update_ReplacesEditableValues()
        {
            var book = new Book(42, "Dune", "Frank Herbert", Genre.ScienceFiction, ReadingStatus.WantToRead, OwnerId);

            book.Update("Dracula", "Bram Stoker", Genre.Horror, ReadingStatus.Read);

            Assert.Equal("Dracula", book.Title);
            Assert.Equal("Bram Stoker", book.Author);
            Assert.Equal(Genre.Horror, book.Genre);
            Assert.Equal(ReadingStatus.Read, book.Status);
        }

        [Fact]
        public void Update_KeepsIdentityAndOwner()
        {
            var book = new Book(42, "Dune", "Frank Herbert", Genre.ScienceFiction, ReadingStatus.WantToRead, OwnerId);

            book.Update("Dracula", "Bram Stoker", Genre.Horror, ReadingStatus.Read);

            Assert.Equal(42, book.Id);
            Assert.Equal(OwnerId, book.UserId);
        }

        [Fact]
        public void Update_WithInvalidData_Throws()
        {
            var book = CreateBook();

            Assert.ThrowsAny<ArgumentException>(() =>
                book.Update("", "Bram Stoker", Genre.Horror, ReadingStatus.Read));
        }

        [Fact]
        public void IsOwnedBy_ReturnsTrueOnlyForTheOwner()
        {
            var book = CreateBook();

            Assert.True(book.IsOwnedBy(OwnerId));
            Assert.False(book.IsOwnedBy(OwnerId + 1));
        }
    }
}
