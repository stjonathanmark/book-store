using BookStore.Application.Features.Books.SearchOpenLibrary;
using BookStore.Domain.Books;
using BookStore.Domain.Books.Entities;
using BookStore.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Text;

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
        List<string> values = [];
        if (value.Contains('.'))
            values.AddRange(value.Split('.'));

        values.Add(value);

        List<string> searchBys = [SearchOpenLibraryBy.Author, SearchOpenLibraryBy.ISBN, SearchOpenLibraryBy.Title];

        searchBy = searchBy.ToLower();
        if (!searchBys.Contains(searchBy)) return [];

        var sb = new StringBuilder();
        var first = true;
        foreach (string val in values)
        {
            if (string.IsNullOrWhiteSpace(val))
                continue;

            sb.Append($"{(!first ? " || " : string.Empty)}{searchBy}.ToLower().Contains(\"{val.ToLower().Trim()}\")");

            if (first)
                first = false;
        }

        var query = set.Where(sb.ToString());

        return await query.Select(b => b.OpenLibraryKey).ToListAsync();
    }

    public async Task<int> NumberOfBooksWithOpenLibaryKey(string openLibraryKey)
    {
        return await set.CountAsync(b => b.OpenLibraryKey == openLibraryKey);
    }
}
