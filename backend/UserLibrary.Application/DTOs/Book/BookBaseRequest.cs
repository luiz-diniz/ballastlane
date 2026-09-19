using System.ComponentModel.DataAnnotations;
using UserLibrary.Domain.Entities.Enums;

namespace UserLibrary.Application.DTOs.Book
{
    public abstract class BookBaseRequest
    {
        [Required]
        [MaxLength(Domain.Entities.Book.TitleMaxLength)]
        public required string Title { get; set; }

        [Required]
        [MaxLength(Domain.Entities.Book.AuthorMaxLength)]
        public required string Author { get; set; }

        [EnumDataType(typeof(Genre))]
        public Genre Genre { get; set; }

        [EnumDataType(typeof(ReadingStatus))]
        public ReadingStatus Status { get; set; }
    }
}
