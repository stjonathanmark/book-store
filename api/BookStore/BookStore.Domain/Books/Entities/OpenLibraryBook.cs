namespace BookStore.Domain.Books.Entities;

public class OpenLibraryBook : BaseBook
{
    public List<string> AuthorName { get; set; } = [];

    public List<string> Isbn { get; set; } = [];

    public string Key { get; set; } = string.Empty;

    public int FirstPublishYear { get; set; }

    public int? CoverI { get; set; }

    public static implicit operator Book(OpenLibraryBook openLibBook)
    {
        return new()
        {
            Title = openLibBook.Title,
            Author = string.Join(", ", openLibBook.AuthorName),
            Isbn = openLibBook.Isbn.FirstOrDefault() ?? string.Empty,
            PublishedYear = openLibBook.FirstPublishYear,
            Description = openLibBook.Description,
            OpenLibraryKey = openLibBook.Key,
            CoverUrl = openLibBook.CoverI!.Value.ToString()
        };
    }
}
