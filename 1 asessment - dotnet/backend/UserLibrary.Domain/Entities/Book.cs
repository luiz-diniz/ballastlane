using System.Diagnostics.CodeAnalysis;
using UserLibrary.Domain.Entities.Enums;

namespace UserLibrary.Domain.Entities
{
    public class Book
    {
        public const int TitleMaxLength = 200;
        public const int AuthorMaxLength = 150;

        public int Id { get; private set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public Genre Genre { get; private set; }
        public ReadingStatus Status { get; private set; }
        public int UserId { get; private set; }

        public Book(string title, string author, Genre genre, ReadingStatus status, int userId)
        {
            if (userId <= 0)
                throw new ArgumentOutOfRangeException(nameof(userId));

            UserId = userId;

            SetValues(title, author, genre, status);
        }

        public Book(int id, string title, string author, Genre genre, ReadingStatus status, int userId)
            : this(title, author, genre, status, userId)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));

            Id = id;
        }

        public void Update(string title, string author, Genre genre, ReadingStatus status)
        {
            SetValues(title, author, genre, status);
        }

        public bool IsOwnedBy(int userId) => UserId == userId;

        [MemberNotNull(nameof(Title), nameof(Author))]
        private void SetValues(string title, string author, Genre genre, ReadingStatus status)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentNullException(nameof(title));

            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentNullException(nameof(author));

            if (title.Trim().Length > TitleMaxLength)
                throw new ArgumentException($"Title must be at most {TitleMaxLength} characters long.", nameof(title));

            if (author.Trim().Length > AuthorMaxLength)
                throw new ArgumentException($"Author must be at most {AuthorMaxLength} characters long.", nameof(author));

            if (!Enum.IsDefined(genre))
                throw new ArgumentOutOfRangeException(nameof(genre));

            if (!Enum.IsDefined(status))
                throw new ArgumentOutOfRangeException(nameof(status));

            Title = title.Trim();
            Author = author.Trim();
            Genre = genre;
            Status = status;
        }
    }
}
