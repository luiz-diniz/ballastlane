namespace TaskManager.Api.Models;

/// <summary>
/// A unit of work owned by a <see cref="User"/>.
/// Named TaskItem to avoid clashing with System.Threading.Tasks.Task.
/// </summary>
public class TaskItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

    public DateTime? DueDate { get; set; }

    public int UserId { get; set; }

    public User? User { get; set; }
}
