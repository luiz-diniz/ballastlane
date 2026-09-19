using UserLibrary.Domain.Entities.Enums;

namespace UserLibrary.Application.DTOs.Book
{
    public class BookResponse
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Author { get; set; }
        public Genre Genre { get; set; }
        public ReadingStatus Status { get; set; }
    }
}
