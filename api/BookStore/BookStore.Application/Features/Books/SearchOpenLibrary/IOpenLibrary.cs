namespace BookStore.Application.Features.Books.SearchOpenLibrary;

public interface IOpenLibrary
{
    Task<OpenLibraryResult> Search(string searchTerm, string searchBy, int pageNumber, int pageSize);
}
