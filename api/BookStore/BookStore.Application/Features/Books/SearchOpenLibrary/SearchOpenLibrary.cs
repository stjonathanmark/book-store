using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Application.Paging;
using BookStore.Domain.Books.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;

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

    public class Handler(IOpenLibrary openLibrary) : BaseHandler<Query, Response>
    {
        public override async Task<Response> Handle(Query request, CancellationToken cancellationToken)
           => await HandleMultiEntityQueryAsync<Query, Response, OpenLibraryBook>(
               request, 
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
