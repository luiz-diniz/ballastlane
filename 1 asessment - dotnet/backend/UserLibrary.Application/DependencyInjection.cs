using Microsoft.Extensions.DependencyInjection;
using UserLibrary.Application.Interfaces;
using UserLibrary.Application.Services;

namespace UserLibrary.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IBookService, BookService>();

            return services;
        }
    }
}
