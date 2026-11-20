using BookStore.Domain.Books.Entities;

namespace BookStore.Application.Features.Books.SearchOpenLibrary;

public class OpenLibraryResult
{
    public int NumFound { get; set; }

    public List<OpenLibraryBook> Docs { get; set; } = [];
}
