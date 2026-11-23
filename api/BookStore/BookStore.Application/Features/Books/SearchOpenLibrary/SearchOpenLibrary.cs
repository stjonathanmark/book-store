using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Application.AbstractDto.Validators;
using BookStore.Domain.Books.Entities;
using BookStore.Domain.Utilities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;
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
                .NotEmpty().WithMessage("Search by is required.")
                .Must(searchBy => allowedSearchBys.Contains(searchBy)).WithMessage($"Search by must be {StringOperations.JoinWordsForSentence(allowedSearchBys, "or")}.");
        }
    }

    public class Handler(ILogger<Handler> logger, IOpenLibrary openLibrary, IValidator<Query> validator) : BaseHandler<Query, Response>(logger)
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
