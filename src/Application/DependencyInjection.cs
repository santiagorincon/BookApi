using BookApi.Application.Interfaces;
using BookApi.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BookApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IAuthorService, AuthorService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}