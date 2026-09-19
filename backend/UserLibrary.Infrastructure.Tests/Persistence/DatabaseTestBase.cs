using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using UserLibrary.Infrastructure.Persistence;

namespace UserLibrary.Infrastructure.Tests.Persistence
{
    public abstract class DatabaseTestBase : IDisposable
    {
        private readonly SqliteConnection _connection;

        protected AppDbContext Context { get; }

        protected DatabaseTestBase()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new AppDbContext(options);
            Context.Database.EnsureCreated();
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();

            GC.SuppressFinalize(this);
        }
    }
}
