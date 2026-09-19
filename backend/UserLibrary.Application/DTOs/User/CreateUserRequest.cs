using System.ComponentModel.DataAnnotations;

namespace UserLibrary.Application.DTOs.User
{
    public class CreateUserRequest
    {
        [Required]
        [MaxLength(Domain.Entities.User.NameMaxLength)]
        public required string Name { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(Domain.Entities.User.EmailMaxLength)]
        public required string Email { get; set; }

        [Required]
        [MinLength(PasswordMinLength)]
        [MaxLength(PasswordMaxLength)]
        public required string Password { get; set; }

        public const int PasswordMinLength = 8;
        public const int PasswordMaxLength = 128;
    }
}
