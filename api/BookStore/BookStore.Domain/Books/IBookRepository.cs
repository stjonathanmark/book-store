namespace BookStore.Domain.Books;

public interface IBookRepository
{
    Task<List<string>> GetOpenLibraryKeysAsync(string value, string searchBy);
}
