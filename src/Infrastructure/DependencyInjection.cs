using BookApi.Application.Interfaces;
using BookApi.Domain.Interfaces;
using BookApi.Infrastructure.Authentication;
using BookApi.Infrastructure.Data;
using BookApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IAuthorRepository, AuthorRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
