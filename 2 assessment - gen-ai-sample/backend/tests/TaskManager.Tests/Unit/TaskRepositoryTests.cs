using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.Models;
using TaskManager.Api.Repositories;

namespace TaskManager.Tests.Unit;

/// <summary>
/// Exercises <see cref="TaskRepository"/> against a real (in-memory) SQLite
/// database so the EF Core mapping is covered too.
/// </summary>
public class TaskRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly TaskRepository _repository;

    public TaskRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();
        _repository = new TaskRepository(_context);
    }

    private async Task<User> SeedUserAsync(string email = "owner@taskmanager.local")
    {
        var user = new User { Name = "Owner", Email = email, Password = "secret" };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    [Fact]
    public async Task AddAsync_PersistsTheTaskAndAssignsAnId()
    {
        var user = await SeedUserAsync();

        var created = await _repository.AddAsync(new TaskItem
        {
            Title = "Write docs",
            Description = "Explain the layers",
            UserId = user.Id
        });

        Assert.True(created.Id > 0);
        Assert.Equal(1, await _context.Tasks.CountAsync());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOnlyTheTasksOfThatUser()
    {
        var owner = await SeedUserAsync();
        var other = await SeedUserAsync("other@taskmanager.local");

        await _repository.AddAsync(new TaskItem { Title = "Mine", UserId = owner.Id });
        await _repository.AddAsync(new TaskItem { Title = "Theirs", UserId = other.Id });

        var result = await _repository.GetAllAsync(owner.Id);

        Assert.Single(result);
        Assert.Equal("Mine", result[0].Title);
    }

    [Fact]
    public async Task GetAllAsync_OrdersByDueDateAndPutsUndatedTasksLast()
    {
        var user = await SeedUserAsync();

        await _repository.AddAsync(new TaskItem { Title = "No date", UserId = user.Id });
        await _repository.AddAsync(new TaskItem { Title = "Later", DueDate = new DateTime(2026, 5, 1), UserId = user.Id });
        await _repository.AddAsync(new TaskItem { Title = "Sooner", DueDate = new DateTime(2026, 1, 1), UserId = user.Id });

        var result = await _repository.GetAllAsync(user.Id);

        Assert.Equal(["Sooner", "Later", "No date"], result.Select(t => t.Title));
    }

    [Fact]
    public async Task UpdateAsync_WritesTheNewValues()
    {
        var user = await SeedUserAsync();
        var created = await _repository.AddAsync(new TaskItem { Title = "Draft", UserId = user.Id });

        created.Title = "Final";
        created.Status = TaskItemStatus.Done;
        await _repository.UpdateAsync(created);

        var reloaded = await _repository.GetByIdAsync(created.Id);
        Assert.Equal("Final", reloaded!.Title);
        Assert.Equal(TaskItemStatus.Done, reloaded.Status);
    }

    [Fact]
    public async Task DeleteAsync_RemovesTheTask()
    {
        var user = await SeedUserAsync();
        var created = await _repository.AddAsync(new TaskItem { Title = "Temporary", UserId = user.Id });

        await _repository.DeleteAsync(created);

        Assert.Null(await _repository.GetByIdAsync(created.Id));
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}
