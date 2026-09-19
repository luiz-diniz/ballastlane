using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Dtos;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

/// <summary>
/// CRUD endpoints for tasks. The owner is passed as a query string/route value
/// because this sample has no authentication to derive it from.
/// </summary>
[ApiController]
[Route("api/tasks")]
public class TasksController(ITaskService taskService) : ControllerBase
{
    /// <summary>Lists every task owned by <paramref name="userId"/>.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaskResponse>>> GetAll(
        [FromQuery] int userId,
        CancellationToken cancellationToken)
    {
        return Ok(await taskService.GetAllAsync(userId, cancellationToken));
    }

    /// <summary>Returns a single task.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var task = await taskService.GetByIdAsync(id, cancellationToken);
        return task is null ? NotFound() : Ok(task);
    }

    /// <summary>Creates a task for <paramref name="userId"/>.</summary>
    [HttpPost]
    public async Task<ActionResult<TaskResponse>> Create(
        [FromQuery] int userId,
        [FromBody] CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var created = await taskService.CreateAsync(userId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Replaces every field of an existing task.</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaskResponse>> Update(
        int id,
        [FromBody] UpdateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await taskService.UpdateAsync(id, request, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>Marks a task as done.</summary>
    [HttpPatch("{id:int}/finish")]
    public async Task<ActionResult<TaskResponse>> Finish(int id, CancellationToken cancellationToken)
    {
        var finished = await taskService.FinishAsync(id, cancellationToken);
        return finished is null ? NotFound() : Ok(finished);
    }

    /// <summary>Deletes a task.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await taskService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
