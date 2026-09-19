using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;

namespace TaskManager.Tests.Unit;

/// <summary>The default user must exist exactly once, however often we seed.</summary>
public class DatabaseSeederTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;

    public DatabaseSeederTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _context = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options);
    }

    [Fact]
    public void Seed_CreatesTheDefaultUserWithSampleTasks()
    {
        DatabaseSeeder.Seed(_context);

        var user = _context.Users.Include(u => u.Tasks).Single();
        Assert.Equal(DatabaseSeeder.DefaultUserEmail, user.Email);
        Assert.Equal(DatabaseSeeder.DefaultUserPassword, user.Password);
        Assert.Equal(3, user.Tasks.Count);
    }

    [Fact]
    public void Seed_IsIdempotent()
    {
        DatabaseSeeder.Seed(_context);
        DatabaseSeeder.Seed(_context);

        Assert.Equal(1, _context.Users.Count());
        Assert.Equal(3, _context.Tasks.Count());
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}
