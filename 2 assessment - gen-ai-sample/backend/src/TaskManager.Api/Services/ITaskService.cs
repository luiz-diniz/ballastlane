using TaskManager.Api.Dtos;

namespace TaskManager.Api.Services;

/// <summary>Business rules for tasks. Returns DTOs, never entities.</summary>
public interface ITaskService
{
    Task<IReadOnlyList<TaskResponse>> GetAllAsync(int userId, CancellationToken cancellationToken = default);

    Task<TaskResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<TaskResponse> CreateAsync(int userId, CreateTaskRequest request, CancellationToken cancellationToken = default);

    Task<TaskResponse?> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default);

    /// <summary>Marks a task as <see cref="Models.TaskItemStatus.Done"/>.</summary>
    Task<TaskResponse?> FinishAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Returns false when there is no task with that id.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
