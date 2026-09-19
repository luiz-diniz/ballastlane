using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserLibrary.Application.Interfaces;
using UserLibrary.Domain.Interfaces;
using UserLibrary.Infrastructure.Persistence;
using UserLibrary.Infrastructure.Persistence.Repositories;
using UserLibrary.Infrastructure.Security;

namespace UserLibrary.Infrastructure
{
    public static class DependencyInjection
    {
        public const string ConnectionStringName = "Postgres";

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString(ConnectionStringName)));

            services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IBookRepository, BookRepository>();

            services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
            services.AddSingleton<ITokenService, JwtTokenService>();

            return services;
        }
    }
}
