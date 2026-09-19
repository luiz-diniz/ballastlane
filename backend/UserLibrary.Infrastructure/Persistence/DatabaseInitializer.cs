using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UserLibrary.Application.Interfaces;

namespace UserLibrary.Infrastructure.Persistence
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            if (context.Database.IsNpgsql())
                await context.Database.MigrateAsync(cancellationToken);
            else
                await context.Database.EnsureCreatedAsync(cancellationToken);

            await DatabaseSeeder.SeedAsync(context, passwordHasher, cancellationToken);
        }
    }
}
