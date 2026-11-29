using BookStore.Domain.Books.Entities;
using BookStore.Domain.Data.Repositories;

namespace BookStore.Domain.Books;

public interface IBookRepository : IBaseRepository<Book, int>
{
    Task<List<GenreOption>> GetGenreOptionsAsync();

    Task<List<string>> GetOpenLibraryKeysAsync(string value, string searchBy);

    Task<int> NumberOfBooksWithOpenLibaryKey(string openLibraryKey);
}
