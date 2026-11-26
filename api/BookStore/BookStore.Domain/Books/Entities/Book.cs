namespace BookStore.Domain.Books.Entities;

public class Book : BaseBook
{
    public int Id { get; set; }

    public string Author { get; set; } = string.Empty;

    public string Isbn { get; set; } = string.Empty;

    public string OpenLibraryKey { get; set; } = string.Empty;

    public int? PublishedYear { get; set; }

    public Genre Genre { get; set; }

    public string GenreName => Genre.ToString();

    public string? CoverUrl { get; set; }

    public decimal Price { get; set; }

    public int? Stock { get; set; }
}
