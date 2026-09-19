using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserLibrary.Infrastructure.Persistence;

namespace UserLibrary.Api.Tests
{
    public class ApiFactory : WebApplicationFactory<Program>
    {
        public const string SigningKey = "integration-tests-signing-key-0123456789-abcdefghij";

        public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly SqliteConnection _connection = new("DataSource=:memory:");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            _connection.Open();

            builder.UseEnvironment("Testing");

            builder.ConfigureAppConfiguration((_, configuration) =>
            {
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Issuer"] = "UserLibrary",
                    ["Jwt:Audience"] = "UserLibraryClient",
                    ["Jwt:SecretKey"] = SigningKey,
                    ["Jwt:ExpirationMinutes"] = "60",
                    ["ConnectionStrings:Postgres"] = string.Empty
                });
            });

            builder.ConfigureServices(services =>
            {
                var descriptors = services
                    .Where(descriptor => descriptor.ServiceType.FullName is not null
                        && descriptor.ServiceType.FullName.Contains("DbContextOptions"))
                    .ToList();

                foreach (var descriptor in descriptors)
                    services.Remove(descriptor);

                services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
                _connection.Dispose();
        }
    }
}
