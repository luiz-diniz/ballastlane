using System.ComponentModel.DataAnnotations;
using TaskManager.Api.Models;

namespace TaskManager.Api.Dtos;

/// <summary>Task shape returned by the API.</summary>
public record TaskResponse(
    int Id,
    string Title,
    string Description,
    TaskItemStatus Status,
    DateTime? DueDate,
    int UserId);

/// <summary>Payload used to create a task.</summary>
public class CreateTaskRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

    public DateTime? DueDate { get; set; }
}

/// <summary>Payload used to replace a task. All fields are overwritten.</summary>
public class UpdateTaskRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

    public DateTime? DueDate { get; set; }
}
