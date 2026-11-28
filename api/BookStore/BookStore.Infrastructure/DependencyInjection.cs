using BookStore.Application.Features.Books.SearchOpenLibrary;
using BookStore.Domain.Books;
using BookStore.Domain.Data;
using BookStore.Infrastructure.Database;
using BookStore.Infrastructure.ExternalApi;
using BookStore.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddBookStoreInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<OpenLibraryOptions>(config.GetSection(OpenLibraryOptions.SectionName));

        services.AddDbContext<DataContext>(opts =>
        {
            opts.UseSqlite(config.GetConnectionString("DefaultConnection"));
        });

        services.AddHttpClient<IOpenLibrary>();
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IOpenLibrary, OpenLibrary>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
