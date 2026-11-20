namespace BookStore.Domain.Books.Entities;

public abstract class BaseBook
{
    public string OpenLibraryKey { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int? PublishedYear { get; set; }
}
