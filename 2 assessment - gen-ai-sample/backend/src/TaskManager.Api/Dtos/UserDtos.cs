using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Dtos;

/// <summary>Credentials posted to /api/users/login.</summary>
public class LoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

/// <summary>User shape returned by the API. Never includes the password.</summary>
public record UserResponse(int Id, string Name, string Email);
