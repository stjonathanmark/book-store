using BookStore.Domain.Books.Entities;

namespace BookStore.Application.Features.Books;

public class OpenLibraryResult
{
    public int NumFound { get; set; }

    public List<OpenLibraryBook> Docs { get; set; } = [];
}
