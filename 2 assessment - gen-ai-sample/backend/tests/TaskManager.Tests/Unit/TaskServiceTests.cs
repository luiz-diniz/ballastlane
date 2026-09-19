using Moq;
using TaskManager.Api.Dtos;
using TaskManager.Api.Models;
using TaskManager.Api.Repositories;
using TaskManager.Api.Services;

namespace TaskManager.Tests.Unit;

/// <summary>Business rules of <see cref="TaskService"/> with a mocked repository.</summary>
public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repository = new(MockBehavior.Strict);
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _service = new TaskService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_MapsEveryTaskOfTheUser()
    {
        _repository
            .Setup(r => r.GetAllAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new TaskItem { Id = 10, Title = "First", UserId = 1 },
                new TaskItem { Id = 11, Title = "Second", UserId = 1, Status = TaskItemStatus.Done }
            ]);

        var result = await _service.GetAllAsync(1);

        Assert.Equal(2, result.Count);
        Assert.Equal("First", result[0].Title);
        Assert.Equal(TaskItemStatus.Done, result[1].Status);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenTaskDoesNotExist()
    {
        _repository
            .Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        Assert.Null(await _service.GetByIdAsync(99));
    }

    [Fact]
    public async Task CreateAsync_TrimsTextAndAssignsTheOwner()
    {
        TaskItem? persisted = null;
        _repository
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .Callback<TaskItem, CancellationToken>((task, _) => persisted = task)
            .ReturnsAsync((TaskItem task, CancellationToken _) =>
            {
                task.Id = 7;
                return task;
            });

        var response = await _service.CreateAsync(3, new CreateTaskRequest
        {
            Title = "  Buy milk  ",
            Description = "  two litres  ",
            Status = TaskItemStatus.InProgress,
            DueDate = new DateTime(2026, 1, 1)
        });

        Assert.Equal(7, response.Id);
        Assert.Equal("Buy milk", response.Title);
        Assert.Equal("two litres", response.Description);
        Assert.Equal(3, response.UserId);
        Assert.Equal(TaskItemStatus.InProgress, persisted!.Status);
    }

    [Fact]
    public async Task UpdateAsync_OverwritesEveryField()
    {
        var existing = new TaskItem
        {
            Id = 5,
            Title = "Old",
            Description = "Old description",
            Status = TaskItemStatus.Pending,
            UserId = 1
        };

        _repository
            .Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        _repository
            .Setup(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var response = await _service.UpdateAsync(5, new UpdateTaskRequest
        {
            Title = "New",
            Description = "New description",
            Status = TaskItemStatus.InProgress,
            DueDate = new DateTime(2026, 3, 4)
        });

        Assert.NotNull(response);
        Assert.Equal("New", response!.Title);
        Assert.Equal("New description", response.Description);
        Assert.Equal(TaskItemStatus.InProgress, response.Status);
        Assert.Equal(new DateTime(2026, 3, 4), response.DueDate);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenTaskDoesNotExist()
    {
        _repository
            .Setup(r => r.GetByIdAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        Assert.Null(await _service.UpdateAsync(42, new UpdateTaskRequest { Title = "x" }));
    }

    [Fact]
    public async Task FinishAsync_SetsStatusToDone()
    {
        var existing = new TaskItem { Id = 5, Title = "Ship it", Status = TaskItemStatus.InProgress };

        _repository
            .Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        _repository
            .Setup(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var response = await _service.FinishAsync(5);

        Assert.Equal(TaskItemStatus.Done, response!.Status);
        _repository.Verify(r => r.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_AndRemovesTheTask()
    {
        var existing = new TaskItem { Id = 8, Title = "Obsolete" };

        _repository
            .Setup(r => r.GetByIdAsync(8, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        _repository
            .Setup(r => r.DeleteAsync(existing, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        Assert.True(await _service.DeleteAsync(8));
        _repository.Verify(r => r.DeleteAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenTaskDoesNotExist()
    {
        _repository
            .Setup(r => r.GetByIdAsync(8, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        Assert.False(await _service.DeleteAsync(8));
    }
}
