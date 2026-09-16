using UserLibrary.Domain.Entities.Enums;

namespace UserLibrary.Domain.Entities
{
    public class Book
    {
        public int? Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public Genre Genre { get; set; }
        public ReadingStatus Status { get; set; }

        public Book(string title, string author, Genre genre, ReadingStatus status)
        {
            BaseValidation(title, author);

            Title = title;
            Author = author;
            Genre = genre;
            Status = status;
        }

        public Book(int id, string title, string author, Genre genre, ReadingStatus status)
        {
            BaseValidation(title, author);

            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id));

            Id = id;
            Title = title;
            Author = author;
            Genre = genre;
            Status = status;
        }

        private void BaseValidation(string title, string author)
        {
            if (string.IsNullOrEmpty(title))
                throw new ArgumentNullException(nameof(title));

            if (string.IsNullOrEmpty(author))
                throw new ArgumentNullException(nameof(author));
        }
    }
}