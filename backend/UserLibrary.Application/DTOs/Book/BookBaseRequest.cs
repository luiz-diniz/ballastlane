using UserLibrary.Domain.Entities.Enums;

namespace UserLibrary.Application.DTOs.Book
{
    public abstract class BookBaseRequest
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public Genre Genre { get; set; }
        public ReadingStatus Status { get; set; }
    }
}
