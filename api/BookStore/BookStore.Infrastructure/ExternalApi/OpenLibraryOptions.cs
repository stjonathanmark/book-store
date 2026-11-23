namespace BookStore.Infrastructure.ExternalApi;

public class OpenLibraryOptions
{
   public const string SectionName = "BookStore:OpenLibrary";

    public string ApiUrl { get; set; } = string.Empty;

    public List<string> Fields { get; set; } = [];

    public int SecondsBeforeTimeout { get; set; }
}
