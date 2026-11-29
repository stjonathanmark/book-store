using BookStore.Application.Features.Books.SearchOpenLibrary;
using BookStore.Domain.Books;
using BookStore.Domain.Books.Entities;
using BookStore.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Repositories;

public class BookRepository : BaseRepository<Book, int>, IBookRepository
{
    public BookRepository(DataContext context)
        : base(context)
    { }

    public async Task<List<GenreOption>> GetGenreOptionsAsync()
    {
        return await context.Database.SqlQuery<GenreOption>($"""
            SELECT 
                COUNT(*) AS NumberOfBooksInGenre, 
                Genre 
            FROM 
                Books 
            GROUP BY 
                Genre
            ORDER BY
                Genre;
            """).ToListAsync();
    }

    public async Task<List<string>> GetOpenLibraryKeysAsync(string value, string searchBy)
    {
        var query = searchBy switch
        {
            SearchOpenLibraryBy.Author => set.Where(b => b.Author.ToLower().Contains(value.ToLower())),
            SearchOpenLibraryBy.ISBN => set.Where(b => b.Isbn.ToLower().Contains(value.ToLower())),
            SearchOpenLibraryBy.Title => set.Where(b => b.Title.ToLower().Contains(value.ToLower())),
            _ => set
        };

        return await query.Select(b => b.OpenLibraryKey).ToListAsync();
    }

    public async Task<int> NumberOfBooksWithOpenLibaryKey(string openLibraryKey)
    {
        return await set.CountAsync(b => b.OpenLibraryKey == openLibraryKey);
    }
}
