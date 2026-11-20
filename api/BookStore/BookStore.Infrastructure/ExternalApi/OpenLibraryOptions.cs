namespace BookStore.Infrastructure.ExternalApi;

public class OpenLibraryOptions
{
    public string ApiUrl { get; set; } = string.Empty;

    public List<string> Fields { get; set; } = [];

    public List<string> AllowedSearchAttributes { get; set; } = [];
}
