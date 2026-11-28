using BookStore.Application.Features.Books.SearchOpenLibrary;
using BookStore.Domain.Books;
using BookStore.Domain.Utilities;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace BookStore.Infrastructure.ExternalApi;

public class OpenLibrary(IOptions<OpenLibraryOptions> options, HttpClient httpClient, IBookRepository bookRepository) : IOpenLibrary
{
    private readonly HttpClient http = httpClient;
    private readonly OpenLibraryOptions settings = options.Value;
    private readonly IBookRepository bookRepo = bookRepository;
    private readonly List<string> allowedSearchAttrs = [SearchOpenLibraryBy.Author, SearchOpenLibraryBy.ISBN, SearchOpenLibraryBy.Title];

    public async Task<OpenLibraryResult> SearchAsync(string searchTerm, string searchBy, int pageNumber, int pageSize)
    {
        HttpResponseMessage? httpResponse = null;

        try
        {
            EnsureSearchByAttributeIsAllowed(searchBy);

            var openLibKeys = await bookRepo.GetOpenLibraryKeysAsync(searchTerm, searchBy);

            http.BaseAddress = new Uri(settings.ApiUrl);
            http.Timeout = new TimeSpan(0, 0, settings.SecondsBeforeTimeout);

            httpResponse = await http.GetAsync($"?q={searchBy}:{searchTerm}&fields={string.Join(", ", settings.Fields)}&sort={searchBy}&page={pageNumber}&limit={pageSize + openLibKeys.Count}");

            httpResponse.EnsureSuccessStatusCode();

            var json = await httpResponse.Content.ReadAsStringAsync();

            var jsonSettings = new JsonSerializerSettings()
            {
                ContractResolver = new LowerCaseUnderscoreContractResolver()
            };

            var openLibraryResult = JsonConvert.DeserializeObject<OpenLibraryResult>(json, jsonSettings);

            if (openLibKeys.Count > 0)
                openLibraryResult?.Docs = openLibraryResult.Docs.FindAll(d => !openLibKeys.Contains(d.Key)).Take(pageSize).ToList();

            return openLibraryResult!;
        }
        catch (Exception ex)
        {
            var msg = (ex.InnerException is TimeoutException)
                ? $"Request for Open Library API search timed out, excceding the configured {settings.SecondsBeforeTimeout} seconds to complete."
                : "Request to the Open Library API failed. Please try again. If the issue continues, try a different search term";

            var appEx = new ApplicationException(msg, ex);
            if (httpResponse is not null)
                appEx.Data.Add("OpenLibraryHttpCode", (int)httpResponse.StatusCode);

            throw appEx;
        }
    } 

    private void EnsureSearchByAttributeIsAllowed(string searchByAttribute)
    {
        if (!allowedSearchAttrs.Contains(searchByAttribute))
        {
            var sb = new StringBuilder("Open Library can only be searched by ");

            sb.Append(StringOperations.JoinWordsForSentence(allowedSearchAttrs, "and"));

            sb.Append('.');

            throw new ApplicationException(sb.ToString()) 
            { 
                Data = { 
                    { "HttpCode", HttpStatusCode.BadRequest } 
                } 
            };
        }
    }
}

public class LowerCaseUnderscoreContractResolver : DefaultContractResolver
{
    private readonly Regex regex = new("(?!(^[A-Z]))([A-Z])");

    protected override string ResolvePropertyName(string propertyName)
    {
        return regex.Replace(propertyName, "_$2").ToLower();
    }
}
