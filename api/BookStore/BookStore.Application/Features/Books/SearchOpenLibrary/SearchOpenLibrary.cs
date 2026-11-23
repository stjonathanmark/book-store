using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Application.AbstractDto.Validators;
using BookStore.Application.Paging;
using BookStore.Domain.Books.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace BookStore.Application.Features.Books.SearchOpenLibrary;

public static class SearchOpenLibrary
{
    [RequestType(Name = "Search Open Library")]
    public class Query : MultiEntityRequest<Response>
    {
        public string SearchTerm { get; set; } = string.Empty;

        public string SearchBy { get; set; } = "Title";
    }

    public class Response : MultiEntityResponse<OpenLibraryBook>
    { }

    public class Validator : MultiEntityRequestValidator<Query, Response>
    {
        private readonly List<string> allowedSearchBys = [SearchOpenLibraryBy.Author, SearchOpenLibraryBy.ISBN, SearchOpenLibraryBy.Title];

        public Validator()
        {
            RuleFor(q => q.SearchTerm)
                .NotEmpty().WithMessage("Search term is required.");

            RuleFor(q => q.SearchBy)
                .NotEmpty().WithMessage("A search by is required.")
                .Must(searchBy => allowedSearchBys.Contains(searchBy)).WithMessage(GetSearchByErrorMessage());
        }

        // TODO: Find a central location for this functionality that can be accessed anywhere it is needed in the application
        private string GetSearchByErrorMessage()
        {
            var sb = new StringBuilder("Open Library can only be searched by ");

            if (allowedSearchBys.Count == 1)
                sb.Append($"{allowedSearchBys.First()}.");
            else if (allowedSearchBys.Count == 2)
                sb.Append($"{allowedSearchBys[0]} and {allowedSearchBys[0]}.");
            else
            {
                var lastIdx = allowedSearchBys.Count - 1;
                for (int i = 0; i < allowedSearchBys.Count; i++)
                {
                    var attrToAppend = (i > 0 && i < lastIdx
                        ? ", "
                        : i == lastIdx
                            ? ", and "
                            : string.Empty) + $"{allowedSearchBys[i]}";

                    sb.Append(attrToAppend);
                }

                sb.Append('.');
            }

            return sb.ToString();
        }
    }

    public class Handler(IOpenLibrary openLibrary, IValidator<Query> validator) : BaseHandler<Query, Response>
    {
        public override async Task<Response> Handle(Query request, CancellationToken cancellationToken)
           => await HandleMultiEntityQueryAsync<Query, Response, OpenLibraryBook>(
               request, 
               validator,
               HttpStatusCode.OK, 
               async (request) =>
               {
                   var result = await openLibrary.SearchAsync(request.SearchTerm, request.SearchBy, request.PageNumber!.Value, request.PageSize!.Value);

                   return (result.NumFound, result.Docs);
               });
    }
}

[ApiController]
[Route("api/catalog")]
public class SearchOpenLibraryController(ISender sender) : ControllerBase
{
    [HttpGet("search")]
    public async Task<IActionResult> SearchOpenLibrary(SearchOpenLibrary.Query request)
    {
        var response = await sender.Send(request);

        return StatusCode(response.HttpCode, response);
    }
}
