using System.ComponentModel.DataAnnotations;

namespace UserLibrary.Application.DTOs.Auth
{
    public class AuthRequest
    {
        [Required]
        [EmailAddress]
        [MaxLength(Domain.Entities.User.EmailMaxLength)]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }
    }
}
