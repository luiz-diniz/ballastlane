namespace TaskManager.Api.Models;

/// <summary>
/// A person who owns tasks. This sample ships with a single seeded user and has
/// no real authentication, so the password is stored as plain text on purpose.
/// </summary>
public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public List<TaskItem> Tasks { get; set; } = [];
}
