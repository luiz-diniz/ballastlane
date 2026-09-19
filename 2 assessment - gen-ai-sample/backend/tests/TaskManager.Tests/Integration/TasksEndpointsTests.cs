using System.Net;
using System.Net.Http.Json;
using TaskManager.Api.Data;
using TaskManager.Api.Dtos;
using TaskManager.Api.Models;

namespace TaskManager.Tests.Integration;

/// <summary>End-to-end coverage of the HTTP surface, seeded database included.</summary>
public class TasksEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<int> LoginAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/users/login", new LoginRequest
        {
            Email = DatabaseSeeder.DefaultUserEmail,
            Password = DatabaseSeeder.DefaultUserPassword
        });

        response.EnsureSuccessStatusCode();
        var user = await response.Content.ReadFromJsonAsync<UserResponse>();
        return user!.Id;
    }

    [Fact]
    public async Task Login_WithTheSeededCredentials_ReturnsTheUser()
    {
        var response = await _client.PostAsJsonAsync("/api/users/login", new LoginRequest
        {
            Email = DatabaseSeeder.DefaultUserEmail,
            Password = DatabaseSeeder.DefaultUserPassword
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var user = await response.Content.ReadFromJsonAsync<UserResponse>();
        Assert.Equal(DatabaseSeeder.DefaultUserName, user!.Name);
    }

    [Fact]
    public async Task Login_WithABadPassword_Returns401()
    {
        var response = await _client.PostAsJsonAsync("/api/users/login", new LoginRequest
        {
            Email = DatabaseSeeder.DefaultUserEmail,
            Password = "nope"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsTheSeededTasks()
    {
        var userId = await LoginAsync();

        var tasks = await _client.GetFromJsonAsync<List<TaskResponse>>($"/api/tasks?userId={userId}");

        Assert.NotNull(tasks);
        Assert.NotEmpty(tasks!);
        Assert.All(tasks!, task => Assert.Equal(userId, task.UserId));
    }

    [Fact]
    public async Task FullCrudLifecycle_Works()
    {
        var userId = await LoginAsync();

        // Create
        var createResponse = await _client.PostAsJsonAsync($"/api/tasks?userId={userId}", new CreateTaskRequest
        {
            Title = "Integration task",
            Description = "Created from a test",
            DueDate = new DateTime(2026, 7, 1)
        });
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<TaskResponse>();
        Assert.Equal(TaskItemStatus.Pending, created!.Status);

        // Read
        var fetched = await _client.GetFromJsonAsync<TaskResponse>($"/api/tasks/{created.Id}");
        Assert.Equal("Integration task", fetched!.Title);

        // Update
        var updateResponse = await _client.PutAsJsonAsync($"/api/tasks/{created.Id}", new UpdateTaskRequest
        {
            Title = "Integration task (edited)",
            Description = "Updated from a test",
            Status = TaskItemStatus.InProgress,
            DueDate = new DateTime(2026, 8, 1)
        });
        updateResponse.EnsureSuccessStatusCode();
        var updated = await updateResponse.Content.ReadFromJsonAsync<TaskResponse>();
        Assert.Equal("Integration task (edited)", updated!.Title);
        Assert.Equal(TaskItemStatus.InProgress, updated.Status);

        // Finish
        var finishResponse = await _client.PatchAsync($"/api/tasks/{created.Id}/finish", null);
        finishResponse.EnsureSuccessStatusCode();
        var finished = await finishResponse.Content.ReadFromJsonAsync<TaskResponse>();
        Assert.Equal(TaskItemStatus.Done, finished!.Status);

        // Delete
        var deleteResponse = await _client.DeleteAsync($"/api/tasks/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var afterDelete = await _client.GetAsync($"/api/tasks/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, afterDelete.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutATitle_Returns400()
    {
        var userId = await LoginAsync();

        var response = await _client.PostAsJsonAsync($"/api/tasks?userId={userId}", new CreateTaskRequest
        {
            Title = string.Empty,
            Description = "No title"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_AnUnknownTask_Returns404()
    {
        var response = await _client.DeleteAsync("/api/tasks/987654");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
