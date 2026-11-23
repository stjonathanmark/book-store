using BookStore.Application.Features.Books.CreateBook;
using BookStore.Application.Paging;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddBookStoreApplication(this IServiceCollection services)
    {
        services.AddMediatR(opts =>
        {
            opts.RegisterServicesFromAssembly(typeof(Pager).Assembly);
        });

        services.AddValidatorsFromAssemblyContaining<CreateBook.Validator>();

        return services;
    }
}
