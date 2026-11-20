namespace BookStore.Infrastructure.ExternalApi;

public class OpenLibraryOptions
{
    public string ApiUrl { get; set; } = string.Empty;

    public List<string> Fields { get; set; } = [];
}
