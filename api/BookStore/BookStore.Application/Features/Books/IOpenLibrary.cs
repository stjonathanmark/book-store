namespace BookStore.Application.Features.Books;

public interface IOpenLibrary
{
    Task<OpenLibraryResult> Search(string searchTerm, string searchBy, int pageNumber, int pageSize);
}
