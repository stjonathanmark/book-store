using BookStore.Application.Features.Books;
using BookStore.Domain.Books;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

namespace BookStore.Infrastructure.ExternalApi;

public class OpenLibrary(IOptions<OpenLibraryOptions> options, IBookRepository bookRepository) : IOpenLibrary
{
    private readonly OpenLibraryOptions settings = options.Value;
    private readonly IBookRepository books = bookRepository;

    public async Task<OpenLibraryResult> Search(string searchTerm, string searchBy, int pageNumber, int pageSize)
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
        var allowedAttrs = settings.AllowedSearchAttributes;

        if (allowedAttrs.Contains(searchByAttribute))
        {
            var sb = new StringBuilder("Open Library can only be searched by ");

            if (allowedAttrs.Count == 1)
                sb.Append($"{allowedAttrs.First()}.");
            else if (allowedAttrs.Count == 2)
                sb.Append($"{allowedAttrs[0]} and {allowedAttrs[0]}.");
            else
            {
                var lastIdx = allowedAttrs.Count - 1;
                for (int i = 0; i < lastIdx; i++)
                {
                    var attrToAppend = (i > 0 && i < lastIdx
                        ? ", "
                        : i == lastIdx 
                            ? ", and "
                            : string.Empty) + $"{allowedAttrs[i]}.";

                    sb.Append(attrToAppend);
                }
            }

            throw new Exception(sb.ToString());
        }
    }
}
