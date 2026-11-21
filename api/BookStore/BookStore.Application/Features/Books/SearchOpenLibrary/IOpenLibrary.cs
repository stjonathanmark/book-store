namespace BookStore.Application.Features.Books.SearchOpenLibrary;

public interface IOpenLibrary
{
    Task<OpenLibraryResult> SearchAsync(string searchTerm, string searchBy, int pageNumber, int pageSize);
}
