using TaskManager.Api.Models;

namespace TaskManager.Api.Data;

/// <summary>
/// Creates the SQLite schema and inserts the single default user the sample
/// logs in with. Safe to call on every startup — it is a no-op once seeded.
/// </summary>
public static class DatabaseSeeder
{
    public const string DefaultUserName = "Demo User";
    public const string DefaultUserEmail = "demo@taskmanager.local";
    public const string DefaultUserPassword = "demo1234";

    public static void Seed(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Users.Any())
        {
            return;
        }

        var user = new User
        {
            Name = DefaultUserName,
            Email = DefaultUserEmail,
            Password = DefaultUserPassword,
            Tasks =
            [
                new TaskItem
                {
                    Title = "Read the project README",
                    Description = "Get familiar with how this sample is wired together.",
                    Status = TaskItemStatus.Done,
                    DueDate = DateTime.UtcNow.Date.AddDays(-1)
                },
                new TaskItem
                {
                    Title = "Plan the sprint",
                    Description = "Break the next milestone into small tasks.",
                    Status = TaskItemStatus.InProgress,
                    DueDate = DateTime.UtcNow.Date.AddDays(2)
                },
                new TaskItem
                {
                    Title = "Write the release notes",
                    Description = "Summarise what changed for the stakeholders.",
                    Status = TaskItemStatus.Pending,
                    DueDate = DateTime.UtcNow.Date.AddDays(5)
                }
            ]
        };

        context.Users.Add(user);
        context.SaveChanges();
    }
}
