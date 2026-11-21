using BookStore.Application.Features.Books.SearchOpenLibrary;
using BookStore.Domain.Books;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

namespace BookStore.Infrastructure.ExternalApi;

public class OpenLibrary : IOpenLibrary
{
    private readonly OpenLibraryOptions settings;
    private readonly IBookRepository books;
    private readonly List<string> allowedSearchAttrs = [SearchOpenLibraryBy.Author, SearchOpenLibraryBy.ISBN, SearchOpenLibraryBy.Title];

    public OpenLibrary(IOptions<OpenLibraryOptions> options, IBookRepository bookRepository)
    {
        settings = options.Value;
        books = bookRepository;
    }

    public async Task<OpenLibraryResult> SearchAsync(string searchTerm, string searchBy, int pageNumber, int pageSize)
    {
        EnsureSearchByAttributeIsAllowed(searchBy);

        HttpClient http = new()
        {
            BaseAddress = new Uri(settings.ApiUrl)
        };

        var httpResponse = await http.GetAsync($"?q={searchBy}:{searchTerm}&fields={string.Join(", ", settings.Fields)}&sort={searchBy}&page={pageNumber}&limit={pageSize}");

        httpResponse.EnsureSuccessStatusCode();

        var json = await httpResponse.Content.ReadAsStringAsync();

        var openLibraryResult = JsonConvert.DeserializeObject<OpenLibraryResult>(json);

        var openLibKeys = await books.GetOpenLibraryKeysAsync(searchTerm, searchBy);

        if (openLibKeys.Count > 0)
            openLibraryResult?.Docs = openLibraryResult.Docs.FindAll(d => !openLibKeys.Contains(d.Key));

        return openLibraryResult!;
    }

    private void EnsureSearchByAttributeIsAllowed(string searchByAttribute)
    {
        if (!allowedSearchAttrs.Contains(searchByAttribute))
        {
            var sb = new StringBuilder("Open Library can only be searched by ");

            if (allowedSearchAttrs.Count == 1)
                sb.Append($"{allowedSearchAttrs.First()}.");
            else if (allowedSearchAttrs.Count == 2)
                sb.Append($"{allowedSearchAttrs[0]} and {allowedSearchAttrs[0]}.");
            else
            {
                var lastIdx = allowedSearchAttrs.Count - 1;
                for (int i = 0; i < allowedSearchAttrs.Count; i++)
                {
                    var attrToAppend = (i > 0 && i < lastIdx
                        ? ", "
                        : i == lastIdx 
                            ? ", and "
                            : string.Empty) + $"{allowedSearchAttrs[i]}";

                    sb.Append(attrToAppend);
                }

                sb.Append(".");
            }

            throw new ApplicationException(sb.ToString());
        }
    }
}
