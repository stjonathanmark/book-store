namespace BookStore.Domain.Books.Entities;

public class Book : BaseBook
{
    public int Id { get; set; }

    public string Author { get; set; } = string.Empty;

    public string Isbn { get; set; } = string.Empty;

    public string? CoverUrl { get; set; }

    public decimal Price { get; set; }

    public int? Stock { get; set; }
}
