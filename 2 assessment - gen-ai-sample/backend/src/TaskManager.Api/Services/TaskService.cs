using TaskManager.Api.Dtos;
using TaskManager.Api.Models;
using TaskManager.Api.Repositories;

namespace TaskManager.Api.Services;

/// <inheritdoc cref="ITaskService"/>
public class TaskService(ITaskRepository repository) : ITaskService
{
    public async Task<IReadOnlyList<TaskResponse>> GetAllAsync(int userId, CancellationToken cancellationToken = default)
    {
        var tasks = await repository.GetAllAsync(userId, cancellationToken);
        return tasks.Select(ToResponse).ToList();
    }

    public async Task<TaskResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await repository.GetByIdAsync(id, cancellationToken);
        return task is null ? null : ToResponse(task);
    }

    public async Task<TaskResponse> CreateAsync(int userId, CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Status = request.Status,
            DueDate = request.DueDate,
            UserId = userId
        };

        var created = await repository.AddAsync(task, cancellationToken);
        return ToResponse(created);
    }

    public async Task<TaskResponse?> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var task = await repository.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return null;
        }

        task.Title = request.Title.Trim();
        task.Description = request.Description.Trim();
        task.Status = request.Status;
        task.DueDate = request.DueDate;

        await repository.UpdateAsync(task, cancellationToken);
        return ToResponse(task);
    }

    public async Task<TaskResponse?> FinishAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await repository.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return null;
        }

        task.Status = TaskItemStatus.Done;
        await repository.UpdateAsync(task, cancellationToken);
        return ToResponse(task);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await repository.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return false;
        }

        await repository.DeleteAsync(task, cancellationToken);
        return true;
    }

    private static TaskResponse ToResponse(TaskItem task) =>
        new(task.Id, task.Title, task.Description, task.Status, task.DueDate, task.UserId);
}
