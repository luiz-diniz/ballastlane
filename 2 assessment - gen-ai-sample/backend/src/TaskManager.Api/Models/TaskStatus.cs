namespace TaskManager.Api.Models;

/// <summary>
/// Lifecycle of a task. Stored as an integer in SQLite.
/// </summary>
public enum TaskItemStatus
{
    Pending = 0,
    InProgress = 1,
    Done = 2
}
