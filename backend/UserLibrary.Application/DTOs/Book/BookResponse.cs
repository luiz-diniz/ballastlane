using UserLibrary.Domain.Entities.Enums;

namespace UserLibrary.Application.DTOs.Book
{
    public class BookResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public Genre Genre { get; set; }
        public ReadingStatus Status { get; set; }
    }
}
