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

    public class Handler(IOpenLibrary openLibrary) : IRequestHandler<Query, Response>
    {
        public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
        {
            Response response;

            try
            {
                var result = await openLibrary.SearchAsync(request.SearchTerm, request.SearchBy, request.PageNumber!.Value, request.PageSize!.Value);

                response = new()
                {
                    HttpCode = (int)HttpStatusCode.OK,
                    Entities = result.Docs,
                    Successful = true,
                    Message = request.DefaultSuccessMessage,
                    PagingInfo = new Pager(result.NumFound, request.PageNumber!.Value, request.PageSize!.Value, request.MaximumNumberOfPageLinks)
                };
            }
            catch(Exception ex)
            {
                response = new()
                {
                    HttpCode = (int)HttpStatusCode.InternalServerError,
                    Successful = false,
                    Message = ex is ApplicationException ? ex.Message : request.DefaultErrorMessage
                };
            }

            return response;
        }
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
