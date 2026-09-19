using Moq;
using TaskManager.Api.Dtos;
using TaskManager.Api.Models;
using TaskManager.Api.Repositories;
using TaskManager.Api.Services;

namespace TaskManager.Tests.Unit;

/// <summary>Credential checking in <see cref="UserService"/>.</summary>
public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repository = new(MockBehavior.Strict);
    private readonly UserService _service;

    public UserServiceTests()
    {
        _service = new UserService(_repository.Object);
    }

    private static User DemoUser() => new()
    {
        Id = 1,
        Name = "Demo User",
        Email = "demo@taskmanager.local",
        Password = "demo1234"
    };

    [Fact]
    public async Task LoginAsync_ReturnsTheUser_WhenCredentialsMatch()
    {
        _repository
            .Setup(r => r.GetByEmailAsync("demo@taskmanager.local", It.IsAny<CancellationToken>()))
            .ReturnsAsync(DemoUser());

        var response = await _service.LoginAsync(new LoginRequest
        {
            Email = "  demo@taskmanager.local  ",
            Password = "demo1234"
        });

        Assert.NotNull(response);
        Assert.Equal(1, response!.Id);
        Assert.Equal("Demo User", response.Name);
    }

    [Fact]
    public async Task LoginAsync_ReturnsNull_WhenPasswordIsWrong()
    {
        _repository
            .Setup(r => r.GetByEmailAsync("demo@taskmanager.local", It.IsAny<CancellationToken>()))
            .ReturnsAsync(DemoUser());

        var response = await _service.LoginAsync(new LoginRequest
        {
            Email = "demo@taskmanager.local",
            Password = "wrong"
        });

        Assert.Null(response);
    }

    [Fact]
    public async Task LoginAsync_ReturnsNull_WhenEmailIsUnknown()
    {
        _repository
            .Setup(r => r.GetByEmailAsync("nobody@taskmanager.local", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var response = await _service.LoginAsync(new LoginRequest
        {
            Email = "nobody@taskmanager.local",
            Password = "demo1234"
        });

        Assert.Null(response);
    }

    [Fact]
    public async Task GetByIdAsync_NeverExposesThePassword()
    {
        _repository
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(DemoUser());

        var response = await _service.GetByIdAsync(1);

        Assert.NotNull(response);
        Assert.DoesNotContain("demo1234", response!.ToString());
    }
}
