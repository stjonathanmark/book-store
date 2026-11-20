using BookStore.Application.Features.Books.SearchOpenLibrary;
using BookStore.Domain.Books;
using BookStore.Domain.Books.Entities;
using BookStore.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly DbSet<Book> books;

    public BookRepository(DataContext context)
    {
        books = context.Set<Book>();
    }

    public async Task<List<string>> GetOpenLibraryKeysAsync(string value, string searchBy)
    {
        var query = searchBy switch
        {
            SearchOpenLibraryBy.Author => books.Where(b => b.Author.Contains(value)),
            SearchOpenLibraryBy.ISBN => books.Where(b => b.Isbn.Contains(value)),
            SearchOpenLibraryBy.Title => books.Where(b => b.Title.Contains(value)),
            _ => books
        };

        return await query.Select(b => b.OpenLibraryKey).ToListAsync();
    }
}
