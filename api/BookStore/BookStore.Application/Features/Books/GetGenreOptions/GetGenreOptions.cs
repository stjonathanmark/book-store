using BookStore.Application.AbstractDto.Requests;
using BookStore.Application.AbstractDto.Responses;
using BookStore.Domain.Books;
using BookStore.Domain.Books.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net;

namespace BookStore.Application.Features.Books.GetGenreOptions;

public static class GetGenreOptions
{
    [RequestType(Name = "Get Genre Options")]
    public class Query : BaseRequest<Response> { }

    public class Response : BaseResponse
    {
        public List<GenreOption> GenreOptions { get; set; } = [];
    }

    public class Handler(ILogger<Handler> logger, IBookRepository bookRepository) : BaseHandler<Query, Response>(logger)
    {
        private readonly IBookRepository bookRepo = bookRepository;

        public override Task<Response> Handle(Query request, CancellationToken cancellationToken)
            => HandleRequestAsync(
                request,
                null,
                HttpStatusCode.OK,
                async (request) =>
                {
                    var options = await bookRepo.GetGenreOptionsAsync();

                    return new Response()
                    {
                        GenreOptions = options
                    };
                });
    }
}

[ApiController]
[Route("api/books")]
public class GetGenreOptionsController(ISender sender) : ControllerBase
{
    [HttpGet("options/genres")]
    public async Task<IActionResult> GetGenreOptions([FromRoute] GetGenreOptions.Query request)
    {
        var response = await sender.Send(request);

        return StatusCode(response.HttpCode, response);
    }
}
